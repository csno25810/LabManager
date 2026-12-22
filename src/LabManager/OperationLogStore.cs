using System;
using System.Data;

namespace LabManager
{
    /// <summary>
    /// 論文 6.2.4 の操作ログ。誰がいつどの操作をしたかを operation_log に残す。
    /// duty_edit_log（出席状況の編集）と touch_edit_log（タッチ履歴の編集）とは別表。
    /// 記録に失敗しても呼び出し元の処理は止めない。
    /// </summary>
    public static class OperationLogStore
    {
        public const string TableName = "operation_log";
        public const string UnloggedActor = "未ログイン";

        public const string ActionReferenceAdd = "文献登録";
        public const string ActionReferenceEdit = "文献編集";
        public const string ActionReferenceDelete = "文献削除";
        public const string ActionReferenceImport = "文献取込";
        public const string ActionDutyRegister = "日直登録";
        public const string ActionDutyDelete = "日直削除";
        public const string ActionDutySwap = "日直変更";
        public const string ActionDutyRosterSave = "曜日担当保存";
        public const string ActionDutyAdjust = "日直回数調整";
        public const string ActionFormAuthPass = "フォーム認証通過";
        public const string ActionFormAuthReject = "フォーム認証拒否";

        private static string currentActor = UnloggedActor;
        private static bool schemaReady;

        private const string CreateTableSql =
            @"CREATE TABLE IF NOT EXISTS operation_log (
                id           INT          NOT NULL AUTO_INCREMENT,
                operated_at  DATETIME     NOT NULL,
                actor        VARCHAR(80)  NOT NULL,
                action       VARCHAR(40)  NOT NULL,
                target       VARCHAR(120) NOT NULL DEFAULT '',
                summary      TEXT         NOT NULL,
                PRIMARY KEY (id),
                KEY idx_operation_log_time (operated_at),
                KEY idx_operation_log_action (action)
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4";

        /// <summary>
        /// いま画面から取れる操作者。ログインが無いときは「未ログイン」。
        /// </summary>
        public static string CurrentActor
        {
            get
            {
                string actor = (currentActor ?? "").Trim();
                return actor.Length == 0 ? UnloggedActor : actor;
            }
        }

        public static void SetActor(string actor)
        {
            string value = (actor ?? "").Trim();
            currentActor = value.Length == 0 ? UnloggedActor : value;
        }

        public static void SetActorFromSession(LabSession session)
        {
            if (session == null)
            {
                SetActor(UnloggedActor);
                return;
            }

            string loginId = (session.LoginId ?? "").Trim();
            string studentId = (session.StudentId ?? "").Trim();
            string name = (session.Name ?? "").Trim();
            string role = (session.Role ?? "").Trim();

            string idPart = loginId.Length > 0 ? loginId : studentId;
            if (idPart.Length == 0)
            {
                SetActor(UnloggedActor);
                return;
            }

            string actor = idPart;
            if (name.Length > 0)
                actor += " " + name;
            if (role.Length > 0)
                actor += " (" + role + ")";
            SetActor(actor);
        }

        public static void ClearActor()
        {
            currentActor = UnloggedActor;
        }

        public static bool EnsureSchema()
        {
            if (schemaReady)
                return true;
            if (!Connector.IsConnected)
                return false;
            if (!Connector.TryExecuteCommand(CreateTableSql, out _))
                return false;
            schemaReady = true;
            return true;
        }

        /// <summary>
        /// 操作を1件残す。失敗しても例外を投げず、出席記録などの本処理は止めない。
        /// </summary>
        public static void Record(string action, string target, string summary)
        {
            try
            {
                if (!Connector.IsConnected)
                    return;
                if (!EnsureSchema())
                    return;

                string actor = CurrentActor;
                string actionText = Truncate((action ?? "").Trim(), 40);
                string targetText = Truncate((target ?? "").Trim(), 120);
                string summaryText = (summary ?? "").Trim();
                if (actionText.Length == 0)
                    actionText = "操作";
                if (summaryText.Length == 0)
                    summaryText = actionText;

                string sql = $@"
                    INSERT INTO operation_log (operated_at, actor, action, target, summary)
                    VALUES (
                        '{DateTime.Now:yyyy-MM-dd HH:mm:ss}',
                        '{Escape(actor)}',
                        '{Escape(actionText)}',
                        '{Escape(targetText)}',
                        '{Escape(summaryText)}'
                    )";
                Connector.TryExecuteCommand(sql, out _);
            }
            catch
            {
                // ログ失敗は本処理を止めない
            }
        }

        public static bool TryList(DataTable view, out string error)
        {
            error = null;
            view.Clear();
            if (!EnsureSchema())
            {
                error = "操作ログの表を用意できません。";
                return false;
            }

            string sql = @"
                SELECT
                    DATE_FORMAT(operated_at, '%Y-%m-%d %H:%i:%s') AS `日時`,
                    actor AS `操作した人`,
                    action AS `操作の種類`,
                    target AS `対象`,
                    summary AS `内容の要約`
                FROM operation_log
                ORDER BY operated_at DESC, id DESC";

            var raw = new DataTable();
            if (!Connector.TryTableReader(sql, raw, out error))
                return false;

            view.Columns.Clear();
            view.Columns.Add("日時");
            view.Columns.Add("操作した人");
            view.Columns.Add("操作の種類");
            view.Columns.Add("対象");
            view.Columns.Add("内容の要約");
            foreach (DataRow row in raw.Rows)
            {
                view.Rows.Add(
                    Convert.ToString(row["日時"]) ?? "",
                    Convert.ToString(row["操作した人"]) ?? "",
                    Convert.ToString(row["操作の種類"]) ?? "",
                    Convert.ToString(row["対象"]) ?? "",
                    Convert.ToString(row["内容の要約"]) ?? "");
            }

            return true;
        }

        private static string Truncate(string value, int max)
        {
            if (string.IsNullOrEmpty(value) || value.Length <= max)
                return value ?? "";
            return value.Substring(0, max);
        }

        private static string Escape(string value)
        {
            return (value ?? "").Replace("\\", "\\\\").Replace("'", "''");
        }
    }
}
