// Created: M.MohammadBagheri  95/07/25

using Oracle.ManagedDataAccess.Client;
using ApplicantManagement.Repository.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;

namespace ApplicantManagement.Repository.Utility
{
    public class OracleUtility
    {
        public OracleUtility()
        {

        }

        private bool IsSecureParam(OracleParameter param)
        {
            string[] stringArray = { "DELETE", "UPDATE", "*", "INSERT" };

            if (param.OracleDbType != OracleDbType.Varchar2)
                return true;

            foreach (string x in stringArray)
            {
                if (param.Value != null && param.Value.ToString().ToUpper().Contains(x))
                {
                    return false;
                }
            }

            return true;
        }

        private bool IsSecureParam(List<OracleParameter> ParamList)
        {
            //if (ParamList!= null && ParamList.Any(x => !IsSecureParam(x)))
            //    return false;

            return true;
        }

        public DataTable GetTables(string connection, string cmdText, List<OracleParameter> param, CommandType cmdType)
        {
            DataTable dt = new DataTable();

            using (OracleConnection cnn = new OracleConnection(connection))
            {
                OracleCommand cmd = new OracleCommand(cmdText, cnn);
                cmd.CommandType = cmdType;
                cmd.BindByName = true;
                cmd.CommandTimeout = 3000000;

                if (param != null && !IsSecureParam(param))
                {
                    throw new Exception("");
                }

                if (param != null && param.Count > 0)
                {
                    foreach (OracleParameter p in param)
                        cmd.Parameters.Add(p);
                }
                try
                {
                    cnn.Open();

                    //cnn.Open();
                    OracleDataReader dr = cmd.ExecuteReader();
                    cmd.Parameters.Clear();
                    dt.Load(dr);
                }
                catch (Exception ex)
                {
                    throw HandleOracleException(ex);
                }
                finally
                {
                    cnn.Close();
                }
            } //using
            return dt;
        }

        public DataTable GetTables(string connection, string cmdText)
        {
            return GetTables(connection, cmdText, null, CommandType.Text);
        }

        public DataSet GetDataSet(string connection, string cmdText, List<OracleParameter> param, CommandType cmdType)
        {
            DataSet ds = new DataSet();

            using (OracleConnection cnn = new OracleConnection(connection))
            {
                OracleCommand cmd = new OracleCommand(cmdText, cnn);
                cmd.CommandType = cmdType;
                cmd.BindByName = true;

                if (param != null && !IsSecureParam(param))
                {
                    throw new Exception("");
                }

                if (param != null)
                {
                    foreach (OracleParameter p in param)
                        cmd.Parameters.Add(p);
                }
                try
                {
                    cnn.Open();
                    // cnn.Open();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    da.Fill(ds);
                    cmd.Parameters.Clear();
                }
                catch (Exception ex)
                {
                    throw HandleOracleException(ex);
                }
                finally
                {
                    cnn.Close();
                }
            } //using
            return ds;
        }

        public DataSet GetDataSet(string connection, string cmdText)
        {
            return GetDataSet(connection, cmdText, null, CommandType.Text);
        }

        public DataRow GetRow(string connection, string cmdText, List<OracleParameter> param, CommandType cmdType)
        {
            var dt = GetTables(connection, cmdText, param, cmdType);

            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0];
            }
            return null;
        }

        public List<OracleParameter> ExecuteNonQuery(string connection, string cmdText, List<OracleParameter> param, CommandType cmdType)
        {

            List<OracleParameter> output = new List<OracleParameter>();

            using (OracleConnection cnn = new OracleConnection(connection))
            {
                OracleCommand cmd = new OracleCommand(cmdText, cnn);
                cmd.CommandType = cmdType;
                cmd.BindByName = true;

                if (param != null && !IsSecureParam(param))
                {
                    throw new Exception("");
                }

                if (param != null && param.Any())
                {
                    foreach (OracleParameter p in param)
                        cmd.Parameters.Add(p);

                    var paramFirst = param.FirstOrDefault().Value;

                    if (paramFirst != null)
                    {
                        Type valueType = paramFirst.GetType();
                        if (valueType.IsArray)
                        {
                            if (param.FirstOrDefault().OracleDbType == OracleDbType.Int32)
                                cmd.ArrayBindCount = ((int[])param.FirstOrDefault().Value).Length;
                            else if (param.FirstOrDefault().OracleDbType == OracleDbType.Varchar2)
                                cmd.ArrayBindCount = ((string[])param.FirstOrDefault().Value).Length;
                            else if (param.FirstOrDefault().OracleDbType == OracleDbType.Decimal)
                                cmd.ArrayBindCount = ((decimal[])param.FirstOrDefault().Value).Length;
                            else if (param.FirstOrDefault().OracleDbType == OracleDbType.Long)
                                cmd.ArrayBindCount = ((long[])param.FirstOrDefault().Value).Length;
                        }
                    }
                }

                try
                {
                    cnn.Open();
                    cmd.ExecuteNonQuery();
                    if (param != null)
                    {
                        foreach (OracleParameter p in param)
                        {
                            if (p.Direction == ParameterDirection.Output || p.Direction == ParameterDirection.InputOutput || p.Direction == ParameterDirection.ReturnValue)
                                output.Add(cmd.Parameters[p.ParameterName]);
                        }
                    }

                    return output;
                }
                catch (Exception ex)
                {
                    throw HandleOracleException(ex);
                }
                finally
                {
                    cnn.Close();
                }
            } //using
        }

        public int ExecuteNonQueryAffected(string connection, string cmdText, List<OracleParameter> param, CommandType cmdType)
        {

            int rowAffected = 0;
            using (OracleConnection cnn = new OracleConnection(connection))
            {
                OracleCommand cmd = new OracleCommand(cmdText, cnn);
                cmd.CommandType = cmdType;
                cmd.BindByName = true;

                if (param != null && !IsSecureParam(param))
                {
                    throw new Exception("");
                }

                if (param != null && param.Any())
                {
                    foreach (OracleParameter p in param)
                        cmd.Parameters.Add(p);

                    var paramFirst = param.FirstOrDefault().Value;

                    if (paramFirst != null)
                    {
                        Type valueType = paramFirst.GetType();
                        if (valueType.IsArray)
                        {
                            if (param.FirstOrDefault().OracleDbType == OracleDbType.Int32)
                                cmd.ArrayBindCount = ((int[])param.FirstOrDefault().Value).Length;
                            else if (param.FirstOrDefault().OracleDbType == OracleDbType.Varchar2)
                                cmd.ArrayBindCount = ((string[])param.FirstOrDefault().Value).Length;
                            else if (param.FirstOrDefault().OracleDbType == OracleDbType.Decimal)
                                cmd.ArrayBindCount = ((decimal[])param.FirstOrDefault().Value).Length;
                            else if (param.FirstOrDefault().OracleDbType == OracleDbType.Long)
                                cmd.ArrayBindCount = ((long[])param.FirstOrDefault().Value).Length;
                        }
                    }
                }

                try
                {
                    cnn.Open();
                    //cnn.Open();
                    rowAffected = cmd.ExecuteNonQuery();
                    return rowAffected;
                }
                catch (Exception ex)
                {
                    throw HandleOracleException(ex);
                }
                finally
                {
                    cnn.Close();
                }
            } //using

        }

        public List<T> GetList<T>(string connection, string cmdText, List<OracleParameter> param, CommandType cmdType)
        {
            var dtResult = this.GetTables(connection, cmdText, param, cmdType);

            if (dtResult.Rows.Count > 0)
            {
                return dtResult.ToList<T>();
            }
            return new List<T>();
        }

        public T GetObject<T>(string connection, string cmdText, List<OracleParameter> param, CommandType cmdType)
        {
            var dtResult = this.GetTables(connection, cmdText, param, cmdType);

            if (dtResult.Rows.Count > 0)
            {
                return dtResult.Rows[0].ToObject<T>();
            }
            return default(T);
        }

        internal object ExecuteNonQuery(string saleApp, object queryGetStatus, List<OracleParameter> param, CommandType text)
        {
            throw new NotImplementedException();
        }

        #region Oracle Transaction Support
        private OracleConnection gConnection { get; set; }
        private OracleTransaction gTransaction { get; set; }
        public void OpenConnectionTransactional(string connection)
        {
            if (gConnection != null && gConnection.State != ConnectionState.Closed)
            {
                throw new Exception("Connection is in use!");
            }

            gConnection = new OracleConnection(connection);

            gConnection.Open();
            gTransaction = gConnection.BeginTransaction();
        }
        public int ExecuteNonQueryTransactional(string cmdText, List<OracleParameter> param, CommandType cmdType)
        {
            List<OracleParameter> outParams;
            return ExecuteNonQueryTransactional(cmdText, param, cmdType, out outParams);
        }
        public int ExecuteNonQueryTransactional(string cmdText, List<OracleParameter> param, CommandType cmdType, out List<OracleParameter> outParams)
        {
            if (gConnection != null && gConnection.State != ConnectionState.Open)
            {
                throw new Exception("Connection is not opened!");
            }

            outParams = new List<OracleParameter>();

            OracleCommand cmd = new OracleCommand(cmdText, gConnection);
            cmd.CommandType = cmdType;
            cmd.BindByName = true;
            if (param != null)
            {
                foreach (OracleParameter p in param)
                    cmd.Parameters.Add(p);
            }

            var affectedCount = cmd.ExecuteNonQuery();

            if (param != null)
            {
                foreach (OracleParameter p in param)
                {
                    if (p.Direction == ParameterDirection.Output || p.Direction == ParameterDirection.InputOutput)
                        outParams.Add(cmd.Parameters[p.ParameterName]);
                }
            }

            return affectedCount;
        }
        public DataTable GetDataTableTransactional(string cmdText, List<OracleParameter> param, CommandType cmdType)
        {
            DataTable dt = new DataTable();

            if (gConnection != null && gConnection.State != ConnectionState.Open)
            {
                throw new Exception("Connection is not opened!");
            }

            OracleCommand cmd = new OracleCommand(cmdText, gConnection);
            cmd.CommandType = cmdType;
            cmd.BindByName = true;
            if (param != null)
            {
                foreach (OracleParameter p in param)
                    cmd.Parameters.Add(p);
            }


            OracleDataReader dr = cmd.ExecuteReader();
            dt.Load(dr);

            return dt;
        }

        internal void InsertWinServiceLog()
        {
            string sql100 = @"BEGIN  dbms_session.set_identifier(:userId);  
                                       dbms_application_info.set_client_info(:ip);
                                END;";

            var _params = new List<OracleParameter>
                {
                    new OracleParameter {ParameterName=":userId" ,Value="TransInquiryService",OracleDbType=OracleDbType.Varchar2 ,Direction=ParameterDirection.Input},
                    new OracleParameter {ParameterName=":ip" ,Value="172.20.9.104",OracleDbType=OracleDbType.Int32 ,Direction=ParameterDirection.Input},
                };

            ExecuteNonQuery(Connection.Instance.CRMApp, sql100, _params, CommandType.Text);
        }

        public List<T> GetListTransactional<T>(string cmdText, List<OracleParameter> param, CommandType cmdType)
        {
            var dtResult = this.GetDataTableTransactional(cmdText, param, cmdType);

            if (dtResult.Rows.Count > 0)
            {
                return dtResult.ToList<T>();
            }
            return new List<T>();
        }
        public void CommitTransaction()
        {
            gTransaction.Commit();
            gConnection.Close();
        }
        public void RollbackTransaction()
        {
            gTransaction.Rollback();
            gConnection.Close();
        }

        #endregion
        private Exception HandleOracleException(Exception ex)
        {
            if (ex.Message.ToUpper().Contains("ORA-00001")) return new Exception("اين ركورد در شرايط تعريف شده منحصر بفرد نيست", ex);
            else if (ex.Message.ToUpper().StartsWith("ORA-20001")) return new Exception(ex.Message.Substring(11, ex.Message.ToUpper().IndexOf("ORA-", 11) < 0 ? ex.Message.Length - 11 : ex.Message.ToUpper().IndexOf("ORA-", 11) - 11), ex);
            else if (ex.Message.ToUpper().Contains("ORA-01422")) return new Exception("خطا: در مقداردهی INTO بیش از یک رکورد برگشته است", ex);
            //else if (ex.Message.ToUpper().StartsWith("ORA-00001")) return new Exception("ركورد تكراري مي باشد", ex);
            //else if (ex.Message.ToUpper().StartsWith("ORA-00001")) return new Exception("ركورد تكراري مي باشد", ex);

            return ex;
        }

        public string ToMulti_OR_Condition(string[] arr, string col_name)
        {
            arr = arr.Distinct().Where(o => !string.IsNullOrEmpty(o)).ToArray();
            string cond_temp = "", condition = "";
            int i = 0;
            for (int x = 0; x <= arr.Length - 1; x++)
            {
                i++;
                cond_temp += (cond_temp == "" ? "" : ",") + arr[x];
                if (i >= 999 || x >= arr.Length - 1)
                {
                    condition += (condition == "" ? "" : " or ") + string.Format(" {0} in(" + cond_temp + ") ", col_name);
                    cond_temp = "";
                    i = 0;
                }
            }

            return condition;
        }

    }


}
