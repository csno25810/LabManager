using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ListMemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadMemos();
        }

        private void LoadMemos()
        {
            const string sql = "★SELECT文";
            if (sql.StartsWith("★"))
            {
                MessageBox.Show("★SELECT文 を、手順書の SELECT に書き換えてから、もう一度 F5 を押してください。");
                return;
            }

            listBox1.Items.Clear();
            using (var conn = Db.Open())
            {
                if (conn == null)
                    return;
                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        listBox1.Items.Add(reader.GetString(0));
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string text = textBox1.Text.Trim();
            if (text.Length == 0)
                return;

            const string sql = "★INSERT文";
            if (sql.StartsWith("★"))
            {
                MessageBox.Show("★INSERT文 を、手順書の INSERT に書き換えてください。");
                return;
            }

            using (var conn = Db.Open())
            {
                if (conn == null)
                    return;
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@body", text);
                    cmd.ExecuteNonQuery();
                }
            }

            textBox1.Clear();
            textBox1.Focus();
            LoadMemos();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
                return;
            label1.Text = listBox1.SelectedItem.ToString();
        }
    }
}
