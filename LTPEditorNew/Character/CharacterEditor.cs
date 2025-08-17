using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;

namespace LTPEditorNew
{
    public partial class CharacterEditor : Form
    {
        private int _connectStatus;

        public static SortedDictionary<int,string> MapInfo = new SortedDictionary<int, string>();
        public CharacterEditor()
        {
            InitializeComponent();

            comboBox3.Items.Add(new ComboboxItem { Text = "Dark Wizard", Value = 0 });
            comboBox3.Items.Add(new ComboboxItem { Text = "Soul Master", Value = 1 });
            comboBox3.Items.Add(new ComboboxItem { Text = "Grand Master", Value = 2 });
            comboBox3.Items.Add(new ComboboxItem { Text = "Dark Knight", Value = 16 });
            comboBox3.Items.Add(new ComboboxItem { Text = "Blade Knight", Value = 17 });
            comboBox3.Items.Add(new ComboboxItem { Text = "Blade Master", Value = 18 });
            comboBox3.Items.Add(new ComboboxItem { Text = "Fairy Elf", Value = 32 });
            comboBox3.Items.Add(new ComboboxItem { Text = "Muse Elf", Value = 33 });
            comboBox3.Items.Add(new ComboboxItem { Text = "High Elf", Value = 34 });
            comboBox3.Items.Add(new ComboboxItem { Text = "Magic Gladiator", Value = 48 });
            comboBox3.Items.Add(new ComboboxItem { Text = "Duel Master", Value = 50 });
            comboBox3.Items.Add(new ComboboxItem { Text = "Dark Lord", Value = 64 });
            comboBox3.Items.Add(new ComboboxItem { Text = "Lord Emperor", Value = 66 });
            comboBox3.Items.Add(new ComboboxItem { Text = "Summoner", Value = 80 });
            comboBox3.Items.Add(new ComboboxItem { Text = "Bloody Summoner", Value = 81 });
            comboBox3.Items.Add(new ComboboxItem { Text = "Dimension Master", Value = 82 });
            comboBox3.Items.Add(new ComboboxItem { Text = "Rage Fighter", Value = 96 });
            comboBox3.Items.Add(new ComboboxItem { Text = "First Master", Value = 98 });

            comboBox6.Items.Add(new ComboboxItem { Text = "None", Value = 255 });
            comboBox6.Items.Add(new ComboboxItem { Text = "Find the 'Scroll of Emperor'", Value = 254 });
            comboBox6.Items.Add(new ComboboxItem { Text = "Three Treasures of Mu", Value = 250 });
            comboBox6.Items.Add(new ComboboxItem { Text = "Gain 'Hero Status'", Value = 234 });
            comboBox6.Items.Add(new ComboboxItem { Text = "Secret of 'Dark Stone' (BK)", Value = 170 });
            comboBox6.Items.Add(new ComboboxItem { Text = "Certificate of Strength! (I)", Value = 176 });
            comboBox6.Items.Add(new ComboboxItem { Text = "Certificate of Strength! (II)", Value = 177 });
            comboBox6.Items.Add(new ComboboxItem { Text = "Certificate of Strength! (III)", Value = 178 });
            comboBox6.Items.Add(new ComboboxItem { Text = "Infiltration of Barracks of Ballgass! (I)", Value = 179 });
            comboBox6.Items.Add(new ComboboxItem { Text = "Infiltration of Barracks of Ballgass! (II)", Value = 180 });
            comboBox6.Items.Add(new ComboboxItem { Text = "Infiltration of Refuge! (I)", Value = 181 });
            comboBox6.Items.Add(new ComboboxItem { Text = "Infiltration of Refuge! (II)", Value = 182 });
            comboBox6.Items.Add(new ComboboxItem { Text = "Completed 3rd class", Value = 186 });

            comboBox4.Items.Add(new ComboboxItem { Text = "Normal", Value = 0 });
            comboBox4.Items.Add(new ComboboxItem { Text = "Blocked", Value = 1 });
            comboBox4.Items.Add(new ComboboxItem { Text = "Items Blocked", Value = 1 });
            comboBox4.Items.Add(new ComboboxItem { Text = "Game Master", Value = 32 });
        }

        private void CharacterEditor_Load(object sender, EventArgs e)
        {
            FillAccBox();

            foreach (var pair in MapInfo)
            {
                comboBox5.Items.Add(new ComboboxItem { Text = pair.Value, Value = pair.Key });
            }

            comboBox3.SelectedIndex = 0;
            comboBox4.SelectedIndex = 0;
            comboBox6.SelectedIndex = 0;
        }

        private void CharacterEditor_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Hide();
        }

        public void FillAccBox()
        {
            comboBox1.Text = "";
            comboBox1.Items.Clear();
            comboBox2.Text = "";
            comboBox2.Items.Clear();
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

        private void LoadCharacters()
        {

            comboBox2.Text = "";
            comboBox2.Items.Clear();
            if (comboBox1.Text != "")
            {
                DBLite.dbMu.Read("select Name from Character where AccountID = '" + comboBox1.Text + "' order by Name");
                while (DBLite.dbMu.Fetch())
                {
                    string name = DBLite.dbMu.GetAsString("Name");
                    comboBox2.Items.Add(name);
                }
                DBLite.dbMu.Close();
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCharacters();
            CreateCharacter.Enabled = true;
        }

        public static void LoadMapNames(string path)
        {
            MapInfo.Clear();
            XDocument doc = XDocument.Load(path);
            if (doc.Root == null) return;
            foreach (XElement el in doc.Root.Elements())
            {
                var MapIndex = Convert.ToInt32(el.Attribute("Index")?.Value);
                var MapName = Convert.ToString(el.Attribute("Name")?.Value);

                MapInfo.Add(MapIndex, MapName);
            }
        }

        public void InformationLoad()
        {
            if (comboBox2.Text == "")
            {
                return;
            }

            DBLite.dbMu.Read("select * from Character where Name = '" + comboBox2.Text + "'");
            DBLite.dbMu.Fetch();

            int Class = DBLite.dbMu.GetAsInteger("Class");
            int Access = DBLite.dbMu.GetAsInteger("CtlCode");

            for (int i = 0; i < comboBox3.Items.Count; i++)
            {
                if (((ComboboxItem) comboBox3.Items[i]).Value != Class) continue;

                comboBox3.SelectedIndex = i;
                break;
            }

            for (int i = 0; i < comboBox4.Items.Count; i++)
            {
                if (((ComboboxItem) comboBox4.Items[i]).Value != Access) continue;

                comboBox4.SelectedIndex = i;
                break;
            }

            numericUpDown2.Value = DBLite.dbMu.GetAsInteger("cLevel");
            numericUpDown3.Value = DBLite.dbMu.GetAsInteger("ResetCount");
            numericUpDown4.Value = DBLite.dbMu.GetAsInteger("LevelUpPoint");
            numericUpDown5.Value = DBLite.dbMu.GetAsInteger64("Experience");
            numericUpDown6.Value = DBLite.dbMu.GetAsInteger("Strength");
            numericUpDown7.Value = DBLite.dbMu.GetAsInteger("Dexterity");
            numericUpDown19.Value = DBLite.dbMu.GetAsInteger("Vitality");
            numericUpDown8.Value = DBLite.dbMu.GetAsInteger("Energy");
            numericUpDown20.Value = DBLite.dbMu.GetAsInteger("Leadership");
            numericUpDown1.Value = DBLite.dbMu.GetAsInteger("ExtInventory");
            //numericUpDown12.Value = DBLite.dbMu.GetAsInteger("ChatLimitTime");
            numericUpDown11.Value = DBLite.dbMu.GetAsInteger("Money");
            numericUpDown22.Value = DBLite.dbMu.GetAsInteger("FruitPoint");
            numericUpDown14.Value = DBLite.dbMu.GetAsInteger("MasterResetCount");
            //numericUpDown12.Value = DBLite.dbMu.GetAsInteger("Vip");
            //numericUpDown13.Value = DBLite.dbMu.GetAsInteger("VipTime");
            var MapNumber = DBLite.dbMu.GetAsInteger("MapNumber");
            PosXBox.Text = DBLite.dbMu.GetAsString("MapPosX");
            PosYBox.Text = DBLite.dbMu.GetAsString("MapPosY");


            comboBox7.SelectedIndex = DBLite.dbMu.GetAsInteger("PkLevel") - 1;

            if (comboBox7.SelectedIndex < 0)
            {
                comboBox7.SelectedIndex = 0;
            }

            if (comboBox7.SelectedIndex > 5)
            {
                comboBox7.SelectedIndex = 5;
            }

            numericUpDown10.Value = DBLite.dbMu.GetAsInteger("PkCount");
            numericUpDown21.Value = DBLite.dbMu.GetAsInteger("PkTime");

            DBLite.dbMu.Close();

            for (int i = 0; i < comboBox5.Items.Count; i++)
            {
                if (((ComboboxItem)comboBox5.Items[i]).Value != MapNumber) continue;

                comboBox5.SelectedIndex = i;
                break;
            }

            DBLite.dbMu.Read("select * from MasterSkillTree where Name = '" + comboBox2.Text + "'");
            DBLite.dbMu.Fetch();
            numericUpDown15.Value = DBLite.dbMu.GetAsInteger("MasterLevel");
            numericUpDown17.Value = DBLite.dbMu.GetAsInteger64("MasterExperience");
            numericUpDown16.Value = DBLite.dbMu.GetAsInteger("MasterPoint");
            DBLite.dbMu.Close();

            DBLite.dbMu.Read("select * from Character where Name = '" + comboBox2.Text + "'");
            DBLite.dbMu.Fetch();
            string Account = DBLite.dbMu.GetAsString("AccountID");
            DBLite.dbMu.Close();

            DBLite.dbMu.Read("select * from MEMB_STAT where memb___id = '" + Account + "'");
            DBLite.dbMu.Fetch();

            _connectStatus = DBLite.dbMu.GetAsInteger("ConnectStat");

            if (_connectStatus == 1)
            {
                label21.Text = @"ONLINE";
                label21.ForeColor = Color.White;
                label21.BackColor = Color.Green;
            }
            else
            {
                label21.Text = @"OFFLINE";
                label21.ForeColor = Color.White;
                label21.BackColor = Color.Red;
            }
            DBLite.dbMu.Close();
        }

        public void InformationSave()
        {
            if (comboBox2.Text == "")
            {
                return;
            }

            if (_connectStatus == 1)
            {
                MessageBox.Show(@"Can't save! Account online!", @"LTPEditor");
            }

            DBLite.dbMu.Exec("update Character set cLevel = " + numericUpDown2.Value + ", Class = " + ((ComboboxItem) comboBox3.Items[comboBox3.SelectedIndex]).Value + ", CtlCode = " + ((ComboboxItem) comboBox4.Items[comboBox4.SelectedIndex]).Value
                + ", ResetCount = " + numericUpDown3.Value + ", LevelUpPoint = " + numericUpDown4.Value + ", Experience = " + numericUpDown5.Value + ", Strength = " + numericUpDown6.Value + ", Dexterity = " + numericUpDown7.Value + ", Vitality = " + numericUpDown19.Value
                + ", Energy = " + numericUpDown8.Value + ", Leadership = " + numericUpDown20.Value + ", ExtInventory = " + numericUpDown1.Value + ", Money = " + numericUpDown11.Value + ", PkLevel = " + (comboBox7.SelectedIndex + 1)
                + ", PkCount = " + numericUpDown10.Value + ", PkTime = " + numericUpDown21.Value + ", FruitPoint = " + numericUpDown22.Value + ", MasterResetCount = " + numericUpDown14.Value
                + ", MapNumber = " + ((ComboboxItem)comboBox5.SelectedItem).Value + ", MapPosX = " + Convert.ToInt32(PosXBox.Text) + ", MapPosY = " + Convert.ToInt32(PosYBox.Text) + " where Name = '" + comboBox2.Text + "'");
            DBLite.dbMu.Close();

            int Result = DBLite.dbMu.ExecWithResult("select count(*) from T_SkillTree_Info where CHAR_NAME = '" + comboBox2.Text + "'");
            DBLite.dbMu.Close();

            if (Result > 0)
            {
                DBLite.dbMu.Exec("update MasterSkillTree set MasterLevel = " + numericUpDown15.Value + ", MasterExperience = " + numericUpDown17.Value + ", MasterPoint = " + numericUpDown16.Value
                    + " where Name = '" + comboBox2.Text + "'");
            }
            else
            {
                DBLite.dbMu.Exec("insert into MasterSkillTree (Name, MasterLevel, MasterExperience, MasterPoint) values('" + comboBox2.Text + "', " + numericUpDown15.Value
                    + ", " + numericUpDown17.Value + ", " + numericUpDown16.Value + ")");
            }
            DBLite.dbMu.Close();

            MessageBox.Show(@"Character has been saved", @"LTPEditor", MessageBoxButtons.OK);
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            InformationLoad();
            DeleteCharacter.Enabled = true;
            SkillEditor.Enabled = true;
            EffectsManager.Enabled = true;
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            InformationSave();
        }

        public void CheckText(KeyPressEventArgs e)
        {
            char ch = e.KeyChar;

            if (!Char.IsDigit(ch) && ch != 8 && ch != 56)
            {
                e.Handled = true;
            }
        }


        private void AllBoxKeyPress(object sender, KeyPressEventArgs e)
        {
            CheckText(e);
        }

        private void CreateCharacter_Click(object sender, EventArgs e)
        {
            CreateCharacter CreateChar = new CreateCharacter(comboBox1.Text);

            var Result = CreateChar.ShowDialog();

            if (Result == DialogResult.OK)
            {
                LoadCharacters();
            }
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            if (SearchCharacterBox.Text == "")
            {
                MessageBox.Show(@"Please fill Character field!");
                return;
            }
            if (SearchCharacterBox.Text.Length < 4)
            {
                MessageBox.Show(@"The minimum number of characters - 4", @"ERROR!");
                return;
            }
            this.SearchCharacter(SearchCharacterBox.Text);
        }

        private void SearchCharacter(string characterName)
        {
            DBLite.dbMu.Read("select * from Character where Name = '" + characterName + "'");
            DBLite.dbMu.Fetch();
            string Acc = DBLite.dbMu.GetAsString("AccountID");
            DBLite.dbMu.Close();

            comboBox1.SelectedIndex = 0;

            //comboBox1.Items.Count
            for (int i = 0; i < comboBox1.Items.Count; i++)
            {
                if (comboBox1.Items[i].ToString() == Acc)
                {
                    comboBox1.SelectedIndex = i;
                }
            }

            for (int i = 0; i < comboBox2.Items.Count; i++)
            {
                if (string.Equals(comboBox2.Items[i].ToString(), characterName, StringComparison.CurrentCultureIgnoreCase))
                {
                    comboBox2.SelectedIndex = i;
                }
            }
        }

        private void DeleteCharacter_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show(
                $@"Are you sure you want to delete character '{comboBox2.Text}' ?", @"Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.No)
            {
                return;
            }

            bool result = DBLite.dbMu.Exec("DELETE FROM Character WHERE AccountID='" + comboBox1.Text + "' AND Name='" + comboBox2.Text + "'");
            DBLite.dbMu.Close();
            DBLite.dbMu.Exec("EXEC WZ_Delete_C_DregInfo '" + comboBox2.Text + "'");
            DBLite.dbMu.Close();
            SearchAccountCharacter(comboBox1.Text, comboBox2.Text);
            DBLite.dbMu.Close();
            if (result)
            {
                MessageBox.Show($@"Character '{comboBox2.Text}' successfully deleted!", @"LTPEditor", MessageBoxButtons.OK);
            }
            else
            {
                MessageBox.Show(@"Something went wrong!", @"Error", MessageBoxButtons.OK);
            }

            LoadCharacters();

        }

        private void SearchAccountCharacter(string account, string character)
        {
            DBLite.dbMu.Read("SELECT * FROM AccountCharacter where Id='" + account +"'");
            DBLite.dbMu.Fetch();

            string idc1 = DBLite.dbMu.GetAsString("GameID1");
            if (idc1 == character)
            {
                DBLite.dbMu.Close();
                DBLite.dbMu.Exec("UPDATE AccountCharacter SET GameID1='' WHERE Id='" + account + "'");
                return;
            }

            string idc2 = DBLite.dbMu.GetAsString("GameID2");
            if (idc2 == character)
            {
                DBLite.dbMu.Close();
                DBLite.dbMu.Exec("UPDATE AccountCharacter SET GameID2='' WHERE Id='" + account + "'");
                return;
            }

            string idc3 = DBLite.dbMu.GetAsString("GameID3");
            if (idc3 == character)
            {
                DBLite.dbMu.Close();
                DBLite.dbMu.Exec("UPDATE AccountCharacter SET GameID3='' WHERE Id='" + account + "'");
                return;
            }

            string idc4 = DBLite.dbMu.GetAsString("GameID4");
            if (idc4 == character)
            {
                DBLite.dbMu.Close();
                DBLite.dbMu.Exec("UPDATE AccountCharacter SET GameID4='' WHERE Id='" + account + "'");
                return;
            }

            string idc5 = DBLite.dbMu.GetAsString("GameID5");
            if (idc5 == character)
            {
                DBLite.dbMu.Close();
                DBLite.dbMu.Exec("UPDATE AccountCharacter SET GameID5='' WHERE Id='" + account + "'");
            }
        }

        private void linkLabel2_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("http://LTP-team.com");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SkillsEditor skills = new SkillsEditor(comboBox1.Text, comboBox2.Text);
            skills.Show();
        }

        private void EffectsManager_Click(object sender, EventArgs e)
        {
            EffectManager frm = new EffectManager(comboBox1.SelectedItem.ToString(),comboBox2.SelectedItem.ToString());
            frm.Show();
        }
    }
}
