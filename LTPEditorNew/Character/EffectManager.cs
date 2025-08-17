using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;



namespace LTPEditorNew
{
    public partial class EffectManager : Form
    {
        public struct EffectData
        {
            public int Index;
            public int Time;
            public int[] Value;
            public int X;
            public int Y;
            public string ItemHex;
        }

        public class EffectListData
        {
            public int Index;
            public int Group;
            public int ItemIndex;
            public string Name;
            public int Save;
            public int Type;
            public int Flag;
            public int Count;
            public int[] Value = new int[4];
        }


        private readonly EffectData[] _effects = new EffectData[MaxEffectList];
        private static readonly SortedDictionary<int, EffectListData> EffectsStruct = new SortedDictionary<int, EffectListData>();

        private const int MaxEffectList = 16;
        // ----
        private readonly Bitmap _bitmap;
        private ToolTip _t;
        private int _objectCount;
        private string _effectHex;
        private int _connectStatus;

        public EffectManager()
        {
            InitializeComponent();
            FillAccBox();
            _bitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            _objectCount = 0;
            _connectStatus = 0;
        }

        public EffectManager(string AccountID, string Name)
        {
            InitializeComponent();
            FillAccBox();
            _bitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            _objectCount = 0;
            _connectStatus = 0;

            comboBox1.SelectedIndex = comboBox1.FindStringExact(AccountID);

            comboBox2.SelectedIndex = comboBox2.FindStringExact(Name);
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
            if (comboBox1.Text == "") return;

            DBLite.dbMu.Read("select Name from Character where AccountID = '" + comboBox1.Text + "' order by Name");
            while (DBLite.dbMu.Fetch())
            {
                string name = DBLite.dbMu.GetAsString("Name");
                comboBox2.Items.Add(name);
            }
            DBLite.dbMu.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearBitmap();
            LoadCharacters();

            DBLite.dbMu.Read("select * from MEMB_STAT where memb___id = '" + comboBox1.Text + "'");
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

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadEffectList();
        }

        private void LoadEffectList()
        {
            ClearBitmap();

            DBLite.dbMu.Read(
                $"select EffectList from Character where AccountID = '{comboBox1.Text}' and Name = '{comboBox2.Text}'");
            while (DBLite.dbMu.Fetch())
            {
                var EffectsData = DBLite.dbMu.GetAsBinary("EffectList");
                if (EffectsData == null)
                {
                    MessageBox.Show(@"Character don't have EffectList!");
                    return;
                }
                string EffectsList = BitConverter.ToString(EffectsData).Replace("-", "");
                _effectHex = EffectsList;

                for (int i = 0; i < MaxEffectList; i++)
                {
                    var Arr = GetEffectInfo(EffectsList.Substring((i * 26), 26), i);
                    if (Arr == null) continue;

                    var value = new int[4];
                    value[0] = Convert.ToInt32(Arr[2]);
                    value[1] = Convert.ToInt32(Arr[3]);
                    value[2] = Convert.ToInt32(Arr[4]);
                    value[3] = Convert.ToInt32(Arr[5]);
                    AddEffect(Convert.ToInt32(Arr[0]), Convert.ToInt32(Arr[1]), value, Arr[6]);
                }
            }
            DBLite.dbMu.Close();
        }

        public string[] GetEffectInfo(string ItemHex, int Position)
        {
            if (ItemHex.Substring(0, 2) == "FF")
            {
                return null;
            }

            string[] Effect = new string[7];
            Effect[0] = Convert.ToInt32(ItemHex.Substring(0, 2), 16).ToString();
            Effect[1] = MAKE_NUMBERDW(MAKE_NUMBERW(Convert.ToInt32(ItemHex.Substring(2, 2), 16), Convert.ToInt32(ItemHex.Substring(4, 2), 16)), MAKE_NUMBERW(Convert.ToInt32(ItemHex.Substring(6, 2), 16), Convert.ToInt32(ItemHex.Substring(8, 2), 16)));
            //Effect[1] = MAKE_NUMBERDW(MAKE_NUMBERW(Convert.ToInt32(ItemHex.Substring(2, 2), 16), Convert.ToInt32(ItemHex.Substring(4, 2), 16)), MAKE_NUMBERW(Convert.ToInt32(ItemHex.Substring(6, 2), 16), Convert.ToInt32(ItemHex.Substring(8, 2), 16)));
            Effect[2] = MAKE_NUMBERW(Convert.ToInt32(ItemHex.Substring(10, 2), 16), Convert.ToInt32(ItemHex.Substring(12, 2), 16)).ToString();
            Effect[3] = MAKE_NUMBERW(Convert.ToInt32(ItemHex.Substring(14, 2), 16), Convert.ToInt32(ItemHex.Substring(16, 2), 16)).ToString();
            Effect[4] = MAKE_NUMBERW(Convert.ToInt32(ItemHex.Substring(18, 2), 16), Convert.ToInt32(ItemHex.Substring(20, 2), 16)).ToString();
            Effect[5] = MAKE_NUMBERW(Convert.ToInt32(ItemHex.Substring(22, 2), 16), Convert.ToInt32(ItemHex.Substring(24, 2), 16)).ToString();
            Effect[6] = ItemHex; 
            return Effect;
        }

        public int MAKE_NUMBERW(int x, int y)
        {
            return (((y) & 0xFF)) | (((x) & 0xFF) << 8);
        }

        public string MAKE_NUMBERDW(int x, int y)
        {
            return ((((y) & 0xFFFF)) | (((x) & 0xFFFF) << 16)).ToString();
        }

        public static void GetCoordinates(int index, ref int x, ref int y)
        {
            index--;
            if (index >= 0 && index <= 9)
            {
                y = 0;
                x = index * 20;
            }
            else if (index >= 10 && index <= 19)
            {
                y = 28;
                x = (index - 10) * 20;
            }
            else if (index >= 20 && index <= 29)
            {
                y = 56;
                x = (index - 20) * 20;
            }
            else if (index >= 30 && index <= 39)
            {
                y = 84;
                x = (index - 30) * 20;
            }
            else if (index >= 40 && index <= 49)
            {
                y = 112;
                x = (index - 40) * 20;
            }
            else if (index >= 50 && index <= 59)
            {
                y = 130;
                x = (index - 50) * 20;
            }
            else if (index >= 60 && index <= 69)
            {
                y = 158;
                x = (index - 60) * 20;
            }
            else if (index >= 70 && index <= 79)
            {
                y = 186;
                x = (index - 70) * 20;
            }
        }

        public void ClearBitmap()
        {
            Rectangle FullSize = new Rectangle(0, 0, _bitmap.Width, _bitmap.Height);
            Graphics myGraphic = Graphics.FromImage(_bitmap);
            PaintEventArgs e = new PaintEventArgs(myGraphic, FullSize);
            SolidBrush MatteBrush = new SolidBrush(pictureBox1.BackColor);
            e.Graphics.FillRectangle(MatteBrush, e.ClipRectangle);

            pictureBox1.Image = _bitmap;
            _objectCount = 0;
        }

        public void SetToolTip()
        {
            _t = toolTip1;
            toolTip1.AutoPopDelay = 999999;
            toolTip1.InitialDelay = 100;
            toolTip1.ReshowDelay = 50;
            toolTip1.ShowAlways = true;
            toolTip1.UseAnimation = false;
            toolTip1.UseFading = false;
            toolTip1.OwnerDraw = true;
        }

        private void DrawToolTip(MouseEventArgs e)
        {
            SetToolTip();
            string tip = "";

            for (int i = 0; i < _objectCount; i++)
            {
                if ((Math.Abs(e.X) > _effects[i].X && Math.Abs(e.X) < _effects[i].X + 28) &&
                    (Math.Abs(e.Y) > _effects[i].Y && Math.Abs(e.Y) < _effects[i].Y + 38))
                {
                    EffectListData effects = GetEffectStruct(_effects[i].Index);
                    if (effects.Name == "")
                    {
                        effects.Name = "ERROR!";  
                    }
                    tip = effects.Name + "\n" + _effects[i].Index + "\n" + _effects[i].Time;
                }
            }

            if (_t.GetToolTip(pictureBox1) != tip)
            {
                _t.SetToolTip(pictureBox1, tip);
            }
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            DrawToolTip(e);
        }

        private void toolTip1_Draw(object sender, DrawToolTipEventArgs e)
        {
            Font f = new Font("Arial", 10.0f);
            toolTip1.BackColor = Color.FromArgb(255, Color.FromArgb(0xC7, 0xC7, 0xC7));
           e.DrawBackground();
            e.DrawBorder();
            e.Graphics.DrawString(e.ToolTipText, f, Brushes.Black, new PointF(2, 2));
        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {
            using (Font f = new Font("Arial", 10.0f))
            {
                e.ToolTipSize = TextRenderer.MeasureText(
                    toolTip1.GetToolTip(e.AssociatedControl), f);
            }
        }

        private void AddEffect(int index, int time, int[] value, string ItemHex)
        {
            Graphics gr = Graphics.FromImage(_bitmap);
            int Type = 0;
            if (index > 80 && index < 160)
            {
                Type = 1;
            }
            else if (index > 160)
            {
                Type = 2;
            }

            Image newImage = Image.FromFile("image\\statusicon.jpg");

            if (Type == 1)
            {
                newImage = Image.FromFile("image\\statusicon2.jpg");
            }
            else if (Type == 2)
            {
                newImage = Image.FromFile("image\\statusicon3.jpg");
            }



            int x = 0;
            int y = 0;

            if (Type == 0)
            {
                GetCoordinates(index, ref x, ref y);
            }
            else if (Type == 1)
            {
                GetCoordinates(index - 80, ref x, ref y);
            }
            else if (Type == 2)
            {
                GetCoordinates(index - 160, ref x, ref y);
            }

            Rectangle srcRect = new Rectangle(x, y, 20, 28);
            const GraphicsUnit units = GraphicsUnit.Pixel;

            gr.DrawImage(newImage, 5 + (32 * _objectCount), 5, srcRect, units);

            _effects[_objectCount].Index = index;
            _effects[_objectCount].Time = time;
            _effects[_objectCount].Value = value;
            _effects[_objectCount].X = 5 + (32 * _objectCount);
            _effects[_objectCount].Y = 5;
            _effects[_objectCount].ItemHex = ItemHex;
            _objectCount++;

            pictureBox1.Image = _bitmap;
        }

        public static void LoadEffectFile(string fName)
        {
            var array = File.ReadAllLines(fName);
            foreach (var text in array)
            {
                if (!(!text.StartsWith("//") & !text.StartsWith("end"))) continue;

                string line = text.Split('/')[0];
                var trimmedSplitString = Util.GetTrimmedSplitString(line);
                //MessageBox.Show(line);

                if (trimmedSplitString == null) continue;

                EffectListData info = new EffectListData
                {
                    Index = Convert.ToInt32(trimmedSplitString[0]),
                    Group = Convert.ToInt32(trimmedSplitString[1]),
                    ItemIndex = Convert.ToInt32(trimmedSplitString[2]),
                    Name = trimmedSplitString[3].Replace("\"", "").Replace("$", " ").Replace("/", ""),
                    Save = Convert.ToInt32(trimmedSplitString[4]),
                    Type = Convert.ToInt32(trimmedSplitString[5]),
                    Flag = Convert.ToInt32(trimmedSplitString[6]),
                    Count = Convert.ToInt32(trimmedSplitString[7]),
                    Value =
                    {
                        [0] = Convert.ToInt32(trimmedSplitString[8]),
                        [1] = Convert.ToInt32(trimmedSplitString[9]),
                        [2] = Convert.ToInt32(trimmedSplitString[10]),
                        [3] = Convert.ToInt32(trimmedSplitString[11])
                    }
                };

                //MessageBox.Show(EffectsStruct[m_LoadedCount].Name);

                EffectsStruct.Add(info.Index,info);
            }
        }

        public EffectListData GetEffectStruct(int index)
        {
            if (EffectsStruct.ContainsKey(index))
            {
                return EffectsStruct[index];
            }

            EffectListData info = new EffectListData
            {
                Index = -1,
                Group = -1,
                ItemIndex = -1,
                Name = "",
                Save = -1,
                Type = -1,
                Flag = -1,
                Count = -1,
                Value = {[0] = -1, [1] = -1, [2] = -1, [3] = -1}
            };


            return info;
        }

        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if ((e.Button != MouseButtons.Right)) return;

            if (_connectStatus == 1)
            {
                MessageBox.Show(@"Can't remove effect! Account Online!");
                return;
            }
            DeleteEffect(e);
        }

        private void DeleteEffect(MouseEventArgs e)
        {
            for (int i = 0; i < _objectCount; i++)
            {
                if ((Math.Abs(e.X) <= _effects[i].X || Math.Abs(e.X) >= _effects[i].X + 28) ||
                    (Math.Abs(e.Y) <= _effects[i].Y || Math.Abs(e.Y) >= _effects[i].Y + 38)) continue;

                EffectListData effects = GetEffectStruct(_effects[i].Index);
                if (effects.Name == "")
                {
                    effects.Name = "ERROR!";
                }

                DialogResult dialogResult = MessageBox.Show(@"Are you sure you want to delete this effect?", @"Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dialogResult == DialogResult.No)
                {
                    return;
                }

                _effectHex = _effectHex.Replace(_effects[i].ItemHex, "FFFFFFFFFFFFFFFFFFFFFFFFFF");

                string sql =
                    $"update Character set EffectList =0x{_effectHex} where AccountId = '{comboBox1.Text}' and Name = '{comboBox2.Text}'";
                if (!DBLite.dbMu.Exec(sql))
                {
                    MessageBox.Show(@"Error when updating effect list!");
                }
                DBLite.dbMu.Close();
                LoadEffectList();
            }
        }
    }
}
