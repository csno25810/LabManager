using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace LabManager
{
    /// <summary>
    /// 日直担当回数の確認と、調整月の指定。
    /// 実際の寄せは Form5 の自動割り振りが、指定した月だけ行う。
    /// </summary>
    public class Form24 : Form
    {
        private readonly Setting settings;
        private readonly DataGridView gridCounts;
        private readonly DataGridView gridMonths;
        private readonly NumericUpDown yearPicker;
        private readonly ComboBox monthPicker;
        private readonly Label labelStatus;

        public Form24(Setting settings)
        {
            this.settings = settings ?? new Setting();

            Text = "22:日直回数";
            Font = UiFonts.Get(9F);
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(860, 640);
            MinimumSize = new Size(720, 520);

            var title = new Label
            {
                Dock = DockStyle.Fill,
                Font = UiFonts.Get(14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Text = "日直回数の確認と調整月"
            };
            var help = new Label
            {
                Dock = DockStyle.Fill,
                Text =
                    "duty_schedule から学生番号ごとの担当回数を出します。調整月は三か月ごとを目安に指定します。\r\n" +
                    "調整月の自動割り振り（MENU「5:日直管理システム」）だけ、回数の多い学生を減らし少ない学生へ寄せます。調整月以外はこれまでの曜日可否と授業日判定のままです。授業日以外は lab_calendar_day を使います。"
            };

            gridCounts = MakeGrid();
            gridMonths = MakeGrid();

            yearPicker = new NumericUpDown
            {
                Minimum = 2020,
                Maximum = 2100,
                Value = DateTime.Today.Year,
                Width = 80
            };
            monthPicker = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 70
            };
            for (int m = 1; m <= 12; m++)
                monthPicker.Items.Add(m);
            monthPicker.SelectedItem = DateTime.Today.Month;

            var buttonReload = new Button { Text = "回数を再表示", Width = 110 };
            var buttonSet = new Button { Text = "この月を調整月にする", Width = 160 };
            var buttonUnset = new Button { Text = "調整月から外す", Width = 130 };
            buttonReload.Click += (sender, e) => Reload();
            buttonSet.Click += (sender, e) => SetAdjustMonth(true);
            buttonUnset.Click += (sender, e) => SetAdjustMonth(false);

            var picker = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };
            picker.Controls.Add(new Label { AutoSize = true, Padding = new Padding(0, 6, 4, 0), Text = "年" });
            picker.Controls.Add(yearPicker);
            picker.Controls.Add(new Label { AutoSize = true, Padding = new Padding(8, 6, 4, 0), Text = "月" });
            picker.Controls.Add(monthPicker);
            picker.Controls.Add(buttonSet);
            picker.Controls.Add(buttonUnset);
            picker.Controls.Add(buttonReload);

            labelStatus = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Text = ""
            };

            var body = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            body.Controls.Add(Wrap("担当回数", gridCounts), 0, 0);
            body.Controls.Add(Wrap("調整月", gridMonths), 1, 0);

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
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            layout.Controls.Add(title, 0, 0);
            layout.Controls.Add(help, 0, 1);
            layout.Controls.Add(picker, 0, 2);
            layout.Controls.Add(labelStatus, 0, 3);
            layout.Controls.Add(body, 0, 4);
            layout.Controls.Add(closeBar, 0, 5);
            Controls.Add(layout);

            Load += (sender, e) => Reload();
        }

        private static DataGridView MakeGrid()
        {
            return new DataGridView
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
        }

        private static GroupBox Wrap(string title, DataGridView grid)
        {
            var group = new GroupBox
            {
                Text = title,
                Dock = DockStyle.Fill,
                Padding = new Padding(8)
            };
            group.Controls.Add(grid);
            return group;
        }

        private void Reload()
        {
            if (!EnsureConnected())
            {
                labelStatus.Text = "データベースに接続できません。";
                return;
            }

            var counts = new DataTable();
            if (!DutyCountStore.TryLoadCounts(counts, out string error))
            {
                labelStatus.Text = error ?? "担当回数を読めません。";
                gridCounts.DataSource = null;
                return;
            }

            var months = new DataTable();
            if (!DutyCountStore.TryListAdjustMonths(months, out error))
            {
                labelStatus.Text = error ?? "調整月を読めません。";
                gridMonths.DataSource = null;
            }
            else
            {
                gridMonths.DataSource = months;
            }

            gridCounts.DataSource = counts;
            labelStatus.Text = "学生 " + counts.Rows.Count + " 人、調整月 " + months.Rows.Count + " 件";
        }

        private void SetAdjustMonth(bool enabled)
        {
            if (!EnsureConnected())
            {
                labelStatus.Text = "データベースに接続できません。";
                return;
            }

            int year = (int)yearPicker.Value;
            int month = monthPicker.SelectedItem == null ? DateTime.Today.Month : Convert.ToInt32(monthPicker.SelectedItem);
            if (!DutyCountStore.TrySetAdjustMonth(year, month, enabled, out string error))
            {
                labelStatus.Text = error ?? "調整月を保存できません。";
                return;
            }

            OperationLogStore.Record(
                OperationLogStore.ActionDutyAdjust,
                year + "-" + month.ToString("00"),
                enabled
                    ? "調整月に指定。" + year + "年" + month + "月"
                    : "調整月から外した。" + year + "年" + month + "月");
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
