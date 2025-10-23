using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using Me.DataBase;
using System.ComponentModel;
using System.Drawing;
using Newtonsoft.Json;
using Sfc.Library.HttpClient.V2;
using Sfc.Core.Extentsions;
using System.Reflection;
using Sfc.Core.Parameters;
using System.Linq;

namespace AP
{
    public class UpdVersion
    {
       // DBHelperUI db;        
        DataTable dt = new DataTable();
        DataTable dt1 = new DataTable();
        SfcHttpClientV2 sfcClient;
        //public SFC_DB db = new SFC_DB();
        /// <summary>
        /// 检查系统当前版本是否是最新版本
        /// </summary>
        /// <param name="prgName">系统名称</param>
        /// <param name="tempVersion">系统版本</param>
        /// <returns>是否需要更新版本</returns>
        public bool CheckVersion(string prgName, string tempVersion, SfcHttpClientV2 sfcClient)
        {
            try
            {
                string newVersion = FindVersion(prgName, sfcClient);
                if (newVersion == null)
                {
                    newVersion = FindVersion(prgName, sfcClient);
                }

                if (tempVersion.Contains(newVersion))
                {
                    return true;
                }
                else if (!tempVersion.Contains(newVersion) )
                {
                    //UpdateVersion(prgName, tempVersion);
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return false;
        }

        /// <summary>
        /// 查找系统版本信息
        /// </summary>
        /// <param name="prgName">系统名称</param>
        /// <returns>系统最新版本</returns>
        /// 
        private string FindVersion(string prgName, SfcHttpClientV2 sfcClient)
        {
            string result = null;
            try
            {
                string sql = "select AP_VERSION from SFIS1.C_AMS_PATTERN_T where AP_NAME='" + prgName + "'";
                //dt1 = db.DoSelectSQL(sql);
                var _listRework = sfcClient.QueryList(new Sfc.Core.Parameters.QuerySingleParameterModel()
                {
                    CommandText = sql,
                    SfcCommandType = Sfc.Core.Parameters.SfcCommandType.Text
                });
                if (_listRework.Data.Count() > 0)
                {
                    dt1 = _listRework.Data.ToDataTable();
                }
                if (dt1.Rows.Count > 0)
                {
                    result = dt1.Rows[0]["AP_VERSION"].ToString();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            //finally
            //{
            //    DBHelper.getConnection.Close();
            //}
            return result;
        }
        //public static DataTable FindVersion(string prgName)
        //{
        //    //DataTable dt = new DataTable();
        //    DataTable dt2 = new DataTable();
        //    try
        //    {
        //        string sql = "select AP_VERSION from sfism4.ams_ap where AP_NAME='"+ prgName + "'";
        //        //OracleParameter parameter = new OracleParameter(":AP_NAME", prgName);
        //        dt2 = db.DoSelectSQL(sql);//DBHelper.ExecuteSclar(sql, parameter);

        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.ToString());
        //    }
        //    //finally
        //    //{
        //    //    DBHelperUI.getConnection.Close();
        //    //}
        //    return dt2;
        //}

        /// <summary>
        /// 更新系统版本信息
        /// </summary>
        /// <param name="prgName">系统名称</param>
        /// <param name="tempVersion">系统版本</param>
        /// <returns>系统最新版本</returns>
        private int UpdateVersion(string prgName, string tempVersion, SfcHttpClientV2 sfcClient)
        {
            int result = 0;
            try
            {
               // string sql = "update sfism4.ams_ap  set AP_VERSION='"+ tempVersion + "' where AP_NAME='"+ prgName + "'";
                //OracleParameter[] parameter = new OracleParameter[]
                //{
                //    new OracleParameter(":AP_VERSION", tempVersion),
                //    new OracleParameter(":AP_NAME", prgName)
                //};
               // result = Convert.ToInt32(db.ExecuteNonQuery(sql));
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return result;
        }

        //private int AddVersion(string prgName, string tempVersion)

        //{
        //    int result = 0;
        //    try
        //    {
        //        string sql = string.Format(@"insert into  sfism4.ams_ap (ap_name,ap_version,ap_path,ap_desc,
        //        ap_type,file_name,UPDATE_TIME,ap_group)
        //        values('{0}','{1}','{0}','{0}','FILE','{0}',sysdate,'Online')", prgName, tempVersion);
        //        // db.ExecuteNonQuery(sql);
        //        result = Convert.ToInt32(db.ExecuteNonQuery(sql));
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.ToString());
        //    }
        //    //finally
        //    //{
        //    //    DBHelper.getConnection.Close();
        //    //}
        //    return result;
        //}
    }
}
