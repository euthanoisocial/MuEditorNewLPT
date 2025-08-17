using System;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text;
using System.Runtime.InteropServices;
using System.Linq;

namespace LTPEditorNew
{

    public partial class AccountEditor : Form
    {

        [DllImport("MD5.dll", CharSet = CharSet.Ansi, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        private static extern void MD5_WZ_HASH(string inputStr, string accountStr, byte[] output);


        private String PasswordCrypted;

        public AccountEditor()
        {
            InitializeComponent();
        }

        private void AccountEditor_Load(object sender, EventArgs e)
        {
            FillAccBox();
        }

        public void FillAccBox()
        {
            comboBox1.Text = "";
            comboBox1.Items.Clear();
            DBLite.dbMu.Read("select memb___id from MEMB_INFO order by memb___id");

            //----
            comboBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            comboBox1.AutoCompleteSource = AutoCompleteSource.CustomSource;
            AutoCompleteStringCollection data = new AutoCompleteStringCollection();
            //----

            while (DBLite.dbMu.Fetch())
            {
                comboBox1.Items.Add(DBLite.dbMu.GetAsString("memb___id"));
                data.Add(DBLite.dbMu.GetAsString("memb___id"));
            }
            comboBox1.AutoCompleteCustomSource = data;
            DBLite.dbMu.Close();
        }

        private void AccountInfo_Load()
        {

            ChangeAccBtn.Enabled = true;
            // -------------------------------------------------------------------------------------------------------
            DBLite.dbMu.Read("select memb__pwd, master.dbo.fn_varbintohexstr(CAST(memb__pwd AS VARBINARY)) as memb__pwd__dump, mail_addr from MEMB_INFO where memb___id = '" + comboBox1.Text + "'");
            DBLite.dbMu.Fetch();
            
            

            if(Properties.Settings.Default.Crypto == 2) // BCrypt
            {
                PasswordCrypted = DBLite.dbMu.GetAsString("memb__pwd");
                textBox1.Text = "<password hidden>";
                textBox3.Text = PasswordCrypted;
            }
            else if (Properties.Settings.Default.Crypto == 1) // MD5
            {
                PasswordCrypted = "0x"+DBLite.dbMu.GetAsString("memb__pwd__dump").Substring(2).ToUpper();
                textBox1.Text = "<password hidden>";
                textBox3.Text = PasswordCrypted;
            }
            else 
            {
                PasswordCrypted = DBLite.dbMu.GetAsString("memb__pwd");
                textBox1.Text = PasswordCrypted;
                textBox3.Text = textBox1.Text;
            }

            textBox2.Text = DBLite.dbMu.GetAsString("mail_addr");
            DBLite.dbMu.Close();
            // -------------------------------------------------------------------------------------------------------
            DBLite.dbMu.Read("select * from BankEx where AccountID = '" + comboBox1.Text + "'");
            DBLite.dbMu.Fetch();
            CreditsTB.Text = DBLite.dbMu.GetAsString("Credits");
            BlessTB.Text = DBLite.dbMu.GetAsString("Bless");
            SoulTB.Text = DBLite.dbMu.GetAsString("Soul");
            ChaosTB.Text = DBLite.dbMu.GetAsString("Chaos");
            CreationTB.Text = DBLite.dbMu.GetAsString("Creation");
            LifeTB.Text = DBLite.dbMu.GetAsString("Life");
            HarmonyTB.Text = DBLite.dbMu.GetAsString("Harmony");
            MoneyTB.Text = DBLite.dbMu.GetAsString("Money");
            GuardianTB.Text = DBLite.dbMu.GetAsString("Guardian");
            LowStoneTB.Text = DBLite.dbMu.GetAsString("LowStone");
            HighStoneTB.Text = DBLite.dbMu.GetAsString("HighStone");
            GemStoneTB.Text = DBLite.dbMu.GetAsString("GemStone");
            DBLite.dbMu.Close();
            // -------------------------------------------------------------------------------------------------------
            DBLite.dbMu.Read("select WCoinC, WCoinP, GoblinPoint from CashShopData where AccountID = '" + comboBox1.Text + "'");
            DBLite.dbMu.Fetch();
            textBox7.Text = DBLite.dbMu.GetAsString("WCoinC");
            textBox8.Text = DBLite.dbMu.GetAsString("WCoinP");
            textBox9.Text = DBLite.dbMu.GetAsString("GoblinPoint");
            DBLite.dbMu.Close();
            // -------------------------------------------------------------------------------------------------------
            DBLite.dbMu.Read("select * from MEMB_STAT where memb___id = '" + comboBox1.Text + "'");
            DBLite.dbMu.Fetch();

            int Status = DBLite.dbMu.GetAsInteger("ConnectStat");

            if (Status == 1)
            {
                label20.Text = @"ONLINE";
                label20.ForeColor = System.Drawing.Color.White;
                label20.BackColor = System.Drawing.Color.Green;
            }
            else
            {
                label20.Text = @"OFFLINE";
                label20.ForeColor = System.Drawing.Color.White;
                label20.BackColor = System.Drawing.Color.Red;
            }
            textBox12.Text = DBLite.dbMu.GetAsString("ServerName");
            textBox13.Text = DBLite.dbMu.GetAsString("IP");
            textBox14.Text = DBLite.dbMu.GetAsString("ConnectTM");
            textBox15.Text = DBLite.dbMu.GetAsString("DisConnectTM");
            DBLite.dbMu.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

            if (textBox1.Text == "<password hidden>") return;

            PasswordCrypted = EncryptPassword(textBox1.Text, comboBox1.Text);
            textBox3.Text =  PasswordCrypted;
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            AccountInfo_Load();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            if (Properties.Settings.Default.Crypto == 1) // MD5
            {
                DBLite.dbMu.Exec("update MEMB_INFO set memb__pwd = " + PasswordCrypted + ", mail_addr = '" + textBox2.Text + "' where memb___id = '" + comboBox1.Text + "'");
            }
            else //BCrypt, PLAIN
            {
                DBLite.dbMu.Exec("update MEMB_INFO set memb__pwd = '" + PasswordCrypted + "', mail_addr = '" + textBox2.Text + "' where memb___id = '" + comboBox1.Text + "'");
            }
            
            DBLite.dbMu.Close();

            DBLite.dbMu.Exec("update BankEx set Credits = '" + CreditsTB.Text + "', Bless = '" + BlessTB.Text + "', Soul = '" + SoulTB.Text + "', Chaos = '" 
                             + ChaosTB.Text + "', Creation = '" + CreationTB.Text + "', Life = '" + LifeTB.Text + "', Harmony = '" 
                             + HarmonyTB.Text + "', Money = '" + MoneyTB.Text + "', Guardian = '" + GuardianTB.Text + "', LowStone = '" 
                             + LowStoneTB.Text + "', HighStone = '" + HighStoneTB.Text + "', GemStone = '"+ GemStoneTB.Text 
                             + "' where AccountID = '" + comboBox1.Text + "'");
            DBLite.dbMu.Close();

            DBLite.dbMu.Exec("update CashShopData set WCoinC = '" + textBox7.Text + "', WCoinP = '" + textBox8.Text + "', GoblinPoint = '" + textBox9.Text + "' where AccountID = '" + comboBox1.Text + "'");
            DBLite.dbMu.Close();

            MessageBox.Show(@"Account has been saved!", @"LTPEditor", MessageBoxButtons.OK);
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (NewAccountBox.Text == "")
            {
                MessageBox.Show(@"Please fill new account field!");
                return;
            }
            if (NewAccountBox.Text.Length < 4)
            {
                MessageBox.Show(@"The minimum number of characters - 4", @"ERROR!");
                return;
            }
            // ----
            DBLite.dbMu.Exec("LTP_ChangeAccountID '" + comboBox1.Text + "','" + NewAccountBox.Text + "'");
            DBLite.dbMu.Close();
            MessageBox.Show(@"AccountID successfully changed!", @"LTPEditor", MessageBoxButtons.OK);
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Int32 CheckResult = DBLite.dbMu.ExecWithResult("select count(*) from MEMB_INFO where memb___id = '" + AccountTextBox.Text + "'");

            if (AccountTextBox.Text.Length < 2)
            {
                MessageBox.Show(@"Create error, please check entered account name", @"LTP Editor", MessageBoxButtons.OK);
                DBLite.dbMu.Close();
                return;
            }

            if (PasswordTextBox.Text.Length < 2)
            {
                MessageBox.Show(@"Create error, please check entered password", @"LTP Editor", MessageBoxButtons.OK);
                DBLite.dbMu.Close();
                return;
            }

            if (CheckResult > 0)
            {
                MessageBox.Show(@"Create error, account already exist", @"LTP Editor", MessageBoxButtons.OK);
                DBLite.dbMu.Close();
                return;
            }

            DBLite.dbMu.Close();

            if (Properties.Settings.Default.Crypto == 1) //MD5
            {
                DBLite.dbMu.Exec(
                    $"INSERT INTO MEMB_INFO (memb___id, memb__pwd, mail_addr, sno__numb, bloc_code, ctl1_code, memb_name) values ('{AccountTextBox.Text}', {EncryptPassword(PasswordTextBox.Text, AccountTextBox.Text)}, '{EmailTextBox.Text}', 1, 0, 0, 'LTP_Editor') insert into GameShopPoint (AccountID, WCoinC,WCoinP,GoblinPoint) values ('{AccountTextBox.Text}', 0,0,0) insert into BankEx (AccountID, Bless, Soul,Life,Credits) values ('{AccountTextBox.Text}',0,0,0,0)");
            }
            else // BCrypt, PLAIN
            {
                DBLite.dbMu.Exec(
                    $"INSERT INTO MEMB_INFO (memb___id, memb__pwd, mail_addr, sno__numb, bloc_code, ctl1_code, memb_name) values ('{AccountTextBox.Text}', '{EncryptPassword(PasswordTextBox.Text, AccountTextBox.Text)}', '{EmailTextBox.Text}', 1, 0, 0, 'LTP_Editor') insert into GameShopPoint (AccountID, WCoinC,WCoinP,GoblinPoint) values ('{AccountTextBox.Text}', 0,0,0) insert into BankEx (AccountID, Bless, Soul,Life,Credits) values ('{AccountTextBox.Text}',0,0,0,0)");
            }
            DBLite.dbMu.Close();
            MessageBox.Show(@"Account has been created", @"LTP Editor", MessageBoxButtons.OK);
            FillAccBox();
            comboBox1.Text = AccountTextBox.Text;
            AccountInfo_Load(); 
        }

        private void linkLabel2_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("http://LTP-team.ru");
        }

        private void AccountEditor_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Hide();
        }

        private string EncryptPassword(string password, string login)
        {
            if (Properties.Settings.Default.Crypto == 1) // MD5
            {
                byte[] hash = new byte[16];
                MD5_WZ_HASH(password, login, hash);
                return "0x" + BitConverter.ToString(hash).Replace("-", "");
            }
            else if (Properties.Settings.Default.Crypto == 2) //BCrypt
            {
                return BCrypt.Net.BCrypt.HashPassword(password);
            }
            else
            {
                return password;
            }

        }

        private void label28_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
