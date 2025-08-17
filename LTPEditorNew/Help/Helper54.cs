using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using Ini;

namespace LTPEditorNew
{
    class Helper
    {
        public bool Check(string account, string table, string column)
        {
            string AppIniPath = System.Environment.CurrentDirectory;
            AppIniPath = AppIniPath + "\\" + "Settings.ini";
            IniFile ini = new IniFile(AppIniPath);
            string Adress = ini.IniReadValue("Connect", "Adress");
            string Database = ini.IniReadValue("Connect", "Database");
            string DBLogin = ini.IniReadValue("Connect", "DBLogin");
            string DBPass = ini.IniReadValue("Connect", "DBPassword");

            string SqlLine = string.Format(@"Data Source={0};Initial Catalog={1};Persist Security Info=True;User ID={2};Password={3}", Adress, Database, DBLogin, DBPass);

            SqlConnection connect = new SqlConnection(SqlLine);

            string var = string.Format("select * from {0} where {1} = '{2}'", table, column, account);

            connect.Open();
            SqlDataAdapter da = new SqlDataAdapter(var, connect);
            SqlCommandBuilder cb = new SqlCommandBuilder(da);
            DataSet ds = new DataSet();
            da.Fill(ds, table);
            foreach (DataRow dr in ds.Tables[table].Rows)
            {
                if (Convert.ToString(dr[column]) == account)
                {
                    return true;
                }
            }
                //comboBox1.Items.Add(dr["memb___id"]);
            // foreach (DataRow dr in ds.Tables["memb_info"].Rows)
            //    comboBox2.Items.Add(dr["memb__pwd"]);
            connect.Close();
            // ----
            return false;
        }
    }
}
