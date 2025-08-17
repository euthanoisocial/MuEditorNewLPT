using System;
using System.Windows.Forms;
using System.IO;

namespace LTPEditorNew
{
    public partial class LogWindow : Form
    {
        public static LogWindow SqlLog = new LogWindow("Sql execution log");
        public object Sender;

        public LogWindow(string Title)
        {
            Sender = new object();
            this.Visible = false;
            InitializeComponent();
            Text = @"LTPEditor :: " + Title;
        }

        public sealed override string Text
        {
            get => base.Text;
            set => base.Text = value;
        }
        public void LogAdd(string text)
        {
            this.textBox1.AppendText("["+DateTime.Now.ToString("HH:mm:ss")+"] "+ text + "\r\n");
        }

        private void LogWindow_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            if (Sender.GetType() == Type.GetType("ToolStripMenuItem"))
            {
                ((ToolStripMenuItem) Sender).Checked = false;
            }
            e.Cancel = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.textBox1.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SaveFileDialog Dialog = new SaveFileDialog
            {
                InitialDirectory = Directory.GetCurrentDirectory(), Filter = @"Log file (*.log)|*.log"
            };

            if (Dialog.ShowDialog() == DialogResult.OK && Dialog.FileName.Length > 0)
            {
                File.WriteAllText(Dialog.FileName, textBox1.Text);
            }
        }
    }
}
