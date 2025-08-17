using System;
using System.Windows.Forms;
using LTPEditorNew.Properties;


namespace LTPEditorNew
{
    public partial class CreateCharacter : Form
    {
        private readonly string _accountID;
        private int _class;
        public CreateCharacter(string text)
        {
            _accountID = text;
            InitializeComponent();
            radioButton1.Checked = true;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Image = Resources.DW;
            _class = 0;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Image = Resources.DK;
            _class = 16;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Image = Resources.ELF;
            _class = 32;
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Image = Resources.MG;
            _class = 48;
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Image = Resources.DL;
            _class = 64;
        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Image = Resources.SUM;
            _class = 80;
        }

        private void radioButton7_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Image = Resources.RF;
            _class = 96;
        }

        private void CreateBtn_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length < 4)
            {
                MessageBox.Show(@"Wrong name, length < 4", @"LTPEditor", MessageBoxButtons.OK);
                return;
            }

            bool res = DBLite.dbMu.Exec($"WZ_CreateCharacter '{_accountID}','{textBox1.Text}',{_class}");
            DBLite.dbMu.Close();

            MessageBox.Show($@"Character {textBox1.Text} has been added", @"LTPEditor", MessageBoxButtons.OK);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void linkLabel2_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("http://LTP-team.ru");
        }
    }

    public class ComboboxItem
    {
        public string Text { get; set; }
        public int Value { get; set; }

        public override string ToString()
        {
            return Text;
        }
    }
}
