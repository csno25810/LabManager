using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace LabManager
{
    /// <summary>
    /// 操作ログ閲覧。operation_log を読む。
    /// duty_edit_log と touch_edit_log は別画面の履歴であり、ここには出さない。
    /// </summary>
    public class Form22 : Form
    {
        private readonly Setting settings;
        private readonly Label labelStatus;
        private readonly DataGridView grid;

        public Form22(Setting settings)
        {
            this.settings = settings ?? new Setting();

            Text = "21:操作ログ";
            Font = UiFonts.Get(9F);
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(980, 640);
            MinimumSize = new Size(800, 520);

            var title = new Label
            {
                Dock = DockStyle.Fill,
                Font = UiFonts.Get(14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Text = "操作ログ"
            };
            var help = new Label
            {
                Dock = DockStyle.Fill,
                Text =
                    "文献の登録・編集・削除・取込と、日直情報の登録などを operation_log に残します。\r\n" +
                    "出席状況の編集は duty_edit_log（MENU「13:出席状況編集」）、タッチ履歴の編集は touch_edit_log（MENU「17:タッチ履歴編集」）です。この画面には出しません。"
            };

            var buttonReload = new Button
            {
                Text = "再表示",
                Width = 80
            };
            buttonReload.Click += (sender, e) => Reload();
            var picker = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };
            picker.Controls.Add(buttonReload);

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
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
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

            Load += Form22_Load;
        }

        private void Form22_Load(object sender, EventArgs e)
        {
            Reload();
        }

        private void Reload()
        {
            if (!EnsureConnected())
            {
                labelStatus.Text = "データベースに接続できません。";
                grid.DataSource = null;
                return;
            }

            var table = new DataTable();
            if (!OperationLogStore.TryList(table, out string error))
            {
                labelStatus.Text = error ?? "操作ログを読めません。";
                grid.DataSource = null;
                return;
            }

            grid.DataSource = table;
            if (grid.Columns.Count > 0)
            {
                foreach (DataGridViewColumn column in grid.Columns)
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                if (grid.Columns.Contains("内容の要約"))
                    grid.Columns["内容の要約"].FillWeight = 180;
            }

            if (table.Rows.Count == 0)
                labelStatus.Text = "未登録";
            else
                labelStatus.Text = table.Rows.Count + "件";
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
