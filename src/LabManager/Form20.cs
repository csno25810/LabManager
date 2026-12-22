using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace LabManager
{
    /// <summary>
    /// 進捗閲覧。学生ごと、および全体の一覧。
    /// 日付・学籍番号・氏名・タイトル・内容を出す。日誌は読まない。
    /// </summary>
    public class Form20 : Form
    {
        private sealed class StudentChoice
        {
            public string StudentId;
            public string Name;

            public override string ToString()
            {
                if (string.IsNullOrEmpty(StudentId))
                    return "（全体）";
                return StudentId + "  " + Name;
            }
        }

        private readonly Setting settings;
        private readonly ComboBox comboStudent;
        private readonly Label labelStatus;
        private readonly DataGridView grid;
        private bool loadingStudents;

        public Form20(Setting settings)
        {
            this.settings = settings ?? new Setting();

            Text = "19:進捗閲覧";
            Font = UiFonts.Get(9F);
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(980, 640);
            MinimumSize = new Size(800, 520);

            var title = new Label
            {
                Dock = DockStyle.Fill,
                Font = UiFonts.Get(14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Text = "進捗閲覧"
            };
            var help = new Label
            {
                Dock = DockStyle.Fill,
                Text = "progress_log の研究進捗です。日誌（diary_log）は出しません。\r\n学生を選ぶとその人だけ、全体を選ぶと全員分が出ます。"
            };

            comboStudent = new ComboBox
            {
                Width = 280,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            var buttonShow = new Button
            {
                Text = "表示",
                Width = 80
            };
            var buttonRegister = new Button
            {
                Text = "進捗を登録",
                Width = 110
            };
            var picker = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };
            var pickerLabel = new Label
            {
                AutoSize = true,
                Padding = new Padding(0, 6, 8, 0),
                Text = "対象"
            };
            buttonShow.Click += (sender, e) => Reload();
            buttonRegister.Click += buttonRegister_Click;
            comboStudent.SelectedIndexChanged += (sender, e) =>
            {
                if (!loadingStudents)
                    Reload();
            };
            picker.Controls.Add(pickerLabel);
            picker.Controls.Add(comboStudent);
            picker.Controls.Add(buttonShow);
            picker.Controls.Add(buttonRegister);

            labelStatus = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Text = ""
            };
            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            var buttonClose = new Button
            {
                Text = "閉じる",
                Dock = DockStyle.Right,
                Width = 100
            };
            buttonClose.Click += (sender, e) => Close();
            var closeBar = new Panel { Dock = DockStyle.Fill };
            closeBar.Controls.Add(buttonClose);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 6,
                Padding = new Padding(8)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            layout.Controls.Add(title, 0, 0);
            layout.Controls.Add(help, 0, 1);
            layout.Controls.Add(picker, 0, 2);
            layout.Controls.Add(labelStatus, 0, 3);
            layout.Controls.Add(grid, 0, 4);
            layout.Controls.Add(closeBar, 0, 5);
            Controls.Add(layout);

            Load += Form20_Load;
        }

        private void Form20_Load(object sender, EventArgs e)
        {
            if (!EnsureConnected())
            {
                labelStatus.Text = "データベースに接続できません。";
                return;
            }

            LoadStudentChoices();
            Reload();
        }

        private void LoadStudentChoices()
        {
            loadingStudents = true;
            comboStudent.Items.Clear();
            comboStudent.Items.Add(new StudentChoice { StudentId = "", Name = "" });
            try
            {
                var table = new DataTable();
                if (!ProgressLogStore.TryLoadStudents(table, out string error))
                {
                    labelStatus.Text = "学生一覧を読めません。 " + error;
                    comboStudent.SelectedIndex = 0;
                    return;
                }

                foreach (DataRow row in table.Rows)
                {
                    comboStudent.Items.Add(new StudentChoice
                    {
                        StudentId = Convert.ToString(row["student_id"]) ?? "",
                        Name = Convert.ToString(row["name"]) ?? ""
                    });
                }
            }
            finally
            {
                loadingStudents = false;
            }

            comboStudent.SelectedIndex = 0;
        }

        private void Reload()
        {
            if (!EnsureConnected())
            {
                labelStatus.Text = "データベースに接続できません。";
                grid.DataSource = null;
                return;
            }

            var choice = comboStudent.SelectedItem as StudentChoice;
            string studentId = choice == null ? "" : choice.StudentId;
            var table = new DataTable();
            if (!ProgressLogStore.TryList(studentId, table, out string error))
            {
                labelStatus.Text = error ?? "進捗を読めません。";
                grid.DataSource = null;
                return;
            }

            grid.DataSource = table;
            if (grid.Columns.Count > 0)
            {
                foreach (DataGridViewColumn column in grid.Columns)
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                if (grid.Columns.Contains("内容"))
                    grid.Columns["内容"].FillWeight = 180;
            }

            string scope = string.IsNullOrEmpty(studentId) ? "全体" : "学籍番号 " + studentId;
            if (table.Rows.Count == 0)
                labelStatus.Text = scope + "　未登録";
            else
                labelStatus.Text = scope + "　" + table.Rows.Count + "件";
        }

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            using (var form = new Form21(settings))
                form.ShowDialog(this);
            Reload();
        }

        private bool EnsureConnected()
        {
            if (Connector.IsConnected)
                return true;

            return Connector.Connect(
                settings.UserID,
                settings.PassWd,
                settings.DataBaseName,
                settings.ServerIP);
        }
    }
}
