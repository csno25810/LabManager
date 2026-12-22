using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace LabManager
{
    public partial class Form4 : Form
    {
        private Setting mySqlSet;
        public Form4(Setting settings)
        {
            InitializeComponent();
            this.mySqlSet = settings;
            Text = AppVersion.Title("4:統合管理システム用MenuForm");
            label1.Text = "本Formは統合管理システムの各Formへ遷移するための\r\nMenuFormです。  バージョン " + AppVersion.Current + "\r\n";
        }

        private void MenuForm_Load(object sender, EventArgs e)
        {

        }

            private void button2_Click(object sender, EventArgs e)
        {
            //日直管理システム
            Form5 form5 = new Form5(mySqlSet);
            form5.ShowDialog();
        }


        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            using (Form3 configWindow = new Form3(mySqlSet))
            {
                configWindow.ShowDialog();
            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            //日直変更Form
            Form7 form7 = new Form7(mySqlSet);
            form7.ShowDialog();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            Form6 form6 = new Form6(mySqlSet);
            form6.ShowDialog();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            //文献管理システム。個人カルテとは別ログイン。
            using (Form23 login = new Form23(mySqlSet))
            {
                if (login.ShowDialog(this) != DialogResult.OK || login.Session == null)
                    return;

                using (Form8 form8 = new Form8(mySqlSet, login.Session))
                    form8.ShowDialog(this);
            }
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            //日直登録システム
            Form9 form9 = new Form9(mySqlSet);
            form9.ShowDialog();
        }


        private void button7_Click_1(object sender, EventArgs e)
        {
            //カレンダーシステム
            Form10 form10 = new Form10(mySqlSet);  
            form10.ShowDialog();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Form11 form11 = new Form11(mySqlSet);
            form11.ShowDialog();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form12 form12 = new Form12(mySqlSet);
            form12.ShowDialog();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            using (Form13 form13 = new Form13(mySqlSet))
            {
                form13.ShowDialog();
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            using (Form15 form15 = new Form15(mySqlSet))
            {
                form15.ShowDialog();
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            using (Form17 form17 = new Form17(mySqlSet))
            {
                form17.ShowDialog();
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            using (Form18 login = new Form18(mySqlSet))
            {
                if (login.ShowDialog(this) != DialogResult.OK || login.Session == null)
                    return;

                using (Form19 carte = new Form19(mySqlSet, login.Session))
                    carte.ShowDialog(this);
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            using (Form20 form20 = new Form20(mySqlSet))
                form20.ShowDialog(this);
        }

        private void button15_Click(object sender, EventArgs e)
        {
            using (Form21 form21 = new Form21(mySqlSet))
                form21.ShowDialog(this);
        }

        private void button16_Click(object sender, EventArgs e)
        {
            using (Form22 form22 = new Form22(mySqlSet))
                form22.ShowDialog(this);
        }

        private void button17_Click(object sender, EventArgs e)
        {
            using (Form24 form24 = new Form24(mySqlSet))
                form24.ShowDialog(this);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
