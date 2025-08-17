using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LTPEditorNew.DatabaseTools
{
    public partial class CastleSiegeSettings : Form
    {
        public CastleSiegeSettings()
        {
            InitializeComponent();

            TimeDateTimePicker.CustomFormat = @"dd/MM/yyyy (HH:mm:ss)";

            DBLite.dbMu.Read("select * from MuCastle_DATA");
            DBLite.dbMu.Fetch();

            DateTime dt = DateTime.Parse(DBLite.dbMu.GetAsString("SIEGE_START_DATE"));

            string ownerGuild = DBLite.dbMu.GetAsString("OWNER_GUILD");

            MoneyNumericUpDown.Value = DBLite.dbMu.GetAsInteger("MONEY");

            RegistrationOpenCheckBox.Checked = !Convert.ToBoolean(DBLite.dbMu.GetAsInteger("SIEGE_GUILDLIST_SETTED"));

            DBLite.dbMu.Close();

            DBLite.dbMu.Read("select * from Guild");

            while (DBLite.dbMu.Fetch())
            {
                OwnerComboBox.Items.Add(DBLite.dbMu.GetAsString("G_Name"));
            }

            DBLite.dbMu.Close();

            OwnerComboBox.SelectedIndex = 0;

            for (int i = 0; i < OwnerComboBox.Items.Count; i++)
            {
                if (OwnerComboBox.Items[i].Equals(ownerGuild))
                    OwnerComboBox.SelectedIndex = i;
            }

            TimeDateTimePicker.Value = dt;
        }

        private void CastleSiegeSettings_Load(object sender, EventArgs e)
        {
            Owner.Hide();
        }

        private void CastleSiegeSettings_FormClosed(object sender, FormClosedEventArgs e)
        {
            Owner.Show();
        }
    }
}
