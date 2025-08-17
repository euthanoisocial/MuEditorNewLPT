using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using System.IO;

namespace LTPEditorNew
{
    public partial class ItemEditor : Form
    {
        public static SortedDictionary<int, Items.ItemBase> ItemList = new SortedDictionary<int, Items.ItemBase>();

        public static List<Items.HarmonyInfo> HarmonyPhysical = new List<Items.HarmonyInfo>();
        public static List<Items.HarmonyInfo> HarmonyMagical = new List<Items.HarmonyInfo>();
        public static List<Items.HarmonyInfo> HarmonyDefense = new List<Items.HarmonyInfo>();
        public static List<Items.SocketsInfo> SocketsInfo = new List<Items.SocketsInfo>();

        public static SortedDictionary<int,Items.SetItemType> SetItemTypeInfo = new SortedDictionary<int,Items.SetItemType>();
        public static SortedDictionary<int, string> SetItemOptionInfo = new SortedDictionary<int, string>();

        public static List<Items.SpecialItemInfo> SpecialItemInfo = new List<Items.SpecialItemInfo>();

        private readonly Items _item = new Items();
        private readonly Warehouse _myWarehouse;
        private Inventory _myInventory;
        private readonly ExtendedInventory _myExtendedInventory;

        private readonly string[] _weaponExcOpt = { "Mob Kill + mana/8", "Mob Kill + Life/8", "Attack(Wizardy) Speed +7", 
            "Damage +2%", "Damage +level/20", "Exc Damage Rate+10%" };
        private readonly string[] _armorExcOpt = { "Zen Drop + 30%", "Dmg success rate +10%", "Reflect Damage +5%", 
            "Damage Decrease +4%", "Increase Max Mana +4%", "Increase Max HP +4%" };
        private readonly string[] _wing2ExcOpt = { "HP +50", "Mana +50", "Ignor", "Max AG + 50", "Attack(Wizardy) Speed +5" };
        private readonly string[] _wing35ExcOpt = { "Ignor", "Return enemy power", "Recovery of life 5%", "Recovery of mana 5%" };
        private readonly string[] _fenrirExcOpt = {"Black Fenrir", "Blue Fenrir", "Golder Fenrir"};

        public static void LoadData()
        {
            LoadItemsFromTxt("Data//Items//Item.txt");
            LoadHarmOptions("Data//Items//Harmony_Physical.xml", HarmonyPhysical);
            LoadHarmOptions("Data//Items//Harmony_Magical.xml", HarmonyMagical);
            LoadHarmOptions("Data//Items//Harmony_Defensive.xml", HarmonyDefense);
            LoadSocketOptions("Data//Items//Sockets.xml");
            LoadSetItemType("Data//Items//SetItemType.txt");
            LoadSetItemOption("Data//Items//SetItemOption.txt");
            LoadSpecialItemIndex("Data//Items//SpecialItemList.xml");
        }

        public ItemEditor()
        {
            InitializeComponent();

            FillAccounts();

            CharactersBox.Items.Clear();
            comboBox4.Items.Clear();

            AncientGroup.Visible = false;
            AncientOption1.Visible = false;
            AncientOption2.Visible = false;

            LoadExOpt();
            LoadHarmCB();
            LoadSocketsCB();
            ChangeSocketCB(true, false, false);
            LoadItemTypes();

            _myWarehouse = new Warehouse(this);
            AddOwnedForm(_myWarehouse);

            _myInventory = new Inventory(this);
            AddOwnedForm(_myInventory);

            _myExtendedInventory = new ExtendedInventory(this);
            AddOwnedForm(_myExtendedInventory);

            Warehouse.SetItemLevel(0);
            Warehouse.SetItemOpt(0);
        }

        private void ItemEditor_VisibleChanged(object sender, EventArgs e)
        {
           
        }

        private void ItemEditor_Load(object sender, EventArgs e)
        {
            
        }

        private static void ManageCheckGroupBox(CheckBox chk, GroupBox grp)
        {
            if (chk.Parent == grp)
            {
                grp.Parent.Controls.Add(chk);

                chk.Location = new Point(
                    chk.Left + grp.Left,
                    chk.Top + grp.Top);

                chk.BringToFront();
            }

            grp.Enabled = chk.Checked;
        }

        public void CreateWarehouse(int warehouseNumber)
        {
            if (warehouseNumber == 0)
            {
                DBLite.dbMu.Exec(
                    $"INSERT INTO warehouse (AccountID, Money, DbVersion, EndUseDate) values ('{comboBox1.Text}',  0, 3, GETDATE())");
                DBLite.dbMu.Close();

                DBLite.dbMu.Exec(
                    "UPDATE warehouse SET Items=CONVERT(varbinary(3840),REPLICATE(char(0xFF),3840)) WHERE " +
                    $"AccountID='{comboBox1.Text}'");
                DBLite.dbMu.Close();
            }
            else
            {
                DBLite.dbMu.Exec(
                    $"INSERT INTO ExtWarehouse (AccountID, Money, Number) values ('{comboBox1.Text}', 0, {warehouseNumber})");
                DBLite.dbMu.Close();

                DBLite.dbMu.Exec(
                    "UPDATE ExtWarehouse SET Items=CONVERT(varbinary(3840),REPLICATE(char(0xFF),3840)) WHERE " +
                    $"AccountID='{comboBox1.Text}' AND Number={warehouseNumber}");
            }
            
            DBLite.dbMu.Close();
            MessageBox.Show(@"Warehouse created!");
        }

        private void FillAccounts()
        {
            comboBox1.Text = "";
            comboBox1.Items.Clear();
            DBLite.dbMu.Read("select memb___id from MEMB_INFO order by memb___id");

            comboBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            comboBox1.AutoCompleteSource = AutoCompleteSource.CustomSource;
            AutoCompleteStringCollection data = new AutoCompleteStringCollection();

            while (DBLite.dbMu.Fetch())
            {
                comboBox1.Items.Add(DBLite.dbMu.GetAsString("memb___id"));
                data.Add(DBLite.dbMu.GetAsString("memb___id"));
            }
            comboBox1.AutoCompleteCustomSource = data;
            DBLite.dbMu.Close();
        }

        public static string[] GetExOptionsName(int unused, int type)
        {
            var RetValue = new string[7];
            switch (type) {
                case 0:
                    RetValue[0] = "Increase acquisition rate of Mana after hunting monsters +Mana/8\n";
                    RetValue[1] = "Increase acquisition rate of Life after hunting monsters +life/8\n";
                    RetValue[2] = "Increase Attacking(Wizardry)speed +7\n";
                    RetValue[3] = "Increase Damage +2%\n";
                    RetValue[4] = "Increase Damage +level/20\n";
                    RetValue[5] = "Excellent Damage Rate +10%\n";
                    RetValue[6] = "Additional Dmg\n";
                    break;

                case 1:
                    RetValue[0] = "Increases acquisition rate of Zen after hunting monsters +30%\n";
                    RetValue[1] = "Defense success rate +10%\n";
                    RetValue[2] = "Reflect Damage +5%\n";
                    RetValue[3] = "Damage Decrease +4%\n";
                    RetValue[4] = "Increase Max Mana +4%\n";
                    RetValue[5] = "Increase Max HP +4%\n";
                    RetValue[6] = "Additional defense\n";
                    break;

                case 2:
                    RetValue[0] = "HP +50 increased\n";
                    RetValue[1] = "Mana +50 increased\n";
                    RetValue[2] = "Ignor opponents defensive power by 3%\n";
                    RetValue[3] = "Max AG +50 increased\n";
                    RetValue[4] = "Increase Attacking(Wizardry)speed +5\n";
                    RetValue[5] = null;
                    RetValue[6] = "Additional Dmg\n";
                    break;

                case 3:
                    RetValue[0] = "Ignor opponents defensive power by 5%\n";
                    RetValue[1] = "Returns the enemy's attack power in 5%\n";
                    RetValue[2] = "Complete recovery of life in 5% rate\n";
                    RetValue[3] = "Complete recover of Mana in 5% rate\n";
                    RetValue[4] = null;
                    RetValue[5] = null;
                    RetValue[6] = "Additional Dmg\n";
                    break;

                case 4:
                    RetValue[0] = "Ignor opponents defensive power by 8%\n";
                    RetValue[1] = "Returns the enemy's attack power in 10%\n";
                    RetValue[2] = "Complete recovery of life in 5% rate\n";
                    RetValue[3] = "Complete recover of Mana in 5% rate\n";
                    RetValue[4] = null;
                    RetValue[5] = null;
                    RetValue[6] = "Additional Dmg\n";
                    break;
                case 5:
                    RetValue[0] = "Ignor opponents defensive power by 12%\n";
                    RetValue[1] = "Returns the enemy's attack power in 15%\n";
                    RetValue[2] = "Complete recovery of life in 5% rate\n";
                    RetValue[3] = "Complete recover of Mana in 5% rate\n";
                    RetValue[4] = null;
                    RetValue[5] = null;
                    RetValue[6] = "Additional Dmg\n";
                    break;
            }
            return RetValue;
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            int checkResult;

            if (comboBox4.SelectedIndex == 0)
            {
                checkResult = DBLite.dbMu.ExecWithResult($"select count(*) from warehouse where AccountID = '{comboBox1.Text}'");
            }
            else
            {
                checkResult = DBLite.dbMu.ExecWithResult("select count(*) from ExtWarehouse where " +
                                                         $"AccountID = '{comboBox1.Text}' and Number = {comboBox4.SelectedIndex}");
            }
            DBLite.dbMu.Close();

            if (checkResult == 0)
            {
                CreateWarehouse(comboBox4.SelectedIndex);
            }

            button4.Enabled = true;
            expanded_vault_btn.Enabled = true;
            if (_myWarehouse.Visible)
            {
                ReloadWarehouse();
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            for (int i = 1; i <= 8; i++)
            {
                comboBox4.Items.Add(i);
            }

            LoadCharacters();
        }

        private void LoadCharacters()
        {
            CharactersBox.Text = "";
            CharactersBox.Items.Clear();
            if (comboBox1.Text == "") 
                return;

            DBLite.dbMu.Read("select Name from Character where AccountID = '" + comboBox1.Text + "' order by Name");
            while (DBLite.dbMu.Fetch())
            {
                CharactersBox.Items.Add(DBLite.dbMu.GetAsString("Name"));
            }
            DBLite.dbMu.Close();

            comboBox4.SelectedIndex = 0;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            _myInventory = new Inventory(this);
            AddOwnedForm(_myInventory);
            _myInventory.LoadInventoryByName(comboBox1.Text, CharactersBox.Text);
        }

        public int GetMoneyInWarehouse()
        {
            if (comboBox4.SelectedIndex == 0)
            {
                DBLite.dbMu.Read("select * from warehouse where AccountID = '" + comboBox1.Text + "'");
            }
            else
            {
                DBLite.dbMu.Read("select * from ExtWarehouse where AccountID = '" + comboBox1.Text + $"' and Number = {comboBox4.SelectedIndex}");
            }
            
            DBLite.dbMu.Fetch();
            var Money = DBLite.dbMu.GetAsInteger("Money");
            DBLite.dbMu.Close();
            return Money;
        }

        public void UpdateMoneyInWarehouse()
        {
            if (comboBox4.SelectedIndex == 0)
            {
                DBLite.dbMu.Exec("update warehouse set Money = '" + _myWarehouse.numericUpDown1.Value + "' where AccountID = '" + comboBox1.Text + "'");
            }
            else
            {
                DBLite.dbMu.Exec("update ExtWarehouse set Money = '" + _myWarehouse.numericUpDown1.Value + "' where AccountID = '" + 
                                 comboBox1.Text + $"' and Number = {comboBox4.SelectedIndex}");
            }
            DBLite.dbMu.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            _myWarehouse.WawrehouseText.Text = @"Warehouse";
            _myWarehouse.IsNormalWarehouse = true;
            ReloadWarehouse();
        }

        private void expanded_vault_btn_Click(object sender, EventArgs e)
        {
            _myWarehouse.WawrehouseText.Text = @"Expanded Warehouse";
            _myWarehouse.IsExpandedWarehouse = true;
            ReloadWarehouse();
        }

        private void CharactersBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            button3.Enabled = true;
            expanded_inv_btn.Enabled = true;
            //_myInventory.LoadInventoryByName(comboBox1.Text, CharactersBox.Text);
        }

        public void LoadExOpt()
        {
            WeaponRadio.Checked = true;
            checkBox5.Enabled = true;
            checkBox6.Enabled = true;
            checkBox1.Text = _weaponExcOpt[0];
            checkBox2.Text = _weaponExcOpt[1];
            checkBox3.Text = _weaponExcOpt[2];
            checkBox4.Text = _weaponExcOpt[3];
            checkBox5.Text = _weaponExcOpt[4];
            checkBox6.Text = _weaponExcOpt[5];
        }

        private void WeaponRadio_CheckedChanged(object sender, EventArgs e)
        {
            CheckBoxCheckedOff();
            checkBox5.Enabled = true;
            checkBox6.Enabled = true;
            checkBox1.Text = _weaponExcOpt[0];
            checkBox2.Text = _weaponExcOpt[1];
            checkBox3.Text = _weaponExcOpt[2];
            checkBox4.Text = _weaponExcOpt[3];
            checkBox5.Text = _weaponExcOpt[4];
            checkBox6.Text = _weaponExcOpt[5];
        }

        private void ArmorRadio_CheckedChanged(object sender, EventArgs e)
        {
            CheckBoxCheckedOff();
            checkBox5.Enabled = true;
            checkBox6.Enabled = true;
            checkBox1.Text = _armorExcOpt[0];
            checkBox2.Text = _armorExcOpt[1];
            checkBox3.Text = _armorExcOpt[2];
            checkBox4.Text = _armorExcOpt[3];
            checkBox5.Text = _armorExcOpt[4];
            checkBox6.Text = _armorExcOpt[5];
        }

        private void Wing2Radio_CheckedChanged(object sender, EventArgs e)
        {
            CheckBoxCheckedOff();
            checkBox5.Enabled = true;
            checkBox1.Text = _wing2ExcOpt[0];
            checkBox2.Text = _wing2ExcOpt[1];
            checkBox3.Text = _wing2ExcOpt[2];
            checkBox4.Text = _wing2ExcOpt[3];
            checkBox5.Text = _wing2ExcOpt[4];
            checkBox6.Text = @"NOT USED!";
            checkBox6.Enabled = false;
        }

        private void Wing3Radio_CheckedChanged(object sender, EventArgs e)
        {
            CheckBoxCheckedOff();
            checkBox1.Text = _wing35ExcOpt[0];
            checkBox2.Text = _wing35ExcOpt[1];
            checkBox3.Text = _wing35ExcOpt[2];
            checkBox4.Text = _wing35ExcOpt[3];
            checkBox5.Text = @"NOT USED!";
            checkBox6.Text = @"NOT USED!";
            checkBox5.Enabled = false;
            checkBox6.Enabled = false;
        }

        public void CheckRadioButtons(int Type, int Index, int opt1, int opt2, int opt3, int opt4, int opt5, int opt6)
        {
            CheckBoxCheckedOff();
            if (Type >= 0 && Type <= 5)
            {
                //Swords
                WeaponRadio.Checked = true;
                // ----
                checkBox1.Enabled = true;
                checkBox2.Enabled = true;
                checkBox3.Enabled = true;
                checkBox4.Enabled = true;
                checkBox5.Enabled = true;
                checkBox6.Enabled = true;
                // ----
                if (opt1 > 0)
                {
                    checkBox1.Text = _weaponExcOpt[0];
                    checkBox1.Checked = true;
                }
                if (opt2 > 0)
                {
                    checkBox2.Text = _weaponExcOpt[1];
                    checkBox2.Checked = true;
                }
                if (opt3 > 0)
                {
                    checkBox3.Text = _weaponExcOpt[2];
                    checkBox3.Checked = true;
                }
                if (opt4 > 0)
                {
                    checkBox4.Text = _weaponExcOpt[3];
                    checkBox4.Checked = true;
                }
                if (opt5 > 0)
                {
                    checkBox5.Text = _weaponExcOpt[4];
                    checkBox5.Checked = true;
                }
                if (opt6 > 0)
                {
                    checkBox6.Text = _weaponExcOpt[5];
                    checkBox6.Checked = true;
                }

            }
            else if (Type >= 6 && Type <= 11)
            {
                //Armors
                ArmorRadio.Checked = true;
                // ----
                checkBox5.Enabled = true;
                checkBox6.Enabled = true;
                // ----
                if (opt1 > 0)
                {
                    checkBox1.Text = _armorExcOpt[0];
                    checkBox1.Checked = true;
                }
                if (opt2 > 0)
                {
                    checkBox2.Text = _armorExcOpt[1];
                    checkBox2.Checked = true;
                }
                if (opt3 > 0)
                {
                    checkBox3.Text = _armorExcOpt[2];
                    checkBox3.Checked = true;
                }
                if (opt4 > 0)
                {
                    checkBox4.Text = _armorExcOpt[3];
                    checkBox4.Checked = true;
                }
                if (opt5 > 0)
                {
                    checkBox5.Text = _armorExcOpt[4];
                    checkBox5.Checked = true;
                }
                if (opt6 > 0)
                {
                    checkBox6.Text = _armorExcOpt[5];
                    checkBox6.Checked = true;
                }
            }
            else if ((Type == 12 && ((Index >= 3 && Index <= 6) || Index == 43 || Index == 49)) || Type == 13 && Index == 30)
            {
                //Wings 2lvl
                Wing2Radio.Checked = true;
                // ----
                checkBox5.Enabled = true;
                // ----
                if (opt1 > 0)
                {
                    checkBox1.Text = _wing2ExcOpt[0];
                    checkBox1.Checked = true;
                }
                if (opt2 > 0)
                {
                    checkBox2.Text = _wing2ExcOpt[1];
                    checkBox2.Checked = true;
                }
                if (opt3 > 0)
                {
                    checkBox3.Text = _wing2ExcOpt[2];
                    checkBox3.Checked = true;
                }
                if (opt4 > 0)
                {
                    checkBox4.Text = _wing2ExcOpt[3];
                    checkBox4.Checked = true;
                }
                if (opt5 > 0)
                {
                    checkBox5.Text = _wing2ExcOpt[4];
                    checkBox5.Checked = true;
                }
                if (opt6 > 0)
                {
                    checkBox6.Text = @"NOT USED!";
                }
                checkBox6.Enabled = false;
            }
            else if (Type == 12 && (((Index >= 36 && Index <= 40) || Index == 43 || Index == 50) || Index >= 180))
            {
                //Wings 3-5lvl
                Wing3Radio.Checked = true;
                // ----
                if (opt1 > 0)
                {
                    checkBox1.Text = _wing35ExcOpt[0];
                    checkBox1.Checked = true;
                }
                if (opt2 > 0)
                {
                    checkBox2.Text = _wing35ExcOpt[1];
                    checkBox2.Checked = true;
                }
                if (opt3 > 0)
                {
                    checkBox3.Text = _wing35ExcOpt[2];
                    checkBox3.Checked = true;
                }
                if (opt4 > 0)
                {
                    checkBox4.Text = _wing35ExcOpt[3];
                    checkBox4.Checked = true;
                }
                if (opt5 > 0)
                {
                    checkBox5.Text = @"NOT USED!";
                }
                if (opt6 > 0)
                {
                    checkBox6.Text = @"NOT USED!";
                }
                checkBox5.Enabled = false;
                checkBox6.Enabled = false;
            }
            else
            {
                WeaponRadio.Checked = true;
                checkBox5.Enabled = true;
                checkBox6.Enabled = true;
                checkBox1.Text = _weaponExcOpt[0];
                checkBox2.Text = _weaponExcOpt[1];
                checkBox3.Text = _weaponExcOpt[2];
                checkBox4.Text = _weaponExcOpt[3];
                checkBox5.Text = _weaponExcOpt[4];
                checkBox6.Text = _weaponExcOpt[5];
            }
        }

        private void CheckBoxCheckedOff()
        {
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
            checkBox6.Checked = false;
        }

        public static void LoadSetItemOption(string path)
        {
            SetItemOptionInfo.Clear();
            try
            {
                var array = File.ReadAllLines(path);

                foreach (var line in array)
                {
                    if (line.StartsWith("end") || line.StartsWith("//") || line.Length == 0)
                        continue;

                    var trimmedSplitString = Util.GetTrimmedSplitString(line);

                    if (trimmedSplitString == null) continue;

                    int OptionIndex = Convert.ToInt32(trimmedSplitString[0]);
                    string OptionName = trimmedSplitString[1];

                    OptionName = OptionName.Replace("\"", "");

                    SetItemOptionInfo.Add(OptionIndex, OptionName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                MessageBox.Show(ex.StackTrace.Split(':')[2], @"ItemSetType.txt Read Error");
            }
        }

        public static void LoadSetItemType(string path)
        {
            SetItemTypeInfo.Clear();
            try
            {
                var array = File.ReadAllLines(path);

                foreach (var line in array)
                {
                    if (line.StartsWith("end") || line.StartsWith("//") || line.Length == 0)
                        continue;

                    var trimmedSplitString = Util.GetTrimmedSplitString(line);

                    if (trimmedSplitString == null) continue;

                    Items.SetItemType info = new Items.SetItemType
                    {
                        Section = Convert.ToInt32(trimmedSplitString[0]),
                        Type = Convert.ToInt32(trimmedSplitString[1]),
                        OptionIndex =
                        {
                            [0] = Convert.ToInt32(trimmedSplitString[3]),
                            [1] = Convert.ToInt32(trimmedSplitString[4])
                        }
                    };

                    int ItemIndex = info.Section * 512 + info.Type;
                    SetItemTypeInfo.Add(ItemIndex,info);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                MessageBox.Show(ex.StackTrace.Split(':')[2], @"ItemSetType.txt Read Error");
            }
        }

        public static void LoadItemsFromTxt(string fName)
        {
            ItemList.Clear();
            try
            {
                var array = File.ReadAllLines(fName);
                int num = 0;

                var TypeNames = new[] { "Swords", "Axes", "Maces and Scepters", "Spears", "Bows and Crossbows",
                "Staffs", "Shields", "Helmets", "Armors", "Pants", "Gloves", "Boots", "Wings and Orbs and Spheres", 
                "Pets and Rings and Misc", "Jewel and Misc", "Scrolls"};

                foreach (var line in array)
                {
                    if (line.StartsWith("end") || line.StartsWith("//") || line.Length == 0) 
                        continue;

                    var array3 = line.Split('/');
                    string text2 = array3[0].Replace(" ", "\t");
                    if (text2.Length <= 2 || text2.Replace("\t", string.Empty).Length <= 2)
                    {
                        num = Convert.ToInt32(text2);
                    }
                    else
                    {
                        var trimmedSplitString = Util.GetTrimmedSplitString(line);

                        if (trimmedSplitString == null) continue;

                        int durColumn = 13;

                        if (num >= 6 && num <= 11)
                        {
                            durColumn = 12;
                        }
                        else if (num == 12)
                        {
                            durColumn = 11;
                        }
                        else if (num == 13)
                        {
                            durColumn = 10;
                        }

                        var Type = num;
                        var TypeName = TypeNames[num];
                        var Index = Convert.ToUInt16(trimmedSplitString[0]);
                        var Slot = Convert.ToInt32(trimmedSplitString[1]);
                        var Skill = Convert.ToInt32(trimmedSplitString[2]);
                        var ItemName = trimmedSplitString[8].Replace("\"", "").Replace("$", " ").Replace("/", "");
                        var ItemWidth = Convert.ToInt32(trimmedSplitString[3]);
                        var ItemHeight = Convert.ToInt32(trimmedSplitString[4]);
                        // ----
                        Items.ItemBase itemInfo;

                        itemInfo.ItemType = Type;
                        itemInfo.ItemTypeName = TypeName;
                        itemInfo.ItemIndex = Index;
                        itemInfo.ItemName = ItemName;
                        itemInfo.ItemWidth = ItemWidth;
                        itemInfo.ItemHeight = ItemHeight;
                        itemInfo.ItemSlot = Slot;
                        itemInfo.SkillId = Skill;

                        itemInfo.ItemDurability = num < 14 ? Convert.ToInt32(trimmedSplitString[durColumn]) : 1;
                        
                        ItemList.Add(Type * 512 + Index,itemInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                MessageBox.Show(ex.StackTrace.Split(':')[2], @"item.txt Read Error");
            }
        }

        public static void LoadHarmOptions(string File, List<Items.HarmonyInfo> list)
        {
            XDocument doc = XDocument.Load(File);
            if (doc.Root == null) return;
            foreach (XElement el in doc.Root.Elements())
            {
                var Option = Convert.ToInt32(el.Attribute("Index")?.Value);
                var ElementName = Convert.ToString(el.Attribute("Name")?.Value);
                foreach (XElement element in el.Elements())
                {
                    var OptionLevel = Convert.ToInt32(element.Attribute("Level")?.Value);
                    var OptionName = Convert.ToString(element.Attribute("Name")?.Value);

                    Items.HarmonyInfo info = new Items.HarmonyInfo
                    {
                        Name = ElementName,
                        Option = Option,
                        Level = OptionLevel,
                        OptName = OptionName
                    };

                    list.Add(info);
                }
            }
        }

        public static void LoadSpecialItemIndex(string path)
        {
            XDocument doc = XDocument.Load(path);
            if (doc.Root == null) return;
            foreach (XElement el in doc.Root.Elements())
            {
                Items.SpecialItemInfo info = new Items.SpecialItemInfo
                {
                    Group = Convert.ToInt32(el.Attribute("Group")?.Value),
                    Index = Convert.ToInt32(el.Attribute("Index")?.Value),
                    Level = Convert.ToByte(el.Attribute("Level")?.Value),
                    Durability = Convert.ToInt32(el.Attribute("Durability")?.Value),
                    ExcellentOption = Convert.ToByte(el.Attribute("ExcOption")?.Value),
                    Name = Convert.ToString(el.Attribute("Name")?.Value)
                };

                SpecialItemInfo.Add(info);
            }
        }

        public static void LoadSocketOptions(string File)
        {
            XDocument doc = XDocument.Load(File);
            if (doc.Root == null) return;
            foreach (XElement el in doc.Root.Elements())
            {
                foreach (XElement element in el.Elements())
                {
                    var HexCode = Convert.ToString(element.Attribute("Hex")?.Value);
                    var OptName = Convert.ToString(element.Attribute("Name")?.Value);
                    var OptType = Convert.ToString(element.Attribute("OptType")?.Value);

                    Items.SocketsInfo info = new Items.SocketsInfo
                    {
                        HexCode = HexCode, OptName = OptName, OptType = OptType
                    };

                    SocketsInfo.Add(info);
                }
            }
        }

        public bool CheckSpecialItem(int ItemGroup, int ItemIndex, int ItemLevel)
        {
            foreach (var item in SpecialItemInfo)
            {
                if (item.Level == 0)
                    continue;

                if (ItemGroup != item.Group || ItemIndex != item.Index)
                    continue;

                if (item.Level != ItemLevel)
                    continue;

                return true;
            }

            return false;
        }

        public static string GetSpecialItemInfo(Items.ItemInfo itemInfo)
        {
            foreach (var item in SpecialItemInfo)
            {
                if (itemInfo.ItemType != item.Group || itemInfo.ItemIndex != item.Index)
                    continue;

                int ItemLevel = (itemInfo.ItemSkill / 8);

                if (item.Level != ItemLevel)
                    continue;

                int itemExc = itemInfo.ItemOption;

                if (itemExc >= 64)
                    itemExc -= 64;

                if (item.ExcellentOption != itemExc)
                    continue;

                if (item.Durability != -1 && item.Durability != itemInfo.ItemDur)
                    continue;

                return item.Name;
            }
            
            return null;
        }

        public void SetHarmonyCB(int Type, int OptType, int OptValue)
        {
            if (Type < 5)
            {
                PhysicalRB.Checked = true;
                LoadHarmonyPhysicalCB();

                HarmOptNameCB.SelectedIndex = OptType - 1;
                HarmOptValueCB.Items.Clear();
                HarmOptValueCB.Items.Add("None");
                for (int i = 0; i < HarmonyPhysical.Count; i++)
                {
                    if (HarmOptNameCB.Items[HarmOptNameCB.SelectedIndex].ToString() == HarmonyPhysical[i].Name)
                    {
                        HarmOptValueCB.Items.Add(HarmonyPhysical[i].OptName);
                    }
                }

                for (int i = 0; i < HarmonyPhysical.Count; i++)
                {
                    if (OptType == HarmonyPhysical[i].Option && OptValue == HarmonyPhysical[i].Level)
                    {
                        HarmOptValueCB.SelectedIndex = HarmOptValueCB.FindString(HarmonyPhysical[i].OptName);
                    }
                }
            }
            else if (Type == 5)
            {
                MagicalRB.Checked = true;
                LoadHarmonyMagicalCB();

                HarmOptNameCB.SelectedIndex = OptType - 1;
                HarmOptValueCB.Items.Clear();
                HarmOptValueCB.Items.Add("None");
                for (int i = 0; i < HarmonyMagical.Count; i++)
                {
                    if (HarmOptNameCB.Items[HarmOptNameCB.SelectedIndex].ToString() == HarmonyMagical[i].Name)
                    {
                        HarmOptValueCB.Items.Add(HarmonyMagical[i].OptName);
                    }
                }

                for (int i = 0; i < HarmonyMagical.Count; i++)
                {
                    if (OptType == HarmonyMagical[i].Option && OptValue == HarmonyMagical[i].Level)
                    {
                        HarmOptValueCB.SelectedIndex = HarmOptValueCB.FindString(HarmonyMagical[i].OptName);
                    }
                }
            }
            else if (Type > 5 && Type < 12)
            {
                DefRB.Checked = true;
                LoadHarmonyDefensiveCB();

                HarmOptNameCB.SelectedIndex = OptType - 1;
                HarmOptValueCB.Items.Clear();
                HarmOptValueCB.Items.Add("None");
                for (int i = 0; i < HarmonyDefense.Count; i++)
                {
                    if (HarmOptNameCB.Items[HarmOptNameCB.SelectedIndex].ToString() == HarmonyDefense[i].Name)
                    {
                        HarmOptValueCB.Items.Add(HarmonyDefense[i].OptName);
                    }
                }

                for (int i = 0; i < HarmonyDefense.Count; i++)
                {
                    if (OptType == HarmonyDefense[i].Option && OptValue == HarmonyDefense[i].Level)
                    {
                        HarmOptValueCB.SelectedIndex = HarmOptValueCB.FindString(HarmonyDefense[i].OptName);
                    }
                }
            }
            else
            { 
                groupBox5.Enabled = false;
            }
        }

        private void LoadHarmCB()
        {
            LoadHarmonyPhysicalCB();
            PhysicalRB.Checked = true;
        }

        public void LoadHarmonyPhysicalCB()
        {
            HarmOptNameCB.Items.Clear();
            HarmOptNameCB.Items.Add("None");
            for (int i = 0; i < HarmonyPhysical.Count; i++)
            {
                var a = 0;
                foreach (var t in HarmOptNameCB.Items)
                {
                    if (t.ToString() != HarmonyPhysical[i].Name) continue;

                    a = 1;
                    break;
                }
                if (a == 0)
                {
                    HarmOptNameCB.Items.Add(HarmonyPhysical[i].Name);
                }
            }
        }

        public void LoadHarmonyMagicalCB()
        {
            HarmOptNameCB.Items.Clear();
            HarmOptNameCB.Items.Add("None");
            for (int i = 0; i < HarmonyMagical.Count; i++)
            {
                var a = 0;
                foreach (var t in HarmOptNameCB.Items)
                {
                    if (t.ToString() != HarmonyMagical[i].Name) continue;

                    a = 1;
                    break;
                }
                if (a == 0)
                {
                    HarmOptNameCB.Items.Add(HarmonyMagical[i].Name);
                }
            }
        }

        public void LoadHarmonyDefensiveCB()
        {
            HarmOptNameCB.Items.Clear();
            HarmOptNameCB.Items.Add("None");
            for (int i = 0; i < HarmonyDefense.Count; i++)
            {
                var a = 0;
                foreach (var t in HarmOptNameCB.Items)
                {
                    if (t.ToString() != HarmonyDefense[i].Name) continue;

                    a = 1;
                    break;
                }
                if (a == 0)
                {
                    HarmOptNameCB.Items.Add(HarmonyDefense[i].Name);
                }
            }
        }

        private void RadioButton1_CheckedChanged(object sender, EventArgs e)
        {
            LoadHarmonyPhysicalCB();
            HarmOptValueCB.Items.Clear();
        }

        private void RadioButton2_CheckedChanged(object sender, EventArgs e)
        {
            LoadHarmonyMagicalCB();
            HarmOptValueCB.Items.Clear();
        }

        private void RadioButton3_CheckedChanged(object sender, EventArgs e)
        {
            LoadHarmonyDefensiveCB();
            HarmOptValueCB.Items.Clear();
        }

        private void HarmOptNameCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            HarmOptValueCB.Items.Clear();
            if (HarmOptNameCB.SelectedIndex < 0)
            {
                return;
            }
            if (PhysicalRB.Checked)
            {
                HarmOptValueCB.Items.Add("None");
                for (int i = 0; i < HarmonyPhysical.Count; i++)
                {
                    if (HarmOptNameCB.Items[HarmOptNameCB.SelectedIndex].ToString() == HarmonyPhysical[i].Name)
                    {
                        HarmOptValueCB.Items.Add(HarmonyPhysical[i].OptName);
                    }
                }
            }
            else if (MagicalRB.Checked)
            {
                HarmOptValueCB.Items.Add("None");
                for (int i = 0; i < HarmonyMagical.Count; i++)
                {
                    if (HarmOptNameCB.Items[HarmOptNameCB.SelectedIndex].ToString() == HarmonyMagical[i].Name)
                    {
                        HarmOptValueCB.Items.Add(HarmonyMagical[i].OptName);
                    }
                }
            }
            else if (DefRB.Checked)
            {
                HarmOptValueCB.Items.Add("None");
                for (int i = 0; i < HarmonyDefense.Count; i++)
                {
                    if (HarmOptNameCB.Items[HarmOptNameCB.SelectedIndex].ToString() == HarmonyDefense[i].Name)
                    {
                        HarmOptValueCB.Items.Add(HarmonyDefense[i].OptName);
                    }
                }
            }
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            if (ItemCodeBox.Text.Length <= 0)
            {
                return;
            }
            Clipboard.SetText(ItemCodeBox.Text);
        }

        private void DrawSocketOptions(string Type)
        {
            SocketCB_1.Items.Clear();
            SocketCB_2.Items.Clear();
            SocketCB_3.Items.Clear();
            SocketCB_4.Items.Clear();
            SocketCB_5.Items.Clear();

            for (int i = 0; i < SocketsInfo.Count; i++)
            {
                if (SocketsInfo[i].OptType != Type && SocketsInfo[i].OptType != "ALL") continue;

                SocketCB_1.Items.Add(SocketsInfo[i].OptName);
                SocketCB_2.Items.Add(SocketsInfo[i].OptName);
                SocketCB_3.Items.Add(SocketsInfo[i].OptName);
                SocketCB_4.Items.Add(SocketsInfo[i].OptName);
                SocketCB_5.Items.Add(SocketsInfo[i].OptName);
            }

            SocketCB_1.Sorted = true;
            SocketCB_2.Sorted = true;
            SocketCB_3.Sorted = true;
            SocketCB_4.Sorted = true;
            SocketCB_5.Sorted = true;
        }

        private void LoadSocketsCB()
        {
            WeaponRB.Checked = true;
            DrawSocketOptions("Weapon");
        }

        private void ItemEditor_FormClosing(object sender, FormClosingEventArgs e)
        {
            _myInventory.Hide();
            _myWarehouse.Hide();
            _myExtendedInventory.Hide();

            e.Cancel = true;
            this.Hide();
        }

        private void WeaponRB_CheckedChanged(object sender, EventArgs e)
        {
            DrawSocketOptions("Weapon");
        }

        private void ArmorRB_CheckedChanged(object sender, EventArgs e)
        {
            DrawSocketOptions("Armor");
        }

        public static string GetSocketOptionText(string Hex)
        {
            for (int i = 0; i < SocketsInfo.Count; i++)
            {
                if (SocketsInfo[i].HexCode == Hex)
                {
                    return SocketsInfo[i].OptName;
                }
            }
            return "";
        }

        public void SetSocketsCB(int Type, string optText1, string optText2, string optText3, string optText4, string optText5)
        {
            ChangeSocketCB(true, true, true);
            if (Type >= 6 && Type < 12)
            {
                ArmorRB.Checked = true;
                DrawSocketOptions("Armor");
                for (int i = 0; i < SocketCB_1.Items.Count; i++)
                {
                    if (SocketCB_1.Items[i].ToString() == GetSocketOptionText(optText1))
                    {
                        SocketCB_1.SelectedIndex = i;
                    }
                }
                for (int i = 0; i < SocketCB_2.Items.Count; i++)
                {
                    if (SocketCB_2.Items[i].ToString() == GetSocketOptionText(optText2))
                    {
                        SocketCB_2.SelectedIndex = i;
                    }
                }
                for (int i = 0; i < SocketCB_3.Items.Count; i++)
                {
                    if (SocketCB_3.Items[i].ToString() == GetSocketOptionText(optText3))
                    {
                        SocketCB_3.SelectedIndex = i;
                    }
                }
                for (int i = 0; i < SocketCB_4.Items.Count; i++)
                {
                    if (SocketCB_4.Items[i].ToString() == GetSocketOptionText(optText4))
                    {
                        SocketCB_4.SelectedIndex = i;
                    }
                }
                for (int i = 0; i < SocketCB_5.Items.Count; i++)
                {
                    if (SocketCB_5.Items[i].ToString() == GetSocketOptionText(optText5))
                    {
                        SocketCB_5.SelectedIndex = i;
                    }
                }
            }
            else if (Type >= 0 && Type <= 5)
            {
                WeaponRB.Checked = true;
                DrawSocketOptions("Weapon");
                for (int i = 0; i < SocketCB_1.Items.Count; i++)
                {
                    if (SocketCB_1.Items[i].ToString() == GetSocketOptionText(optText1))
                    {
                        SocketCB_1.SelectedIndex = i;
                    }
                }
                for (int i = 0; i < SocketCB_2.Items.Count; i++)
                {
                    if (SocketCB_2.Items[i].ToString() == GetSocketOptionText(optText2))
                    {
                        SocketCB_2.SelectedIndex = i;
                    }
                }
                for (int i = 0; i < SocketCB_3.Items.Count; i++)
                {
                    if (SocketCB_3.Items[i].ToString() == GetSocketOptionText(optText3))
                    {
                        SocketCB_3.SelectedIndex = i;
                    }
                }
                for (int i = 0; i < SocketCB_4.Items.Count; i++)
                {
                    if (SocketCB_4.Items[i].ToString() == GetSocketOptionText(optText4))
                    {
                        SocketCB_4.SelectedIndex = i;
                    }
                }
                for (int i = 0; i < SocketCB_5.Items.Count; i++)
                {
                    if (SocketCB_5.Items[i].ToString() == GetSocketOptionText(optText5))
                    {
                        SocketCB_5.SelectedIndex = i;
                    }
                }
            }
            else
            {
                ChangeSocketCB(false, false, false);
            }
        }

        public void LuckSkill380CB(int Luck, int Skill, int Refinery)
        {
            LuckCB.Checked = false;
            SkillCB.Checked = false;
            Lvl380CB.Checked = false;
            if (Luck > 0)
            {
                LuckCB.Checked = true; 
            }
            if (Skill > 0)
            {
                SkillCB.Checked = true;
            }
            if (Refinery > 0)
            {
                Lvl380CB.Checked = true;
            }
        }

        private void Button5_Click(object sender, EventArgs e)
        {
            if (_myInventory.ItemUpdateIndex != -1)
            {
                //string itemUpdateCode = GetInventoryChangedItem(_myInventory.ItemUpdateIndex);

                //var itemInfo = _myInventory.GetItemInfoByIndex(_myInventory.ItemUpdateIndex);
                string itemUpdateCode = GetChangedItem(Inventory.InventoryItems[_myInventory.ItemUpdateIndex]);
                //string itemUpdateCode = GetChangedItem(itemInfo);

                if (Inventory.InventoryItems[_myInventory.ItemUpdateIndex].ItemHexCode == itemUpdateCode)
                {
                    MessageBox.Show(@"Item not change!", @"Item Editor", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _myInventory.UpdateItem(_myInventory.ItemUpdateIndex, itemUpdateCode);
                return;
            }

            if (_myWarehouse.ItemUpdateIndex != -1)
            {
                //string itemUpdateCode = GetWarehouseChangedItem(_myWarehouse.ItemUpdateIndex);
                string itemUpdateCode = GetChangedItem(Warehouse.WarehouseItems[_myWarehouse.ItemUpdateIndex]);

                if (Warehouse.WarehouseItems[_myWarehouse.ItemUpdateIndex].ItemHexCode == itemUpdateCode)
                {
                    MessageBox.Show(@"Item not change!", @"Item Editor", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _myWarehouse.UpdateItem(_myWarehouse.ItemUpdateIndex, itemUpdateCode);
                return;
            }

            if (_myExtendedInventory.ItemUpdateIndex != -1)
            {
                //string itemUpdateCode = GetExpandedInventoryChangedItem(_myExtendedInventory.ItemUpdateIndex);
                string itemUpdateCode = GetChangedItem(ExtendedInventory.InventoryItems[_myExtendedInventory.ItemUpdateIndex]);

                if (ExtendedInventory.InventoryItems[_myExtendedInventory.ItemUpdateIndex].ItemHexCode == itemUpdateCode)
                {
                    MessageBox.Show(@"Item not change!", @"Item Editor", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _myExtendedInventory.UpdateItem(_myExtendedInventory.ItemUpdateIndex, itemUpdateCode);
                return;
            }

            ReloadWarehouse();
        }

        private void UpdateWarehouse(string SavedItem, int Type)
        {
            if (Type == 0)
            {
                DialogResult dialogResult = MessageBox.Show(@"Are you sure you want to delete this item?",
                    @"Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dialogResult == DialogResult.No)
                {
                    return;
                }
            }
            else if (Type == 1)
            {
                DialogResult dialogResult = MessageBox.Show(@"Are you sure you want to delete all item from this warehouse?",
                    @"Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dialogResult == DialogResult.No)
                {
                    return;
                }
            }

            var MyBytes = new byte[3840];
            for (int i = 0; i < 3840; i++)
            {
                MyBytes[i] = Convert.ToByte(SavedItem.Substring(i * 2, 2), 16);
            }

            var Warehouse = BitConverter.ToString(MyBytes).Replace("-", "");

            DBLite.dbMu.Exec(comboBox4.SelectedIndex == 0
                ? $"update warehouse set Items=0x{Warehouse} where AccountId = '{comboBox1.Text}'"
                : $"update ExtWarehouse set Items=0x{Warehouse} where AccountId = '{comboBox1.Text}' and Number = {comboBox4.SelectedIndex}");

            DBLite.dbMu.Close();
        }

        //private string GetWarehouseChangedItem(int index)
        //{
        //    int itemId = Warehouse.WarehouseItems[index].ItemIndex;
        //    int ItemSkill = 0;
        //    int ItemDur = Convert.ToInt32( numericUpDown1.Value);
        //    string ItemSerial = Warehouse.WarehouseItems[index].ItemSerial;
        //    int ItemOption = 0;
        //    int Ancient = 0;
        //    int ItemTyp = Warehouse.WarehouseItems[index].ItemType * 16;

        //    ItemSkill |= Convert.ToInt32(comboBox2.Items[comboBox2.SelectedIndex].ToString()) * 8;

        //    if (SkillCB.Checked)
        //    {
        //        ItemSkill |= 1 * 128;
        //    }

        //    if (LuckCB.Checked)
        //    {
        //        ItemSkill |= 1 * 4;
        //    }

        //    ItemSkill |= comboBox3.SelectedIndex & 3;

        //    if (comboBox3.SelectedIndex > 3)
        //    {
        //        ItemOption |= 64;
        //    }

        //    if (this.checkBox6.Checked)
        //    {
        //        ItemOption |= 32;
        //    }

        //    if (this.checkBox5.Checked)
        //    {
        //        ItemOption |= 16;
        //    }

        //    if (this.checkBox4.Checked)
        //    {
        //        ItemOption |= 8;
        //    }

        //    if (this.checkBox3.Checked)
        //    {
        //        ItemOption |= 4;
        //    }

        //    if (this.checkBox2.Checked)
        //    {
        //        ItemOption |= 2;
        //    }

        //    if (this.checkBox1.Checked)
        //    {
        //        ItemOption |= 1;
        //    }

        //    int harmtype = GetHarmonyOption();
        //    int harmvalue = GetHarmonyLevel();
        //    if (harmtype < 0 || harmvalue < 0)
        //    {
        //        harmtype = 0;
        //        harmvalue = 0;
        //    }

        //    if (AncientOption1.Checked)
        //    {
        //        Ancient = 5;
        //    }
        //    else if (AncientOption2.Checked)
        //    {
        //        Ancient = 6;
        //    }

        //    string Ret = "";
        //    Ret = Ret.Insert(Ret.Length, _item.HexFormat(itemId.ToString("X")));                                                             // ItemID
        //    Ret = Ret.Insert(Ret.Length, _item.HexFormat(ItemSkill.ToString("X")));                                                          // ItemSkill
        //    Ret = Ret.Insert(Ret.Length, _item.HexFormat(ItemDur.ToString("X")));                                                            // Durability
        //    Ret = Ret.Insert(Ret.Length, ItemSerial);                                                                                       // Serial
        //    Ret = Ret.Insert(Ret.Length, _item.HexFormat(ItemOption.ToString("X")));                                                         // ItemOption
        //    Ret = Ret.Insert(Ret.Length, _item.HexFormat(Ancient.ToString("X")));                                                            // Ancient
        //    Ret = Ret.Insert(Ret.Length, _item.HexFormat(ItemTyp.ToString("X")));                                                            // ItemType
        //    Ret = Ret.Insert(Ret.Length, harmtype.ToString("X"));                                                                 // Harmony Option
        //    Ret = Ret.Insert(Ret.Length, harmvalue.ToString("X"));                                                                  // Harmony Value
        //    if (ItemTyp/16 >= 0 && ItemTyp/16 <= 11)
        //    {
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat(GetSocketOptByName(SocketCB_1.Items[SocketCB_1.SelectedIndex].ToString())));    // Socket_01
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat(GetSocketOptByName(SocketCB_2.Items[SocketCB_2.SelectedIndex].ToString())));    // Socket_02
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat(GetSocketOptByName(SocketCB_3.Items[SocketCB_3.SelectedIndex].ToString())));    // Socket_03
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat(GetSocketOptByName(SocketCB_4.Items[SocketCB_4.SelectedIndex].ToString())));    // Socket_04
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat(GetSocketOptByName(SocketCB_5.Items[SocketCB_5.SelectedIndex].ToString())));    // Socket_05
        //    }
        //    else
        //    {
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat("FF"));                                                                         // Socket_01
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat("FF"));                                                                         // Socket_02
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat("FF"));                                                                         // Socket_03
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat("FF"));                                                                         // Socket_04
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat("FF"));                                                                         // Socket_05
        //    }
        //    return Ret;
        //}

        //private string GetInventoryChangedItem(int index)
        //{
        //    var inventoryItem = Inventory.InventoryItems[index];
        //    int itemId = inventoryItem.ItemIndex;
        //    int ItemSkill = 0;
        //    int ItemDur = Convert.ToInt32(numericUpDown1.Value);
        //    string ItemSerial = inventoryItem.ItemSerial;
        //    int ItemOption = 0;
        //    int Ancient = 0;
        //    int ItemTyp = inventoryItem.ItemType * 16;

        //    ItemSkill |= Convert.ToInt32(comboBox2.Items[comboBox2.SelectedIndex].ToString()) * 8;

        //    if (SkillCB.Checked)
        //    {
        //        ItemSkill |= 1 * 128;
        //    }

        //    if (LuckCB.Checked)
        //    {
        //        ItemSkill |= 1 * 4;
        //    }

        //    ItemSkill |= comboBox3.SelectedIndex & 3;

        //    if (comboBox3.SelectedIndex > 3)
        //    {
        //        ItemOption |= 64;
        //    }

        //    if (this.checkBox6.Checked)
        //    {
        //        ItemOption |= 32;
        //    }

        //    if (this.checkBox5.Checked)
        //    {
        //        ItemOption |= 16;
        //    }

        //    if (this.checkBox4.Checked)
        //    {
        //        ItemOption |= 8;
        //    }

        //    if (this.checkBox3.Checked)
        //    {
        //        ItemOption |= 4;
        //    }

        //    if (this.checkBox2.Checked)
        //    {
        //        ItemOption |= 2;
        //    }

        //    if (this.checkBox1.Checked)
        //    {
        //        ItemOption |= 1;
        //    }

        //    int harmtype = GetHarmonyOption();
        //    int harmvalue = GetHarmonyLevel();
        //    if (harmtype < 0 || harmvalue < 0)
        //    {
        //        harmtype = 0;
        //        harmvalue = 0;
        //    }

        //    if (AncientOption1.Checked)
        //    {
        //        Ancient = 5;
        //    }
        //    else if (AncientOption2.Checked)
        //    {
        //        Ancient = 6;
        //    }

        //    string Ret = "";
        //    Ret = Ret.Insert(Ret.Length, _item.HexFormat(itemId.ToString("X")));                                                             // ItemID
        //    Ret = Ret.Insert(Ret.Length, _item.HexFormat(ItemSkill.ToString("X")));                                                          // ItemSkill
        //    Ret = Ret.Insert(Ret.Length, _item.HexFormat(ItemDur.ToString("X")));                                                            // Durability
        //    Ret = Ret.Insert(Ret.Length, ItemSerial);                                                                                       // Serial
        //    Ret = Ret.Insert(Ret.Length, _item.HexFormat(ItemOption.ToString("X")));                                                         // ItemOption
        //    Ret = Ret.Insert(Ret.Length, _item.HexFormat(Ancient.ToString("X")));                                                            // Ancient
        //    Ret = Ret.Insert(Ret.Length, _item.HexFormat(ItemTyp.ToString("X")));                                                            // ItemType
        //    Ret = Ret.Insert(Ret.Length, harmtype.ToString("X"));                                                                 // Harmony Option
        //    Ret = Ret.Insert(Ret.Length, harmvalue.ToString("X"));                                                                  // Harmony Value
        //    if (ItemTyp / 16 >= 0 && ItemTyp / 16 <= 11)
        //    {
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat(GetSocketOptByName(SocketCB_1.Items[SocketCB_1.SelectedIndex].ToString())));    // Socket_01
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat(GetSocketOptByName(SocketCB_2.Items[SocketCB_2.SelectedIndex].ToString())));    // Socket_02
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat(GetSocketOptByName(SocketCB_3.Items[SocketCB_3.SelectedIndex].ToString())));    // Socket_03
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat(GetSocketOptByName(SocketCB_4.Items[SocketCB_4.SelectedIndex].ToString())));    // Socket_04
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat(GetSocketOptByName(SocketCB_5.Items[SocketCB_5.SelectedIndex].ToString())));    // Socket_05
        //    }
        //    else
        //    {
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat("FF"));                                                                         // Socket_01
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat("FF"));                                                                         // Socket_02
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat("FF"));                                                                         // Socket_03
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat("FF"));                                                                         // Socket_04
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat("FF"));                                                                         // Socket_05
        //    }
        //    return Ret;
        //}

        //private string GetExpandedInventoryChangedItem(int index)
        //{
        //    var inventoryItem = ExtendedInventory.InventoryItems[index];
        //    int itemId = inventoryItem.ItemIndex;
        //    int ItemSkill = 0;
        //    int ItemDur = Convert.ToInt32(numericUpDown1.Value);
        //    string ItemSerial = inventoryItem.ItemSerial;
        //    int ItemOption = 0;
        //    int Ancient = 0;
        //    int ItemTyp = inventoryItem.ItemType * 16;

        //    ItemSkill |= Convert.ToInt32(comboBox2.Items[comboBox2.SelectedIndex].ToString()) * 8;

        //    if (SkillCB.Checked)
        //    {
        //        ItemSkill |= 1 * 128;
        //    }

        //    if (LuckCB.Checked)
        //    {
        //        ItemSkill |= 1 * 4;
        //    }

        //    ItemSkill |= comboBox3.SelectedIndex & 3;

        //    if (comboBox3.SelectedIndex > 3)
        //    {
        //        ItemOption |= 64;
        //    }

        //    if (this.checkBox6.Checked)
        //    {
        //        ItemOption |= 32;
        //    }

        //    if (this.checkBox5.Checked)
        //    {
        //        ItemOption |= 16;
        //    }

        //    if (this.checkBox4.Checked)
        //    {
        //        ItemOption |= 8;
        //    }

        //    if (this.checkBox3.Checked)
        //    {
        //        ItemOption |= 4;
        //    }

        //    if (this.checkBox2.Checked)
        //    {
        //        ItemOption |= 2;
        //    }

        //    if (this.checkBox1.Checked)
        //    {
        //        ItemOption |= 1;
        //    }

        //    int harmtype = GetHarmonyOption();
        //    int harmvalue = GetHarmonyLevel();
        //    if (harmtype < 0 || harmvalue < 0)
        //    {
        //        harmtype = 0;
        //        harmvalue = 0;
        //    }

        //    if (AncientOption1.Checked)
        //    {
        //        Ancient = 5;
        //    }
        //    else if (AncientOption2.Checked)
        //    {
        //        Ancient = 6;
        //    }

        //    string Ret = "";
        //    Ret = Ret.Insert(Ret.Length, _item.HexFormat(itemId.ToString("X")));                                                             // ItemID
        //    Ret = Ret.Insert(Ret.Length, _item.HexFormat(ItemSkill.ToString("X")));                                                          // ItemSkill
        //    Ret = Ret.Insert(Ret.Length, _item.HexFormat(ItemDur.ToString("X")));                                                            // Durability
        //    Ret = Ret.Insert(Ret.Length, ItemSerial);                                                                                       // Serial
        //    Ret = Ret.Insert(Ret.Length, _item.HexFormat(ItemOption.ToString("X")));                                                         // ItemOption
        //    Ret = Ret.Insert(Ret.Length, _item.HexFormat(Ancient.ToString("X")));                                                            // Ancient
        //    Ret = Ret.Insert(Ret.Length, _item.HexFormat(ItemTyp.ToString("X")));                                                            // ItemType
        //    Ret = Ret.Insert(Ret.Length, harmtype.ToString("X"));                                                                 // Harmony Option
        //    Ret = Ret.Insert(Ret.Length, harmvalue.ToString("X"));                                                                  // Harmony Value
        //    if (ItemTyp / 16 >= 0 && ItemTyp / 16 <= 11)
        //    {
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat(GetSocketOptByName(SocketCB_1.Items[SocketCB_1.SelectedIndex].ToString())));    // Socket_01
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat(GetSocketOptByName(SocketCB_2.Items[SocketCB_2.SelectedIndex].ToString())));    // Socket_02
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat(GetSocketOptByName(SocketCB_3.Items[SocketCB_3.SelectedIndex].ToString())));    // Socket_03
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat(GetSocketOptByName(SocketCB_4.Items[SocketCB_4.SelectedIndex].ToString())));    // Socket_04
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat(GetSocketOptByName(SocketCB_5.Items[SocketCB_5.SelectedIndex].ToString())));    // Socket_05
        //    }
        //    else
        //    {
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat("FF"));                                                                         // Socket_01
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat("FF"));                                                                         // Socket_02
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat("FF"));                                                                         // Socket_03
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat("FF"));                                                                         // Socket_04
        //        Ret = Ret.Insert(Ret.Length, _item.HexFormat("FF"));                                                                         // Socket_05
        //    }
        //    return Ret;
        //}

        public int GetHarmonyOption()
        {
            if (HarmOptNameCB.SelectedIndex == -1)
            {
                return 0;
            }
            if (PhysicalRB.Checked)
            {
                for (int i = 0; i < HarmonyPhysical.Count; i++)
                {
                    if (HarmOptNameCB.Items[HarmOptNameCB.SelectedIndex].ToString() == HarmonyPhysical[i].Name)
                    {
                        return HarmonyPhysical[i].Option;
                    }
                }
            }
            else if (MagicalRB.Checked)
            {
                for (int i = 0; i < HarmonyMagical.Count; i++)
                {
                    if (HarmOptNameCB.Items[HarmOptNameCB.SelectedIndex].ToString() == HarmonyMagical[i].Name)
                    {
                        return HarmonyMagical[i].Option;
                    }
                }
            }
            else if (DefRB.Checked)
            {
                for (int i = 0; i < HarmonyDefense.Count; i++)
                {
                    if (HarmOptNameCB.Items[HarmOptNameCB.SelectedIndex].ToString() == HarmonyDefense[i].Name)
                    {
                        return HarmonyDefense[i].Option;
                    }
                }
            }
            return 0;
        }

        public int GetHarmonyLevel()
        {
            if (HarmOptValueCB.SelectedIndex == -1)
            {
                return 0;
            }
            if (PhysicalRB.Checked)
            {
                for (int i = 0; i < HarmonyPhysical.Count; i++)
                {
                    if (HarmOptValueCB.Items[HarmOptValueCB.SelectedIndex].ToString() == HarmonyPhysical[i].OptName)
                    {
                        return HarmonyPhysical[i].Level;
                    }
                }
            }
            else if (MagicalRB.Checked)
            {
                for (int i = 0; i < HarmonyMagical.Count; i++)
                {
                    if (HarmOptValueCB.Items[HarmOptValueCB.SelectedIndex].ToString() == HarmonyMagical[i].OptName)
                    {
                        return HarmonyMagical[i].Level;
                    }
                }
            }
            else if (DefRB.Checked)
            {
                for (int i = 0; i < HarmonyDefense.Count; i++)
                {
                    if (HarmOptValueCB.Items[HarmOptValueCB.SelectedIndex].ToString() == HarmonyDefense[i].OptName)
                    {
                        return HarmonyDefense[i].Level;
                    }
                }
            }
            return 0;
        }

        public void DeleteItems()
        {
            string UpdateString = "";
            for (int i = 0; i < 240; i++)
            {
                UpdateString = UpdateString.Insert(UpdateString.Length, "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF");
            }
            UpdateWarehouse(UpdateString, 2);
            ReloadWarehouse();
        }

        public void ReloadWarehouse()
        {
            _myWarehouse.Account = comboBox1.Text;
            _myWarehouse.WarehouseIndex = comboBox4.SelectedIndex;
            if (comboBox4.SelectedIndex == 0)
            {
                DBLite.dbMu.Read("select Items from warehouse where AccountID = '" + comboBox1.Text + "'");
            }
            else
            {
                DBLite.dbMu.Read("select Items from ExtWarehouse where AccountID = '" + comboBox1.Text + 
                                 $"' and Number = {comboBox4.SelectedIndex}");
            }

            DBLite.dbMu.Fetch();
            string warehouse = BitConverter.ToString(DBLite.dbMu.GetAsBinary("Items")).Replace("-", "");
            DBLite.dbMu.Close();

            if (warehouse == "00000000")
            {
                DialogResult dialogResult = MessageBox.Show(@"Error!\nThis user not have Warehouse!\nDo You want to create warehouse?",
                    @"Error", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                if (dialogResult == DialogResult.Yes)
                {
                    CreateWarehouse(comboBox4.SelectedIndex);
                }
                return;
            }

            _myWarehouse.LoadWarehouseBackground();
            _myWarehouse.numericUpDown1.Value = GetMoneyInWarehouse();

            Warehouse.WarehouseItems?.Clear();

            Warehouse.WarehouseItems = Items.LoadWarehouse(comboBox1.Text, comboBox4.SelectedIndex);

            _myWarehouse.ReDrawWarehouse();

            if (_myWarehouse.Visible) return;

            _myWarehouse.StartPosition = FormStartPosition.Manual;
            Point loc = this.Location;
            if (!_myInventory.Visible || _myInventory.Location.X >= this.Location.X + this.Width - _myInventory.Width)
            {
                _myWarehouse.Location = new Point(loc.X - _myWarehouse.Width, loc.Y);
            }
            else
            {
                _myWarehouse.Location = new Point(loc.X + this.Width, loc.Y);
            }

            _myWarehouse.Show();
        }

        private static string GetSocketOptByName(string OptText)
        {
            for (int i = 0; i < SocketsInfo.Count; i++)
            {
                if (SocketsInfo[i].OptName == OptText)
                {
                    return SocketsInfo[i].HexCode;
                }
            }
            return "FF";
        }

        private void CheckBox7_CheckedChanged(object sender, EventArgs e)
        {
            ManageCheckGroupBox(checkBox7, groupBox6);
        }

        public void ChangeSocketCB(bool cbE, bool cbC, bool gbE)
        {
            ManageCheckGroupBox(checkBox7, groupBox6);
            checkBox7.Enabled = cbE;
            checkBox7.Checked = cbC;
            groupBox6.Enabled = gbE;
        }

        public void LoadItemTypes()
        {
            ItemTypesLB.Items.Clear();
            foreach (var itemInfo in ItemList)
            {
                var a = 0;
                foreach (var t in ItemTypesLB.Items)
                {
                    if (t.ToString() != itemInfo.Value.ItemTypeName) continue;

                    a = 1;
                    break;
                }

                if (a != 0) continue;

                if (!string.IsNullOrEmpty(itemInfo.Value.ItemTypeName))
                {
                    ItemTypesLB.Items.Add(itemInfo.Value.ItemTypeName);
                }
            }
        }

        public void MakeItem(MouseEventArgs e)
        {
            if (ItemNamesLB.SelectedIndex != -1)
            {
                GetItemInfo(e);
            }
            else
            {
                MessageBox.Show(@"To create an item, you must first select it!", @"Item Editor", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void InventoryMakeItem(MouseEventArgs e)
        {
            if (ItemNamesLB.SelectedIndex == -1)
            {
                MessageBox.Show(@"To create an item, you must first select it!", @"Item Editor", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int position = _myInventory.GetItemPositionByXY(Math.Abs(e.X), Math.Abs(e.Y));

            Items.ItemBase item = (Items.ItemBase)ItemNamesLB.Items[ItemNamesLB.SelectedIndex];
            int itemIndex = item.ItemType * 512 + item.ItemIndex;

            if (position >= 12)
            {
                int cursorX = Math.Abs(e.X);
                int cursorY = Math.Abs(e.Y);
                cursorX -= (cursorX - 20) % 32;
                cursorY -= (cursorY - 318) % 32;

                if (cursorX + ItemList[itemIndex].ItemWidth * 32 > 20 + 256)
                    return;

                if (cursorY + ItemList[itemIndex].ItemHeight * 32 > 318 + 256)
                    return;
            }

            foreach (var pair in Inventory.InventoryItems)
            {
                Items.ItemInfo itemInfo = pair.Value;
                if (string.IsNullOrEmpty(itemInfo.ItemHexCode)) continue;

                if (_myInventory.CheckCollision(itemIndex, pair.Key, e))
                {
                    MessageBox.Show(
                        $@"Not enough free space! Item Size:[{item.ItemWidth}x{item.ItemHeight}]",
                        @"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            _myInventory.CreateItem(Math.Abs(e.X), Math.Abs(e.Y), item.ItemSlot, GetCreateItem(item.ItemType, item.ItemIndex));
        }

        //public void InventoryMakeItem(object sender,MouseEventArgs e)
        //{
        //    MyPictureBox myPictureBox = ((MyPictureBox) sender);

        //    int position = myPictureBox.Index;//_myInventory.GetItemPositionByXY(Math.Abs(e.X), Math.Abs(e.Y));

        //    //LogWindow.SqlLog.LogAdd($"Position: {position}");
        //    //MessageBox.Show($"Position: {position}");

        //    if(position == -1)
        //        position = _myInventory.GetItemPositionByXY(Math.Abs(e.X), Math.Abs(e.Y));

        //    if (position == -1)
        //        return;

        //    if (ItemNamesLB.SelectedIndex == -1)
        //    {
        //        MessageBox.Show(@"To create an item, you must first select it!", @"Item Editor", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return;
        //    }

        //    Items.ItemBase item = (Items.ItemBase)ItemNamesLB.Items[ItemNamesLB.SelectedIndex];
        //    int itemIndex = item.ItemType * 512 + item.ItemIndex;

        //    if (position >= 12)
        //    {
        //        int cursorX = Math.Abs(e.X);
        //        int cursorY = Math.Abs(e.Y);
        //        cursorX -= (cursorX) % 32;
        //        cursorY -= (cursorY) % 32;

        //        if (cursorX + ItemList[itemIndex].ItemWidth * 32 > 256)
        //            return;

        //        if (cursorY + ItemList[itemIndex].ItemHeight * 32 > 256)
        //            return;

        //        foreach (var pair in _myInventory.pictureBox1.GetItemsInfo())
        //        {
        //            if (string.IsNullOrEmpty(pair.Value.ItemHexCode)) continue;

        //            if (_myInventory.CheckCollision(itemIndex, pair.Key, e))
        //            {
        //                MessageBox.Show(
        //                    $@"Not enough free space! Name: ({ItemList[pair.Value.ItemType * 512 + pair.Value.ItemIndex].ItemName}) Item Size:[{item.ItemWidth}x{item.ItemHeight}]",
        //                    @"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //                return;
        //            }
        //        }
        //    }

        //    _myInventory.CreateItem(Math.Abs(e.X), Math.Abs(e.Y), item.ItemSlot, GetCreateItem(item.ItemType, item.ItemIndex));
        //}

        public void ExpandedInventoryMakeItem(object sender, MouseEventArgs e)
        {
            if (ItemNamesLB.SelectedIndex == -1)
            {
                MessageBox.Show(@"To create an item, you must first select it!", @"Item Editor", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int type = int.Parse(((PictureBox)sender).Tag.ToString());

            Items.ItemBase item = (Items.ItemBase)ItemNamesLB.Items[ItemNamesLB.SelectedIndex];
            int itemIndex = item.ItemType * 512 + item.ItemIndex;

            int cursorX = Math.Abs(e.X);
            int cursorY = Math.Abs(e.Y);
            cursorX -= cursorX % 32 - 2;
            cursorY -= cursorY % 32 - 2;

            if (cursorX + ItemList[itemIndex].ItemWidth * 32 > 258)
                return;

            if (cursorY + ItemList[itemIndex].ItemHeight * 32 > 130)
                return;

            foreach (var pair in ExtendedInventory.InventoryItems)
            {
                if (type != pair.Value.Type)
                    continue;

                Items.ItemInfo itemInfo = pair.Value;
                if (string.IsNullOrEmpty(itemInfo.ItemHexCode)) continue;

                if (_myExtendedInventory.CheckCollision(itemIndex, pair.Key, e))
                {
                    MessageBox.Show(
                        $@"Not enough free space! Item Size:[{item.ItemWidth}x{item.ItemHeight}]",
                        @"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            _myExtendedInventory.CreateItem(sender, Math.Abs(e.X), Math.Abs(e.Y), GetCreateItem(item.ItemType, item.ItemIndex));
        }

        public void GetItemInfo(MouseEventArgs e)
        {
            int Error = 0;
            int index = -1;
            int Error2 = 0;
            foreach (var itemInfo in ItemList)
            {
                if (itemInfo.Value.ItemName == ItemNamesLB.Items[ItemNamesLB.SelectedIndex].ToString())
                {
                    int itemIndex = itemInfo.Value.ItemType * 512 + itemInfo.Value.ItemIndex;
                    index = itemIndex;

                    foreach (var pair in Warehouse.WarehouseItems)
                    {
                        if (_myWarehouse.IsNormalWarehouse && pair.Key >= 120)
                            break;

                        if (_myWarehouse.IsExpandedWarehouse && pair.Key < 120)
                            continue;

                        if (!string.IsNullOrEmpty(pair.Value.ItemHexCode))
                        {
                            var Result = GetEmptySpace(itemIndex, pair.Key, e);
                            if (Result == 0)
                            {
                                index = itemIndex;
                                Error += 1;
                            }
                            else if (Result == 2)
                            {
                                Error += 1;
                                Error2 += 1;
                            }
                        }
                    }
                }
            }
            if (Error < 1 && index != -1)
            {
                _myWarehouse.CreateItem(GetPosition(Math.Abs(e.X), Math.Abs(e.Y)), GetCreateItem(ItemList[index].ItemType, ItemList[index].ItemIndex));
            }

            if (Error2 > 0)
            {
                MessageBox.Show(
                    $@"Not enough free space! Item Size:[{ItemList[index].ItemWidth}x{ItemList[index].ItemHeight}]", 
                    @"Error Code:[1]", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Error > 0)
            {
                MessageBox.Show(
                    $@"Not enough free space! Item Size:[{ItemList[index].ItemWidth}x{ItemList[index].ItemHeight}]", 
                    @"Error. Code: [0]", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public int GetEmptySpace(int idItemBase, int idItemStruct, MouseEventArgs e)
        {
            if (((Math.Abs(e.X) + (ItemList[idItemBase].ItemWidth - 1) * 32) > (Warehouse.WarehouseItems[idItemStruct].ItemPosX * 32)) && 
                (Math.Abs(e.X) < (Warehouse.WarehouseItems[idItemStruct].ItemPosX * 32 + (32 * Warehouse.WarehouseItems[idItemStruct].ItemWidth))) &&
                ((Math.Abs(e.Y) + (ItemList[idItemBase].ItemHeight - 1) * 32) > (Warehouse.WarehouseItems[idItemStruct].ItemPosY * 32)) && 
                (Math.Abs(e.Y) < (Warehouse.WarehouseItems[idItemStruct].ItemPosY * 32) + (32 * Warehouse.WarehouseItems[idItemStruct].ItemHeight)))
            {
                return 0;
            }

            if (((Math.Abs(e.X) + (ItemList[idItemBase].ItemWidth - 1) * 32) > (8 * 32)) ||
                ((Math.Abs(e.Y) + (ItemList[idItemBase].ItemHeight - 1) * 32) > (15 * 32)))
            {
                return 2;
            }

            return 1;
        }

        public int GetPosition(int X, int Y)
        {
            int XValue = 0;
            int YValue = 0;

            if (X >= 0 && X < 256)
            {
                XValue = (X / 32) + 1;
            }

            if (Y >= 0 && Y < 480)
            {
                YValue = (Y / 32) + 1;
            }

            var Index = ((YValue - 1) * 8) + XValue - 1;

            if (Index >= 0)
            {
                if (_myWarehouse.IsExpandedWarehouse)
                    Index += 120;

                return Index;
            }

            return -1;
        }

        private string GetChangedItem(Items.ItemInfo item)
        {
            int ItemID = item.ItemIndex;
            int ItemType = item.ItemType * 16;

            int ItemSkill = 0;
            string ItemSerial = item.ItemSerial;
            int Ancient = 0;
            var ItemOption = (byte)(ItemID >> 1 & 128);

            if (Lvl380CB.Checked)
            {
                ItemType |= ((128 & 128) >> 4);
            }

            var ItemDur = Convert.ToInt32(numericUpDown1.Value);
            ItemSkill |= Convert.ToInt32(comboBox2.Items[comboBox2.SelectedIndex].ToString()) * 8;

            if (AncientOption1.Checked)
            {
                Ancient = 5;
            }
            else if (AncientOption2.Checked)
            {
                Ancient = 6;
            }

            if (SkillCB.Checked)
            {
                ItemSkill |= 1 * 128;
            }

            if (LuckCB.Checked)
            {
                ItemSkill |= 1 * 4;
            }

            ItemSkill |= comboBox3.SelectedIndex & 3;

            if (comboBox3.SelectedIndex > 3)
            {
                ItemOption |= 64;
            }

            if (checkBox6.Checked)
            {
                ItemOption |= 32;
            }

            if (checkBox5.Checked)
            {
                ItemOption |= 16;
            }

            if (checkBox4.Checked)
            {
                ItemOption |= 8;
            }

            if (checkBox3.Checked)
            {
                ItemOption |= 4;
            }

            if (checkBox2.Checked)
            {
                ItemOption |= 2;
            }

            if (checkBox1.Checked)
            {
                ItemOption |= 1;
            }

            int harmtype = GetHarmonyOption();
            int harmvalue = GetHarmonyLevel();
            if (harmtype < 0 || harmvalue < 0)
            {
                harmtype = 0;
                harmvalue = 0;
            }


            string Ret = "";
            Ret = Ret.Insert(Ret.Length, _item.HexFormat((ItemID & 0xFF).ToString("X")));                                                             // ItemID
            Ret = Ret.Insert(Ret.Length, _item.HexFormat(ItemSkill.ToString("X")));                                                          // ItemSkill
            Ret = Ret.Insert(Ret.Length, _item.HexFormat(ItemDur.ToString("X")));                                                            // Durability
            Ret = Ret.Insert(Ret.Length, ItemSerial);                                                                                       // Serial
            Ret = Ret.Insert(Ret.Length, _item.HexFormat(ItemOption.ToString("X")));                                                         // ItemOption
            Ret = Ret.Insert(Ret.Length, _item.HexFormat(Ancient.ToString("X")));                                                            // Ancient
            Ret = Ret.Insert(Ret.Length, _item.HexFormat(ItemType.ToString("X")));                                                            // ItemType
            Ret = Ret.Insert(Ret.Length, harmtype.ToString("X"));                                                                           // Harmony Option
            Ret = Ret.Insert(Ret.Length, harmvalue.ToString("X"));                                                                          // Harmony Value
            if (ItemType / 16 >= 0 && ItemType / 16 <= 11)
            {
                Ret = Ret.Insert(Ret.Length, _item.HexFormat(GetSocketOptByName(SocketCB_1.Items[SocketCB_1.SelectedIndex].ToString())));    // Socket_01
                Ret = Ret.Insert(Ret.Length, _item.HexFormat(GetSocketOptByName(SocketCB_2.Items[SocketCB_2.SelectedIndex].ToString())));    // Socket_02
                Ret = Ret.Insert(Ret.Length, _item.HexFormat(GetSocketOptByName(SocketCB_3.Items[SocketCB_3.SelectedIndex].ToString())));    // Socket_03
                Ret = Ret.Insert(Ret.Length, _item.HexFormat(GetSocketOptByName(SocketCB_4.Items[SocketCB_4.SelectedIndex].ToString())));    // Socket_04
                Ret = Ret.Insert(Ret.Length, _item.HexFormat(GetSocketOptByName(SocketCB_5.Items[SocketCB_5.SelectedIndex].ToString())));    // Socket_05
            }
            else
            {
                Ret = Ret.Insert(Ret.Length, _item.HexFormat("FF"));                                                                         // Socket_01
                Ret = Ret.Insert(Ret.Length, _item.HexFormat("FF"));                                                                         // Socket_02
                Ret = Ret.Insert(Ret.Length, _item.HexFormat("FF"));                                                                         // Socket_03
                Ret = Ret.Insert(Ret.Length, _item.HexFormat("FF"));                                                                         // Socket_04
                Ret = Ret.Insert(Ret.Length, _item.HexFormat("FF"));                                                                         // Socket_05
            }
            return Ret;
        }

        private string GetCreateItem(int ItemType, ushort ItemID)
        {
            int ItemSkill = 0;
            string ItemSerial = _item.GetSerial();
            int Ancient = 0;
            ItemType *= 16;
            var ItemOption = (byte)(ItemID >> 1 & 128);

            if (Lvl380CB.Checked)
            {
                ItemType |= ((128 & 128) >> 4);
            }

            var ItemDur = Convert.ToInt32(numericUpDown1.Value);
            ItemSkill |= Convert.ToInt32(comboBox2.Items[comboBox2.SelectedIndex].ToString()) * 8;

            if (AncientOption1.Checked)
            {
                Ancient = 5;
            }
            else if (AncientOption2.Checked)
            {
                Ancient = 6;
            }

            if (SkillCB.Checked)
            {
                ItemSkill |= 1 * 128;
            }

            if (LuckCB.Checked)
            {
                ItemSkill |= 1 * 4;
            }

            ItemSkill |= comboBox3.SelectedIndex & 3;

            if (comboBox3.SelectedIndex > 3)
            {
                ItemOption |= 64;
            }

            if (checkBox6.Checked)
            {
                ItemOption |= 32;
            }

            if (checkBox5.Checked)
            {
                ItemOption |= 16;
            }

            if (checkBox4.Checked)
            {
                ItemOption |= 8;
            }

            if (checkBox3.Checked)
            {
                ItemOption |= 4;
            }

            if (checkBox2.Checked)
            {
                ItemOption |= 2;
            }

            if (checkBox1.Checked)
            {
                ItemOption |= 1;
            }

            int harmtype = GetHarmonyOption();
            int harmvalue = GetHarmonyLevel();
            if (harmtype < 0 || harmvalue < 0)
            {
                harmtype = 0;
                harmvalue = 0;
            }


            string Ret = "";
            Ret = Ret.Insert(Ret.Length, _item.HexFormat((ItemID & 0xFF).ToString("X")));                                                             // ItemID
            Ret = Ret.Insert(Ret.Length, _item.HexFormat(ItemSkill.ToString("X")));                                                          // ItemSkill
            Ret = Ret.Insert(Ret.Length, _item.HexFormat(ItemDur.ToString("X")));                                                            // Durability
            Ret = Ret.Insert(Ret.Length, ItemSerial);                                                                                       // Serial
            Ret = Ret.Insert(Ret.Length, _item.HexFormat(ItemOption.ToString("X")));                                                         // ItemOption
            Ret = Ret.Insert(Ret.Length, _item.HexFormat(Ancient.ToString("X")));                                                            // Ancient
            Ret = Ret.Insert(Ret.Length, _item.HexFormat(ItemType.ToString("X")));                                                            // ItemType
            Ret = Ret.Insert(Ret.Length, harmtype.ToString("X"));                                                                           // Harmony Option
            Ret = Ret.Insert(Ret.Length, harmvalue.ToString("X"));                                                                          // Harmony Value
            if (ItemType / 16 >= 0 && ItemType / 16 <= 11)
            {
                Ret = Ret.Insert(Ret.Length, _item.HexFormat(GetSocketOptByName(SocketCB_1.Items[SocketCB_1.SelectedIndex].ToString())));    // Socket_01
                Ret = Ret.Insert(Ret.Length, _item.HexFormat(GetSocketOptByName(SocketCB_2.Items[SocketCB_2.SelectedIndex].ToString())));    // Socket_02
                Ret = Ret.Insert(Ret.Length, _item.HexFormat(GetSocketOptByName(SocketCB_3.Items[SocketCB_3.SelectedIndex].ToString())));    // Socket_03
                Ret = Ret.Insert(Ret.Length, _item.HexFormat(GetSocketOptByName(SocketCB_4.Items[SocketCB_4.SelectedIndex].ToString())));    // Socket_04
                Ret = Ret.Insert(Ret.Length, _item.HexFormat(GetSocketOptByName(SocketCB_5.Items[SocketCB_5.SelectedIndex].ToString())));    // Socket_05
            }
            else
            {
                Ret = Ret.Insert(Ret.Length, _item.HexFormat("FF"));                                                                         // Socket_01
                Ret = Ret.Insert(Ret.Length, _item.HexFormat("FF"));                                                                         // Socket_02
                Ret = Ret.Insert(Ret.Length, _item.HexFormat("FF"));                                                                         // Socket_03
                Ret = Ret.Insert(Ret.Length, _item.HexFormat("FF"));                                                                         // Socket_04
                Ret = Ret.Insert(Ret.Length, _item.HexFormat("FF"));                                                                         // Socket_05
            }
            return Ret;

        }
        private void ItemTypesLB_SelectedIndexChanged(object sender, EventArgs e)
        {
            string nameText = "";
            if (ItemTypesLB.SelectedIndex >= 7 && ItemTypesLB.SelectedIndex <= 12)
            {
                if (ItemNamesLB.SelectedIndex != -1)
                {
                    var values = ItemNamesLB.Items[ItemNamesLB.SelectedIndex].ToString().Split(' ');

                    if (values.Length == 2)
                    {
                        nameText = values[0];
                    }
                    else if (values.Length == 3)
                    {
                        nameText = values[0] + " " + values[1];
                    }
                }
            }

            ItemNamesLB.Items.Clear();
            foreach (var itemInfo in ItemList)
            {
                if (ItemTypesLB.Items[ItemTypesLB.SelectedIndex].ToString() == itemInfo.Value.ItemTypeName)
                {
                    ItemNamesLB.Items.Add(itemInfo.Value);
                }
            }

            if (!string.IsNullOrEmpty(nameText))
            {
                for (int i = 0; i < ItemNamesLB.Items.Count; i++)
                {
                    if (!ItemNamesLB.Items[i].ToString().Contains(nameText)) continue;

                    ItemNamesLB.SelectedIndex = i;
                    break;
                }
            }

            _myInventory.ItemUpdateIndex = -1;
            _myWarehouse.ItemUpdateIndex = -1;
            _myExtendedInventory.ItemUpdateIndex = -1;

            AncientOption1.Checked = false;
            AncientOption2.Checked = false;
        }

        public void DrawAncientByItemIndex(int itemIndex, int ancientValue)
        {
            AncientGroup.Visible = false;
            AncientOption1.Visible = false;
            AncientOption2.Visible = false;

            if (SetItemTypeInfo.ContainsKey(itemIndex))
            {
                var OptionIndex = SetItemTypeInfo[itemIndex].OptionIndex;

                AncientGroup.Visible = true;

                if (OptionIndex[0] > 0)
                {
                    AncientOption1.Visible = true;
                    AncientOption1.Text = SetItemOptionInfo[OptionIndex[0]];
                    if (ancientValue == 5)
                    {
                        AncientOption1.Checked = true;
                    }

                    if (ancientValue == 0)
                    {
                        AncientOption1.Checked = false;
                    }
                }
                if (OptionIndex[1] > 0)
                {
                    AncientOption2.Visible = true;
                    AncientOption2.Text = SetItemOptionInfo[OptionIndex[1]];
                    if (ancientValue > 5)
                    {
                        AncientOption2.Checked = true;
                    }

                    if (ancientValue == 0)
                    {
                        AncientOption2.Checked = false;
                    }
                }
            }
            else
            {
                AncientGroup.Visible = false;
                AncientOption1.Visible = false;
                AncientOption2.Visible = false;
            }
        }

        private void ItemNamesLB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ItemNamesLB.SelectedIndex == -1) return;

            Lvl380CB.Checked = false;

            Items.ItemBase item = (Items.ItemBase) ItemNamesLB.Items[ItemNamesLB.SelectedIndex];

            numericUpDown1.Value = item.ItemDurability;

            numericUpDown1.Enabled = item.ItemType < 14;

            SetSocketsCB(0, "FF", "FF", "FF", "FF", "FF");

            groupBox5.Enabled = true;
            SetHarmonyCB(item.ItemType, 1, 1);
            this.Text = $@"Item Editor :: Selected Item: [{item.ItemName}]";

            if (item.ItemType >= 12)
            {
                groupBox5.Enabled = false;
            }

            int Type = item.ItemType;
            int Index = item.ItemIndex;
            // ----
            checkBox1.Enabled = true;
            checkBox2.Enabled = true;
            checkBox3.Enabled = true;
            checkBox4.Enabled = true;
            checkBox5.Enabled = true;
            checkBox6.Enabled = true;

            if (Type >= 0 && Type <= 5)
            {
                //Swords
                WeaponRadio.Checked = true;
                // ----
                checkBox1.Text = _weaponExcOpt[0];
                checkBox2.Text = _weaponExcOpt[1];
                checkBox3.Text = _weaponExcOpt[2];
                checkBox4.Text = _weaponExcOpt[3];
                checkBox5.Text = _weaponExcOpt[4];
                checkBox6.Text = _weaponExcOpt[5];
            }
            else if (Type >= 6 && Type <= 11)
            {
                //Armors
                ArmorRadio.Checked = true;
                // ----
                checkBox1.Text = _armorExcOpt[0];
                checkBox2.Text = _armorExcOpt[1];
                checkBox3.Text = _armorExcOpt[2];
                checkBox4.Text = _armorExcOpt[3];
                checkBox5.Text = _armorExcOpt[4];
                checkBox6.Text = _armorExcOpt[5];
            }
            else if ((Type == 12 && ((Index >= 3 && Index <= 6) || Index == 43 || Index == 49)) || Type == 13 && Index == 30)
            {
                //Wings 2lvl
                Wing2Radio.Checked = true;
                // ----
                checkBox1.Text = _wing2ExcOpt[0];
                checkBox2.Text = _wing2ExcOpt[1];
                checkBox3.Text = _wing2ExcOpt[2];
                checkBox4.Text = _wing2ExcOpt[3];
                checkBox5.Text = _wing2ExcOpt[4];
                checkBox6.Text = @"NOT USED!";

                checkBox6.Enabled = false;
            }
            else if (Type == 12 && (((Index >= 36 && Index <= 40) || Index == 43 || Index == 50) || Index >= 180))
            {
                //Wings 3-5lvl
                Wing3Radio.Checked = true;
                checkBox1.Text = _wing35ExcOpt[0];
                checkBox2.Text = _wing35ExcOpt[1];
                checkBox3.Text = _wing35ExcOpt[2];
                checkBox4.Text = _wing35ExcOpt[3];
                checkBox5.Text = @"NOT USED!";
                checkBox6.Text = @"NOT USED!";

                checkBox5.Enabled = false;
                checkBox6.Enabled = false;
            }
            else if (item.ItemType == 13 && item.ItemIndex == 37)
            {
                checkBox1.Text = _fenrirExcOpt[0];
                checkBox2.Text = _fenrirExcOpt[1];
                checkBox3.Text = _fenrirExcOpt[2];
                checkBox4.Text = @"NOT USED!";
                checkBox5.Text = @"NOT USED!";
                checkBox6.Text = @"NOT USED!";
                checkBox4.Enabled = false;
                checkBox5.Enabled = false;
                checkBox6.Enabled = false;
            }
            else
            {
                //Armors
                ArmorRadio.Checked = true;
                // ----
                checkBox1.Text = _armorExcOpt[0];
                checkBox2.Text = _armorExcOpt[1];
                checkBox3.Text = _armorExcOpt[2];
                checkBox4.Text = _armorExcOpt[3];
                checkBox5.Text = _armorExcOpt[4];
                checkBox6.Text = _armorExcOpt[5];
            }

            LoadImg(item.ItemType, item.ItemIndex, item.ItemWidth, item.ItemHeight);

            int itemIndex = item.ItemType * 512 + item.ItemIndex;

            DrawAncientByItemIndex(itemIndex,0);

            _myInventory.ItemUpdateIndex = -1;
            _myWarehouse.ItemUpdateIndex = -1;
            _myExtendedInventory.ItemUpdateIndex = -1;

            AncientOption1.Checked = false;
            AncientOption2.Checked = false;
        }

        private void CheckBox8_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox8.Checked)
            {
                comboBox2.SelectedIndex = 15;
                comboBox3.SelectedIndex = 7;
                LuckCB.Checked = true;

                foreach (var itemInfo in ItemList)
                {
                    if (ItemNamesLB.SelectedIndex == -1 || itemInfo.Value.ItemName != ItemNamesLB.Items[ItemNamesLB.SelectedIndex].ToString()) continue;

                    SkillCB.Checked = itemInfo.Value.SkillId != 0;
                }

                checkBox1.Checked = true;
                checkBox2.Checked = true;
                checkBox3.Checked = true;
                checkBox4.Checked = true;
                checkBox5.Checked = true;
                checkBox6.Checked = true;
            }
            else
            {
                comboBox2.SelectedIndex = 0;
                comboBox3.SelectedIndex = 0;
                LuckCB.Checked = false;
                SkillCB.Checked = false;
                checkBox1.Checked = false;
                checkBox2.Checked = false;
                checkBox3.Checked = false;
                checkBox4.Checked = false;
                checkBox5.Checked = false;
                checkBox6.Checked = false;
            }
        }

        public void LoadImg(int Type, int Index, int width, int height)
        {
            bool isSpecial = CheckSpecialItem(Type, Index, comboBox2.SelectedIndex);

            string image = $"image\\Items\\{Type}-{Index}.gif";

            if (isSpecial)
                image = $"image\\Items\\{Type}-{Index}-{comboBox2.SelectedIndex}.gif";

            if (!File.Exists(Application.StartupPath + "\\" + image))
                image = "image\\Items\\item_noimg.png";

            pictureBox1.Image = Image.FromFile(image);
            label7.Text = $@"[ Width(X): {width}    Height(Y):{height} ]";
        }

        private void AncientOption1_CheckedChanged(object sender, EventArgs e)
        {
            if (AncientOption1.Checked && AncientOption2.Checked)
            {
                AncientOption2.Checked = false;
            }
        }

        private void AncientOption2_CheckedChanged(object sender, EventArgs e)
        {
            if (AncientOption2.Checked && AncientOption1.Checked)
            {
                AncientOption1.Checked = false;
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ItemNamesLB.Items.Count <= 0)
            {
                return;
            }

            Items.ItemBase item = (Items.ItemBase)ItemNamesLB.Items[ItemNamesLB.SelectedIndex];

            LoadImg(item.ItemType, item.ItemIndex, item.ItemWidth, item.ItemHeight);
        }

        private void expanded_inv_btn_Click(object sender, EventArgs e)
        {
            _myExtendedInventory.LoadInventoryByName(comboBox1.Text, CharactersBox.Text);
        }
    }
}
