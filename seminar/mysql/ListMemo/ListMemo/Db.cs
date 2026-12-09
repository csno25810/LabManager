using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ListMemo
{
    static class Db
    {
        const string ConnectionString =
            "Server=127.0.0.1;Port=3306;Database=listmemo;Uid=listmemo;Pwd=listmemo;SslMode=None;AllowPublicKeyRetrieval=True;Charset=utf8mb4;";

        public static MySqlConnection Open()
        {
            var conn = new MySqlConnection(ConnectionString);
            try
            {
                conn.Open();
                using (var cmd = new MySqlCommand(
                    "CREATE TABLE IF NOT EXISTS memo (" +
                    "id INT NOT NULL AUTO_INCREMENT, " +
                    "body VARCHAR(100) NOT NULL, " +
                    "PRIMARY KEY (id))", conn))
                {
                    cmd.ExecuteNonQuery();
                }
                return conn;
            }
            catch (MySqlException ex)
            {
                conn.Dispose();
                MessageBox.Show(
                    "MySQL に接続できません。\n準備.bat を実行して、MySQL が起動しているか確認してください。\n\n" + ex.Message,
                    "一覧メモ");
                return null;
            }
        }
    }
}
