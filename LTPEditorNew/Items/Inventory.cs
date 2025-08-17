using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Windows.Forms;

namespace LTPEditorNew
{
    public partial class Inventory : Form
    {
        private Bitmap _bitmap;
        private Bitmap _bitmap2;
        private int _iFormX, _iFormY, _iMouseX, _iMouseY;
        private readonly ItemEditor _itemEdit;

        public int ItemUpdateIndex;

        public static SortedDictionary<int, Items.ItemInfo> InventoryItems;
        public static SortedDictionary<int, Items.WearItemsInfo> WearInfo = new SortedDictionary<int, Items.WearItemsInfo>();

        public static TooltipForm Tooltip;

        public string Account;
        public string CharacterName;

        public Inventory(ItemEditor item)
        {
            _itemEdit = item;
            InitializeComponent();
            LoadInvImage();
            LoadInvBoxes();

            WearInfo.Clear();

            WearInfo.Add(0, new Items.WearItemsInfo(26, 139, 98, 65));
            WearInfo.Add(1, new Items.WearItemsInfo(219, 139, 98, 65));
            WearInfo.Add(2, new Items.WearItemsInfo(121, 70, 65, 65));
            WearInfo.Add(3, new Items.WearItemsInfo(123, 139, 98, 65));
            WearInfo.Add(4, new Items.WearItemsInfo(123, 240, 65, 65));
            WearInfo.Add(5, new Items.WearItemsInfo(26, 240, 65, 65));
            WearInfo.Add(6, new Items.WearItemsInfo(219, 240, 65, 65));
            WearInfo.Add(7, new Items.WearItemsInfo(193, 70, 65, 90));
            WearInfo.Add(8, new Items.WearItemsInfo(26, 70, 65, 65));
            WearInfo.Add(9, new Items.WearItemsInfo(89, 139, 35, 35));
            WearInfo.Add(10, new Items.WearItemsInfo(89, 240, 35, 35));
            WearInfo.Add(11, new Items.WearItemsInfo(185, 240, 35, 35));

            ItemUpdateIndex = -1;
        }

        private void PictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if ((Math.Abs(e.X) > 262) && (Math.Abs(e.X) < 394) &&
                 (Math.Abs(e.Y) > 2) && (Math.Abs(e.Y) <= 34))
            {
                Owner.BringToFront();
                Hide();
            }
            else if (e.Button == MouseButtons.Left)
            {
                if (ModifyItem(e) == false)
                {
                    _itemEdit.InventoryMakeItem(e);
                }
            }
            else if (e.Button == MouseButtons.Right)
            {
                ClickToImageRight(e);
            }
        }

        private void PictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            _iFormX = this.Location.X;
            _iFormY = this.Location.Y;
            _iMouseX = MousePosition.X;
            _iMouseY = MousePosition.Y;
        }

        private void PictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            //Owner.Text = $"X: {e.X}, Y: {e.Y}";
            DrawToolTip(e);
            int iMouseX2 = MousePosition.X;
            int iMouseY2 = MousePosition.Y;
            if (e.Button == MouseButtons.Left)
            {
                this.Location = new Point(_iFormX + (iMouseX2 - _iMouseX), _iFormY + (iMouseY2 - _iMouseY));
            }
        }

        public void LoadInvImage()
        {
            _bitmap = new Bitmap(300, 623);
            Graphics gr = Graphics.FromImage(_bitmap);
            Image newImage = Image.FromFile("image\\Inventory.png");

            Point ulCorner1 = new Point(0, 0);
            gr.DrawImage(newImage, ulCorner1);

            pictureBox1.Image = _bitmap;
        }

        public void LoadInvBoxes()
        {
            Graphics gr = Graphics.FromImage(_bitmap);
            Image newImage = Image.FromFile("image\\WH.png");

            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    Point ulCorner1 = new Point(20 + (j * 32), 318 + (i * 32));
                    gr.DrawImage(newImage, ulCorner1);
                }
            }
            pictureBox1.Image = _bitmap;
        }

        public void LoadInventoryByName(string account, string name)
        {
            Account = account;
            CharacterName = name;
            Graphics gr = Graphics.FromImage(_bitmap);
            gr.Clear(Color.White);
            LoadInvImage();
            LoadInvBoxes();

            InventoryItems?.Clear();

            int money = 0;

            InventoryItems = Items.LoadInventory(account, name, ref money);

            MoneyBox.Value = money;

            foreach (var pair in InventoryItems)
            {
                DrawItem(pair.Key);
            }

            if (this.Visible) return;

            this.StartPosition = FormStartPosition.Manual;
            Point loc = _itemEdit.Location;

            foreach (var form in _itemEdit.OwnedForms)
            {
                if (form.Name == "Warehouse")
                {
                    if (!form.Visible || form.Location.X >= _itemEdit.Location.X + _itemEdit.Width - this.Width)
                    {
                        this.Location = new Point(loc.X - this.Width, loc.Y);
                    }
                    else
                    {
                        this.Location = new Point(loc.X + _itemEdit.Width, loc.Y);
                    }

                    break;
                }
            }

            this.Show();
        }

        public void DrawItem(int number)
        {
            Items.ItemInfo item = InventoryItems[number];
            int Y = item.ItemPosY * 32;
            int X = item.ItemPosX * 32;
            int height = item.ItemHeight;
            int width = item.ItemWidth;

            if (item.Type == 0)
            {
                Y = item.Wear.Y;
                X = item.Wear.X;
                height = item.Wear.Height;
                width = item.Wear.Width;
            }

            if (Y < 0)
            {
                MessageBox.Show(@"ERROR! Y < 0");
            }
            if (X < 0)
            {
                MessageBox.Show(@"ERROR! X < 0");
            }

            bool isSpecialItem = ItemEditor.GetSpecialItemInfo(item) != null;

            string image = $"image\\Items\\{item.ItemType}-{item.ItemIndex}.gif";

            int itemSkill = item.ItemSkill;

            if (itemSkill >= 128)
                itemSkill -= 128;

            int ItemLevel = (itemSkill / 8);

            if (isSpecialItem)
            {
                image = $"image\\Items\\{item.ItemType}-{item.ItemIndex}-{ItemLevel}.gif";
            }

            if (!System.IO.File.Exists(Application.StartupPath + "\\" + image))
            {
                image = "image\\Items\\item_noimg.png";
            }

            Graphics gr = Graphics.FromImage(_bitmap);
            gr.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            Image newImage = Image.FromFile(image);
            var brush = new SolidBrush(Color.FromArgb(150, Color.FromArgb(53, 60, 22)));
            //var pen = new Pen(Color.DarkSlateGray,2);
            var pen = new Pen(Color.FromArgb(70, Color.DarkSlateGray),2);
            if (item.Type == 0)
            {
                int itemWidth = item.ItemWidth * 32;
                int itemHeight = item.ItemHeight * 32;
                int itemX = X + width / 2 - itemWidth / 2;
                int itemY = Y + height / 2 - itemHeight / 2;
                gr.FillRectangle(brush, X, Y, width, height);
                gr.DrawImage(newImage, itemX, itemY, itemWidth, itemHeight);
                //gr.DrawRectangle(pen, X, Y, width, height);
                if (ItemLevel > 0 && isSpecialItem == false)
                {
                    Font drawFont = new Font("Arial", 10);
                    SolidBrush drawBrush = new SolidBrush(Color.Yellow);
                    gr.DrawString($"+{ItemLevel}", drawFont, drawBrush, X, Y);
                }
            }
            else
            {
                gr.FillRectangle(brush, X + 20, Y + 318, width * 32, height * 32);
                gr.DrawImage(newImage, X + 20, Y + 318, width * 32, height * 32);
                gr.DrawRectangle(pen, X + 20, Y + 318, width * 32, height * 32);
                if (ItemLevel > 0 && isSpecialItem == false)
                {
                    Font drawFont = new Font("Arial", 10);
                    SolidBrush drawBrush = new SolidBrush(Color.Yellow);
                    gr.DrawString($"+{ItemLevel}", drawFont, drawBrush, X + 20, Y + 318);
                }
            }

            pictureBox1.Image = _bitmap;
            _bitmap2 = _bitmap.Clone(new Rectangle(0, 0, _bitmap.Width, _bitmap.Height), _bitmap.PixelFormat);
        }

        public bool ModifyItem(MouseEventArgs e)
        {
            foreach (var pair in InventoryItems)
            {
                Items.ItemInfo itemInfo = pair.Value;

                int itemX = (itemInfo.ItemPosX * 32 + 20);
                int itemMaxX = (itemInfo.ItemPosX * 32) + 20 +
                               (32 * itemInfo.ItemWidth);

                int itemY = (itemInfo.ItemPosY * 32 + 318);
                int itemMaxY = (itemInfo.ItemPosY * 32) + 318 +
                               (32 * itemInfo.ItemHeight);

                if (itemInfo.Type == 0)
                {
                    itemX = itemInfo.Wear.X;
                    itemMaxX = itemInfo.Wear.X + itemInfo.Wear.Width;

                    itemY = itemInfo.Wear.Y;
                    itemMaxY = itemInfo.Wear.Y + itemInfo.Wear.Height;
                }


                if ((Math.Abs(e.X) > itemX) && (Math.Abs(e.X) < itemMaxX) &&
                    (Math.Abs(e.Y) > itemY) && (Math.Abs(e.Y) < itemMaxY))
                {
                    _bitmap = _bitmap2.Clone(new Rectangle(0, 0, _bitmap2.Width, _bitmap2.Height), _bitmap2.PixelFormat);
                    Graphics gr = Graphics.FromImage(_bitmap);
                    var pen = new Pen(Color.FromArgb(255, Color.FromArgb(0xFF, 0xFF, 0xFF)));
                    gr.DrawRectangle(pen, itemX, itemY,
                        itemMaxX - itemX, itemMaxY - itemY);
                    pictureBox1.Image = _bitmap;

                    foreach (var item in ItemEditor.ItemList)
                    {
                        if (item.Value.ItemIndex != itemInfo.ItemIndex ||
                            item.Value.ItemType != itemInfo.ItemType) continue;

                        int ItemSkill = itemInfo.ItemSkill;
                        int ItemDur = itemInfo.ItemDur;
                        int ItemOption = itemInfo.ItemOption;
                        int Ancient = itemInfo.ItemAncient;
                        int HarmOption = itemInfo.ItemHarmonyOption;
                        int HarmValue = itemInfo.ItemHarmonyValue;
                        int ItemTyp = itemInfo.ItemType;

                        var Sockets = itemInfo.ItemSocket;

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
                        int ItemLevel = (ItemSkill / 8);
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

                        _itemEdit.ItemTypesLB.SelectedIndex = item.Value.ItemType;

                        for (int i = 0; i < _itemEdit.ItemNamesLB.Items.Count; i++)
                        {
                            Items.ItemBase itemB = (Items.ItemBase)_itemEdit.ItemNamesLB.Items[i];
                            if (itemB.ItemType != item.Value.ItemType || itemB.ItemIndex != item.Value.ItemIndex)
                                continue;

                            _itemEdit.ItemNamesLB.SelectedIndex = i;
                            break;
                        }

                        _itemEdit.AncientOption1.Checked = false;
                        _itemEdit.AncientOption2.Checked = false;

                        _itemEdit.Text = item.Value.ItemName;
                        _itemEdit.ItemCodeBox.Text = itemInfo.ItemHexCode;
                        Warehouse.SetItemLevel(ItemLevel);
                        Warehouse.SetItemOpt(ItemSkill);
                        _itemEdit.numericUpDown1.Value = ItemDur;

                        _itemEdit.SetSocketsCB(ItemTyp, Sockets[0], Sockets[1], Sockets[2], Sockets[3], Sockets[4]);
                        _itemEdit.LuckSkill380CB(Luck, Skill, itemInfo.ItemOptionEx);

                        _itemEdit.CheckRadioButtons(itemInfo.ItemType, itemInfo.ItemIndex, ItemSkillx1,
                            ItemSkillx2, ItemSkillx3, ItemSkillx4, ItemSkillx5, ItemSkillx6);
                        if (HarmOption > 0)
                        {
                            _itemEdit.groupBox5.Enabled = true;
                            _itemEdit.SetHarmonyCB(ItemTyp, HarmOption, HarmValue);
                        }

                        if (ItemTyp >= 12)
                        {
                            _itemEdit.groupBox5.Enabled = false;
                        }

                        if (Ancient == 0)
                        {
                            _itemEdit.AncientGroup.Visible = false;
                            _itemEdit.AncientOption1.Visible = false;
                            _itemEdit.AncientOption2.Visible = false;
                        }

                        int itemIndex = item.Value.ItemType * 512 + item.Value.ItemIndex;

                        _itemEdit.DrawAncientByItemIndex(itemIndex, Ancient);

                        ItemUpdateIndex = pair.Key;

                        return true;
                    }
                }
                else
                {
                    pictureBox1.Image = _bitmap2;
                }
            }

            return false;
        }

        public void DrawToolTip(MouseEventArgs e)
        {
            foreach (var pair in InventoryItems)
            {
                Items.ItemInfo itemInfo = pair.Value;

                int itemX = (itemInfo.ItemPosX * 32 + 20);
                int itemMaxX = (itemInfo.ItemPosX * 32) + 20 +
                               (32 * itemInfo.ItemWidth);

                int itemY = (itemInfo.ItemPosY * 32 + 318);
                int itemMaxY = (itemInfo.ItemPosY * 32) + 318 +
                               (32 * itemInfo.ItemHeight);

                if (itemInfo.Type == 0)
                {
                    itemX = itemInfo.Wear.X;
                    itemMaxX = itemInfo.Wear.X + itemInfo.Wear.Width;

                    itemY = itemInfo.Wear.Y;
                    itemMaxY = itemInfo.Wear.Y + itemInfo.Wear.Height;
                }

                if ((Math.Abs(e.X) > itemX) && (Math.Abs(e.X) < itemMaxX) &&
                    (Math.Abs(e.Y) > itemY) && (Math.Abs(e.Y) < itemMaxY))
                {
                    _bitmap = _bitmap2.Clone(new Rectangle(0, 0, _bitmap2.Width, _bitmap2.Height), _bitmap2.PixelFormat);
                    Graphics gr = Graphics.FromImage(_bitmap);
                    var pen = new Pen(Color.FromArgb(220, Color.FromArgb(167, 138, 0)), 2);
                    gr.DrawRectangle(pen, itemX, itemY,
                        itemMaxX - itemX, itemMaxY - itemY);
                    pictureBox1.Image = _bitmap;

                    int tooltipX = MousePosition.X - itemInfo.ToolTipImage.Width / 2;
                    int tooltipY = MousePosition.Y + 30;

                    if (Tooltip == null || Tooltip.IsDisposed)
                    {
                        Tooltip = new TooltipForm(itemInfo.ToolTipImage, tooltipX, tooltipY, itemInfo.ToolTipImage.Width, itemInfo.ToolTipImage.Height);
                        Tooltip.Show(this);
                    }
                    else
                    {
                        Tooltip.Change(itemInfo.ToolTipImage, tooltipX, tooltipY, itemInfo.ToolTipImage.Width, itemInfo.ToolTipImage.Height);

                        if (!Tooltip.Visible)
                            Tooltip.Show(this);
                    }

                    return;

                }

                pictureBox1.Image = _bitmap2;
            }

            Tooltip?.Hide();
        }

        private void ClickToImageRight(MouseEventArgs e)
        {
            foreach (var pair in InventoryItems)
            {
                Items.ItemInfo itemInfo = pair.Value;

                int itemX = (itemInfo.ItemPosX * 32 + 20);
                int itemMaxX = (itemInfo.ItemPosX * 32) + 20 +
                               (32 * itemInfo.ItemWidth);

                int itemY = (itemInfo.ItemPosY * 32 + 318);
                int itemMaxY = (itemInfo.ItemPosY * 32) + 318 +
                               (32 * itemInfo.ItemHeight);

                if (itemInfo.Type == 0)
                {
                    itemX = itemInfo.Wear.X;
                    itemMaxX = itemInfo.Wear.X + itemInfo.Wear.Width;

                    itemY = itemInfo.Wear.Y;
                    itemMaxY = itemInfo.Wear.Y + itemInfo.Wear.Height;
                }

                if ((Math.Abs(e.X) > itemX) && (Math.Abs(e.X) < itemMaxX) &&
                    (Math.Abs(e.Y) > itemY) && (Math.Abs(e.Y) < itemMaxY))
                {
                    DeleteItem(pair.Key);
                    return;
                }
                else
                {
                    pictureBox1.Image = _bitmap2;
                }
            }
        }

        private void ReDrawInventory()
        {
            LoadInvImage();
            LoadInvBoxes();

            foreach (var pair in InventoryItems)
            {
                DrawItem(pair.Key);
            }
        }

        public void UpdateItem(int index, string itemCode)
        {
            DBLite.dbMu.Read($"select Inventory from Character where AccountID = '{Account}' and Name = '{CharacterName}'");
            DBLite.dbMu.Fetch();

            byte[] MyBytes = DBLite.dbMu.GetAsBinary("Inventory");

            DBLite.dbMu.Close();

            byte[] updateArr = new byte[16];

            for (int i = 0; i < 16; i++)
            {
                updateArr[i] = Convert.ToByte(itemCode.Substring(i * 2, 2), 16);
            }

            Array.Copy(updateArr, 0, MyBytes, index * 16, 16);
            var inventory = BitConverter.ToString(MyBytes);
            inventory = inventory.Replace("-", "");

            DBLite.dbMu.Exec(
                $"update Character set Inventory = 0x{inventory} where AccountID = '{Account}' and Name = '{CharacterName}'");

            DBLite.dbMu.Close();

            InventoryItems.Clear();

            int money = 0;

            InventoryItems = Items.LoadInventory(Account, CharacterName, ref money);

            MoneyBox.Value = money;

            ReDrawInventory();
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

        public int GetItemPositionByXY(int X, int Y)
        {
            int position = GetWearPosition(X, Y);

            if (position == -1)
            {
                position = GetPosition(X, Y);
                if (position != -1)
                {
                    position += 12;
                }
            }

            return position;
        }

        public bool CheckItemSlotByPosition(int itemSlot, int position)
        {
            if (position == 11 && itemSlot == 10)
            {
                return true;
            }

            if (position == 1 && itemSlot == 0)
            {
                return true;
            }

            if (position == itemSlot)
            {
                return true;
            }

            return false;
        }

        public void CreateItem(int X, int Y, int itemSlot, string itemCode)
        {
            int position = GetItemPositionByXY(X, Y);
            if (position == -1)
            {
                return;
            }

            if (position < 12 && CheckItemSlotByPosition(itemSlot, position) == false)
            {
                return;
            }

            UpdateItem(position, itemCode);
        }

        public int GetWearPosition(int X, int Y)
        {
            if (X < 0 || Y < 0)
            {
                return -1;
            }

            foreach (var pair in WearInfo)
            {
                if (X > pair.Value.X && X < pair.Value.X + pair.Value.Width &&
                    Y > pair.Value.Y && Y < pair.Value.Y + pair.Value.Height)
                {
                    return pair.Key;
                }
            }

            return -1;
        }

        private void MoneyBox_ValueChanged(object sender, EventArgs e)
        {
            DBLite.dbMu.Exec(
                $"update Character set Money = {MoneyBox.Value} where Name='{CharacterName}' and AccountID='{Account}'");
            DBLite.dbMu.Close();
        }

        public int GetPosition(int X, int Y)
        {
            X -= 20;
            Y -= 318;
            int XValue = 0;
            int YValue = 0;
            if (X < 0 || Y < 0)
            {
                return -1;
            }

            if (X >= 0 && X < 256)
            {
                XValue = (X / 32) + 1;
            }

            if (Y >= 0 && Y < 256)
            {
                YValue = (Y / 32) + 1;
            }

            var Index = ((YValue - 1) * 8) + XValue - 1;
            if (Index >= 0)
            {
                return Index;
            }
            return -1;
        }

        private bool CheckIsWearItem(int X, int Y)
        {
            foreach (var itemInfo in InventoryItems.Select(pair => pair.Value))
            {
                if (itemInfo.Type != 0)
                {
                    return false;
                }

                int itemX = itemInfo.Wear.X;
                int itemMaxX = itemInfo.Wear.X + itemInfo.Wear.Width;

                int itemY = itemInfo.Wear.Y;
                int itemMaxY = itemInfo.Wear.Y + itemInfo.Wear.Height;

                if (X > itemX && X < itemMaxX &&
                    Y > itemY && Y < itemMaxY)
                {
                    return true;
                }
            }

            return false;
        }

        //public int GetEmptySpace(int X, int Y, int idItemBase, int index, MouseEventArgs e)
        //{
        //    int itemX = (InventoryItems[index].ItemPosX * 32 + 20);
        //    int itemMaxX = (InventoryItems[index].ItemPosX * 32) + 20 +
        //                   (32 * InventoryItems[index].ItemWidth);

        //    int itemY = (InventoryItems[index].ItemPosY * 32 + 318);
        //    int itemMaxY = (InventoryItems[index].ItemPosY * 32) + 318 +
        //                   (32 * InventoryItems[index].ItemHeight);

        //    if (InventoryItems[index].Type == 0)
        //    {
        //        return CheckIsWearItem(X, Y) ? 3 : 1;
        //    }

        //    if (((Math.Abs(e.X) + (ItemEditor.ItemList[idItemBase].ItemWidth - 1) * 32) > itemX) && (Math.Abs(e.X) < itemMaxX) &&
        //        ((Math.Abs(e.Y) + (ItemEditor.ItemList[idItemBase].ItemHeight - 1) * 32) > itemY) && (Math.Abs(e.Y) < itemMaxY))
        //    {
        //        return Math.Abs(e.Y) < 303 ? 3 : 0;
        //    }
        //    if (((Math.Abs(e.X) + (ItemEditor.ItemList[idItemBase].ItemWidth - 1) * 32) > 20+(8 * 32)) ||
        //             ((Math.Abs(e.Y) + (ItemEditor.ItemList[idItemBase].ItemHeight - 1) * 32) > 318+(8 * 32)))
        //    {
        //        return Math.Abs(e.Y) < 303 ? 1 : 2;
        //    }

        //    return 1;
        //}

        public bool CheckCollision(int idItemBase, int index, MouseEventArgs e)
        {
            if (InventoryItems[index].Type == 0)
            {
                return CheckIsWearItem(Math.Abs(e.X), Math.Abs(e.Y));
            }

            int itemX = (InventoryItems[index].ItemPosX * 32 + 20);
            int itemY = (InventoryItems[index].ItemPosY * 32 + 318);

            int cursorX = Math.Abs(e.X);
            int cursorY = Math.Abs(e.Y);
            cursorX -= (cursorX - 20) % 32;
            cursorY -= (cursorY - 318) % 32;

            Rectangle inventoryRect = new Rectangle(itemX, itemY, (32 * InventoryItems[index].ItemWidth),
                (32 * InventoryItems[index].ItemHeight));

            Rectangle newItemRect = new Rectangle(cursorX, cursorY,
                ItemEditor.ItemList[idItemBase].ItemWidth * 32,
                ItemEditor.ItemList[idItemBase].ItemHeight * 32);

            return newItemRect.IntersectsWith(inventoryRect);
        }
    }
}
