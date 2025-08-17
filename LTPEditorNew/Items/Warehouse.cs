using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace LTPEditorNew
{
    public partial class Warehouse : Form
    {
        private Bitmap _bitmap;
        private Bitmap _bitmap2;
        private int _iFormX, _iFormY, _iMouseX, _iMouseY;
        private static ItemEditor _itemEdit;
        public bool IsExpandedWarehouse;
        public bool IsNormalWarehouse;

        public static SortedDictionary<int, Items.ItemInfo> WarehouseItems;

        public static TooltipForm Tooltip;

        public int ItemUpdateIndex;

        public string Account;
        public int WarehouseIndex;

        public Warehouse(ItemEditor item)
        {
            _itemEdit = item;
            InitializeComponent();
            LoadWarehouseBackground();

            ItemUpdateIndex = -1;
        }

        private void Warehouse_MouseDown(object sender, MouseEventArgs e)
        {
            _iFormX = this.Location.X;
            _iFormY = this.Location.Y;
            _iMouseX = MousePosition.X;
            _iMouseY = MousePosition.Y;
        }

        private void Warehouse_MouseMove(object sender, MouseEventArgs e)
        {
            int iMouseX2 = MousePosition.X;
            int iMouseY2 = MousePosition.Y;
            if (e.Button == MouseButtons.Left)
            {
                this.Location = new Point(_iFormX + (iMouseX2 - _iMouseX), _iFormY + (iMouseY2 - _iMouseY));
            }
        }

        private void Warehouse_MouseClick(object sender, MouseEventArgs e)
        {
            if ((Math.Abs(e.X) > 264) && (Math.Abs(e.X) < 305) &&
                (Math.Abs(e.Y) > 0) && (Math.Abs(e.Y) <= 35))
            {
                IsExpandedWarehouse = false;
                IsNormalWarehouse = false;
                this.Hide();
            }
        }

        public void LoadWarehouseBackground()
        {
            _bitmap = new Bitmap(256, 480);
            Graphics gr = Graphics.FromImage(_bitmap);
            Image newImage = Image.FromFile("image\\WH.png");

            for (int i = 0; i < 15; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    Point ulCorner1 = new Point(0 + (j * 32), 0 + (i * 32));
                    gr.DrawImage(newImage, ulCorner1);
                }
            }
            pictureBox1.Image = _bitmap;
        }

        public void ReDrawWarehouse()
        {
            LoadWarehouseBackground();
            numericUpDown1.Value = _itemEdit.GetMoneyInWarehouse();

            foreach (var pair in WarehouseItems)
            {
                if (IsExpandedWarehouse && pair.Key < 120)
                    continue;

                if (IsNormalWarehouse && pair.Key >= 120)
                    continue;

                DrawItem(pair.Key);
            }
        }

/*
        public static Color Blend(Color color, Color backColor, double amount)
        {
            byte r = (byte)((color.R * amount) + backColor.R * (1 - amount));
            byte g = (byte)((color.G * amount) + backColor.G * (1 - amount));
            byte b = (byte)((color.B * amount) + backColor.B * (1 - amount));
            return Color.FromArgb(r, g, b);
        }
*/

        public void DrawItem(int number)
        {
            //MessageBox.Show(number.ToString());
            Items.ItemInfo item = WarehouseItems[number];

            int y = item.ItemPosY;
            int x = item.ItemPosX;
            int height = item.ItemHeight;
            int width = item.ItemWidth;

            if (y < 0)
            {
                MessageBox.Show(@"ERROR! Y < 0");
            }

            if (x < 0)
            {
                MessageBox.Show(@"ERROR! X < 0");
            }

            bool isSpecialItem = ItemEditor.GetSpecialItemInfo(item) != null;

            string image = $"image\\Items\\{item.ItemType}-{item.ItemIndex}.gif";

            int itemSkill = item.ItemSkill;

            if (itemSkill >= 128)
                itemSkill -= 128;

            int itemLevel = (itemSkill / 8);

            if (isSpecialItem)
            {
                image = $"image\\Items\\{item.ItemType}-{item.ItemIndex}-{itemLevel}.gif";
            }

            if (!System.IO.File.Exists(Application.StartupPath + "\\" + image))
            {
                image = "image\\Items\\item_noimg.png";
            }

            Graphics gr = Graphics.FromImage(_bitmap);
            Image newImage = Image.FromFile(image);

            var brush = new SolidBrush(Color.FromArgb(70, Color.FromArgb(0x94, 0x83, 0x1D)));
            var pen = new Pen(Color.FromArgb(255, Color.FromArgb(0x00, 0x7A, 0x49)));
            gr.FillRectangle(brush, x * 32, y * 32, width * 32, height * 32);
            gr.DrawImage(newImage, x * 32, y * 32, width * 32, height * 32);
            gr.DrawRectangle(pen, x * 32, y * 32, width * 32, height * 32);
            if (itemLevel > 0 && isSpecialItem == false)
            {
                Font drawFont = new Font("Arial", 10);
                SolidBrush drawBrush = new SolidBrush(Color.Yellow);
                gr.DrawString($"+{itemLevel}", drawFont, drawBrush, x * 32, y * 32);
            }
            pictureBox1.Image = _bitmap;
            _bitmap2 = _bitmap.Clone(new Rectangle(0, 0, _bitmap.Width, _bitmap.Height), _bitmap.PixelFormat);
        }

        public void DrawToolTip(MouseEventArgs e)
        {
            foreach (var pair in WarehouseItems)
            {
                if (IsNormalWarehouse && pair.Key >= 120)
                    break;

                if (IsExpandedWarehouse && pair.Key < 120)
                    continue;

                if (pair.Value.ItemHeight <= 0)
                    continue;

                if ((Math.Abs(e.X) > (pair.Value.ItemPosX * 32)) &&
                    (Math.Abs(e.X) < (pair.Value.ItemPosX * 32 + (32 * pair.Value.ItemWidth))) &&
                    (Math.Abs(e.Y) > (pair.Value.ItemPosY * 32)) &&
                    (Math.Abs(e.Y) < (pair.Value.ItemPosY * 32) + (32 * pair.Value.ItemHeight)))
                {
                    _bitmap = _bitmap2.Clone(new Rectangle(0, 0, _bitmap2.Width, _bitmap2.Height), _bitmap2.PixelFormat);
                    Graphics gr = Graphics.FromImage(_bitmap);
                    var pen = new Pen(Color.FromArgb(220, Color.FromArgb(167, 138, 0)), 2);
                    gr.DrawRectangle(pen, (pair.Value.ItemPosX) * 32, (pair.Value.ItemPosY) * 32,
                        (pair.Value.ItemWidth) * 32, (pair.Value.ItemHeight) * 32);
                    pictureBox1.Image = _bitmap;

                    int tooltipX = MousePosition.X - pair.Value.ToolTipImage.Width / 2;
                    int tooltipY = MousePosition.Y + 30;

                    if (Tooltip == null || Tooltip.IsDisposed)
                    {
                        Tooltip = new TooltipForm(pair.Value.ToolTipImage, tooltipX, tooltipY, pair.Value.ToolTipImage.Width, pair.Value.ToolTipImage.Height);
                        Tooltip.Show(this);
                    }
                    else
                    {
                        Tooltip.Change(pair.Value.ToolTipImage, tooltipX, tooltipY, pair.Value.ToolTipImage.Width, pair.Value.ToolTipImage.Height);

                        if (!Tooltip.Visible)
                            Tooltip.Show(this);
                    }

                    return;
                }

                pictureBox1.Image = _bitmap2;
            }

            Tooltip?.Hide();
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            DrawToolTip(e);
        }

        private void pictureBox1_MouseLeave(object sender, EventArgs e)
        {
            Tooltip?.Hide();
        }

        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (!ClickToImageLeft(e))
                {
                    _itemEdit.MakeItem(e);
                }
            }
            else if (e.Button == MouseButtons.Right)
            {
                ClickToImageRight(e);
            }
        }

        private bool ClickToImageLeft(MouseEventArgs e)
        {
            foreach (var pair in WarehouseItems)
            {
                if (IsNormalWarehouse && pair.Key >= 120)
                    break;

                if (IsExpandedWarehouse && pair.Key < 120)
                    continue;

                if (pair.Value.ItemHeight <= 0)
                {
                    continue;
                }
                if ((Math.Abs(e.X) > (pair.Value.ItemPosX * 32)) && (Math.Abs(e.X) < (pair.Value.ItemPosX * 32 + (32 * pair.Value.ItemWidth))) &&
                (Math.Abs(e.Y) > (pair.Value.ItemPosY * 32)) && (Math.Abs(e.Y) < (pair.Value.ItemPosY * 32) + (32 * pair.Value.ItemHeight)))
                {
                    foreach (var itemInfo in ItemEditor.ItemList)
                    {
                        if (itemInfo.Value.ItemIndex != pair.Value.ItemIndex ||
                            itemInfo.Value.ItemType != pair.Value.ItemType) continue;

                        _itemEdit.HarmOptNameCB.SelectedIndex = -1;
                        _itemEdit.HarmOptValueCB.SelectedIndex = -1;

                        int ItemSkill = pair.Value.ItemSkill;
                        int ItemDur = pair.Value.ItemDur;
                        int ItemOption = pair.Value.ItemOption;
                        int Ancient = pair.Value.ItemAncient;
                        int HarmOption = pair.Value.ItemHarmonyOption;
                        int HarmValue = pair.Value.ItemHarmonyValue;
                        int ItemTyp = pair.Value.ItemType;

                        string[] Sockets = pair.Value.ItemSocket;

                        int Skill;
                        int Luck;
                        int ItemSkillx2;
                        int ItemSkillx3;
                        int ItemSkillx4;
                        int ItemSkillx5;
                        int ItemSkillx6;

                        //Skill
                        if (ItemSkill < 128)
                        {
                            Skill = 0;
                        }
                        else
                        {
                            Skill = 1;
                            ItemSkill -= 128;
                        }

                        // Уровень
                        var ItemLevel = (ItemSkill / 8);
                        ItemSkill -= ItemLevel * 8;

                        // Лак
                        if (ItemSkill < 4)
                        {
                            Luck = 0;
                        }
                        else
                        {
                            Luck = 1;
                            ItemSkill -= 4;
                        }


                        if (ItemOption >= 64)
                        {
                            ItemSkill += 4;
                            ItemOption += -64;
                        }

                        if (ItemOption < 32)
                        {
                            ItemSkillx6 = 0;
                        }
                        else
                        {
                            ItemSkillx6 = 1;
                            ItemOption += -32;
                        }

                        if (ItemOption < 16)
                        {
                            ItemSkillx5 = 0;
                        }
                        else
                        {
                            ItemSkillx5 = 1;
                            ItemOption += -16;
                        }

                        if (ItemOption < 8)
                        {
                            ItemSkillx4 = 0;
                        }
                        else
                        {
                            ItemSkillx4 = 1;
                            ItemOption += -8;
                        }

                        if (ItemOption < 4)
                        {
                            ItemSkillx3 = 0;
                        }
                        else
                        {
                            ItemSkillx3 = 1;
                            ItemOption += -4;
                        }

                        if (ItemOption < 2)
                        {
                            ItemSkillx2 = 0;
                        }
                        else
                        {
                            ItemSkillx2 = 1;
                            ItemOption += -2;
                        }

                        var ItemSkillx1 = ItemOption < 1 ? 0 : 1;

                        _itemEdit.ItemTypesLB.SelectedIndex = itemInfo.Value.ItemType;

                        for (int i = 0; i < _itemEdit.ItemNamesLB.Items.Count; i++)
                        {
                            Items.ItemBase item = (Items.ItemBase)_itemEdit.ItemNamesLB.Items[i];
                            if (item.ItemType != itemInfo.Value.ItemType || item.ItemIndex != itemInfo.Value.ItemIndex)
                                continue;

                            _itemEdit.ItemNamesLB.SelectedIndex = i;
                            break;
                        }

                        _itemEdit.Text = itemInfo.Value.ItemName;
                        _itemEdit.ItemCodeBox.Text = pair.Value.ItemHexCode;
                        SetItemLevel(ItemLevel);
                        SetItemOpt(ItemSkill);
                        _itemEdit.numericUpDown1.Value = ItemDur;

                        _itemEdit.SetSocketsCB(ItemTyp, Sockets[0], Sockets[1], Sockets[2], Sockets[3], Sockets[4]);
                        _itemEdit.LuckSkill380CB(Luck, Skill, pair.Value.ItemOptionEx);

                        _itemEdit.CheckRadioButtons(pair.Value.ItemType, pair.Value.ItemIndex, ItemSkillx1, ItemSkillx2, ItemSkillx3, ItemSkillx4, ItemSkillx5, ItemSkillx6);
                        if (HarmOption > 0)
                        {
                            _itemEdit.groupBox5.Enabled = true;
                            _itemEdit.SetHarmonyCB(ItemTyp, HarmOption, HarmValue);
                        }
                        if (ItemTyp >= 12)
                        {
                            _itemEdit.groupBox5.Enabled = false;
                        }

                        int itemIndex = itemInfo.Value.ItemType * 512 + itemInfo.Value.ItemIndex;

                        _itemEdit.DrawAncientByItemIndex(itemIndex, Ancient);

                        ItemUpdateIndex = pair.Key;
                        return true;
                    }
                    break;
                }
            }
            return false;
        }

        private void ClickToImageRight(MouseEventArgs e)
        {
            foreach (var pair in WarehouseItems)
            {
                if ((Math.Abs(e.X) > (pair.Value.ItemPosX * 32)) && (Math.Abs(e.X) < (pair.Value.ItemPosX * 32 + (32 * pair.Value.ItemWidth))) &&
                (Math.Abs(e.Y) > (pair.Value.ItemPosY * 32)) && (Math.Abs(e.Y) < (pair.Value.ItemPosY * 32) + (32 * pair.Value.ItemHeight)))
                {
                    DeleteItem(pair.Key);
                    return;
                }
            }
        }

        public static void SetItemLevel(int lvl)
        {
            _itemEdit.comboBox2.Items.Clear();
            for (int i = 0; i <= 15; i++)
            {
                var text = $"+{i}";
                _itemEdit.comboBox2.Items.Add(text);
            }
            _itemEdit.comboBox2.SelectedIndex = lvl;
        }

        public static void SetItemOpt(int opt)
        {
            var options = new[] { "+0", "+4", "+8", "+12", "+16", "+20", "+24", "+28" };
            _itemEdit.comboBox3.Items.Clear();
            for (int i = 0; i <= 7; i++)
            {
                _itemEdit.comboBox3.Items.Add(options[i]);
            }
            _itemEdit.comboBox3.SelectedIndex = opt;
        }

        public static string GetHarmOptTextPhysical(int Type, int Level)
        {
            foreach (var item in ItemEditor.HarmonyPhysical)
            {
                if (item.Option == Type && item.Level == Level)
                {
                    return "\n" + item.OptName;
                }
            }
            return "";
        }

        public static string GetHarmOptTextMagical(int Type, int Level)
        {
            foreach (var item in ItemEditor.HarmonyMagical)
            {
                if (item.Option == Type && item.Level == Level)
                {
                    return "\n" + item.OptName;
                }
            }
            return "";
        }

        public static string GetHarmOptTextDefense(int Type, int Level)
        {
            foreach (var item in ItemEditor.HarmonyDefense)
            {
                if (item.Option == Type && item.Level == Level)
                {
                    return "\n" + item.OptName;
                }
            }
            return "";
        }

        public static string GetSocketOptionText(string Hex)
        {
            if (Hex == "FF")
            {
                return "";
            }

            foreach (var item in ItemEditor.SocketsInfo)
            {
                if (item.HexCode == Hex)
                {
                    return item.OptName;
                }
            }
            return "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _itemEdit.DeleteItems();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            _itemEdit.UpdateMoneyInWarehouse();
        }

        public void DeleteItem(int index)
        {
            DialogResult dialogResult = MessageBox.Show(@"Are you sure you want to delete this item?", @"Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.No)
            {
                return;
            }

            UpdateItem(index, "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF");
        }

        public void UpdateItem(int index, string itemCode)
        {
            if (WarehouseIndex == 0)
            {
                DBLite.dbMu.Read("select Items from warehouse where AccountID = '" + Account + "'");
            }
            else
            {
                DBLite.dbMu.Read("select Items from ExtWarehouse where AccountID = '" + Account + $"' and Number = {WarehouseIndex}");
            }

            DBLite.dbMu.Fetch();

            var MyBytes = DBLite.dbMu.GetAsBinary("Items");

            DBLite.dbMu.Close();

            var updateArr = new byte[16];

            for (int i = 0; i < 16; i++)
            {
                updateArr[i] = Convert.ToByte(itemCode.Substring(i * 2, 2), 16);
            }

            Array.Copy(updateArr, 0, MyBytes, index * 16, 16);
            var warehouse = BitConverter.ToString(MyBytes).Replace("-", "");

            DBLite.dbMu.Exec(WarehouseIndex == 0
                ? $"update warehouse set Items=0x{warehouse} where AccountId = '{Account}'"
                : $"update ExtWarehouse set Items=0x{warehouse} where AccountId = '{Account}' and Number = {WarehouseIndex}");

            DBLite.dbMu.Close();

            WarehouseItems.Clear();

            WarehouseItems = Items.LoadWarehouse(Account, WarehouseIndex);

            ReDrawWarehouse();
        }

        public void CreateItem(int index, string itemCode)
        {
            UpdateItem(index, itemCode);
        }
    }

    
}
