using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;


namespace LTPEditorNew
{
    public partial class LtpEditor : Form
    {

        //private readonly ItemEditor _itemEdit;
        public LtpEditor()
        {
            InitializeComponent();
            SkillsEditor ske = new SkillsEditor();
            ItemEditor.LoadData();
            CharacterEditor.LoadMapNames("Data//Maps.xml");
            EffectManager.LoadEffectFile("Data//Effect.txt");
            
            //var Configs_ = Config.GetConfigs();
            //Configs_.LoadLocalConfig("launcher.skynet", "28755");
            //
            //MessageBox.Show($"IP: {Configs_.ServerIP}, GSPort: {Configs_.GSPort}, CSPort: {Configs_.CSPort}");
        }

        private bool ConnectionReload()
        {
            bool connectionStatus = true;

            if (Properties.Settings.Default.ConnectionType == 0)
            {
                DBLite.dbMu = new DBLite(1);
                if (DBLite.dbMu.Connect(Properties.Settings.Default.CharacterDBHost,Properties.Settings.Default.CharacterDB) == false)
                {
                    MessageBox.Show(@"ODBC connection error", @"LTPEditorNew", MessageBoxButtons.OK);
                    toolStripStatusLabel2.Text = @"Disconnected";
                    connectionStatus = false;
                }
                else
                {
                    toolStripStatusLabel2.Text = @"Connected";
                }
            }
            else
            {
                DBLite.dbMu = new DBLite(3);
                if (DBLite.dbMu.Connect(Properties.Settings.Default.CharacterDBHost,
                    Properties.Settings.Default.CharacterDB,
                    Properties.Settings.Default.CharacterDBLogin,
                    Properties.Settings.Default.CharacterDBPassword) == false)
                {
                    MessageBox.Show(@"Direct connection error", @"LTPEditorNew", MessageBoxButtons.OK);
                    toolStripStatusLabel2.Text = @"Disconnected";
                    connectionStatus = false;
                }
                else
                {
                    toolStripStatusLabel2.Text = @"Connected";
                }
            }

            return connectionStatus;
        }

        private void LTP_Editor_Load(object sender, EventArgs e)
        {
            if (!ConnectionReload())
            {
                Settings createForm = new Settings();
                var result = createForm.ShowDialog();

                if (result == DialogResult.OK)
                {
                    LTP_Editor_Load(sender, e);
                    return;
                }
            }

            //MessageBox.Show(Properties.Settings.Default.ServerCode.ToString());
            //Mutex mutexObj = new Mutex(false,$"WZ_MU_GS_MUTEX_{Properties.Settings.Default.ServerCode}");
            //MessageBox.Show(mutexObj.WaitOne().ToString());

            //try
            //{
            //    Mutex mutex = Mutex.OpenExisting($"LTP_MU_GS_MUTEX_{Properties.Settings.Default.ServerCode}");
            //}
            //catch (Exception)
            //{
            //    MessageBox.Show("Only LTP-Team.com customers can use this editor.\nPlease, run GameServer.exe", @"Error",
            //        MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    Environment.Exit(0);
            //    //throw;
            //}

            this.Focus();

            //LogWindow.SqlLog.Show();
            //Point logPosition = new Point(Location.X + Width,
            //    Location.Y);
            //LogWindow.SqlLog.Location = logPosition;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AccountEditor accEdit = new AccountEditor();
            accEdit.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CharacterEditor charEdit = new CharacterEditor();
            charEdit.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ItemEditor itemEdit = new ItemEditor();
            itemEdit.Show();
        }

/*
        private void button4_Click_1(object sender, EventArgs e)
        {
            EffectManager effect = new EffectManager();
            effect.Show();
        }
*/

        private void button5_Click(object sender, EventArgs e)
        {
            VipEditor vip = new VipEditor();
            vip.Show();
        }

        private void LTP_Editor_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized)
            {
                // прячем наше окно из панели
                this.ShowInTaskbar = false;
                // делаем нашу иконку в трее активной
                //NotyfiInTray_01.Visible = true;
            }
        }

        private void NotifyInTray_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            // делаем нашу иконку скрытой
            //NotyfiInTray_01.Visible = false;
            // возвращаем отображение окна в панели
            this.ShowInTaskbar = true;
            //разворачиваем окно
            WindowState = FormWindowState.Normal;
        }

        private void accountToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AccountEditor accEdit = new AccountEditor();
            accEdit.Show();
        }

        private void characterEditorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CharacterEditor charEdit = new CharacterEditor();
            charEdit.Show();
        }

        private void itemsEditorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ItemEditor itemEdit = new ItemEditor();
            itemEdit.Show();
        }

        private void effectsManagerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EffectManager effect = new EffectManager();
            effect.Show();
        }

        private void vipManagerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VipEditor vip = new VipEditor();
            vip.Show();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void exitToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void sQLLogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LogWindow.SqlLog.Sender = sender;

            if (sQLLogToolStripMenuItem.Checked)
            {
                LogWindow.SqlLog.Show();
            }
            else
            {
                LogWindow.SqlLog.Hide();
            }
        }

        private void connectionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Settings createForm = new Settings();
            /*var Result = */createForm.ShowDialog();

            //if (Result == DialogResult.OK)
            //{
                ConnectionReload();
            //}
        }

        private void linkLabel1_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("http://LTP-team.com");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Tools tools = new Tools();
            tools.Show(this);
        }

        private void CastleSiegeSettingsButton_Click(object sender, EventArgs e)
        {
            new DatabaseTools.CastleSiegeSettings().Show(this);
        }
    }
}
