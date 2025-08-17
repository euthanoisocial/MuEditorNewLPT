using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.OleDb;
using System.Data.Odbc;
using System.Data.Sql;
using System.Data.SqlClient;

using System.Windows.Forms;

namespace LTPEditorNew
{
    public class DBLite
    {
        public OdbcConnection OdbcCon;
        private OdbcDataReader _odbcdr;

        public  SqlConnection SqlCon;
        private SqlDataReader _sqldr;

        public Exception ExError;
        private readonly byte _conType;


        public static DBLite dbMu;

        public DBLite(byte ConnectionType)
        {
            if (ConnectionType == 1)
            {
                OdbcCon = new OdbcConnection();
                _conType = 1;
            }
            else if (ConnectionType == 3)
            {
                SqlCon = new SqlConnection();
                _conType = 3;
            }
        }

        public bool Connect(string Server, string DataBase, string User, string Password)
        {
            try
            {
                //DataBase = "MuOnline";
                //MessageBox.Show($@"{Server} - {DataBase} - {User} - {Password}");
                ExError = new Exception();
                //string ConFormat = "Data Source=(local);Initial Catalog = MuOnline; User ID = sa; Password = 741852963qQ";
                string ConFormat = "Data Source=" + Server + ";  Initial Catalog=" + DataBase + ";User ID=" + User + ";Password=" + Password + ";";
                LogWindow.SqlLog.LogAdd(ConFormat);

                SqlCon.ConnectionString = ConFormat;
                SqlCon.Open();
                SqlCon.Close();
                return true;
            }
            catch (SqlException x)
            {
                ExError = x;
                LogWindow.SqlLog.LogAdd(ExError.Message);
                return false;
            }
            finally
            {
                if (SqlCon.State != ConnectionState.Closed)
                    SqlCon.Close();
            }
        }

        public bool Connect(string Server, string Database) 
        {
            try
            {
                ExError = new Exception();
                //string ConFormat = "DSN=" + DNS + ";UID=" + Login + ";PWD=" + Password + ";";

                string ConFormat = "Driver={SQL Server};Server=" + Server + ";Trusted_Connection=Yes; Database=" + Database + ";";

                if (string.IsNullOrEmpty(Database))
                {
                    ConFormat = "Driver={SQL Server};Server=" + Server + ";Trusted_Connection=Yes;";
                }

                OdbcCon.ConnectionString = ConFormat;
                OdbcCon.Open();
                OdbcCon.Close();
                return true;
            }
            catch (Exception x)
            {
                ExError = x;
                LogWindow.SqlLog.LogAdd(ExError.Message);
                return false;
            }
            finally
            {
                if (OdbcCon.State != ConnectionState.Closed)
                    OdbcCon.Close();
            }
        }

        public void Close()
        {
            switch (_conType)
            {
                case 1:
                    {
                        if (OdbcCon.State != ConnectionState.Closed)
                            OdbcCon.Close();
                        if(_odbcdr != null)
                            if (!_odbcdr.IsClosed)
                                _odbcdr.Close();
                    } break;
                case 3:
                    {
                        if (SqlCon.State != ConnectionState.Closed)
                            SqlCon.Close();

                        if (_sqldr != null)
                            if (!_sqldr.IsClosed)
                                _sqldr.Close();
                    } break;
            }
        }

        public bool Exec(string Query)
        {
            try
            {
                ExError = new Exception();
                LogWindow.SqlLog.LogAdd(Query);
                switch (_conType)
                {
                    case 1:
                        {
                            OdbcCon.Open();
                            OdbcCommand cmd = new OdbcCommand(Query, OdbcCon);
                            cmd.ExecuteNonQuery();
                        } break;
                    case 3:
                        {
                            SqlCon.Open();
                            SqlCommand cmd = new SqlCommand(Query, SqlCon);
                            cmd.ExecuteNonQuery();
                        } break;
                }
                return true;
            }
            catch (Exception x)
            {
                ExError = x;
                LogWindow.SqlLog.LogAdd(ExError.Message);
                return false;
            }
        }

        public int ExecWithResult(string Query)
        {
            try
            {
                ExError = new Exception();
                LogWindow.SqlLog.LogAdd(Query);
                switch (_conType)
                {
                    case 1:
                        {
                            OdbcCon.Open();
                            OdbcCommand cmd = new OdbcCommand(Query, OdbcCon);
                            return (Int32)cmd.ExecuteScalar();
                        }
                    case 3:
                        {
                            SqlCon.Open();
                            SqlCommand cmd = new SqlCommand(Query, SqlCon);
                            return (Int32)cmd.ExecuteScalar();
                        }
                }
                return Int32.MaxValue;
            }
            catch (Exception x)
            {
                ExError = x;
                LogWindow.SqlLog.LogAdd(ExError.Message + " Query [" + Query + "]");
                return Int32.MaxValue;
            }
        }

        public bool Read(string Query)
        {
            try
            {
                ExError = new Exception();
                LogWindow.SqlLog.LogAdd(Query);
                switch (_conType)
                {
                    case 1:
                        {
                            _odbcdr = default(OdbcDataReader);
                            OdbcCommand GetData = default(OdbcCommand);
                            GetData = new OdbcCommand(Query, OdbcCon);

                            OdbcCon.Open();
                            _odbcdr = GetData.ExecuteReader();
                        } break;
                    case 3:
                        {
                            _sqldr = default(SqlDataReader);
                            SqlCommand GetData = default(SqlCommand);
                            GetData = new SqlCommand(Query, SqlCon);

                            SqlCon.Open();
                            _sqldr = GetData.ExecuteReader();
                        } break;
                }
                return true;
            }
            catch (Exception x)
            {
                ExError = x;
                LogWindow.SqlLog.LogAdd(ExError.Message);
                return false;
            }
        }

        public bool Fetch()
        {
            try
            {
                ExError = new Exception();
                switch (_conType)
                {
                    case 1:
                        {
                            if (_odbcdr != null)
                            {
                                return _odbcdr.Read();
                            }
                        } break;
                    case 3:
                        {
                            if (_sqldr != null)
                            {
                                return _sqldr.Read();
                            }
                        } break;
                }
                return false;
            }
            catch (Exception x)
            {
                ExError = x;
                LogWindow.SqlLog.LogAdd(ExError.Message);
                return false;
            }
        }


        public string GetAsString(string Row)
        {
            try
            {
                ExError = new Exception();
                switch (_conType)
                {
                    case 1:
                        {
                            if (!_odbcdr.IsClosed)
                            {
                                for (int i = 0; i < _odbcdr.FieldCount; i++)
                                {
                                    if (_odbcdr.GetName(i).ToUpper() == Row.ToUpper())
                                    {
                                        return _odbcdr[i].ToString();
                                    }
                                }
                            }
                        } break;
                    case 3:
                        {
                            if (!_sqldr.IsClosed)
                            {
                                for (int i = 0; i < _sqldr.FieldCount; i++)
                                {
                                    if (_sqldr.GetName(i).ToUpper() == Row.ToUpper())
                                    {
                                        return _sqldr[i].ToString();
                                    }
                                }
                            }
                        } break;
                }
                return null;
            }
            catch (Exception x)
            {
                ExError = x;
                LogWindow.SqlLog.LogAdd(ExError.Message);
                return null;
            }
        }


        public int GetAsInteger(string Row)
        {
            try
            {
                ExError = new Exception();
                switch (_conType)
                {
                    case 1:
                        {
                            if (!_odbcdr.IsClosed)
                            {
                                for (int i = 0; i < _odbcdr.FieldCount; i++)
                                {
                                    if (_odbcdr.GetName(i).ToUpper() == Row.ToUpper())
                                    {
                                        return Convert.ToInt32(_odbcdr[i]);
                                    }
                                }
                            }
                        } break;
                    case 3:
                        {
                            if (!_sqldr.IsClosed)
                            {
                                for (int i = 0; i < _sqldr.FieldCount; i++)
                                {
                                    if (_sqldr.GetName(i).ToUpper() == Row.ToUpper())
                                    {
                                        return Convert.ToInt32(_sqldr[i]);
                                    }
                                }
                            }
                        } break;
                }
                return 0;
            }
            catch (Exception x)
            {
                ExError = x;
                LogWindow.SqlLog.LogAdd(ExError.Message);
                return 0;
            }
        }

        public int GetAsInteger(int Pos)
        {
            try
            {
                ExError = new Exception();
                switch (_conType)
                {
                    case 1:
                        {
                            if (!_odbcdr.IsClosed)
                            {
                                return Convert.ToInt32(_odbcdr[Pos]);
                            }
                        } break;
                    case 3:
                        {
                            if (!_sqldr.IsClosed)
                            {

                                        return Convert.ToInt32(_sqldr[Pos]);
                            }
                        } break;
                }
                return 0;
            }
            catch (Exception x)
            {
                ExError = x;
                LogWindow.SqlLog.LogAdd(ExError.Message);
                return 0;
            }
        }

        public Int64 GetAsInteger64(string Row)
        {
            try
            {
                ExError = new Exception();
                switch (_conType)
                {
                    case 1:
                        {
                            if (!_odbcdr.IsClosed)
                            {
                                for (int i = 0; i < _odbcdr.FieldCount; i++)
                                {
                                    if (_odbcdr.GetName(i).ToUpper() == Row.ToUpper())
                                    {
                                        return Convert.ToInt64(_odbcdr[i]);
                                    }
                                }
                            }
                        } break;
                    case 3:
                        {
                            if (!_sqldr.IsClosed)
                            {
                                for (int i = 0; i < _sqldr.FieldCount; i++)
                                {
                                    if (_sqldr.GetName(i).ToUpper() == Row.ToUpper())
                                    {
                                        return Convert.ToInt64(_sqldr[i]);
                                    }
                                }
                            }
                        } break;
                }
                return 0;
            }
            catch (Exception x)
            {
                ExError = x;
                LogWindow.SqlLog.LogAdd(ExError.Message);
                return 0;
            }
        }

        public float GetAsFloat(string Row)
        {
            try
            {
                ExError = new Exception();
                switch (_conType)
                {
                    case 1:
                        {
                            if (!_odbcdr.IsClosed)
                            {
                                for (int i = 0; i < _odbcdr.FieldCount; i++)
                                {
                                    if (_odbcdr.GetName(i).ToUpper() == Row.ToUpper())
                                    {
                                        return float.Parse(_odbcdr[i].ToString());
                                    }
                                }
                            }
                        } break;
                    case 3:
                        {
                            if (!_sqldr.IsClosed)
                            {
                                for (int i = 0; i < _sqldr.FieldCount; i++)
                                {
                                    if (_sqldr.GetName(i).ToUpper() == Row.ToUpper())
                                    {
                                        return float.Parse(_sqldr[i].ToString());
                                    }
                                }
                            }
                        } break;
                }
                return 0;
            }
            catch (Exception x)
            {
                ExError = x;
                LogWindow.SqlLog.LogAdd(ExError.Message);
                return 0;
            }
        }

        public byte[] GetAsBinary(string Row)
        {
            try
            {
                ExError = new Exception();
                switch (_conType)
                {
                    case 1:
                        {
                            if (!_odbcdr.IsClosed)
                            {
                                for (int i = 0; i < _odbcdr.FieldCount; i++)
                                {
                                    if (_odbcdr.GetName(i).ToUpper() == Row.ToUpper())
                                    {
                                        return (byte[])(_odbcdr[i]);
                                    }
                                }
                            }
                        } break;
                    case 3:
                        {
                            if (!_sqldr.IsClosed)
                            {
                                for (int i = 0; i < _sqldr.FieldCount; i++)
                                {
                                    if (_sqldr.GetName(i).ToUpper() == Row.ToUpper())
                                    {
                                        return (byte[])(_sqldr[i]);
                                    }
                                }
                            }
                        } break;
                }
                return null;
            }
            catch (Exception x)
            {
                ExError = x;
                LogWindow.SqlLog.LogAdd(ExError.Message);
                return null;
            }
        }
    }
}
