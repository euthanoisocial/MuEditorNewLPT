using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Windows.Forms;

namespace LTPEditorNew
{
    public class Items
    {
        public struct WearItemsInfo
        {
            public WearItemsInfo(int x, int y, int h, int w)
            {
                X = x;
                Y = y;
                Width = w;
                Height = h;
            }
            public int X;
            public int Y;
            public int Width;
            public int Height;
        }

        public class ItemInfo
        {
            public int ItemIndex;
            public int ItemSkill;
            public int ItemDur;
            public string ItemSerial;
            public int ItemOption;
            public int ItemAncient;
            public int ItemHarmonyOption;
            public int ItemHarmonyValue;
            public int ItemOptionEx;
            public int ItemType;
            public int ItemPosX;
            public int ItemPosY;
            public int ItemHeight;
            public int ItemWidth;
            public string ItemHexCode;
            public string[] ItemSocket = new string[5];
            // ----
            public int Type;
            public int ItemSlot;
            public WearItemsInfo Wear;
            // ----
            public Image ToolTipImage;
        }

        public class SetItemType
        {
            public int Section;
            public int Type;
            public int[] OptionIndex = new int[2];
        }

        public struct ItemBase
        {
            public int ItemType;
            public string ItemTypeName;
            public ushort ItemIndex;
            public string ItemName;
            public int ItemWidth;
            public int ItemHeight;
            public int ItemSlot;
            public int ItemDurability;
            public int SkillId;

            public override string ToString()
            {
                return ItemName;
            }
        }

        public struct HarmonyInfo
        {
            public string Name;
            public int Option;
            public int Level;
            public string OptName;
        }

        public struct SocketsInfo
        {
            public string HexCode;
            public string OptName;
            public string OptType;
        }

        public struct SpecialItemInfo
        {
            public int Group;
            public int Index;
            public byte Level;
            public int Durability;
            public byte ExcellentOption;
            public string Name;
        }

        public class ItemTooltip
        {
            public string Text;
            public Brush Brush;
            public Brush BrushBg;
            public int Index;
            public FontStyle FontStyle;

            public ItemTooltip(Brush br, string Text)
            {
                Index = -1;
                Brush = br;
                BrushBg = null;
                this.Text = Text;
                FontStyle = FontStyle.Regular;
            }
            public ItemTooltip(int tooltipIndex, Brush br, string Text)
            {
                Index = tooltipIndex;
                Brush = br;
                BrushBg = null;
                this.Text = Text;
                FontStyle = FontStyle.Regular;
            }
            public ItemTooltip(Brush br, FontStyle fontStyle, string Text)
            {
                Index = -1;
                Brush = br;
                BrushBg = null;
                this.Text = Text;
                FontStyle = fontStyle;
            }
            public ItemTooltip(int Index, Brush br, Brush bg, string Text)
            {
                this.Index = Index;
                Brush = br;
                BrushBg = bg;
                this.Text = Text;
                FontStyle = FontStyle.Regular;
            }
        }

        public static List<ItemTooltip> MakeTooltipText(ItemInfo item)
        {
            var itemTooltip = new List<ItemTooltip>();

            foreach (var itemInfo in ItemEditor.ItemList)
            {
                if (itemInfo.Value.ItemIndex != item.ItemIndex ||
                    itemInfo.Value.ItemType != item.ItemType) continue;

                int ItemID = item.ItemIndex;
                int ItemSkill = item.ItemSkill;
                int ItemDur = item.ItemDur;
                string ItemSerial = item.ItemSerial;
                int ItemOption = item.ItemOption;
                int Ancient = item.ItemAncient;
                int HarmOption = item.ItemHarmonyOption;
                int HarmValue = item.ItemHarmonyValue;
                int ItemTyp = item.ItemType;
                string[] ExOptName;

                var Sockets = item.ItemSocket;

                var SocketText = new string[5];

                SocketText[0] = Warehouse.GetSocketOptionText(Sockets[0]);
                SocketText[1] = Warehouse.GetSocketOptionText(Sockets[1]);
                SocketText[2] = Warehouse.GetSocketOptionText(Sockets[2]);
                SocketText[3] = Warehouse.GetSocketOptionText(Sockets[3]);
                SocketText[4] = Warehouse.GetSocketOptionText(Sockets[4]);

                bool isLuck = false;

                var Skill = "";

                if (ItemSkill >= 128)
                {
                    string name = SkillsEditor.GetSkillNameByIndex(itemInfo.Value.SkillId);

                    if (!string.IsNullOrEmpty(name))
                        Skill = $"{name} Skill";

                    ItemSkill -= 128;
                }

                var ItemLevel = (ItemSkill / 8);
                ItemSkill -= ItemLevel * 8;

                if (ItemSkill >= 4)
                {
                    isLuck = true;
                    ItemSkill -= 4;
                }

                if (ItemOption >= 64)
                {
                    ItemSkill += 4;
                    ItemOption += -64;
                }

                bool isExcellent = ItemOption > 0;
                int excOption = ItemOption;

                var excl1 = (ItemOption & 1) != 0;
                var excl2 = (ItemOption & 2) != 0;
                var excl3 = (ItemOption & 4) != 0;
                var excl4 = (ItemOption & 8) != 0;
                var excl5 = (ItemOption & 16) != 0;
                var excl6 = (ItemOption & 32) != 0;

                if (ItemTyp >= 0 && ItemTyp <= 5)
                    ExOptName = ItemEditor.GetExOptionsName(0, 0);
                else if (ItemTyp >= 6 && ItemTyp <= 11)
                    ExOptName = ItemEditor.GetExOptionsName(0, 1);
                else if ((ItemTyp == 12 && ItemID == 3) || (ItemTyp == 12 && ItemID == 4) ||
                         (ItemTyp == 12 && ItemID == 5) || (ItemTyp == 12 && ItemID == 6) ||
                         (ItemTyp == 12 && ItemID == 42) || (ItemTyp == 12 && ItemID == 49) ||
                         (ItemTyp == 13 && ItemID == 30))
                    ExOptName = ItemEditor.GetExOptionsName(0, 2);
                else if (ItemTyp == 12 && ((ItemID >= 36 && ItemID <= 40) || ItemID == 43 || ItemID == 50))
                    ExOptName = ItemEditor.GetExOptionsName(0, 3);
                else if (ItemTyp == 12 && (ItemID >= 180 && ItemID <= 186))
                    ExOptName = ItemEditor.GetExOptionsName(0, 4);
                else if (ItemTyp == 12 && (ItemID >= 187 && ItemID <= 193))
                    ExOptName = ItemEditor.GetExOptionsName(0, 5);
                else ExOptName = ItemEditor.GetExOptionsName(0, 0);


                string Durability = $"Durability: [{ItemDur}/{GetItemDurability(GET_ITEM(ItemTyp, ItemID), ItemLevel, excOption, Ancient)}]";
                string Serial = $"Serial: {ItemSerial}";
                string ItemHex = $"ItemHex: {item.ItemHexCode}";

                string HarmOptionText = "";
                if (ItemTyp < 5)
                {
                    HarmOptionText = Warehouse.GetHarmOptTextPhysical(HarmOption, HarmValue);
                }
                else if (ItemTyp == 5)
                {
                    HarmOptionText = Warehouse.GetHarmOptTextMagical(HarmOption, HarmValue);
                }
                else if (ItemTyp > 5 && ItemTyp < 12)
                {
                    HarmOptionText = Warehouse.GetHarmOptTextDefense(HarmOption, HarmValue);
                }

                int itemIndex = itemInfo.Value.ItemType * 512 + itemInfo.Value.ItemIndex;

                string AncientText = "";

                if (Ancient > 0 && ItemEditor.SetItemTypeInfo.ContainsKey(itemIndex))
                {
                    var OptionIndex = ItemEditor.SetItemTypeInfo[itemIndex].OptionIndex;

                    try
                    {
                        AncientText = Ancient == 5 ? ItemEditor.SetItemOptionInfo[OptionIndex[0]] : ItemEditor.SetItemOptionInfo[OptionIndex[1]];

                        AncientText += " ";
                    }
                    catch (Exception)
                    {
                        int anc_Type = Ancient == 5 ? 1 : 2;
                        AncientText = $"Unknown Ancient ";
                        MessageBox.Show($"Unknown Ancient option.\n" +
                                        $"ItemIndex: ({itemInfo.Value.ItemType} : {itemInfo.Value.ItemIndex})\n" +
                                        $"AncientType: {anc_Type}\n" +
                                        $"OptionIndex: ({OptionIndex[0]} - {OptionIndex[1]})", "Error");
                    }

                }


                string itemName = ItemEditor.GetSpecialItemInfo(item);

                if (itemName == null)
                    itemName = itemInfo.Value.ItemName;
                else
                    ItemLevel = 0;

                string Title;
                if (ItemLevel > 0)
                {
                    Title = $"{AncientText}{itemName} +{ItemLevel}";
                }
                else
                {
                    Title = $"{AncientText}{itemName}";
                }

                string PvpOptionText = "";

                if (item.ItemOptionEx == 128)
                {
                    PvpOptionText = "PVP Options Available";
                }


                if (!string.IsNullOrEmpty(AncientText))
                {
                    itemTooltip.Add(new ItemTooltip(0, new SolidBrush(Color.FromArgb(255, 1, 223, 119)), Brushes.Blue, Title));
                }
                else if (isExcellent)
                {
                    itemTooltip.Add(new ItemTooltip(0, new SolidBrush(Color.FromArgb(255, 0, 225, 139)), Title));
                }
                else
                {
                    itemTooltip.Add(new ItemTooltip(0, new SolidBrush(Color.FromArgb(255, 255, 189, 25)), Title));
                }

                itemTooltip.Add(new ItemTooltip(Brushes.White, "\n"));

                if (ItemSkill > 0)
                {
                    itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), $"Additional defense +{ItemSkill * 4}"));
                }
                if (ItemDur > 1)
                    itemTooltip.Add(new ItemTooltip(Brushes.White, Durability));

                if (!string.IsNullOrEmpty(Skill))
                    itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), Skill));

                if (isLuck)
                {
                    itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), "Luck (success rate of Jewel of Soul +25%)"));
                    itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), "Luck (critical damage rate +5%)"));
                }

                if (itemTooltip[itemTooltip.Count - 1].Text != "\n")
                    itemTooltip.Add(new ItemTooltip(Brushes.White, "\n"));

                if (!string.IsNullOrEmpty(PvpOptionText))
                    itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), PvpOptionText));

                if (itemTooltip[itemTooltip.Count - 1].Text != "\n")
                    itemTooltip.Add(new ItemTooltip(Brushes.White, "\n"));

                if (isExcellent)
                {
                    itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 0, 225, 139)), "Excellent Options:"));
                    if (excl6 && !string.IsNullOrEmpty(ExOptName[5]))
                        itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), ExOptName[5]));
                    if (excl5 && !string.IsNullOrEmpty(ExOptName[4]))
                        itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), ExOptName[4]));
                    if (excl4 && !string.IsNullOrEmpty(ExOptName[3]))
                        itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), ExOptName[3]));
                    if (excl3 && !string.IsNullOrEmpty(ExOptName[2]))
                        itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), ExOptName[2]));
                    if (excl2 && !string.IsNullOrEmpty(ExOptName[1]))
                        itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), ExOptName[1]));
                    if (excl1 && !string.IsNullOrEmpty(ExOptName[0]))
                        itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), ExOptName[0]));
                }

                if (!string.IsNullOrEmpty(HarmOptionText))
                    itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 255, 189, 25)), HarmOptionText));

                if (!string.IsNullOrEmpty(SocketText[0]) || !string.IsNullOrEmpty(SocketText[1]) ||
                    !string.IsNullOrEmpty(SocketText[2]) || !string.IsNullOrEmpty(SocketText[3]) ||
                    !string.IsNullOrEmpty(SocketText[4]))
                {
                    itemTooltip.Add(new ItemTooltip(Brushes.White, "\n"));

                    itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 153, 102, 204)), "Socket item option info"));

                    if (!string.IsNullOrEmpty(SocketText[0]))
                        itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), SocketText[0]));
                    if (!string.IsNullOrEmpty(SocketText[1]))
                        itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), SocketText[1]));
                    if (!string.IsNullOrEmpty(SocketText[2]))
                        itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), SocketText[2]));
                    if (!string.IsNullOrEmpty(SocketText[3]))
                        itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), SocketText[3]));
                    if (!string.IsNullOrEmpty(SocketText[4]))
                        itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), SocketText[4]));
                }

                if (itemTooltip[itemTooltip.Count - 1].Text != "\n")
                    itemTooltip.Add(new ItemTooltip(Brushes.White, "\n"));

                itemTooltip.Add(new ItemTooltip(Brushes.White, Serial));
                //itemTooltip.Add(new ItemTooltip(Brushes.White, ItemHex));

                return itemTooltip;
            }

            return itemTooltip;
        }

        public static string DrawTooltip(ItemInfo item, List<ItemTooltip> itemTooltip,int a)
        {
            string tip = null;

            foreach (var itemInfo in ItemEditor.ItemList)
            {
                if (itemInfo.Value.ItemIndex != item.ItemIndex ||
                    itemInfo.Value.ItemType != item.ItemType) continue;

                int ItemID = item.ItemIndex;
                int ItemSkill = item.ItemSkill;
                int ItemDur = item.ItemDur;
                string ItemSerial = item.ItemSerial;
                int ItemOption = item.ItemOption;
                int Ancient = item.ItemAncient;
                int HarmOption = item.ItemHarmonyOption;
                int HarmValue = item.ItemHarmonyValue;
                int ItemTyp = item.ItemType;
                string[] ExOptName;

                var Sockets = item.ItemSocket;

                var SocketText = new string[5];

                SocketText[0] = Warehouse.GetSocketOptionText(Sockets[0]);
                SocketText[1] = Warehouse.GetSocketOptionText(Sockets[1]);
                SocketText[2] = Warehouse.GetSocketOptionText(Sockets[2]);
                SocketText[3] = Warehouse.GetSocketOptionText(Sockets[3]);
                SocketText[4] = Warehouse.GetSocketOptionText(Sockets[4]);

                bool isLuck = false;

                var Skill = "";

                if (ItemSkill >= 128)
                {
                    string name = SkillsEditor.GetSkillNameByIndex(itemInfo.Value.SkillId);

                    if (!string.IsNullOrEmpty(name))
                        Skill = $"{name} Skill";

                    ItemSkill -= 128;
                }

                var ItemLevel = (ItemSkill / 8);
                ItemSkill -= ItemLevel * 8;

                if (ItemSkill >= 4)
                {
                    isLuck = true;
                    ItemSkill -= 4;
                }

                if (ItemOption >= 64)
                {
                    ItemSkill += 4;
                    ItemOption += -64;
                }

                bool isExcellent = ItemOption > 0;
                int excOption = ItemOption;

                var excl1 = (ItemOption & 1) != 0;
                var excl2 = (ItemOption & 2) != 0;
                var excl3 = (ItemOption & 4) != 0;
                var excl4 = (ItemOption & 8) != 0;
                var excl5 = (ItemOption & 16) != 0;
                var excl6 = (ItemOption & 32) != 0;

                if (ItemTyp >= 0 && ItemTyp <= 5)
                    ExOptName = ItemEditor.GetExOptionsName(0, 0);
                else if (ItemTyp >= 6 && ItemTyp <= 11)
                    ExOptName = ItemEditor.GetExOptionsName(0, 1);
                else if ((ItemTyp == 12 && ItemID == 3) || (ItemTyp == 12 && ItemID == 4) ||
                         (ItemTyp == 12 && ItemID == 5) || (ItemTyp == 12 && ItemID == 6) ||
                         (ItemTyp == 12 && ItemID == 42) || (ItemTyp == 12 && ItemID == 49) ||
                         (ItemTyp == 13 && ItemID == 30))
                    ExOptName = ItemEditor.GetExOptionsName(0, 2);
                else if (ItemTyp == 12 && ((ItemID >= 36 && ItemID <= 40) || ItemID == 43 || ItemID == 50))
                    ExOptName = ItemEditor.GetExOptionsName(0, 3);
                else if (ItemTyp == 12 && (ItemID >= 180 && ItemID <= 186))
                    ExOptName = ItemEditor.GetExOptionsName(0, 4);
                else if (ItemTyp == 12 && (ItemID >= 187 && ItemID <= 193))
                    ExOptName = ItemEditor.GetExOptionsName(0, 5);
                else ExOptName = ItemEditor.GetExOptionsName(0, 0);


                string Durability = $"Durability: [{ItemDur}/{GetItemDurability(GET_ITEM(ItemTyp, ItemID), ItemLevel, excOption, Ancient)}]";
                string Serial = $"Serial: {ItemSerial}";
                string ItemHex = $"ItemHex: {item.ItemHexCode}";

                string HarmOptionText = "";
                if (ItemTyp < 5)
                {
                    HarmOptionText = Warehouse.GetHarmOptTextPhysical(HarmOption, HarmValue);
                }
                else if (ItemTyp == 5)
                {
                    HarmOptionText = Warehouse.GetHarmOptTextMagical(HarmOption, HarmValue);
                }
                else if (ItemTyp > 5 && ItemTyp < 12)
                {
                    HarmOptionText = Warehouse.GetHarmOptTextDefense(HarmOption, HarmValue);
                }

                int itemIndex = itemInfo.Value.ItemType * 512 + itemInfo.Value.ItemIndex;

                string AncientText = "";

                if (Ancient > 0 && ItemEditor.SetItemTypeInfo.ContainsKey(itemIndex))
                {
                    var OptionIndex = ItemEditor.SetItemTypeInfo[itemIndex].OptionIndex;

                    AncientText = Ancient == 5 ? ItemEditor.SetItemOptionInfo[OptionIndex[0]] : ItemEditor.SetItemOptionInfo[OptionIndex[1]];

                    AncientText += " ";
                }

                string itemName = ItemEditor.GetSpecialItemInfo(item);

                if (itemName == null)
                    itemName = itemInfo.Value.ItemName;
                else
                    ItemLevel = 0;

                string Title;
                if (ItemLevel > 0)
                {
                    Title = $"{AncientText}{itemName} +{ItemLevel}";
                }
                else
                {
                    Title = $"{AncientText}{itemName}";
                }

                string PvpOptionText = "";

                if (item.ItemOptionEx == 128)
                {
                    PvpOptionText = "PVP Options Available";
                }


                if (!string.IsNullOrEmpty(AncientText))
                {
                    itemTooltip.Add(new ItemTooltip(0, new SolidBrush(Color.FromArgb(255, 1, 223, 119)), Brushes.Blue, Title));
                }
                else if (isExcellent)
                {
                    itemTooltip.Add(new ItemTooltip(0, new SolidBrush(Color.FromArgb(255, 0, 225, 139)), Title));
                }
                else
                {
                    itemTooltip.Add(new ItemTooltip(0, new SolidBrush(Color.FromArgb(255, 255, 189, 25)), Title));
                }

                itemTooltip.Add(new ItemTooltip(Brushes.White, "\n"));

                if (ItemSkill > 0)
                {
                    itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), $"Additional defense +{ItemSkill * 4}"));
                }
                if (ItemDur > 1)
                    itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), Durability));

                if (!string.IsNullOrEmpty(Skill))
                    itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), Skill));

                if (isLuck)
                {
                    itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), "Luck (success rate of Jewel of Soul +25%)"));
                    itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), "Luck (critical damage rate +5%)"));
                }

                if (itemTooltip[itemTooltip.Count - 1].Text != "\n")
                    itemTooltip.Add(new ItemTooltip(Brushes.White, "\n"));

                if (!string.IsNullOrEmpty(PvpOptionText))
                    itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), PvpOptionText));

                if (isExcellent)
                {
                    itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 0, 225, 139)), FontStyle.Bold, "Excellent Options:"));
                    if (excl6)
                        itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), ExOptName[5]));
                    if (excl5)
                        itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), ExOptName[4]));
                    if (excl4)
                        itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), ExOptName[3]));
                    if (excl3)
                        itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), ExOptName[2]));
                    if (excl2)
                        itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), ExOptName[1]));
                    if (excl1)
                        itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), ExOptName[0]));
                }

                if (!string.IsNullOrEmpty(HarmOptionText))
                    itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 255, 189, 25)), FontStyle.Bold, HarmOptionText));

                if (!string.IsNullOrEmpty(SocketText[0]) || !string.IsNullOrEmpty(SocketText[1]) ||
                    !string.IsNullOrEmpty(SocketText[2]) || !string.IsNullOrEmpty(SocketText[3]) ||
                    !string.IsNullOrEmpty(SocketText[4]))
                {
                    itemTooltip.Add(new ItemTooltip(Brushes.White, "\n"));

                    itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 153, 102, 204)), FontStyle.Bold, "Socket item option info"));

                    if (!string.IsNullOrEmpty(SocketText[0]))
                        itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), SocketText[0]));
                    if (!string.IsNullOrEmpty(SocketText[1]))
                        itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), SocketText[1]));
                    if (!string.IsNullOrEmpty(SocketText[2]))
                        itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), SocketText[2]));
                    if (!string.IsNullOrEmpty(SocketText[3]))
                        itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), SocketText[3]));
                    if (!string.IsNullOrEmpty(SocketText[4]))
                        itemTooltip.Add(new ItemTooltip(new SolidBrush(Color.FromArgb(255, 66, 121, 183)), SocketText[4]));
                }

                if (itemTooltip[itemTooltip.Count - 1].Text != "\n")
                    itemTooltip.Add(new ItemTooltip(Brushes.White, "\n"));

                itemTooltip.Add(new ItemTooltip(Brushes.White, Serial));
                itemTooltip.Add(new ItemTooltip(Brushes.White, ItemHex));

                tip = Title;

                break;
            }

            return tip;
        }

        public static byte[] StringToByteArray(string hex)
        {
            return Enumerable.Range(0, hex.Length)
                .Where(x => x % 2 == 0)
                .Select(x => Convert.ToByte(hex.Substring(x, 2), 16))
                .ToArray();
        }

        public static Image MakeImage(int width, int height, List<ItemTooltip> tooltipList)
        {
            Image image = new Bitmap(width, height);
            Graphics graphics = Graphics.FromImage(image);

            var solidBrush = new SolidBrush(Color.FromArgb(208, Color.FromArgb(0x00, 0x00, 0x00)));
            graphics.FillRectangle(solidBrush, 0, 0, image.Width, image.Height);

            graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            using (var sf = new StringFormat(StringFormatFlags.NoClip | StringFormatFlags.NoWrap))
            {
                sf.LineAlignment = StringAlignment.Center;
                sf.Alignment = StringAlignment.Center;

                TextFormatFlags flags = TextFormatFlags.LeftAndRightPadding | TextFormatFlags.NoClipping |
                                        TextFormatFlags.HorizontalCenter/* | TextFormatFlags.VerticalCenter*/ | TextFormatFlags.SingleLine;

                int x = width / 2;
                int y = 15;

                foreach (var info in tooltipList)
                {
                    Font font = new Font("Consolas", 10.0f, FontStyle.Regular);

                    if (info.FontStyle != FontStyle.Regular)
                    {
                        font.Dispose();
                        font = new Font("Consolas", 10.0f, info.FontStyle);
                    }

                    Size length = TextRenderer.MeasureText(info.Text, font, Size.Empty, flags);
                    if (info.Index != 0)
                    {
                        if (info.Text.Length > 2)
                            y += length.Height;
                        else y += 7;
                    }

                    if (info.BrushBg != null)
                        graphics.FillRectangle(info.BrushBg, 5, y - length.Height / 2 + 1, width - 10, length.Height);

                    PointF p = new PointF(x, y);

                    graphics.DrawString(info.Text, font, info.Brush, p, sf);
                }
            }

            return image;
        }

        public static Size GetTooltipSize(List<ItemTooltip> tooltipList)
        {
            TextFormatFlags flags = TextFormatFlags.LeftAndRightPadding | TextFormatFlags.NoClipping |
                                    TextFormatFlags.HorizontalCenter/* | TextFormatFlags.VerticalCenter*/ | TextFormatFlags.SingleLine;
            int height = 0;
            Size length = new Size(0, 0);
            foreach (var info in tooltipList)
            {
                Font font = new Font("Consolas", 10.0f, FontStyle.Regular);

                if (info.FontStyle != FontStyle.Regular)
                {
                    font.Dispose();
                    font = new Font("Consolas", 10.0f, info.FontStyle);
                }

                Size l = TextRenderer.MeasureText(info.Text, font, Size.Empty, flags);
                if (info.Text.Length > 2)
                    height += l.Height;
                else height += 7;
                if (l.Width > length.Width)
                    length = TextRenderer.MeasureText(info.Text, font, Size.Empty, flags);
            }

            length.Height = height + 20;
            return length;
        }

        public static SortedDictionary<int, ItemInfo> LoadWarehouse(string accountId, int warehouseIndex)
        {
            if (warehouseIndex == 0)
            {
                DBLite.dbMu.Read("select Items from warehouse where AccountID = '" + accountId + "'");
            }
            else
            {
                DBLite.dbMu.Read("select Items from ExtWarehouse where AccountID = '" + accountId + $"' and Number = {warehouseIndex}");
            }

            DBLite.dbMu.Fetch();

            string warehouseResult = BitConverter.ToString(DBLite.dbMu.GetAsBinary("Items")).Replace("-", "");
            DBLite.dbMu.Close();

            var Items = new SortedDictionary<int, ItemInfo>();

            for (int slot = 0; slot < 240; slot++)
            {
                string ItemHex = warehouseResult.Substring(slot * 32, 32);

                if (ItemHex == "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF")
                {
                    continue;
                }

                string Sockets = ItemHex.Substring(22, 10);

                var itemBytes = StringToByteArray(ItemHex);

                int itemId = itemBytes[0] + ((itemBytes[7] & 0x80) * 2);

                ItemInfo itemInfo = new ItemInfo
                {
                    ItemIndex = itemId,
                    ItemSkill = Convert.ToInt32(ItemHex.Substring(2, 2), 16),
                    ItemDur = Convert.ToInt32(ItemHex.Substring(4, 2), 16),
                    ItemSerial = ItemHex.Substring(6, 8),
                    ItemOption = Convert.ToInt32(ItemHex.Substring(14, 2), 16),
                    ItemAncient = Convert.ToInt32(ItemHex.Substring(16, 2), 16),
                    ItemType = Convert.ToInt32(ItemHex.Substring(18, 2), 16) / 16,
                    ItemHarmonyOption = Convert.ToInt32(ItemHex.Substring(20, 1), 16),
                    ItemHarmonyValue = Convert.ToInt32(ItemHex.Substring(21, 1), 16),
                    ItemHexCode = ItemHex,
                    ItemOptionEx = (Convert.ToInt32(ItemHex.Substring(18, 2), 16) & 8) * 16,
                    ItemSocket =
                    {
                        [0] = Sockets.Substring(0, 2),
                        [1] = Sockets.Substring(2, 2),
                        [2] = Sockets.Substring(4, 2),
                        [3] = Sockets.Substring(6, 2),
                        [4] = Sockets.Substring(8, 2)
                    }
                };

                if (slot >= 120)
                {
                    itemInfo.ItemPosX = GetPosX(slot-120);
                    itemInfo.ItemPosY = GetPosY(slot-120);
                }
                else
                {
                    itemInfo.ItemPosX = GetPosX(slot);
                    itemInfo.ItemPosY = GetPosY(slot);
                }

                int itemIndex = itemInfo.ItemType * 512 + itemInfo.ItemIndex;

                if (!ItemEditor.ItemList.ContainsKey(itemIndex))
                {
                    MessageBox.Show($@"Item [{itemInfo.ItemType}-{itemInfo.ItemIndex}] in slot: ({slot}) missing in Item.txt", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    continue;
                }

                itemInfo.ItemHeight = ItemEditor.ItemList[itemIndex].ItemHeight;
                itemInfo.ItemWidth = ItemEditor.ItemList[itemIndex].ItemWidth;
                itemInfo.ItemSlot = ItemEditor.ItemList[itemIndex].ItemSlot;

                var itemTooltip = MakeTooltipText(itemInfo);

                var size = GetTooltipSize(itemTooltip);

                itemInfo.ToolTipImage = MakeImage(size.Width, size.Height, itemTooltip);

                Items.Add(slot, itemInfo);
            }

            return Items;
        }

        // ReSharper disable once RedundantAssignment
        public static SortedDictionary<int, ItemInfo> LoadInventory(string accountId, string name, ref int money)
        {
            int equip_count = 12;
            int item_size = 32;

            if (Properties.Settings.Default.ItemSize == 1)
            {
                equip_count = 12;
                item_size = 64;
            }

            const int itemCount = 64;

            DBLite.dbMu.Read($"select * from Character where AccountID = '{accountId}' and Name = '{name}'");
            DBLite.dbMu.Fetch();

            money = DBLite.dbMu.GetAsInteger("Money");
            string inventoryResult = BitConverter.ToString(DBLite.dbMu.GetAsBinary("Inventory")).Replace("-", "");
            DBLite.dbMu.Close();

            var Items = new SortedDictionary<int, ItemInfo>();

            for (int slot = 0; slot < itemCount + equip_count; slot++)
            {

                if(equip_count == 12 && (slot == 12 || slot == 13))
                    continue;

                string ItemHex = inventoryResult.Substring(slot * item_size, item_size);

                if (ItemHex == string.Concat(Enumerable.Range(0, item_size).Select(i => "F")))
                {
                    continue;
                }

                string Sockets = ItemHex.Substring(22, 10);

                var itemBytes = StringToByteArray(ItemHex);

                int itemId = itemBytes[0] + ((itemBytes[7] & 128) * 2);

                ItemInfo itemInfo = new ItemInfo
                {
                    ItemIndex = itemId,
                    ItemSkill = Convert.ToInt32(ItemHex.Substring(2, 2), 16),
                    ItemDur = Convert.ToInt32(ItemHex.Substring(4, 2), 16),
                    ItemSerial = ItemHex.Substring(6, 8),
                    ItemOption = Convert.ToInt32(ItemHex.Substring(14, 2), 16),
                    ItemAncient = Convert.ToInt32(ItemHex.Substring(16, 2), 16),
                    ItemType = Convert.ToInt32(ItemHex.Substring(18, 2), 16) / 16,
                    ItemOptionEx = (Convert.ToInt32(ItemHex.Substring(18, 2), 16) & 8) * 16,
                    ItemHarmonyOption = Convert.ToInt32(ItemHex.Substring(20, 1), 16),
                    ItemHarmonyValue = Convert.ToInt32(ItemHex.Substring(21, 1), 16),
                    ItemHexCode = ItemHex,
                    ItemSocket =
                    {
                        [0] = Sockets.Substring(0, 2),
                        [1] = Sockets.Substring(2, 2),
                        [2] = Sockets.Substring(4, 2),
                        [3] = Sockets.Substring(6, 2),
                        [4] = Sockets.Substring(8, 2)
                    },
                    ItemPosX = GetPosX(slot - 12),
                    ItemPosY = GetPosY(slot - 12),
                    Type = slot < equip_count ? 0 : 1
                };

                int itemIndex = itemInfo.ItemType * 512 + itemInfo.ItemIndex;

                if (!ItemEditor.ItemList.ContainsKey(itemIndex))
                {
                    MessageBox.Show($@"Item [{itemInfo.ItemType}-{itemInfo.ItemIndex}] in slot: ({slot}) missing in Item.txt", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    continue;
                }

                itemInfo.ItemHeight = ItemEditor.ItemList[itemIndex].ItemHeight;
                itemInfo.ItemWidth = ItemEditor.ItemList[itemIndex].ItemWidth;
                itemInfo.ItemSlot = ItemEditor.ItemList[itemIndex].ItemSlot;

                if (slot < equip_count)
                {
                    itemInfo.Wear = Inventory.WearInfo[slot];
                }

                var itemTooltip = MakeTooltipText(itemInfo);

                var size = GetTooltipSize(itemTooltip);

                itemInfo.ToolTipImage = MakeImage(size.Width, size.Height, itemTooltip);

                bool add = false;

                if (slot >= 14)
                    add = true;

                Items.Add(add ? slot-2 : slot, itemInfo);
            }

            return Items;
        }

        public static SortedDictionary<int, ItemInfo> LoadExpandedInventory(string accountId, string name, int startIndex, int endIndex)
        {
            //const int startIndex = 76;

            DBLite.dbMu.Read($"select * from Character where AccountID = '{accountId}' and Name = '{name}'");
            DBLite.dbMu.Fetch();

            string inventoryResult = BitConverter.ToString(DBLite.dbMu.GetAsBinary("Inventory")).Replace("-", "");
            DBLite.dbMu.Close();

            var Items = new SortedDictionary<int, ItemInfo>();

            for (int slot = startIndex; slot < endIndex; slot++)
            {
                string ItemHex = inventoryResult.Substring(slot * 32, 32);

                if (ItemHex == "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF")
                {
                    continue;
                }

                string Sockets = ItemHex.Substring(22, 10);

                var itemBytes = StringToByteArray(ItemHex);

                int itemId = itemBytes[0] + ((itemBytes[7] & 128) * 2);

                ItemInfo itemInfo = new ItemInfo
                {
                    ItemIndex = itemId,
                    ItemSkill = Convert.ToInt32(ItemHex.Substring(2, 2), 16),
                    ItemDur = Convert.ToInt32(ItemHex.Substring(4, 2), 16),
                    ItemSerial = ItemHex.Substring(6, 8),
                    ItemOption = Convert.ToInt32(ItemHex.Substring(14, 2), 16),
                    ItemAncient = Convert.ToInt32(ItemHex.Substring(16, 2), 16),
                    ItemType = Convert.ToInt32(ItemHex.Substring(18, 2), 16) / 16,
                    ItemOptionEx = (Convert.ToInt32(ItemHex.Substring(18, 2), 16) & 8) * 16,
                    ItemHarmonyOption = Convert.ToInt32(ItemHex.Substring(20, 1), 16),
                    ItemHarmonyValue = Convert.ToInt32(ItemHex.Substring(21, 1), 16),
                    ItemHexCode = ItemHex,
                    ItemSocket =
                    {
                        [0] = Sockets.Substring(0, 2),
                        [1] = Sockets.Substring(2, 2),
                        [2] = Sockets.Substring(4, 2),
                        [3] = Sockets.Substring(6, 2),
                        [4] = Sockets.Substring(8, 2)
                    },
                    ItemPosX = GetPosX(slot- startIndex),
                    ItemPosY = GetPosY((slot- startIndex)%32),
                };

                int itemIndex = itemInfo.ItemType * 512 + itemInfo.ItemIndex;

                if (!ItemEditor.ItemList.ContainsKey(itemIndex))
                {
                    MessageBox.Show($@"Item [{itemInfo.ItemType}-{itemInfo.ItemIndex}] in slot: ({slot}) missing in Item.txt","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                    continue;
                }

                itemInfo.ItemHeight = ItemEditor.ItemList[itemIndex].ItemHeight;
                itemInfo.ItemWidth = ItemEditor.ItemList[itemIndex].ItemWidth;
                itemInfo.ItemSlot = ItemEditor.ItemList[itemIndex].ItemSlot;

                var itemTooltip = MakeTooltipText(itemInfo);

                var size = GetTooltipSize(itemTooltip);

                itemInfo.ToolTipImage = MakeImage(size.Width, size.Height, itemTooltip);

                Items.Add(slot, itemInfo);
            }

            return Items;
        }

        public static int GET_ITEM(int a, int b)
        {
            return a * 512 + b;
        }

        public string GetSerial()
        {
            DBLite.dbMu.Read("EXEC WZ_GetItemSerial");
            DBLite.dbMu.Fetch();

            var Value = DBLite.dbMu.GetAsInteger(0);

            DBLite.dbMu.Close();
            string NewValue = Value.ToString("X");
            for (int i = NewValue.Length; i < 8; i++)
            {
                NewValue = NewValue.Insert(0, "F");
            }

            return NewValue;
        }

        public static int GetItemDurability(int index, int level, int NewOption, int SetOption)
        {
            ItemBase ItemInfo = ItemEditor.ItemList[index];

            if (index == GET_ITEM(12, 144) || index == GET_ITEM(12, 146))
            {
                return ItemInfo.ItemDurability;
            }

            if (index == GET_ITEM(14, 21) || index == GET_ITEM(14, 29) || index == GET_ITEM(14, 100) || index == GET_ITEM(14, 215)) // Rena,Symbol of Kundun,Lucky Coin,Card Piece
            {
                return 1;
            }

            if (index == GET_ITEM(13, 18) || index == GET_ITEM(13, 29) || index == GET_ITEM(13, 51) || index == GET_ITEM(14, 19) || index == GET_ITEM(14, 102) || index == GET_ITEM(14, 109) || index == GET_ITEM(14, 110)) // Invisibility Cloak,Armor of Guardsman,Scroll of Blood,Devil's Invitation,Gaion's Order,Complete Secromicon,Sign of Dimensions
            {
                return 1;
            }

            int dur;

            if (level >= 5)
            {
                if (level == 10)
                {
                    dur = ItemInfo.ItemDurability + ((level * 2) - 3);
                }
                else if (level == 11)
                {
                    dur = ItemInfo.ItemDurability + ((level * 2) - 1);
                }
                else if (level == 12)
                {
                    dur = ItemInfo.ItemDurability + ((level * 2) + 2);
                }
                else if (level == 13)
                {
                    dur = ItemInfo.ItemDurability + ((level * 2) + 6);
                }
                else if (level == 14)
                {
                    dur = ItemInfo.ItemDurability + ((level * 2) + 11);
                }
                else if (level == 15)
                {
                    dur = ItemInfo.ItemDurability + ((level * 2) + 17);
                }
                else
                {
                    dur = ItemInfo.ItemDurability + ((level * 2) - 4);
                }
            }
            else
            {
                dur = ItemInfo.ItemDurability + level;
            }

            if (index != GET_ITEM(0, 19) && index != GET_ITEM(2, 13) && index != GET_ITEM(4, 18) && index != GET_ITEM(5, 10) && index != GET_ITEM(5, 36) && ItemInfo.ItemSlot != 7) // Sword of Archangel,Scepter of Archangel,Crossbow of Archangel,Staff of Archangel,Stick of Archangel
            {
                if (SetOption != 0)
                {
                    dur += 20;
                }
                else if (NewOption != 0)
                {
                    dur += 15;
                }
            }

            return ((dur > 255) ? 255 : dur);
        }

        public static int GetPosX(int number)
        {
            return number % 8;
        }

        public static int GetPosY(int number)
        {
            return number / 8;
        }

        public string HexFormat(string Value)
        {
            return Value.Length == 1 ? Value.Insert(0, "0") : Value;
        }
    }
}
