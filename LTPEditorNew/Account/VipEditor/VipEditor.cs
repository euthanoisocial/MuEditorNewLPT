using System;
using System.Windows.Forms;

namespace LTPEditorNew
{
    public partial class VipEditor : Form
    {
        public VipEditor()
        {
            InitializeComponent();

            AccountLevelBox.Items.Add("None");
            AccountLevelBox.Items.Add("Silver");
            AccountLevelBox.Items.Add("Golden");
            AccountLevelBox.Items.Add("Platinum");

            VipTimePicker.CustomFormat = @"dd/MM/yyyy (HH:mm:ss)";

            FillAccBox();
        }

        public void FillAccBox()
        {
            comboBox1.Text = "";
            comboBox1.Items.Clear();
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

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            DBLite.dbMu.Read("select AccountLevel, AccountExpireDate from MEMB_INFO where memb___id = '" + comboBox1.Text + "'");
            DBLite.dbMu.Fetch();

            AccountLevelBox.SelectedIndex = DBLite.dbMu.GetAsInteger("AccountLevel");
            string ExpireDate = DBLite.dbMu.GetAsString("AccountExpireDate");

            int Day = int.Parse(ExpireDate.Substring(0,2));
            int Month = int.Parse(ExpireDate.Substring(3,2));
            int Year = int.Parse(ExpireDate.Substring(6, 4));

            int SpaceIndex = ExpireDate.IndexOf(" ", StringComparison.Ordinal);
            int ColonIndex = ExpireDate.IndexOf(":", StringComparison.Ordinal);


            int Hour = Int32.Parse(ExpireDate.Substring(SpaceIndex+1, ColonIndex-(SpaceIndex+1)));
            int Minute = Int32.Parse(ExpireDate.Substring(ColonIndex+1, 2));
           // int Hour = 0;

            DateTime AccTime = new DateTime(Year, Month, Day, Hour, Minute, 0);

            //MessageBox.Show(AccTime.ToString());

            VipTimePicker.Value = AccTime;

            //MessageBox.Show("Day = " + Day + " Month = " + Month + " Year = " + Year + " Hour " + Hour + " Min " + Minute);

            DBLite.dbMu.Close();
        }

        // bug update
        // update MEMB_INFO set AccountLevel = '1', AccountExpireDate = CONVERT(SMALLDATETIME, CONVERT(DATETIME, '27.07.2079 21:02:00',103)) where memb___id = 'creative'

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            bool result = DBLite.dbMu.Exec("update MEMB_INFO set AccountLevel = '" + AccountLevelBox.SelectedIndex + "', AccountExpireDate = CONVERT(SMALLDATETIME, CONVERT(DATETIME, '" + VipTimePicker.Value.ToString("MM/dd/yyyy H:mm") + "')) where memb___id = '" + comboBox1.Text + "'");

            if (result)
                MessageBox.Show(@"Successfully updated", @"Info",MessageBoxButtons.OK,MessageBoxIcon.Information);
            else
                MessageBox.Show(@"An error has occurred", @"Info",MessageBoxButtons.OK,MessageBoxIcon.Error);

            DBLite.dbMu.Close();
        }
    }
}
