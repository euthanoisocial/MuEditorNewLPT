using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace LTPEditorNew
{
    public partial class SkillsEditor : Form
    {
        public struct SkillInfo
        {
            public short Number;
            public byte Level;
            public Image Icon;
            public Rectangle DrawPos;
        };

        public struct SkillData
        {
            public string Name;
            public short Number;
            public byte CanBeUsedByWizard;
            public byte CanBeUsedByKnight;
            public byte CanBeUsedByElf;
            public byte CanBeUsedByGladiator;
            public byte CanBeUsedByLord;
            public byte CanBeUsedBySummoner;
            public byte CanBeUsedByFighter;
        };

        private int _selectedSkill;
        private List<SkillInfo> _skillList;
        public static List<SkillData> _skillData = new List<SkillData>();
        private bool _searchProc;

        public SkillsEditor()
        {
            DataLoad("Data\\Skill.txt",0);
        }

        public SkillsEditor(string Account, string Character)
        {
            _selectedSkill = int.MaxValue;
            _skillList = new List<SkillInfo>();

            InitializeComponent();
            pictureBox1.Image = Image.FromFile("Data\\Images\\Skills\\Unknown.jpg");
            Account_Reload();
            Character_Reload();
            comboBox1.Text = Account;
            comboBox2.Text = Character;
        }

        public static string GetSkillNameByIndex(int index)
        {
            foreach (var info in _skillData)
            {
                if (info.Number == index)
                    return info.Name;
            }

            return null;
        }

        public void UpdateClassReqInfo()
        {
            listBox1.Items.Clear();
            short SkillNumber = (short)((ComboboxItem) comboBox3.Items[comboBox3.SelectedIndex]).Value;
            SkillData SelectedSkill = new SkillData();
            bool Setted = false;

            for (int i = 0; i < _skillData.Count; i++)
            {
                if (_skillData[i].Number == SkillNumber)
                {
                    SelectedSkill = _skillData[i];
                    Setted = true;
                    break;
                }
            }

            if (!Setted)
            {
                return;
            }

            if (SelectedSkill.CanBeUsedByWizard > 0)
            {
                switch (SelectedSkill.CanBeUsedByWizard)
                {
                    case 1:
                        listBox1.Items.Add("Dark Wizard");
                        break;
                    case 2:
                        listBox1.Items.Add("Soul Master");
                        break;
                    case 3:
                        listBox1.Items.Add("Grand Master");
                        break;
                }
            }

            if (SelectedSkill.CanBeUsedByKnight > 0)
            {
                switch (SelectedSkill.CanBeUsedByKnight)
                {
                    case 1:
                        listBox1.Items.Add("Dark Knight");
                        break;
                    case 2:
                        listBox1.Items.Add("Blade Knight");
                        break;
                    case 3:
                        listBox1.Items.Add("Blade Master");
                        break;
                }
            }

            if (SelectedSkill.CanBeUsedByElf > 0)
            {
                switch (SelectedSkill.CanBeUsedByElf)
                {
                    case 1:
                        listBox1.Items.Add("Elf");
                        break;
                    case 2:
                        listBox1.Items.Add("Muse Elf");
                        break;
                    case 3:
                        listBox1.Items.Add("High Elf");
                        break;
                }
            }

            if (SelectedSkill.CanBeUsedByGladiator > 0)
            {
                switch (SelectedSkill.CanBeUsedByGladiator)
                {
                    case 1:
                        listBox1.Items.Add("Magic Gladiator");
                        break;
                    case 3:
                        listBox1.Items.Add("Duel Master");
                        break;
                }
            }

            if (SelectedSkill.CanBeUsedByLord > 0)
            {
                switch (SelectedSkill.CanBeUsedByLord)
                {
                    case 1:
                        listBox1.Items.Add("Dark Lord");
                        break;
                    case 3:
                        listBox1.Items.Add("Lord Emperor");
                        break;
                }
            }

            if (SelectedSkill.CanBeUsedBySummoner > 0)
            {
                switch (SelectedSkill.CanBeUsedBySummoner)
                {
                    case 1:
                        listBox1.Items.Add("Summoner");
                        break;
                    case 2:
                        listBox1.Items.Add("Bloody Summoner");
                        break;
                    case 3:
                        listBox1.Items.Add("Dimension Master");
                        break;
                }
            }

            if (SelectedSkill.CanBeUsedByFighter > 0)
            {
                switch (SelectedSkill.CanBeUsedByFighter)
                {
                    case 1:
                        listBox1.Items.Add("Rage Fighter");
                        break;
                    case 3:
                        listBox1.Items.Add("First Master");
                        break;
                }
            }
        }

        public void DataLoad(string fName, int type=1)
        {
            _skillData.Clear();
            string[] array = File.ReadAllLines(fName);
            foreach (var text in array)
            {
                if (!(!text.StartsWith("//") & !text.StartsWith("end"))) continue;

                string line = text.Split('/')[0];
                var trimmedSplitString = Util.GetTrimmedSplitString(line);

                if (trimmedSplitString == null) continue;

                ComboboxItem ComboItem = new ComboboxItem();
                SkillData NewSkill = new SkillData
                {
                    Number = short.Parse(trimmedSplitString[0]),
                    Name = trimmedSplitString[1].Replace("\"", "").Replace("$", " ").Replace("/", ""),
                    CanBeUsedByWizard = byte.Parse(trimmedSplitString[15]),
                    CanBeUsedByKnight = byte.Parse(trimmedSplitString[16]),
                    CanBeUsedByElf = byte.Parse(trimmedSplitString[17]),
                    CanBeUsedByGladiator = byte.Parse(trimmedSplitString[18]),
                    CanBeUsedByLord = byte.Parse(trimmedSplitString[19]),
                    CanBeUsedBySummoner = byte.Parse(trimmedSplitString[20]),
                    CanBeUsedByFighter = byte.Parse(trimmedSplitString[21])
                };


                _skillData.Add(NewSkill);

                if (type == 1)
                {
                    ComboItem.Text = NewSkill.Name;
                    ComboItem.Value = NewSkill.Number;
                    comboBox3.Items.Add(ComboItem);
                }
            }
        }

        public void Account_Reload()
        {
            comboBox2.Text = "";
            comboBox2.Items.Clear();
            comboBox1.Text = "";
            comboBox1.Items.Clear();
            DBLite.dbMu.Read("select memb___id from MEMB_INFO order by memb___id");
            while (DBLite.dbMu.Fetch())
            {
                comboBox1.Items.Add(DBLite.dbMu.GetAsString("memb___id"));
            }
            DBLite.dbMu.Close();
        }

        public void Character_Reload()
        {
            comboBox2.Text = "";
            comboBox2.Items.Clear();
            if (comboBox1.Text != "")
            {
                DBLite.dbMu.Read("select Name from Character where AccountID = '" + comboBox1.Text + "' order by Name");
                while (DBLite.dbMu.Fetch())
                {
                    comboBox2.Items.Add(DBLite.dbMu.GetAsString("Name"));
                }
                DBLite.dbMu.Close();
            }
        }

        private void InformationSave()
        {
            if (comboBox2.Text == "")
            {
                return;
            }

            byte[] MagicList = new byte[180];

            for (int i = 0; i < 60; i++)
            {
                if (i >= _skillList.Count)
                {
                    MagicList[i * 3] = 0xFF;
                    MagicList[i * 3 + 1] = 0;
                    MagicList[i * 3 + 2] = 0;
                }
                else
                {
                    byte Skill = (byte)_skillList[i].Number;
                    byte Level = 0;
                    byte Information = 0;

                    if (_skillList[i].Number > 765)
                    {
                        Skill = 0xFF;
                        Level = 3;
                        Information = (byte)(_skillList[i].Number - Skill * 3);
                    }
                    else if (_skillList[i].Number > 510)
                    {
                        Skill = 0xFF;
                        Level = 2;
                        Information = (byte)(_skillList[i].Number - Skill * 2);
                    }
                    else if (_skillList[i].Number > 255)
                    {
                        Skill = 0xFF;
                        Level = 1;
                        Information = (byte)(_skillList[i].Number - Skill);
                    }

                    MagicList[i * 3] = Skill;
                    MagicList[i * 3 + 1] = (byte)(_skillList[i].Level << 3);
                    MagicList[i * 3 + 1] |= (byte)(Level & 0x07);
                    MagicList[i * 3 + 2] = Information;
                }
            }
            string magiclistStr = "0x" + BitConverter.ToString(MagicList).Replace("-", "");
            DBLite.dbMu.Exec("update Character set magiclist=" + magiclistStr + " where Name='" + comboBox2.Text + "'");
            DBLite.dbMu.Close();
        }

        private void InformationLoad()
        {
            if (comboBox2.Text == "")
            {
                return;
            }

            _skillList.Clear();

            DBLite.dbMu.Read("select magiclist from Character where Name='" + comboBox2.Text + "'");
            DBLite.dbMu.Fetch();

            var MagicList = DBLite.dbMu.GetAsBinary("magiclist");
            DBLite.dbMu.Close();

            if (MagicList != null && MagicList.Length < 180)
            {
                byte[] NewMagicList = new byte[180];
                MagicList.CopyTo(NewMagicList, 1);

                for (int i = MagicList.Length / 3; i < 60; i++)
                {
                    NewMagicList[i * 3] = 0xFF;
                    NewMagicList[i * 3 + 1] = 0;
                    NewMagicList[i * 3 + 2] = 0;
                }

                MagicList = NewMagicList;
            }

            for (int i = 0; i < 60; i++)
            {
                StringBuilder sb = new StringBuilder();

                if (MagicList == null) break;

                sb.AppendFormat("{0:X2}", MagicList[i * 3]);

                short SkillNumber = short.Parse(sb.ToString(), System.Globalization.NumberStyles.AllowHexSpecifier);

                sb = new StringBuilder();
                sb.AppendFormat("{0:X2}", MagicList[i * 3 + 1]);

                byte SkillLevel = byte.Parse(sb.ToString(), System.Globalization.NumberStyles.AllowHexSpecifier);

                if ((SkillLevel & 7) > 0)
                {
                    sb = new StringBuilder();
                    sb.AppendFormat("{0:X2}", MagicList[i * 3 + 2]);
                    var SkillInfo = byte.Parse(sb.ToString(), System.Globalization.NumberStyles.AllowHexSpecifier);
                    SkillNumber = (short) (SkillNumber * (SkillLevel & 7) + SkillInfo);
                }

                const byte startPosX = 3;
                const byte startPosY = 4;
                const byte posXSpace = 6;
                const byte posYSpace = 7;
                const byte width = 20;
                const byte height = 28;

                if (SkillNumber == 255) continue;

                var NewSkill = new SkillInfo {Number = SkillNumber};

                if (SkillNumber >= 300)
                {
                    NewSkill.Level = (byte) (SkillLevel >> 3);
                }
                else
                {
                    NewSkill.Level = (byte) (SkillLevel & 0xF);
                }

                string Path = "Data\\Images\\Skills\\" + SkillNumber + ".jpg";
                if (File.Exists(Path))
                {
                    NewSkill.Icon = Image.FromFile("Data\\Images\\Skills\\" + SkillNumber + ".jpg");
                }
                else
                {
                    NewSkill.Icon = Image.FromFile("Data\\Images\\Skills\\Unknown.jpg");
                }

                int PosX = startPosX + (width + posXSpace) * i - (i / 15) * panel1.Width;
                int PosY = startPosY + (i / 15) * (height + posYSpace);

                NewSkill.DrawPos = new Rectangle(PosX, PosY, width, height);

                _skillList.Add(NewSkill);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Graphics Painter = e.Graphics;

            for (Int32 i = 0; i < _skillList.Count; i++)
            {
                if (i == _selectedSkill)
                {
                    Painter.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;

                    Brush DrawBrush = new SolidBrush(Color.FromArgb(200, 247, 131, 32));
                    Pen DrawPen = new Pen(DrawBrush, 4);
                    Painter.DrawRectangle(DrawPen, _skillList[i].DrawPos);

                    Painter.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
                }

                Painter.DrawImage(_skillList[i].Icon, _skillList[i].DrawPos);
            }
        }

        private void panel1_MouseClick(object sender, MouseEventArgs e)
        {
            Point MousePoint = new Point(e.X, e.Y);

            for (Int32 i = 0; i < _skillList.Count; i++)
            {
                if (_skillList[i].DrawPos.Contains(MousePoint))
                {
                    _selectedSkill = i;
                    textBox2.Text = _skillList[i].Number.ToString();

                    for (Int32 j = 0; j < _skillData.Count; j++)
                    {
                        if (_skillData[j].Number == _skillList[i].Number)
                        {
                            textBox1.Text = _skillData[j].Name;
                            break;
                        }
                    }

                    numericUpDown1.Value = _skillList[i].Level;
                    panel1.Refresh();
                    break;
                }
            }
        }

        private void SkillsEditor_Load(object sender, EventArgs e)
        {
            DataLoad("Data\\Skill.txt");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            InformationSave();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < _skillList.Count; i++)
            {
                if (i != _selectedSkill) continue;

                _selectedSkill = int.MaxValue;
                _skillList.RemoveAt(i);
                break;
            }

            const byte startPosX = 3;
            const byte startPosY = 4;
            const byte posXSpace = 6;
            const byte posYSpace = 7;
            const byte width = 20;
            const byte height = 28;

            for (int i = 0; i < _skillList.Count; i++)
            {
                SkillInfo ModifySkill = _skillList[i];

                string Path = "Data\\Images\\Skills\\" + ModifySkill.Number + ".jpg";
                if (File.Exists(Path))
                {
                    ModifySkill.Icon = Image.FromFile("Data\\Images\\Skills\\" + ModifySkill.Number + ".jpg");
                }
                else
                {
                    ModifySkill.Icon = Image.FromFile("Data\\Images\\Skills\\Unknown.jpg");
                }

                Int32 PosX = startPosX + (width + posXSpace) * i - (i / 15) * panel1.Width;
                Int32 PosY = startPosY + (i / 15) * (height + posYSpace);

                ModifySkill.DrawPos = new Rectangle(PosX, PosY, width, height);

                _skillList[i] = ModifySkill;
            }

            panel1.Refresh();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < _skillList.Count; i++)
            {
                if (i != _selectedSkill) continue;

                SkillInfo ModifySkill = _skillList[i];
                ModifySkill.Level = (byte)numericUpDown1.Value;
                _skillList[i] = ModifySkill;
                break;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_searchProc)
            {
                Character_Reload();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox2.Text == "")
            {
                return;
            }

            _searchProc = true;

            DBLite.dbMu.Read("select AccountID from Character where Name = '" + comboBox2.Text + "'");
            DBLite.dbMu.Fetch();
            comboBox1.Text = DBLite.dbMu.GetAsString("AccountID");
            DBLite.dbMu.Close();

            if (comboBox1.Text == "")
            {
                _searchProc = false;
                return;
            }

            string CharName = comboBox2.Text;
            Character_Reload();

            for (int i = 0; i < comboBox2.Items.Count; i++)
            {
                if (comboBox2.Items[i].ToString() != CharName) continue;

                comboBox2.SelectedIndex = i;
                break;
            }

            _searchProc = false;
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            InformationLoad();
            _selectedSkill = int.MaxValue;
            textBox2.Text = "";
            numericUpDown1.Value = 0;
            panel1.Refresh();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            _selectedSkill = int.MaxValue;
            textBox2.Text = "";
            numericUpDown1.Value = 0;
            _skillList = new List<SkillInfo>();
            panel1.Refresh();
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            short SkillNumber = (short)((ComboboxItem) comboBox3.Items[comboBox3.SelectedIndex]).Value;
            string Path = "Data\\Images\\Skills\\" + SkillNumber + ".jpg";

            if (File.Exists(Path))
            {
                pictureBox1.Image = Image.FromFile("Data\\Images\\Skills\\" + SkillNumber + ".jpg");
            }
            else
            {
                pictureBox1.Image = Image.FromFile("Data\\Images\\Skills\\Unknown.jpg");
            }

            textBox3.Text = SkillNumber.ToString();
            UpdateClassReqInfo();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (comboBox2.Text == "")
            {
                return;
            }

            if (comboBox3.SelectedIndex < 0)
            {
                return;
            }

            short SkillNumber = (short)((ComboboxItem) comboBox3.Items[comboBox3.SelectedIndex]).Value;

            for (int i = 0; i < _skillList.Count; i++)
            {
                if (_skillList[i].Number != SkillNumber) continue;

                MessageBox.Show(@"This skill already exist", @"LTPEditor", MessageBoxButtons.OK);

                _selectedSkill = i;
                textBox2.Text = _skillList[i].Number.ToString();

                for (int j = 0; j < _skillData.Count; j++)
                {
                    if (_skillData[j].Number != _skillList[i].Number) continue;

                    textBox1.Text = _skillData[j].Name;
                    break;
                }

                numericUpDown1.Value = _skillList[i].Level;
                panel1.Refresh();
                return;
            }

            const byte startPosX = 3;
            const byte startPosY = 4;
            const byte posXSpace = 6;
            const byte posYSpace = 7;
            const byte width = 20;
            const byte height = 28;

            SkillInfo NewSkill = new SkillInfo {Number = SkillNumber, Level = 0};

            string Path = "Data\\Images\\Skills\\" + NewSkill.Number + ".jpg";
            if (File.Exists(Path))
            {
                NewSkill.Icon = Image.FromFile("Data\\Images\\Skills\\" + NewSkill.Number + ".jpg");
            }
            else
            {
                NewSkill.Icon = Image.FromFile("Data\\Images\\Skills\\Unknown.jpg");
            }

            int PosX = startPosX + (width + posXSpace) * _skillList.Count - (_skillList.Count / 15) * panel1.Width;
            int PosY = startPosY + (_skillList.Count / 15) * (height + posYSpace);

            NewSkill.DrawPos = new Rectangle(PosX, PosY, width, height);
            _skillList.Add(NewSkill);
            panel1.Refresh();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (textBox3.Text == "")
            {
                return;
            }

            for (int i = 0; i < comboBox3.Items.Count; i++)
            {
                if (((ComboboxItem) comboBox3.Items[i]).Value == short.Parse(textBox3.Text))
                {
                    comboBox3.SelectedIndex = i;
                    break;
                }
            }
        }
    }
}
