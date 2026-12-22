using System;
using System.Data;

namespace LabManager
{
    /// <summary>
    /// 研究進捗 progress_log の登録と閲覧。
    /// 日誌 diary_log は読まない。
    /// </summary>
    public static class ProgressLogStore
    {
        public const string TableName = "progress_log";

        public static void EnsureSchema()
        {
            StudentCarteStore.EnsureSchema();
        }

        /// <summary>
        /// 全体、または学籍番号1人分の進捗。日付・学籍番号・氏名・タイトル・内容。
        /// </summary>
        public static bool TryList(string studentId, DataTable view, out string error)
        {
            error = null;
            view.Clear();
            EnsureSchema();

            string filter = "";
            string id = (studentId ?? "").Trim();
            if (id.Length > 0)
                filter = " WHERE p.student_id = '" + Escape(id) + "'";

            string sql = @"
                SELECT
                    DATE_FORMAT(p.progress_date, '%Y-%m-%d') AS `日付`,
                    p.student_id AS `学籍番号`,
                    IFNULL(i.name, '') AS `氏名`,
                    p.title AS `タイトル`,
                    p.content AS `内容`
                FROM progress_log p
                LEFT JOIN personal_info i ON i.student_id = p.student_id"
                + filter + @"
                ORDER BY p.progress_date DESC, p.student_id, p.id DESC";

            var raw = new DataTable();
            if (!Connector.TryTableReader(sql, raw, out error))
                return false;

            view.Columns.Clear();
            view.Columns.Add("日付");
            view.Columns.Add("学籍番号");
            view.Columns.Add("氏名");
            view.Columns.Add("タイトル");
            view.Columns.Add("内容");
            foreach (DataRow row in raw.Rows)
            {
                view.Rows.Add(
                    Convert.ToString(row["日付"]) ?? "",
                    Convert.ToString(row["学籍番号"]) ?? "",
                    Convert.ToString(row["氏名"]) ?? "",
                    Convert.ToString(row["タイトル"]) ?? "",
                    Convert.ToString(row["内容"]) ?? "");
            }

            return true;
        }

        public static bool TryInsert(string studentId, DateTime progressDate, string title, string content, out string error)
        {
            error = null;
            string id = (studentId ?? "").Trim();
            string titleText = (title ?? "").Trim();
            string contentText = (content ?? "").Trim();

            if (id.Length == 0)
            {
                error = "学籍番号を入力してください。";
                return false;
            }
            if (titleText.Length == 0)
            {
                error = "タイトルを入力してください。";
                return false;
            }
            if (contentText.Length == 0)
            {
                error = "内容を入力してください。";
                return false;
            }
            if (PersonalInfoHelper.IsTeacher(id))
            {
                error = "学生の学籍番号を指定してください。";
                return false;
            }

            EnsureSchema();
            if (!PersonExists(id, out error))
            {
                if (string.IsNullOrEmpty(error))
                    error = "その学籍番号は personal_info にありません。";
                return false;
            }

            string sql = $@"
                INSERT INTO progress_log (student_id, progress_date, title, content)
                VALUES ('{Escape(id)}', '{progressDate:yyyy-MM-dd}', '{Escape(titleText)}', '{Escape(contentText)}')";
            return Connector.TryExecuteCommand(sql, out error);
        }

        public static bool TryLoadStudents(DataTable table, out string error)
        {
            string sql = $@"
                SELECT student_id, name
                FROM personal_info
                WHERE {PersonalInfoHelper.SqlStudentsOnly}
                ORDER BY student_id";
            return Connector.TryTableReader(sql, table, out error);
        }

        private static bool PersonExists(string studentId, out string error)
        {
            var table = new DataTable();
            if (!Connector.TryTableReader(
                    $"SELECT 1 FROM personal_info WHERE student_id = '{Escape(studentId)}' LIMIT 1",
                    table,
                    out error))
                return false;
            return table.Rows.Count > 0;
        }

        private static string Escape(string value)
        {
            return (value ?? "").Replace("\\", "\\\\").Replace("'", "''");
        }
    }
}
