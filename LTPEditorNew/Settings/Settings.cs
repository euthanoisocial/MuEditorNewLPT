using System;
using System.Windows.Forms;

namespace LTPEditorNew
{
    public partial class Settings : Form
    {
        public Settings()
        {
            InitializeComponent();
        }

        private void Settings_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = Properties.Settings.Default.ConnectionType;
            comboBox2.SelectedIndex = Properties.Settings.Default.Crypto;

            textBox7.Text = Properties.Settings.Default.CharacterDBHost;

            LoginTB.Text = Properties.Settings.Default.CharacterDBLogin;

            PasswordTB.Text = Properties.Settings.Default.CharacterDBPassword;

            ServerCodeTB.Text = Properties.Settings.Default.ServerCode.ToString();

            ItemSizeCB.SelectedIndex = Properties.Settings.Default.ItemSize;

            Connect(false);

            if (string.IsNullOrEmpty(Properties.Settings.Default.CharacterDB)) return;

            int index = DatabasesCB.FindStringExact(Properties.Settings.Default.CharacterDB);
            if (index != -1)
                DatabasesCB.SelectedIndex = index;

            SaveButton.Enabled = false;
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.ConnectionType = (byte)comboBox1.SelectedIndex;

            Properties.Settings.Default.Crypto = (byte)comboBox2.SelectedIndex;

            Properties.Settings.Default.CharacterDBHost = textBox7.Text;

            Properties.Settings.Default.CharacterDBLogin = LoginTB.Text;

            Properties.Settings.Default.CharacterDBPassword = PasswordTB.Text;

            Properties.Settings.Default.ServerCode = long.Parse(ServerCodeTB.Text);

            Properties.Settings.Default.ItemSize = byte.Parse(ItemSizeCB.SelectedIndex.ToString());

            Connect(true);

            if(DatabasesCB.Items.Count > 0)
                DatabasesCB.SelectedIndex = 0;
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {

            Properties.Settings.Default.Save();

            DialogResult = DialogResult.OK;
            this.Close();
        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0)
            {
                LoginTB.ReadOnly = true;
                PasswordTB.ReadOnly = true;
                DatabasesCB.Items.Clear();
            }
            else
            {
                LoginTB.ReadOnly = false;
                PasswordTB.ReadOnly = false;
                DatabasesCB.Items.Clear();
            }

            Properties.Settings.Default.ConnectionType = (byte)comboBox1.SelectedIndex;
            SaveButton.Enabled = true;

        }

        private void Connect(bool showError)
        {
            if (Properties.Settings.Default.ConnectionType == 0)
            {
                DBLite.dbMu = new DBLite(1);
                if (DBLite.dbMu.Connect(Properties.Settings.Default.CharacterDBHost,null) == false)
                {
                    if(showError)
                        MessageBox.Show(@"(CharacterDB) ODBC connection error", @"LTPEditorNew", MessageBoxButtons.OK);
                }
                else
                {
                    DatabasesCB.Items.Clear();
                    DBLite.dbMu.Read("SELECT name from sys.databases");
                    while (DBLite.dbMu.Fetch())
                    {
                        string name = DBLite.dbMu.GetAsString("name");
                        DatabasesCB.Items.Add(name);
                    }
                    DBLite.dbMu.Close();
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
                    if(showError)
                        MessageBox.Show(@"(CharacterDB) Direct connection error", @"LTPEditorNew", MessageBoxButtons.OK);
                }
                else
                {
                    DatabasesCB.Items.Clear();
                    DBLite.dbMu.Read("SELECT name from sys.databases");
                    while (DBLite.dbMu.Fetch())
                    {
                        string name = DBLite.dbMu.GetAsString("name");
                        DatabasesCB.Items.Add(name);
                    }
                    DBLite.dbMu.Close();
                }
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.Crypto = (byte)comboBox2.SelectedIndex;
            SaveButton.Enabled = true;
        }

        private void ServerCodeTB_TextChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.ServerCode = long.Parse(ServerCodeTB.Text);
            SaveButton.Enabled = true;
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.CharacterDBHost = textBox7.Text;
            SaveButton.Enabled = true;
        }

        private void LoginTB_TextChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.CharacterDBLogin = LoginTB.Text;
            SaveButton.Enabled = true;
        }

        private void PasswordTB_TextChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.CharacterDBPassword = PasswordTB.Text;
            SaveButton.Enabled = true;
        }

        private void ItemSizeCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.ItemSize = byte.Parse(ItemSizeCB.SelectedIndex.ToString());
            SaveButton.Enabled = true;
        }

        private void DatabasesCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            string dbName = DatabasesCB.SelectedItem.ToString();
            Properties.Settings.Default.CharacterDB = dbName;
            SaveButton.Enabled = true;
        }

        public bool is_32bit_items()
        {
            return ItemSizeCB.SelectedIndex == 1;
        }

    }
}
