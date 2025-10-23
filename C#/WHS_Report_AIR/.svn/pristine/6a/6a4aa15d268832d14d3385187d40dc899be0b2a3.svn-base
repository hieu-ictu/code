using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using Newtonsoft.Json;
using Sfc.Library.HttpClient.V2;
using Sfc.Core.Extentsions;
using System.Reflection;
using Sfc.Core.Parameters;
using System.Linq;
using System.ComponentModel;
using System.Drawing;
using Me.DataBase;


namespace LONGIN
{
    public class C103Service
    {
        //public static DataTable GetC103Employee(string password)
        //{
        //    DataTable dt = null;
        //    try
        //    {
        //        string sql = string.Format(@"SELECT * FROM SFIS1.C103 WHERE (emp_bc = '{0}' OR emp_bc= SFIS1.HASH_PASSWORD('{0}'))  AND QUIT_DATE > SYSDATE", password);
        //        dt = DBHelper.GetDataTable(sql, null);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.ToString());
        //    }
        //    return dt;
        //}
        //public static DataTable GetC103EMPNO(string EMPNO)
        //{
        //    DataTable dt = null;
        //    try
        //    {
        //        string sql = string.Format(@"SELECT * FROM SFIS1.C_EMP_DESC_T WHERE (EMP_NO='{0}' or emp_bc = '{0}' OR  emp_bc= SFIS1.HASH_PASSWORD('{0}') )", EMPNO);
        //        dt = DBHelper.GetDataTable(sql, null);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.ToString());
        //    }
        //    return dt;
        //}
        //public static DataTable GetREPRINT( string password,string PRG_NAME,string FUN)
        //{
        //    DataTable dt = null;
        //    try
        //    {
        //        string sql = string.Format(@"SELECT * FROM SFIS1.C_PRIVILEGE A,SFIS1.C_EMP_DESC_T B WHERE A.emp=B.EMP_NO AND (B.EMP_BC='{0}' OR B.EMP_BC= SFIS1.HASH_PASSWORD('{0}') ) AND A.PRG_NAME='{1}' AND A.FUN='{2}' AND ROWNUM=1", password,PRG_NAME,FUN);
        //        dt = DBHelper.GetDataTable(sql, null);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.ToString());
        //    }
        //    return dt;
        //}
        public static DataTable GetC103empdesc_bc(string password, SfcHttpClientV2 sfcClient)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"select * from sfis1.c_emp_desc_t where emp_bc= '{0}' ", password);
                var _listRework = sfcClient.QueryList(new Sfc.Core.Parameters.QuerySingleParameterModel()
                {
                    CommandText = sql,
                    SfcCommandType = Sfc.Core.Parameters.SfcCommandType.Text
                });
                if (_listRework.Data.Count() > 0)
                {
                    dt = _listRework.Data.ToDataTable();
                }
                //dt = DBHelper.GetDataTable(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        //public static DataTable Getmodelsite(string model_name)
        //{
        //    DataTable dt = null;
        //    try
        //    {
        //        string sql = string.Format(@"select * from sfis1.c_model_site_t where model_name = '{0}'", model_name);
        //        dt = DBHelper.GetDataTable(sql, null);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.ToString());
        //    }
        //    return dt;
        //}
        //public static DataTable Getbom_keypart(string group_name,string bom_no)
        //{
        //    DataTable dt = null;
        //    try
        //    {
        //        string sql = string.Format(@"select * from sfis1.c_bom_keypart_t where group_name= '{0}' and bom_no= '{1}' and rownum=1", group_name, bom_no);
        //        dt = DBHelper.GetDataTable(sql, null);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.ToString());
        //    }
        //    return dt;
        //}
        //public static DataTable IP_ADDRESS()
        //{
        //    DataTable dt = null;
        //    try
        //    {
        //        string sql = string.Format(@"Select  SYS_CONTEXT ('USERENV', 'IP_ADDRESS')  ip from dual");
        //        dt = DBHelper.GetDataTable(sql, null);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.ToString());
        //    }
        //    return dt;
        //}
        //public static DataTable CLASS_NAME_VISIBLE(string password)
        //{
        //    DataTable dt = null;
        //    try
        //    {
        //        string sql = string.Format(@"SELECT * FROM SFIS1.C_EMP_DESC_T WHERE (EMP_BC ='{0}' OR EMP_BC= SFIS1.HASH_PASSWORD('{0}')) AND CLASS_NAME LIKE '%V%'", password);
        //        dt = DBHelper.GetDataTable(sql, null);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.ToString());
        //    }
        //    return dt;
        //}
        public static int r_system_log_t(string emp, string name, string type, string desc, DBHelper db)
        {
            int result = 0;
            try
            {
                string sql = string.Format(@"insert into sfism4.r_system_log_t(emp_no,prg_name,action_type,action_desc)
               values('{0}','{1}','{2}','{3}')", emp, name, type, desc);

                result = db.ExecuteNonQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return result;
        }
        public static int R_PRINT_INPUT_T(string sqlall, DBHelper db)
        {
            int result = 0;
            try
            {
                string sql = string.Format(@"insert into sfism4.R_PRINT_INPUT_T(MAC1,SSN1,MO_NUMBER,MODEL_NAME,IN_STATION_TIME,GROUP_NAME,MODEL_FLAG,MOVE_FLAG,PRINT_FLAG,SSN11,SSN12) (SELECT MAC1,SSN1,MO_NUMBER,MODEL_NAME,IN_STATION_TIME,GROUP_NAME,MODEL_FLAG,MOVE_FLAG,PRINT_FLAG,SSN11,SSN12 FROM({0}))", sqlall);

                result = db.ExecuteNonQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return result;
        }
        public static DataTable EMP(string EMP, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"select * from sfis1.c103 where EMP_NO='{0}'", EMP);
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static string CheckLogin(string emp, string LoginPwd,DBHelper DB)
        {
            string result = null;
            DataTable dt = null;
            //OracleDataReader reader = null;
            try
            {
                string sql = "select emp_no,emp_name,emp_rank,DEPT_NAME from SFIS1.C_EMP_DESC_T where emp_no='" + emp + "' and emp_bc ='" + LoginPwd + "'";
                  dt = DB.DoSelectQuery(sql);
                if (dt.Rows.Count > 0)
                {
                    result = dt.Rows[0]["emp_no"].ToString();
                    result += "-" + dt.Rows[0]["emp_name"].ToString();
                    result += "-" + dt.Rows[0]["emp_rank"].ToString();
                    result += "-" + dt.Rows[0]["DEPT_NAME"].ToString();
                }
                else
                {
                    result = "Wrong Password";
                    return result;
                }
            }
            catch (Exception ex)
            {
                result = "DB FAIL";
                return result;
            }
            return result;
        }
        public static int insertC_TEST(string sqlall, DBHelper db)
        {
            int result = 0;
            try
            {
                string sql = string.Format(@"INSERT INTO SFIS1.C_TEST (DATA1,DATA2,DATA3,DATA4,DATA5,DATA6,DATA7,DATA8,DATA9,DATA10) (SELECT MAC1 DATA1,'N' DATA2,SSN1 DATA3,SSN12 DATA4,GROUP_NAME DATA5,MO_NUMBER AS DATA6,MODEL_NAME AS DATA7,SSN11 DATA8, rownum DATA9,rownum DATA10 FROM({0}))", sqlall);

                result = db.ExecuteNonQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return result;
        }
        public static int C_PRIVILEGE(string strEMP,string strFUN, string strPRG_NAME, DBHelper db)
        {
            int result = 0;
            try
            {
                string sql = string.Format(@"INSERT INTO SFIS1.C_PRIVILEGE (EMP,PASSW,FUN,PRIVILEGE,PRG_NAME) VALUES ('{0}','','{1}','2','{2}')", strEMP, strFUN, strPRG_NAME);

                result = db.ExecuteNonQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return result;
        }
        public static int C_C_EMP_2_GROUP_T(string strEMP, string strFUN ,DBHelper db)
        {
            int result = 0;
            try
            {
                string sql = string.Format(@"INSERT INTO SFIS1.C_EMP_2_GROUP_T (EMP_NO,GROUP_NAME)
  VALUES ('{0}','{1}')", strEMP, strFUN);

                result = db.ExecuteNonQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return result;
        }
        public static int INSERTC103(string EMP_NO, string EMP_NAME, string DEPT_NAME, string EDIT_EMP,string Permission, DBHelper db)
        {
            int result = 0;
            try
            {
                string sql = string.Format(@"  INSERT INTO SFIS1.C103 (EMP_NO,EMP_NAME,EMP_RANK,CLASS_NAME,STATION_NAME,QUIT_DATE,EMP_PASS,EMP_BC,EMP_PWD_PASS,EMAIL,DEPT_NAME,OWNER,ESIGN_NO,EMP_APPLY,STATUS,LOGIN_TIME,LOGIN_ATTEMPT,CREATE_TIME,LEVEL_ROLE,EDIT_TIME,EDIT_EMP,LAST_CHANGE_PASSWORD_TIME)
  VALUES ('{0}','{1}','0','','',SYSDATE,'{0}','{0}','','','{2}','','','','1',null,'',SYSDATE,'',null,'{3}',null)", EMP_NO, EMP_NAME, DEPT_NAME, Permission);

                result = db.ExecuteNonQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return result;
        }
        public static DataTable GetPRIVILEGE11(string emp, string FUN, string PRGNAME, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = @" SELECT * FROM SFIS1.C_PRIVILEGE WHERE EMP='" + emp + "' AND FUN ='" + FUN + "' AND PRG_NAME ='" + PRGNAME + "'";
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable GetC_EMP_2_GROUP_T(string emp, string FUN, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = @" select * from SFIS1.C_EMP_2_GROUP_T  where EMP_NO='"+ emp + "' and GROUP_NAME='"+ FUN + "'";
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        //public static DataTable CLASS_NAME_VISIBLE6(string password)
        //{
        //    DataTable dt = null;
        //    try
        //    {
        //        string sql = string.Format(@"SELECT * FROM SFIS1.C_EMP_DESC_T WHERE (EMP_BC ='{0}' OR EMP_BC= SFIS1.HASH_PASSWORD('{0}')) AND CLASS_NAME LIKE '%6%'", password);
        //        dt = DBHelper.GetDataTable(sql, null);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.ToString());
        //    }
        //    return dt;
        //}

        public static string GETPROMPTMESSAGE(string trMessage, string data, SfcHttpClientV2 sfcClient)
        {//增加SP進去檢查拋錯信息xxd 20210131
            string result1 = R107Service.GET_PROMPT_MESSAGE(trMessage, sfcClient);
            return result1+data;
        }
    }
}
