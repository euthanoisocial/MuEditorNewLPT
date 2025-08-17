using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LTPEditorNew
{
    public partial class Tools : Form
    {
        public Tools()
        {
            InitializeComponent();
        }

        private void dbConverterBtn_Click(object sender, EventArgs e)
        {
            DatabaseTools.DbConverter dbConverter = new DatabaseTools.DbConverter();
            dbConverter.Show(this);
        }

        private void dbClearBtn_Click(object sender, EventArgs e)
        {
            DatabaseTools.DatabaseClear dbClear = new DatabaseTools.DatabaseClear();
            dbClear.Show(this);
        }

        private void Tools_FormClosed(object sender, FormClosedEventArgs e)
        {
            Owner.Show();
        }

        private void Tools_Load(object sender, EventArgs e)
        {
            Owner.Hide();
        }
    }
}
