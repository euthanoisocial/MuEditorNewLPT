using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LTPEditorNew
{
    public partial class MyPictureBox : PictureBox
    {
        //private InventoryItems<int, Items.ItemInfo> _inventoryItemsInfo;
        //public bool IsMouseOver { get; set; } = false;
        //public int Index { get; set; } = -1;
        //public int SelectedItemIndex { get; set; } = -1;

        //public MyPictureBox()
        //{
        //    InitializeComponent();
        //    _inventoryItemsInfo = new InventoryItems<int, Items.ItemInfo>();

        //    this.MouseEnter += MouseEnterEvent;
        //    this.MouseLeave += MouseLeaveEvent;
        //    this.MouseMove += MouseMoveEvent;
        //}

        //public MyPictureBox(Image img, int x, int y, int width, int height)
        //{
        //    InitializeComponent();
        //}

        //public int GetItemInfoCount()
        //{
        //    return _inventoryItemsInfo.Count;
        //}

        //public void AddItemInfo(Items.ItemInfo item, int index)
        //{
        //    _inventoryItemsInfo.Add(index, item);
        //}

        //public KeyValuePair<int, Items.ItemInfo> GetItemInfo(int index)
        //{
        //    foreach (var info in _inventoryItemsInfo)
        //    {
        //        if (info.Key == index)
        //            return info;
        //    }

        //    return _inventoryItemsInfo.FirstOrDefault();
        //}

        //public KeyValuePair<int, Items.ItemInfo> GetItemInfo()
        //{
        //    return _inventoryItemsInfo.FirstOrDefault();
        //}

        //public InventoryItems<int, Items.ItemInfo> GetItemsInfo()
        //{
        //    return _inventoryItemsInfo;
        //}

        //public ref InventoryItems<int, Items.ItemInfo> GetItemsInfoRef()
        //{
        //    return ref _inventoryItemsInfo;
        //}

        //public void ClearItemInfo()
        //{
        //    _inventoryItemsInfo?.Clear();
        //}

        //public void SetDrawRect(int index, bool state)
        //{
        //    if (_inventoryItemsInfo.Count != 1)
        //    {
        //        _inventoryItemsInfo[index].needDrawRect = state;
        //    }
        //    else
        //    {
        //        _inventoryItemsInfo.FirstOrDefault().Value.needDrawRect = state;
        //    }
        //}

        //private void MouseEnterEvent(object sender, EventArgs e)
        //{
        //    Index = Convert.ToInt32(Tag.ToString());
        //    if (Index != -1 && _inventoryItemsInfo.Count > 0)
        //    {
        //        IsMouseOver = true;
        //        SelectedItemIndex = Index;

        //        SetDrawRect(SelectedItemIndex, false);
        //        _inventoryItemsInfo.NeedRedraw = true;
        //    }
        //}

        //private void MouseLeaveEvent(object sender, EventArgs e)
        //{
        //    IsMouseOver = false;
        //    SelectedItemIndex = -1;
        //    Inventory.Tooltip?.Hide();
        //}

        //private void MouseMoveEvent(object sender, MouseEventArgs e)
        //{
        //    if (Index != -1)
        //        return;

        //    foreach (var pair in _inventoryItemsInfo)
        //    {
        //        int itemX = (pair.Value.ItemPosX * 32);
        //        int itemMaxX = (pair.Value.ItemPosX * 32) + (32 * pair.Value.ItemWidth);

        //        int itemY = (pair.Value.ItemPosY * 32);
        //        int itemMaxY = (pair.Value.ItemPosY * 32) + (32 * pair.Value.ItemHeight);

        //        if (e.X > itemX && e.X < itemMaxX &&
        //            e.Y > itemY && e.Y < itemMaxY)
        //        {
        //            if (SelectedItemIndex == pair.Key)
        //                return;

        //            IsMouseOver = true;
        //            SelectedItemIndex = pair.Key;
        //            //LogWindow.SqlLog.LogAdd($"SetItemIndex: {SelectedItemIndex}");
        //            return;
        //        }
        //    }

        //    if (SelectedItemIndex != -1)
        //    {
        //        SetDrawRect(SelectedItemIndex, false);
        //        _inventoryItemsInfo.NeedRedraw = true;
        //    }

        //    IsMouseOver = false;
        //    SelectedItemIndex = -1;
        //}

    }
}
