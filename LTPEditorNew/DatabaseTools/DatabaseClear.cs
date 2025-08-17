using System;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace LTPEditorNew.DatabaseTools
{
    public partial class DatabaseClear : Form
    {
        //public static List<ClearDatabaseData> DatabaseData = new List<ClearDatabaseData>();
        public DatabaseClear()
        {
            InitializeComponent();

            LoadColumnList("Data//ClearDatabase.xml");
        }

        public void LoadColumnList(string path)
        {
            //DatabaseData.Clear();
            checkedListBox1.Items.Clear();

            XDocument doc = XDocument.Load(path);
            if (doc.Root == null) return;
            foreach (XElement el in doc.Root.Elements())
            {
                bool state = Convert.ToBoolean(Convert.ToInt32(el.Attribute("State")?.Value));
                string name = Convert.ToString(el.Attribute("Name")?.Value);
                string query = Convert.ToString(el.Attribute("Query")?.Value);

                ClearDatabaseData info = new ClearDatabaseData(name,query,state);

                checkedListBox1.Items.Add(info, info.State);

                //DatabaseData.Add(info);
            }

            //foreach (var info in DatabaseData)
            //{
            //    checkedListBox1.Items.Add(info, info.State);
            //}
        }

        private void DatabaseClear_Load(object sender, EventArgs e)
        {
            Owner.Hide();
        }

        private void DatabaseClear_FormClosed(object sender, FormClosedEventArgs e)
        {
            Owner.Show();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            ClearDatabaseData info = new ClearDatabaseData(nameTextBox.Text, queryTextBox.Text, stateCheckBox.Checked);
            checkedListBox1.Items.Add(info, info.State);
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show(
                $@"Are you sure you want to delete query with name '{
                    ((ClearDatabaseData)checkedListBox1.Items[checkedListBox1.SelectedIndex]).Name}'?", 
                    @"Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.No)
            {
                return;
            }

            checkedListBox1.Items.RemoveAt(checkedListBox1.SelectedIndex);
        }

        private void LoadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string filePath = "";
            OpenFileDialog ofd = new OpenFileDialog()
            {
                Filter = @"XML files(*.xml)|*.xml",
                InitialDirectory = Application.StartupPath + "\\" + "Data"
            };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                filePath = ofd.FileName;
            }

            LoadColumnList(filePath);
        }

        private void SaveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string filePath = "";
            SaveFileDialog sfd = new SaveFileDialog()
            {
                Filter = @"XML files(*.xml)|*.xml",
                InitialDirectory = Application.StartupPath + "\\" + "Data"
            };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                filePath = sfd.FileName;
            }

            XDocument document = new XDocument(
                new XDeclaration("0.1", "utf-8", "false"),
                new XElement("ClearDatabase")
            );

            foreach (ClearDatabaseData info in checkedListBox1.Items)
            {
                var element = new XElement("Data", new XAttribute("State",Convert.ToInt32(info.State)),
                    new XAttribute("Name", info.Name), new XAttribute("Query", info.Query));
                document.Element("ClearDatabase")?.Add(element);
            }

            document.Save(filePath);
        }

        private void SelectAllButton_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                checkedListBox1.SetItemChecked(i,true);
            }
        }

        private void UnselectAllButton_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                checkedListBox1.SetItemChecked(i, false);
            }
        }

        private void CheckedListBox1_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            var info = (ClearDatabaseData) checkedListBox1.Items[e.Index];
            bool state = e.NewValue == CheckState.Checked;

            info.State = state;
        }

        private void CheckedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (checkedListBox1.SelectedIndex == -1)
                return;

            var info = (ClearDatabaseData)checkedListBox1.Items[checkedListBox1.SelectedIndex];

            nameTextBox.Text = info.Name;
            queryTextBox.Text = info.Query;
            stateCheckBox.Checked = info.State;
        }

        private void ModifyBtn_Click(object sender, EventArgs e)
        {
            var info = (ClearDatabaseData)checkedListBox1.Items[checkedListBox1.SelectedIndex];

            info.Name = nameTextBox.Text;
            info.Query = queryTextBox.Text;
            info.State = stateCheckBox.Checked;

            checkedListBox1.SetItemChecked(checkedListBox1.SelectedIndex, info.State);
            checkedListBox1.Refresh();
        }

        private void ClearDatabaseButton_Click(object sender, EventArgs e)
        {
            foreach (var info in from ClearDatabaseData data in checkedListBox1.Items where data.State select data)
            {
                bool result = DBLite.dbMu.Exec(info.Query);
                DBLite.dbMu.Close();

                if (!result)
                {
                    MessageBox.Show($@"An error occurred in the query: {Environment.NewLine}{Environment.NewLine}""{info.Query}""!", @"Error", MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }
            }

            MessageBox.Show(@"Database cleanup completed successfully", @"Done", MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }

    public class ClearDatabaseData
    {
        public string Name;
        public string Query;
        public bool State;

        public ClearDatabaseData(string name, string query, bool state)
        {
            Name = name;
            Query = query;
            State = state;
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
