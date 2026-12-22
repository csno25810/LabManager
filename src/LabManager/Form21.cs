using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace LabManager
{
    /// <summary>
    /// 同じPCから進捗を1件登録する。progress_log に保存する。日誌は書かない。
    /// </summary>
    public class Form21 : Form
    {
        private sealed class StudentChoice
        {
            public string StudentId;
            public string Name;

            public override string ToString()
            {
                return StudentId + "  " + Name;
            }
        }

        private readonly Setting settings;
        private readonly ComboBox comboStudent;
        private readonly DateTimePicker datePicker;
        private readonly TextBox textTitle;
        private readonly TextBox textContent;
        private readonly Label labelMessage;

        public Form21(Setting settings)
        {
            this.settings = settings ?? new Setting();

            Text = "20:進捗登録";
            Font = UiFonts.Get(10F);
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(640, 460);
            MinimumSize = new Size(560, 420);

            var title = new Label
            {
                Dock = DockStyle.Fill,
                Font = UiFonts.Get(14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Text = "進捗登録"
            };
            var help = new Label
            {
                Dock = DockStyle.Fill,
                Text = "学籍番号・日付・タイトル・内容を progress_log に1件保存します。日誌には書きません。"
            };

            comboStudent = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            datePicker = new DateTimePicker
            {
                Dock = DockStyle.Left,
                Width = 180,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };
            textTitle = new TextBox
            {
                Dock = DockStyle.Fill,
                MaxLength = 255
            };
            textContent = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                AcceptsReturn = true
            };
            labelMessage = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = Color.DarkRed,
                TextAlign = ContentAlignment.MiddleLeft,
                Text = ""
            };

            var fields = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 4
            };
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            fields.Controls.Add(MakeFieldLabel("学籍番号"), 0, 0);
            fields.Controls.Add(comboStudent, 1, 0);
            fields.Controls.Add(MakeFieldLabel("日付"), 0, 1);
            fields.Controls.Add(datePicker, 1, 1);
            fields.Controls.Add(MakeFieldLabel("タイトル"), 0, 2);
            fields.Controls.Add(textTitle, 1, 2);
            fields.Controls.Add(MakeFieldLabel("内容"), 0, 3);
            fields.Controls.Add(textContent, 1, 3);

            var buttonSave = new Button
            {
                Text = "登録",
                Width = 100,
                Height = 32
            };
            var buttonClose = new Button
            {
                Text = "閉じる",
                Width = 100,
                Height = 32
            };
            buttonSave.Click += buttonSave_Click;
            buttonClose.Click += (sender, e) => Close();
            AcceptButton = buttonSave;

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft
            };
            buttons.Controls.Add(buttonClose);
            buttons.Controls.Add(buttonSave);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                Padding = new Padding(12)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            layout.Controls.Add(title, 0, 0);
            layout.Controls.Add(help, 0, 1);
            layout.Controls.Add(fields, 0, 2);
            layout.Controls.Add(labelMessage, 0, 3);
            layout.Controls.Add(buttons, 0, 4);
            Controls.Add(layout);

            Load += Form21_Load;
        }

        private static Label MakeFieldLabel(string text)
        {
            return new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Text = text
            };
        }

        private void Form21_Load(object sender, EventArgs e)
        {
            if (!EnsureConnected())
            {
                labelMessage.Text = "データベースに接続できません。";
                return;
            }

            comboStudent.Items.Clear();
            var table = new DataTable();
            if (!ProgressLogStore.TryLoadStudents(table, out string error))
            {
                labelMessage.Text = "学生一覧を読めません。 " + error;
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

            if (comboStudent.Items.Count > 0)
                comboStudent.SelectedIndex = 0;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            labelMessage.ForeColor = Color.DarkRed;
            labelMessage.Text = "";

            if (!EnsureConnected())
            {
                labelMessage.Text = "データベースに接続できません。";
                return;
            }

            var choice = comboStudent.SelectedItem as StudentChoice;
            if (choice == null || string.IsNullOrWhiteSpace(choice.StudentId))
            {
                labelMessage.Text = "学籍番号を選んでください。";
                return;
            }

            string error;
            if (!ProgressLogStore.TryInsert(
                    choice.StudentId,
                    datePicker.Value.Date,
                    textTitle.Text,
                    textContent.Text,
                    out error))
            {
                labelMessage.Text = error ?? "登録できませんでした。";
                return;
            }

            labelMessage.ForeColor = Color.DarkGreen;
            labelMessage.Text = "登録しました。学籍番号 " + choice.StudentId;
            textTitle.Clear();
            textContent.Clear();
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
