using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using System.ComponentModel;
using System.Drawing;
using Me.DataBase;
using Newtonsoft.Json;
using Sfc.Library.HttpClient.V2;
using Sfc.Core.Extentsions;
using System.Reflection;
using Sfc.Core.Parameters;
using System.Linq;
using System.Net;
namespace LONGIN
{
    public class UserService
    {
        public static string loginNO = null;

        public static string loginName = null;

        public static string userRank = null;

        public static string loginpassword=null;

        public static string loginDEPT_NAME = null;
        SfcHttpClientV2 sfcClient;

        public static string IP_ADDRESS()
        {
            string varResult = null, varResult1 = "";
            IPHostEntry host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (IPAddress iPAddress in host.AddressList)
            {
                if (iPAddress.AddressFamily==System.Net.Sockets.AddressFamily.InterNetwork && !IPAddress.IsLoopback(iPAddress))
                {
                    varResult = iPAddress.ToString();
                }
            }
            return varResult;
        }
        public static string CheckLogin(string emp, string LoginPwd, SfcHttpClientV2 sfcClient)
        {
            string result = null;
            DataTable dt = null;
            //OracleDataReader reader = null;
            try
            {
                string sql = "select emp_no,emp_name,emp_rank,DEPT_NAME from SFIS1.C_EMP_DESC_T where emp_no='" + emp + "' and emp_bc ='" + LoginPwd + "'";
               // DataTable dt = db.DoSelectSQL(sql);
                var _listRework = sfcClient.QueryList(new Sfc.Core.Parameters.QuerySingleParameterModel()
                {
                    CommandText = sql,
                    SfcCommandType = Sfc.Core.Parameters.SfcCommandType.Text
                });
                if (_listRework.Data.Count() > 0)
                {
                    dt = _listRework.Data.ToDataTable();
                    result = dt.Rows[0]["emp_no"].ToString();
                    result += "-" + dt.Rows[0]["emp_name"].ToString();
                    result += "-" + dt.Rows[0]["emp_rank"].ToString();
                    result += "-" + dt.Rows[0]["DEPT_NAME"].ToString();
                }
                else
                {
                   // MessageBox.Show("Wrong Password!！", "Point", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    result = "Wrong Password";
                    return result;
                }
                //if (dt.Rows.Count > 0)
                //{
                //    result = dt.Rows[0]["emp_no"].ToString();
                //    result += "-" + dt.Rows[0]["emp_name"].ToString();
                //    result += "-" + dt.Rows[0]["emp_rank"].ToString();
                //}
            }
            catch (Exception ex)
            {
                //throw new Exception(ex.ToString());
                result = "Wrong Password";
                return result;
            }
            //finally
            //{
            //    reader.Close();
            //    DBHelper.getConnection.Close();
            //}
            return result;
        }

        /// <summary>
        /// Check User is exist
        /// </summary>
        /// <param name="emp"></param>
        /// <returns></returns>
        public static bool CheckUser(string emp, SfcHttpClientV2 sfcClient)
        {
            DataTable dt = null;
            try
            {
                string sql = "SELECT * FROM SFIS1.C_EMP_DESC_T WHERE EMP_NO='" + emp + "'";
                //    OracleParameter parameter = new OracleParameter(":EMP_NO", emp);
                // dt = db.DoSelectSQL(sql);
                var _listRework = sfcClient.QueryList(new Sfc.Core.Parameters.QuerySingleParameterModel()
                {
                    CommandText = sql,
                    SfcCommandType = Sfc.Core.Parameters.SfcCommandType.Text
                });
                if (_listRework.Data.Count() > 0)
                {
                    dt = _listRework.Data.ToDataTable();
                }
                if (dt.Rows.Count == 0)
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return true;
        }

        //僅僅輸入Emp Password查工號信息
        public static DataTable CheckUserByEmpBC(string InEmpPasswordBC, SfcHttpClientV2 sfcClient)
        {
            DataTable dt = null;
            string sql = string.Empty;
            try
            {
                
                    sql = @"SELECT EMP_NO,EMP_NAME,EMP_RANK,CLASS_NAME,STATION_NAME,EMAIL,EMP_BC FROM SFIS1.C_EMP_DESC_T WHERE EMP_BC='" + InEmpPasswordBC + "'  AND ROWNUM=1 ";
                var _listRework = sfcClient.QueryList(new Sfc.Core.Parameters.QuerySingleParameterModel()
                {
                    CommandText = sql,
                    SfcCommandType = Sfc.Core.Parameters.SfcCommandType.Text
                });
                if (_listRework.Data.Count() > 0)
                {
                    dt = _listRework.Data.ToDataTable();
                }
               // dt = db.DoSelectSQL(sql);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }

        /// <summary>
        /// AddUser
        /// </summary>
        /// <param name="emp"></param>
        /// <param name="name"></param>
        /// <param name="pwd"></param>
        /// <returns></returns>
        //public static int AddUser(string sEmpNo,string sEmpName, string sClassName, string sStationName, string sEmpPWD, string sEmpBC, string sEmail,DBHelperUI db)
        //{
        //    int result = 0;
        //    try
        //    {
        //        string sql = string.Format("INSERT INTO SFIS1.C_EMP_DESC_T VALUES ('{0}','{1}',0,'{2}','{3}',SYSDATE+1820,'{4}','{5}','{6}','memppwd')"
        //            , sEmpNo, sEmpName, sClassName, sStationName, sEmpPWD, sEmpBC, sEmail);
        //        result = Convert.ToInt32(db.ExecuteNonQuery(sql));
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.ToString());
        //    }
        //    return result;
        //}

        ////Special Privilege of Reprint
        //public static DataTable GetPrivilegeRePrint(string funName, string empno,DBHelperUI db)
        //{
        //    DataTable dt = null;
        //    string sql = string.Empty;
        //    try
        //    {
        //        {
        //            sql = @"SELECT PRIVILEGE FROM SFIS1.C_PRIVILEGE  WHERE PRG_NAME='Print_barcode' AND FUN='"+ funName + "' AND EMP='"+ empno + "' ";
        //        }
        //        dt = db.DoSelectQuery(sql);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.ToString());
        //    }
        //    return dt;
        //}

        ////僅僅輸入Emp工號和站位信息
        public static DataTable CheckEmpGroupPrivilegeByEmpNoGroup(string InEmpNo, string InGroupName, SfcHttpClientV2 sfcClient)
        {
            DataTable dt = null;
            string sql = string.Empty;
            try
            {
                sql = @" SELECT EMP_NO,GROUP_NAME  FROM SFIS1.C_EMP_2_GROUP_T WHERE EMP_NO='" + InEmpNo + "' AND GROUP_NAME='" + InGroupName + "' AND ROWNUM=1 ";
                // dt = db.DoSelectSQL(sql);
                var _listRework = sfcClient.QueryList(new Sfc.Core.Parameters.QuerySingleParameterModel()
                {
                    CommandText = sql,
                    SfcCommandType = Sfc.Core.Parameters.SfcCommandType.Text
                });
                if (_listRework.Data.Count() > 0)
                {
                    dt = _listRework.Data.ToDataTable();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        //public static DataTable SMTCheckEmpGroupPrivilegeByEmpNoGroup(string InGroupName, string InEmpNo,DBHelperUI db)
        //{
        //    DataTable dt = null;
        //    string sql = string.Empty;
        //    try
        //    {
        //        {
        //            sql = string.Format(@" SELECT EMP_NO,GROUP_NAME  FROM SFIS1.C_EMP_2_GROUP_T WHERE EMP_NO='{0}' AND GROUP_NAME='{1}' AND ROWNUM=1", InEmpNo, InGroupName);
        //        }
        //        dt = db.DoSelectQuery(sql);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.ToString());
        //    }
        //    return dt;
        //}
        ////僅僅輸入Emp工號和程序名稱和Fun信息
        //public static DataTable CheckEmpPrivilegeByEmpNoAPNameFun(string InEmpNo,string InAPName,string InFunName,DBHelperUI db )
        //{
        //    DataTable dt = null;
        //    string sql = string.Empty;
        //    try
        //    {
        //        {
        //            sql = string.Format(@" SELECT EMP,FUN,PRIVILEGE,PRG_NAME FROM SFIS1.C_PRIVILEGE WHERE EMP='{0}' AND PRG_NAME='{1}' AND FUN='{2}' AND ROWNUM=1 ", InEmpNo, InAPName, InFunName);
        //        } 
        //        dt = db.DoSelectQuery(sql);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.ToString());
        //    }
        //    return dt;
        //}
    }
}
