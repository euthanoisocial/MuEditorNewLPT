using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LTPEditorNew
{
    public partial class ExtendedInventory : Form
    {
        private readonly ItemEditor _itemEdit;

        public int ItemUpdateIndex;

        public static SortedDictionary<int, Items.ItemInfo> InventoryItems;
        private int _iFormX, _iFormY, _iMouseX, _iMouseY;
        public string Account;
        public string CharacterName;

        private Bitmap _bitmap1;
        private Bitmap _bitmap2;
        private Bitmap _bitmap3;
        private Bitmap _bitmap1Copy;
        private Bitmap _bitmap2Copy;
        private Bitmap _bitmap3Copy;

        public static TooltipForm Tooltip;

        public ExtendedInventory(ItemEditor item)
        {
            _itemEdit = item;
            InitializeComponent();
            LoadInvBoxes();
        }

        private void ExtendedInventory_MouseMove(object sender, MouseEventArgs e)
        {
            Tooltip?.Hide();
            int iMouseX2 = MousePosition.X;
            int iMouseY2 = MousePosition.Y;
            if (e.Button == MouseButtons.Left)
            {
                this.Location = new Point(_iFormX + (iMouseX2 - _iMouseX), _iFormY + (iMouseY2 - _iMouseY));
            }
        }

        private void ExtendedInventory_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && (Math.Abs(e.X) > 262) && (Math.Abs(e.X) < 295) &&
                (Math.Abs(e.Y) > 2) && (Math.Abs(e.Y) <= 34))
            {
                Hide();
            }
        }

        private void ExtendedInventory_MouseDown(object sender, MouseEventArgs e)
        {
            _iFormX = this.Location.X;
            _iFormY = this.Location.Y;
            _iMouseX = MousePosition.X;
            _iMouseY = MousePosition.Y;
        }

        public void LoadInvBoxes()
        {
            _bitmap1 = LoadInvBoxes(InventoryFirstBox);
            _bitmap2 = LoadInvBoxes(InventorySecondBox);
            _bitmap3 = LoadInvBoxes(InventoryStoreBox);
        }

        public Bitmap LoadInvBoxes(PictureBox pictureBox)
        {
            var bitmap = new Bitmap(260, 132);
            Graphics gr = Graphics.FromImage(bitmap);
            Image newImage = Image.FromFile("image\\WH.png");

            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    Point ulCorner1 = new Point(j * 32 + 2, i * 32 + 2);
                    gr.DrawImage(newImage, ulCorner1);
                }
            }
            pictureBox.Image = bitmap;
            return bitmap;
        }

        public void ClearBitmap(Bitmap bitmap)
        {
            Graphics gr = Graphics.FromImage(bitmap);
            gr.Clear(Color.Black);
        }

        public void ReDrawInventory()
        {
            ClearBitmap(_bitmap1);
            ClearBitmap(_bitmap2);
            ClearBitmap(_bitmap3);

            LoadInvBoxes();

            InventoryItems?.Clear();

            InventoryItems = Items.LoadExpandedInventory(Account, CharacterName, 76, 76 + 32 * 3);

            foreach (var pair in InventoryItems)
            {
                DrawItem(pair.Key);
            }
        }

        public void LoadInventoryByName(string account, string name)
        {
            Account = account;
            CharacterName = name;

            ReDrawInventory();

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
            int y = item.ItemPosY * 32;
            int x = item.ItemPosX * 32;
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

            PictureBox pictureBox;
            ref Bitmap bitmap = ref _bitmap1;
            ref Bitmap bitmap2 = ref _bitmap1Copy;

            if (number >= 76 && number < 108)
            {
                InventoryItems[number].Type = 0;
                pictureBox = InventoryFirstBox;
                bitmap = ref _bitmap1;
                bitmap2 = ref _bitmap1Copy;
            }
            else if (number >= 108 && number < 140)
            {
                InventoryItems[number].Type = 1;
                pictureBox = InventorySecondBox;
                bitmap = ref _bitmap2;
                bitmap2 = ref _bitmap2Copy;
            }
            else
            {
                InventoryItems[number].Type = 2;
                pictureBox = InventoryStoreBox;
                bitmap = ref _bitmap3;
                bitmap2 = ref _bitmap3Copy;
            }

            Graphics gr = Graphics.FromImage(bitmap);
            Image newImage = Image.FromFile(image);
            var brush = new SolidBrush(Color.FromArgb(70, Color.FromArgb(0x94, 0x83, 0x1D)));
            var pen = new Pen(Color.FromArgb(255, Color.FromArgb(0x00, 0x7A, 0x49)));

            gr.FillRectangle(brush, x+2, y+2, width * 32, height * 32);
            gr.DrawImage(newImage, x+2, y+2, width * 32, height * 32);
            gr.DrawRectangle(pen, x+2, y+2, width * 32, height * 32);
            if (itemLevel > 0 && isSpecialItem == false)
            {
                Font drawFont = new Font("Arial", 10);
                SolidBrush drawBrush = new SolidBrush(Color.Yellow);
                gr.DrawString($"+{itemLevel}", drawFont, drawBrush, x+2, y+2);
            }

            pictureBox.Image = bitmap;
            bitmap2 = bitmap.Clone(new Rectangle(0, 0, bitmap.Width, bitmap.Height), bitmap.PixelFormat);
        }

        private void pictureBox_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (!ClickToImageLeft(sender, e))
                {
                    _itemEdit.ExpandedInventoryMakeItem(sender,e);
                }
            }
            else if (e.Button == MouseButtons.Right)
            {
                ClickToImageRight(sender, e);
            }
        }

        private void ClickToImageRight(object sender, MouseEventArgs e)
        {
            PictureBox pictureBox = (PictureBox)sender;
            int type = int.Parse(pictureBox.Tag.ToString());

            foreach (var pair in InventoryItems)
            {
                if (type != pair.Value.Type)
                    continue;

                Items.ItemInfo itemInfo = pair.Value;

                int itemX = (itemInfo.ItemPosX * 32 + 2);
                int itemMaxX = (itemInfo.ItemPosX * 32) + 2 +
                               (32 * itemInfo.ItemWidth);

                int itemY = (itemInfo.ItemPosY * 32 + 2);
                int itemMaxY = (itemInfo.ItemPosY * 32) + 2 +
                               (32 * itemInfo.ItemHeight);


                if ((Math.Abs(e.X) > itemX) && (Math.Abs(e.X) < itemMaxX) &&
                    (Math.Abs(e.Y) > itemY) && (Math.Abs(e.Y) < itemMaxY))
                {
                    DeleteItem(pair.Key);
                    return;
                }
            }
        }

        private bool ClickToImageLeft(object sender, MouseEventArgs e)
        {
            PictureBox pictureBox = (PictureBox) sender;

            int type = int.Parse(pictureBox.Tag.ToString());

            foreach (var pair in InventoryItems)
            {
 
                if (pair.Value.ItemHeight <= 0 || type != pair.Value.Type)
                {
                    continue;
                }

                if ((Math.Abs(e.X) > (pair.Value.ItemPosX * 32)+2) && (Math.Abs(e.X) < (pair.Value.ItemPosX * 32 + (32 * pair.Value.ItemWidth)) + 2) &&
                (Math.Abs(e.Y) > (pair.Value.ItemPosY * 32) + 2) && (Math.Abs(e.Y) < (pair.Value.ItemPosY * 32) + (32 * pair.Value.ItemHeight) + 2))
                {

                    foreach (var itemInfo in ItemEditor.ItemList)
                    {
                        if (itemInfo.Value.ItemIndex != pair.Value.ItemIndex ||
                            itemInfo.Value.ItemType != pair.Value.ItemType) continue;

                        _itemEdit.HarmOptNameCB.SelectedIndex = -1;
                        _itemEdit.HarmOptValueCB.SelectedIndex = -1;

                        int itemSkill = pair.Value.ItemSkill;
                        int itemDur = pair.Value.ItemDur;
                        int itemOption = pair.Value.ItemOption;
                        int ancient = pair.Value.ItemAncient;
                        int harmOption = pair.Value.ItemHarmonyOption;
                        int harmValue = pair.Value.ItemHarmonyValue;
                        int itemTyp = pair.Value.ItemType;

                        string[] sockets = pair.Value.ItemSocket;

                        int skill;
                        int luck;
                        int itemSkillx2;
                        int itemSkillx3;
                        int itemSkillx4;
                        int itemSkillx5;
                        int itemSkillx6;

                        //Skill
                        if (itemSkill < 128)
                        {
                            skill = 0;
                        }
                        else
                        {
                            skill = 1;
                            itemSkill -= 128;
                        }

                        // Уровень
                        var itemLevel = (itemSkill / 8);
                        itemSkill -= itemLevel * 8;

                        // Лак
                        if (itemSkill < 4)
                        {
                            luck = 0;
                        }
                        else
                        {
                            luck = 1;
                            itemSkill -= 4;
                        }


                        if (itemOption >= 64)
                        {
                            itemSkill += 4;
                            itemOption += -64;
                        }

                        if (itemOption < 32)
                        {
                            itemSkillx6 = 0;
                        }
                        else
                        {
                            itemSkillx6 = 1;
                            itemOption += -32;
                        }

                        if (itemOption < 16)
                        {
                            itemSkillx5 = 0;
                        }
                        else
                        {
                            itemSkillx5 = 1;
                            itemOption += -16;
                        }

                        if (itemOption < 8)
                        {
                            itemSkillx4 = 0;
                        }
                        else
                        {
                            itemSkillx4 = 1;
                            itemOption += -8;
                        }

                        if (itemOption < 4)
                        {
                            itemSkillx3 = 0;
                        }
                        else
                        {
                            itemSkillx3 = 1;
                            itemOption += -4;
                        }

                        if (itemOption < 2)
                        {
                            itemSkillx2 = 0;
                        }
                        else
                        {
                            itemSkillx2 = 1;
                            itemOption += -2;
                        }

                        var itemSkillx1 = itemOption < 1 ? 0 : 1;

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
                        Warehouse.SetItemLevel(itemLevel);
                        Warehouse.SetItemOpt(itemSkill);
                        _itemEdit.numericUpDown1.Value = itemDur;

                        _itemEdit.SetSocketsCB(itemTyp, sockets[0], sockets[1], sockets[2], sockets[3], sockets[4]);
                        _itemEdit.LuckSkill380CB(luck, skill, pair.Value.ItemOptionEx);

                        _itemEdit.CheckRadioButtons(pair.Value.ItemType, pair.Value.ItemIndex, itemSkillx1, itemSkillx2, itemSkillx3, itemSkillx4, itemSkillx5, itemSkillx6);
                        if (harmOption > 0)
                        {
                            _itemEdit.groupBox5.Enabled = true;
                            _itemEdit.SetHarmonyCB(itemTyp, harmOption, harmValue);
                        }
                        if (itemTyp >= 12)
                        {
                            _itemEdit.groupBox5.Enabled = false;
                        }

                        int itemIndex = itemInfo.Value.ItemType * 512 + itemInfo.Value.ItemIndex;

                        _itemEdit.DrawAncientByItemIndex(itemIndex, ancient);

                        ItemUpdateIndex = pair.Key;
                        return true;
                    }
                    break;
                }
            }
            return false;
        }

        public void DeleteItem(int index)
        {
            DialogResult dialogResult = MessageBox.Show(@"Are you sure you want to delete this item?", @"Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.No)
                return;

            UpdateItem(index, "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF");
        }

        public int GetItemCountByType(int type)
        {
            return InventoryItems.Count(pair => type == pair.Value.Type);
        }

        private void DrawToolTip(object sender, MouseEventArgs e)
        {
            PictureBox pictureBox = (PictureBox)sender;

            if (_bitmap1Copy != null && GetItemCountByType(int.Parse(InventoryFirstBox.Tag.ToString())) > 0)
                InventoryFirstBox.Image = _bitmap1Copy;
            if (_bitmap2Copy != null && GetItemCountByType(int.Parse(InventorySecondBox.Tag.ToString())) > 0)
                InventorySecondBox.Image = _bitmap2Copy;
            if (_bitmap3Copy != null && GetItemCountByType(int.Parse(InventoryStoreBox.Tag.ToString())) > 0)
                InventoryStoreBox.Image = _bitmap3Copy;

            ref Bitmap bitmap1 = ref _bitmap1;
            ref Bitmap bitmap2 = ref _bitmap1Copy;

            short type;

            if (pictureBox.Name == "InventoryFirstBox")
            {
                type = 0;
                bitmap1 = ref _bitmap1;
                bitmap2 = ref _bitmap1Copy;
            }
            else if (pictureBox.Name == "InventorySecondBox")
            {
                type = 1;
                bitmap1 = ref _bitmap2;
                bitmap2 = ref _bitmap2Copy;
            }
            else
            {
                type = 2;
                bitmap1 = ref _bitmap3;
                bitmap2 = ref _bitmap3Copy;
            }

            foreach (var pair in InventoryItems)
            {
                Items.ItemInfo itemInfo = pair.Value;

                int itemX = (itemInfo.ItemPosX * 32) + 2;
                int itemMaxX = (itemInfo.ItemPosX * 32) +
                               (32 * itemInfo.ItemWidth) + 2;

                int itemY = (itemInfo.ItemPosY * 32)+2;
                int itemMaxY = (itemInfo.ItemPosY * 32) +
                               (32 * itemInfo.ItemHeight) + 2;

                if ((Math.Abs(e.X) > itemX) && (Math.Abs(e.X) < itemMaxX) &&
                    (Math.Abs(e.Y) > itemY) && (Math.Abs(e.Y) < itemMaxY))
                {
                    if (type != pair.Value.Type)
                        continue;

                    bitmap1 = bitmap2.Clone(new Rectangle(0, 0, bitmap2.Width, bitmap2.Height), bitmap2.PixelFormat);
                    Graphics gr = Graphics.FromImage(bitmap1);
                    var pen = new Pen(Color.FromArgb(220, Color.FromArgb(167, 138, 0)), 2);
                    gr.DrawRectangle(pen, itemX, itemY,
                        itemMaxX - itemX, itemMaxY - itemY);
                    pictureBox.Image = bitmap1;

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
            }

            Tooltip?.Hide();
        }

        public int GetPosition(int x, int y, int type)
        {
            int slot = x + (y)*8;

            switch (type)
            {
                case 0:
                    slot += 76;
                    break;
                case 1:
                    slot += 108;
                    break;
                case 2:
                    slot += 204;
                    break;
            }

            return slot;
        }

        public void CreateItem(object sender, int x, int y, string itemCode)
        {
            int position = GetPosition(x/32, y/32, int.Parse(((PictureBox)sender).Tag.ToString()));

            UpdateItem(position, itemCode);
        }

        public void UpdateItem(int index, string itemCode)
        {
            DBLite.dbMu.Read($"select Inventory from Character where AccountID = '{Account}' and Name = '{CharacterName}'");
            DBLite.dbMu.Fetch();

            var myBytes = DBLite.dbMu.GetAsBinary("Inventory");

            DBLite.dbMu.Close();

            var updateArr = new byte[16];

            for (int i = 0; i < 16; i++)
            {
                updateArr[i] = Convert.ToByte(itemCode.Substring(i * 2, 2), 16);
            }

            Array.Copy(updateArr, 0, myBytes, index * 16, 16);
            var inventory = BitConverter.ToString(myBytes);
            inventory = inventory.Replace("-", "");

            DBLite.dbMu.Exec(
                $"update Character set Inventory = 0x{inventory} where AccountID = '{Account}' and Name = '{CharacterName}'");

            DBLite.dbMu.Close();

            ReDrawInventory();
        }

        public bool CheckCollision(int idItemBase, int index, MouseEventArgs e)
        {
            int itemX = (InventoryItems[index].ItemPosX * 32 + 2);

            int itemY = (InventoryItems[index].ItemPosY * 32 + 2);

            int cursorX = Math.Abs(e.X);
            int cursorY = Math.Abs(e.Y);
            cursorX -= cursorX % 32 - 2;
            cursorY -= cursorY % 32 - 2;

            Rectangle inventoryRect = new Rectangle(itemX, itemY, (32 * InventoryItems[index].ItemWidth), 
                (32 * InventoryItems[index].ItemHeight));

            Rectangle newItemRect = new Rectangle(cursorX, cursorY,
                ItemEditor.ItemList[idItemBase].ItemWidth * 32,
                ItemEditor.ItemList[idItemBase].ItemHeight * 32);

            return newItemRect.IntersectsWith(inventoryRect);
        }
    }
}
