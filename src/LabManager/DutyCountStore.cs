using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace LabManager
{
    /// <summary>
    /// 学生番号ごとの日直担当回数と、調整月の指定。
    /// 授業日判定は既存の lab_calendar_day を使い、新しい祝日判定は作らない。
    /// </summary>
    public static class DutyCountStore
    {
        public const string CountTableHint = "duty_schedule";
        public const string AdjustTableName = "duty_adjust_month";

        private static bool schemaReady;

        private const string CreateAdjustTableSql =
            @"CREATE TABLE IF NOT EXISTS duty_adjust_month (
                adjust_year  INT NOT NULL,
                adjust_month INT NOT NULL,
                PRIMARY KEY (adjust_year, adjust_month)
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4";

        public static bool EnsureSchema()
        {
            if (schemaReady)
                return true;
            if (!Connector.IsConnected)
                return false;
            if (!Connector.TryExecuteCommand(CreateAdjustTableSql, out _))
                return false;
            schemaReady = true;
            return true;
        }

        public static bool TryLoadCounts(DataTable view, out string error)
        {
            error = null;
            view.Clear();
            EnsureSchema();

            string sql = $@"
                SELECT
                    p.student_id AS `学籍番号`,
                    p.name AS `氏名`,
                    COUNT(d.duty_date) AS `担当回数`
                FROM personal_info p
                LEFT JOIN duty_schedule d ON d.student_id = p.student_id
                WHERE p.student_id <> '@' AND p.student_id NOT LIKE 'T%'
                GROUP BY p.student_id, p.name
                ORDER BY COUNT(d.duty_date) DESC, p.student_id";

            var raw = new DataTable();
            if (!Connector.TryTableReader(sql, raw, out error))
                return false;

            view.Columns.Clear();
            view.Columns.Add("学籍番号");
            view.Columns.Add("氏名");
            view.Columns.Add("担当回数");
            foreach (DataRow row in raw.Rows)
            {
                view.Rows.Add(
                    Convert.ToString(row["学籍番号"]) ?? "",
                    Convert.ToString(row["氏名"]) ?? "",
                    Convert.ToString(row["担当回数"]) ?? "0");
            }

            return true;
        }

        public static Dictionary<string, int> LoadCountMap(out string error)
        {
            error = null;
            var map = new Dictionary<string, int>(StringComparer.Ordinal);
            var table = new DataTable();
            string sql = @"
                SELECT student_id, COUNT(*) AS cnt
                FROM duty_schedule
                GROUP BY student_id";
            if (!Connector.TryTableReader(sql, table, out error))
                return map;

            foreach (DataRow row in table.Rows)
            {
                string id = Convert.ToString(row["student_id"]) ?? "";
                if (id.Length == 0)
                    continue;
                map[id] = Convert.ToInt32(row["cnt"]);
            }

            return map;
        }

        public static bool IsAdjustMonth(int year, int month)
        {
            if (!EnsureSchema())
                return false;

            var table = new DataTable();
            if (!Connector.TryTableReader(
                    $"SELECT 1 FROM duty_adjust_month WHERE adjust_year = {year} AND adjust_month = {month} LIMIT 1",
                    table,
                    out _))
                return false;
            return table.Rows.Count > 0;
        }

        public static bool TrySetAdjustMonth(int year, int month, bool enabled, out string error)
        {
            error = null;
            if (month < 1 || month > 12)
            {
                error = "月は 1 から 12 です。";
                return false;
            }
            if (!EnsureSchema())
            {
                error = "調整月の表を用意できません。";
                return false;
            }

            if (enabled)
            {
                string sql = $@"
                    INSERT INTO duty_adjust_month (adjust_year, adjust_month)
                    VALUES ({year}, {month})
                    ON DUPLICATE KEY UPDATE adjust_month = adjust_month";
                return Connector.TryExecuteCommand(sql, out error);
            }

            return Connector.TryExecuteCommand(
                $"DELETE FROM duty_adjust_month WHERE adjust_year = {year} AND adjust_month = {month}",
                out error);
        }

        public static bool TryListAdjustMonths(DataTable view, out string error)
        {
            error = null;
            view.Clear();
            if (!EnsureSchema())
            {
                error = "調整月の表を用意できません。";
                return false;
            }

            string sql = @"
                SELECT
                    adjust_year AS `年`,
                    adjust_month AS `月`
                FROM duty_adjust_month
                ORDER BY adjust_year, adjust_month";
            var raw = new DataTable();
            if (!Connector.TryTableReader(sql, raw, out error))
                return false;

            view.Columns.Clear();
            view.Columns.Add("年");
            view.Columns.Add("月");
            foreach (DataRow row in raw.Rows)
            {
                view.Rows.Add(
                    Convert.ToString(row["年"]) ?? "",
                    Convert.ToString(row["月"]) ?? "");
            }

            return true;
        }

        public static string FormatCountChanges(Dictionary<string, int> before, Dictionary<string, int> after)
        {
            var ids = new SortedSet<string>(StringComparer.Ordinal);
            if (before != null)
            {
                foreach (string id in before.Keys)
                    ids.Add(id);
            }
            if (after != null)
            {
                foreach (string id in after.Keys)
                    ids.Add(id);
            }

            var sb = new StringBuilder();
            foreach (string id in ids)
            {
                int oldCount = 0;
                int newCount = 0;
                if (before != null)
                    before.TryGetValue(id, out oldCount);
                if (after != null)
                    after.TryGetValue(id, out newCount);
                if (oldCount == newCount)
                    continue;
                if (sb.Length > 0)
                    sb.Append("、");
                sb.Append(id);
                sb.Append(" ");
                sb.Append(oldCount);
                sb.Append("→");
                sb.Append(newCount);
            }

            return sb.Length == 0 ? "回数の変化なし" : sb.ToString();
        }
    }
}
