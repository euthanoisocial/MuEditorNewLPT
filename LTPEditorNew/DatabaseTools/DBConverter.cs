using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace LTPEditorNew.DatabaseTools
{
    public partial class DbConverter : Form
    {
        public DbConverter()
        {
            InitializeComponent();
            checkBox1.Checked = true;
        }

        public class ExtWarehouseData
        {
            public string Account { get; set; }
            public int Number { get; set; }

        };

        public class CharactersItemData
        {
            public string Account { get; set; }
            public string CharacterName { get; set; }
            //public string Inventory { get; set; }

        };

        private const int WarehouseSize = 7680;
        private const int InventoryBaseSize = 3776;
        private const int InventorySize = 7552;
        private const int InventorySizeEarrings = 7616;

        void ConvertExtWarehouses()
        {
            DBLite.dbMu.Read("select COL_LENGTH ( 'ExtWarehouse' , 'Items' ) as 'length'");
            DBLite.dbMu.Fetch();
            int warehouseLength = DBLite.dbMu.GetAsInteger(0);
            DBLite.dbMu.Close();

            if (warehouseLength == WarehouseSize)
            {
                MessageBox.Show(@"Your ExtWarehouses are already converted!");
                return;
            }

            DBLite.dbMu.Exec("exec sp_rename 'ExtWarehouse.Items', 'Items_old', 'COLUMN';  ");
            DBLite.dbMu.Close();
            DBLite.dbMu.Exec($"alter table ExtWarehouse add Items varbinary({WarehouseSize})");
            DBLite.dbMu.Close();

            DBLite.dbMu.Read("select AccountID, Number from ExtWarehouse");

            List<ExtWarehouseData> accounts = new List<ExtWarehouseData>();

            while (DBLite.dbMu.Fetch())
            {
                accounts.Add(new ExtWarehouseData()
                {
                    Account = DBLite.dbMu.GetAsString("AccountID"),
                    Number = DBLite.dbMu.GetAsInteger("Number")
                });
            }

            DBLite.dbMu.Close();

            foreach (var value in accounts)
            {
                DBLite.dbMu.Read($"select Items_old from ExtWarehouse where AccountID='{value.Account}' and Number={value.Number}");
                DBLite.dbMu.Fetch();
                string ware = (BitConverter.ToString(DBLite.dbMu.GetAsBinary("Items_old")).Replace("-", ""));

                string newWare = null;

                for (int i = 0; i < 240; i++)
                {
                    newWare += ware.Substring((i * 32), 32) + "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF";

                }
                DBLite.dbMu.Close();
                //MessageBox.Show(newWare);
                DBLite.dbMu.Exec($"update ExtWarehouse set Items=0x{newWare} where AccountID = '{value.Account}' and Number = {value.Number}");
                LogWindow.SqlLog.LogAdd($"ExcWarehouse number {value.Number} items successfully converted for ({value.Account}) account");
                DBLite.dbMu.Close();

                if (!checkBox1.Checked)
                {
                    DBLite.dbMu.Exec("alter table dbo.ExtWarehouse drop column Items_old");
                    DBLite.dbMu.Close();
                }

                MessageBox.Show("Successfully converted.");
            }
        }

        void ConvertWarehouseItems()
        {
            DBLite.dbMu.Read("select COL_LENGTH ( 'warehouse' , 'Items' ) as 'length'");
            DBLite.dbMu.Fetch();
            int warehouseLength = DBLite.dbMu.GetAsInteger(0);
            DBLite.dbMu.Close();

            if (warehouseLength == WarehouseSize)
            {
                MessageBox.Show(@"Your warehouses are already converted!");
                return;
            }

            DBLite.dbMu.Exec("exec sp_rename 'warehouse.Items', 'Items_old', 'COLUMN';  ");
            DBLite.dbMu.Close();
            DBLite.dbMu.Exec($"alter table warehouse add Items varbinary({WarehouseSize})");
            DBLite.dbMu.Close();

            DBLite.dbMu.Read("select AccountID from warehouse");

            List<string> accounts = new List<string>();

            while (DBLite.dbMu.Fetch())
            {
                accounts.Add(DBLite.dbMu.GetAsString("AccountID"));
            }

            DBLite.dbMu.Close();

            foreach (var account in accounts)
            {
                DBLite.dbMu.Read($"select Items_old from warehouse where AccountID='{account}'");
                DBLite.dbMu.Fetch();
                string ware = (BitConverter.ToString(DBLite.dbMu.GetAsBinary("Items_old")).Replace("-", ""));

                string newWare = null;

                for (int i = 0; i < 240; i++)
                {
                    newWare += ware.Substring((i * 32), 32) + "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF";

                }
                DBLite.dbMu.Close();
                DBLite.dbMu.Exec($"update warehouse set Items=0x{newWare} where AccountID = '{account}'");
                LogWindow.SqlLog.LogAdd($"Warehouse items successfully converted for ({account}) account");
                DBLite.dbMu.Close();
            }

            if (!checkBox1.Checked)
            {
                DBLite.dbMu.Exec("alter table dbo.warehouse drop column Items_old");
                DBLite.dbMu.Close();
            }

            MessageBox.Show("Successfully converted.");
        }

        void ConvertInventoryItems()
        {
            DBLite.dbMu.Read("select COL_LENGTH ( 'Character' , 'Inventory' ) as 'length'");
            DBLite.dbMu.Fetch();
            int inventoryLength = DBLite.dbMu.GetAsInteger(0);
            DBLite.dbMu.Close();

            if (inventoryLength == InventorySize)
            {
                MessageBox.Show(@"Your inventory are already converted!");
                return;
            }

            DBLite.dbMu.Exec("exec sp_rename 'Character.Inventory', 'Inventory_old', 'COLUMN';  ");
            DBLite.dbMu.Close();
            DBLite.dbMu.Exec($"alter table Character add Inventory varbinary({InventorySize})");
            DBLite.dbMu.Close();

            DBLite.dbMu.Read("select AccountID, Name from Character");

            List<CharactersItemData> CharList = new List<CharactersItemData>();

            while (DBLite.dbMu.Fetch())
            {
                CharList.Add(new CharactersItemData()
                {
                    Account = DBLite.dbMu.GetAsString("AccountID"),
                    CharacterName =DBLite.dbMu.GetAsString("Name")
                });
            }

            DBLite.dbMu.Close();

            foreach (var info in CharList)
            {
                DBLite.dbMu.Read($"select Inventory_old from Character where AccountID='{info.Account}' and Name='{info.CharacterName}'");
                DBLite.dbMu.Fetch();
                string ware = (BitConverter.ToString(DBLite.dbMu.GetAsBinary("Inventory_old")).Replace("-", ""));

                string newWare = null;

                for (int i = 0; i < 236; i++)
                {
                    newWare += ware.Substring((i * 32), 32) + "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF";

                }
                DBLite.dbMu.Close();
                DBLite.dbMu.Exec($"update Character set Inventory=0x{newWare} where AccountID = '{info.Account}' and Name='{info.CharacterName}'");
                LogWindow.SqlLog.LogAdd($"Inventory items successfully converted for account:{info.Account},Name:{info.CharacterName}");
                DBLite.dbMu.Close();
            }

            if (!checkBox1.Checked)
            {
                DBLite.dbMu.Exec("alter table dbo.Character drop column Inventory_old");
                DBLite.dbMu.Close();
            }

            MessageBox.Show("Successfully converted.");
        }

        void InventoryAddEarrings()
        {
            DBLite.dbMu.Read("select COL_LENGTH ( 'Character' , 'Inventory' ) as 'length'");
            DBLite.dbMu.Fetch();
            int inventoryLength = DBLite.dbMu.GetAsInteger(0);
            DBLite.dbMu.Close();

            if (inventoryLength == InventoryBaseSize)
            {
                MessageBox.Show(@"First convert inventory to 32 bit!");
                return;
            }

            if (inventoryLength == InventorySizeEarrings)
            {
                MessageBox.Show(@"Your inventory are already converted!");
                return;
            }

            DBLite.dbMu.Exec("exec sp_rename 'Character.Inventory', 'Inventory_old32bit', 'COLUMN';  ");
            DBLite.dbMu.Close();
            DBLite.dbMu.Exec($"alter table Character add Inventory varbinary({InventorySizeEarrings})");
            DBLite.dbMu.Close();

            DBLite.dbMu.Read("select AccountID, Name from Character");

            List<CharactersItemData> CharList = new List<CharactersItemData>();

            while (DBLite.dbMu.Fetch())
            {
                CharList.Add(new CharactersItemData()
                {
                    Account = DBLite.dbMu.GetAsString("AccountID"),
                    CharacterName = DBLite.dbMu.GetAsString("Name")
                });
            }

            DBLite.dbMu.Close();

            foreach (var info in CharList)
            {
                DBLite.dbMu.Read($"select Inventory_old32bit from Character where AccountID='{info.Account}' and Name='{info.CharacterName}'");
                DBLite.dbMu.Fetch();

                byte[] bin = DBLite.dbMu.GetAsBinary("Inventory_old32bit");

                if (bin == null)
                {
                    DBLite.dbMu.Close();
                    continue;
                }

                string ware = (BitConverter.ToString(bin).Replace("-", ""));

                //string newWare = null;

                //for (int i = 0; i < 236; i++)
                //{
                //    newWare += ware.Substring((i * 32), 32) + "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF";
                //}

                string newWare = ware.Insert(64 * 12,
                    "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF");

                DBLite.dbMu.Close();
                DBLite.dbMu.Exec($"update Character set Inventory=0x{newWare} where AccountID = '{info.Account}' and Name='{info.CharacterName}'");
                LogWindow.SqlLog.LogAdd($"Inventory items successfully converted for account:{info.Account},Name:{info.CharacterName}");
                DBLite.dbMu.Close();
            }

            if (!checkBox1.Checked)
            {
                DBLite.dbMu.Exec("alter table dbo.Character drop column Inventory_old32bit");
                DBLite.dbMu.Close();
            }

            MessageBox.Show("Successfully converted.");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.ConvertWarehouseItems();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.ConvertExtWarehouses();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.ConvertInventoryItems();
        }

        private void DbConverter_Load(object sender, EventArgs e)
        {
            Owner.Hide();
        }

        private void DbConverter_FormClosed(object sender, FormClosedEventArgs e)
        {
            Owner.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.InventoryAddEarrings();
        }
    }
}
