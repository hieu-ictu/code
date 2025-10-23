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

namespace LONGIN
{
    public class R107Service
    {

        DataTable dt = new DataTable();
        DataTable dt1 = new DataTable();
        //DBHelper db = new DBHelper();
        //增加抓取報錯Message中配置表XXD20210131
        public static string GET_PROMPT_MESSAGE(string P_PROMPT_CODE,SfcHttpClientV2 sfcClient)
        {
            // string result = null;
            string result = null;
            string _jsonData = JsonConvert.SerializeObject(P_PROMPT_CODE).ToString();
            var _result = sfcClient.Execute(new QuerySingleParameterModel
            {
                CommandText = "SFIS1.GET_PROMPT_MESSAGE",
                SfcCommandType = SfcCommandType.StoredProcedure,
                SfcParameters = new List<SfcParameter>()
                {
                    new SfcParameter{Name="P_PROMPT_CODE",Value=_jsonData,SfcParameterDataType=SfcParameterDataType.Varchar2,SfcParameterDirection=SfcParameterDirection.Input },
                    new SfcParameter{Name="RES",SfcParameterDataType=SfcParameterDataType.Varchar2,SfcParameterDirection=SfcParameterDirection.Output}
                }
            });
            dynamic _ads = _result.Data;
            result = _ads[0]["RES"];
            //try
            //{
            //    OracleParameter[] parameter = new OracleParameter[2]
            //    {
            //        new OracleParameter("P_PROMPT_CODE",OracleDbType.Varchar2, 25),
            //        new OracleParameter("RES",OracleDbType.Varchar2, 300)
            //    };

            //        parameter[0].Direction = ParameterDirection.Input;
            //    parameter[1].Direction = ParameterDirection.Output;
            //    parameter[0].Value = P_PROMPT_CODE;
            //    result = DBHelper.RunProcedure("SFIS1.GET_PROMPT_MESSAGE", parameter);
            //}
            //catch (Exception ex)
            //{
            //    throw new Exception(ex.ToString());
            //}
            //finally
            //{
            //    DBHelper.getConnection.Close();
            //}
            return result;
        }
        //public static string ExecCheckRouteProcedure(string line, string myGroup, string sn, DBHelper db)
        //{
        //    string result = null;
        //    try
        //    {
        //        OracleParameter[] parameter = new OracleParameter[4]
        //        {
        //            new OracleParameter("LINE",OracleDbType.Varchar2, 25),
        //            new OracleParameter("MYGROUP",OracleDbType.Varchar2, 25),
        //            new OracleParameter("DATA",OracleDbType.Varchar2, 100),
        //            new OracleParameter("RES",OracleDbType.Varchar2, 250)
        //        };

        //        for (int i = 0; i < parameter.Length - 1; i++)
        //        {
        //            parameter[i].Direction = ParameterDirection.Input;
        //        }
        //        parameter[3].Direction = ParameterDirection.Output;

        //        parameter[0].Value = line;
        //        parameter[1].Value = myGroup;
        //        parameter[2].Value = sn;

        //        result = db.RunProcedure("SFIS1.CHECK_ROUTE", parameter);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.ToString());
        //    }
        //    return result;
        //}
        public static DataTable GetR107BySNERICSSON(string sn, DBHelper db)
        {
            DataTable dt = null;
            try
            {

                string sql = @"SELECT DISTINCT A.SERIAL_NUMBER,
                                                A.MO_NUMBER,
                                                A.MODEL_NAME,
                                                A.VERSION_CODE,
                                                A.SHIPPING_SN,
                                                A.SHIPPING_SN2,
                                                A.BILL_NO,
                                                A.TRACK_NO,
                                                A.PO_NO,
                                                A.PMCC,
                                                A.MSN, 
                                                '1' QTY, 
                                                'DU5' FACTORYCODE,                                                         
                                                (SELECT TO_CHAR(PRINT_TIME, 'YYYYMMDD') FROM SFISM4.R_ERICSSON_CSN_T
                                                        WHERE SERIAL_NUMBER = A.SERIAL_NUMBER) DATECODE
                                    FROM SFISM4.R_WIP_TRACKING_T A WHERE A.SERIAL_NUMBER = :SN OR A.SHIPPING_SN = :SN OR A.SHIPPING_SN2 = :SN
                                            AND ROWNUM = 1";

                OracleParameter[] parameter = new OracleParameter[]
                {
                     new OracleParameter(":SN", sn),
   
                };
                dt = db.DoSelectQuery(string.Format(sql, parameter), null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }

        //Get R107 Info By SSN
        public static DataTable GetR107SNInfoBySSN(string InSSN,DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = @"SELECT * FROM SFISM4.R_WIP_TRACKING_T 
                               WHERE SHIPPING_SN=:SSN AND ROWNUM=1 ";
                OracleParameter[] parameter = new OracleParameter[]
                {
                     new OracleParameter(":SSN", InSSN)
  
                };
                dt = db.DoSelectQuery(string.Format(sql, parameter), null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }

        //Get R107 Info By SN
        public static DataTable GetR107SNInfoBySN(string InSN,DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = @"SELECT * FROM SFISM4.R_WIP_TRACKING_T 
                               WHERE SERIAL_NUMBER=:SN AND ROWNUM=1 ";
                OracleParameter[] parameter = new OracleParameter[]
                {
                     new OracleParameter(":SN", InSN)
  
                };
                dt = db.DoSelectQuery(string.Format(sql, parameter), null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }

        public static DataTable GetR107ByIMEI(string IMEI,DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = @"SELECT SERIAL_NUMBER,MO_NUMBER,MODEL_NAME,VERSION_CODE,SHIPPING_SN,SHIPPING_SN2 FROM SFISM4.R_WIP_TRACKING_T 
                               WHERE SHIPPING_SN=:IMEI ";
                OracleParameter[] parameter = new OracleParameter[]
                {
                     new OracleParameter(":IMEI", IMEI)
  
                };
                dt = db.DoSelectQuery(string.Format(sql, parameter), null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }

        public static DataTable GetR107ByReelNo(string reelNo, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string  sql = @"SELECT * FROM SFISM4.R_WIP_TRACKING_T WHERE TRAY_NO =:REELNO ";
                OracleParameter[] parameter = new OracleParameter[]
                     {
                       new OracleParameter(":REELNO",reelNo),
                     };
                dt = db.DoSelectQuery(string.Format(sql, parameter), null);

            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable GetR107ByReelNo_mo(string reelNo,DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = @"SELECT distinct MO_NUMBER FROM SFISM4.R_WIP_TRACKING_T WHERE TRAY_NO =:REELNO ";
                OracleParameter[] parameter = new OracleParameter[]
                     {
                       new OracleParameter(":REELNO",reelNo),
                     };
                dt = db.DoSelectQuery(string.Format(sql, parameter), null);

            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable GetR108BySN(string sn, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = @"SELECT A.*,B.MODEL_NAME MODEL_NAME FROM SFISM4.R_WIP_KEYPARTS_T A,SFISM4.R_WIP_TRACKING_T B 
                                WHERE A.SERIAL_NUMBER=B.SERIAL_NUMBER 
                                AND (B.SERIAL_NUMBER=:SN OR B.SHIPPING_SN =:SN) 
                                AND A.GROUP_NAME='ASSY5'";
                OracleParameter[] parameter = new OracleParameter[]
                {
                     new OracleParameter(":SN", sn),
   
                };
                dt = db.DoSelectQuery(string.Format(sql, parameter), null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }

        public static DataTable GetStockNoQty(string VarStockNo,DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = @"SELECT COUNT(SERIAL_NUMBER) QTY FROM SFISM4.R_WIP_TRACKING_T WHERE STOCK_NO = :STOCKNO ";
                OracleParameter[] parameter = new OracleParameter[]
                {              
                    new OracleParameter(":STOCKNO", VarStockNo)      
                };
                dt = db.DoSelectQuery(string.Format(sql, parameter), null);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
        }

        public static DataTable Get_WPON_BySN(string sn,DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = @"SELECT A.SERIAL_NUMBER,
                                       A.MO_NUMBER,
                                       A.MODEL_NAME,
                                       A.VERSION_CODE,
                                       A.SHIPPING_SN,
                                       B.KEY_PART_SN,
                                       C.MAC1,
                                       C.MAC2
                                  FROM SFISM4.R_WIP_TRACKING_T A,
                                       SFISM4.R_WIP_KEYPARTS_T B,
                                       SFISM4.R_PRINT_INPUT_T  C
                                 WHERE (A.SERIAL_NUMBER = :SN OR A.SHIPPING_SN = :SN)
                                   AND A.SERIAL_NUMBER = B.SERIAL_NUMBER
                                   AND B.GROUP_NAME = 'ASSY1'
                                   AND B.KEY_PART_SN LIKE 'EB%'
                                   AND B.KEY_PART_SN = C.SERIAL_NUMBER";
                OracleParameter[] parameter = new OracleParameter[]
                {
                     new OracleParameter(":SN", sn)
  
                };
                dt = db.DoSelectQuery(string.Format(sql, parameter), null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }

        public static DataTable GetModelType(string model,DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = @"SELECT UPPER(MODEL_SERIAL) MODEL_SERIAL FROM SFIS1.C_MODEL_DESC_T 
                                WHERE MODEL_NAME =:MODEL AND ROWNUM = 1 ";
                OracleParameter[] parameter = new OracleParameter[]
                {
                     new OracleParameter(":MODEL", model)
  
                };
                dt = db.DoSelectQuery(string.Format(sql, parameter), null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }

        public static DataTable GetT77BySN(string sn,DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = @"SELECT A.SERIAL_NUMBER, 
                                      A.MO_NUMBER, 
                                      A.MODEL_NAME,
                                      A.VERSION_CODE,
                                      A.SHIPPING_SN,
                                      A.SHIPPING_SN2, 
                                      A.BILL_NO, 
                                      A.TRACK_NO, 
                                      A.PO_NO, 
                                      A.PMCC, 
                                      A.MSN,
                                      TO_CHAR(B.FT_TIME,'YYYYMMDD') SFIS_DATE
                                 FROM SFISM4.R_WIP_TRACKING_T A, SFISM4.R_T77T943_CSNMAC_T B
                                WHERE A.SERIAL_NUMBER = B.SERIAL_NUMBER
                                  AND (A.SERIAL_NUMBER=:SN OR A.SHIPPING_SN=:SN OR A.SHIPPING_SN2=:SN)";
                OracleParameter[] parameter = new OracleParameter[]
                {
                     new OracleParameter(":SN", sn)
  
                };
                dt = db.DoSelectQuery(string.Format(sql, parameter), null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }

        public static DataTable CheckT77SN(string sn,DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = @"SELECT * FROM SFISM4.R_T77T943_CSNMAC_T
                                WHERE CUST_SN = (SELECT SUBSTR(:SN, 1, 9) || (SUBSTR(:SN, 10, 5) + 21450) NEWSN 
                                                    FROM DUAL)";
                OracleParameter[] parameter = new OracleParameter[]
                {
                     new OracleParameter(":SN", sn)
  
                };
                dt = db.DoSelectQuery(string.Format(sql, parameter), null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable GetWip(string sField, string sValue, SfcHttpClientV2 sfcClient)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"SELECT * FROM SFISM4.R_WIP_TRACKING_T WHERE {0} = '{1}' ", sField, sValue);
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
        public static DataTable Getr107serial_number(string sn,DBHelper db)
        {
            DataTable dt = null;

            try
            {
                string sql = string.Format(@"select * from sfism4.r_wip_tracking_t where serial_number='{0}' and rownum=1 ", sn);
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable Getr107CHECKNOHHINPUTAirspan(string sn,string mo, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"select count(*) aa from sfism4.r_wip_tracking_t where scrap_flag='0' and length(serial_number)=length('{0}')+ length('{1}') and serial_number like'{0}%'  ", sn, mo);
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        //根據指定SN和指定站位和當前時間當前站位比較的分鐘數
        public static DataTable PRINT_TABLE(string MAC,string wpakey, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"SELECT * FROM SFISM4.R_PRINT_INPUT_T where (SSN1='{1}' OR MAC1='{0}') AND ROWNUM=1 ", MAC, wpakey);
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable R_DATA_INPUT_T(string MAC, string wpakey, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"SELECT * FROM SFISM4.R_DATA_INPUT_T@NNATDSFC where (SSN8='{1}' OR MAC1='{0}') AND ROWNUM=1 ", MAC, wpakey);
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable NNDB_PRINT_TABLE(string MAC, string wpakey, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"SELECT * FROM SFISM4.R_PRINT_INPUT_T@NNATDSFC where (SSN8='{1}' OR MAC1='{0}') AND ROWNUM=1 ", MAC, wpakey);
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable NNDB_R_MO_EXT4_T(string MAC, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"select * from SFISM4.R_MO_EXT4_T@nnatdsfc where '{0}' between ITEM_1 and ITEM_2 AND ROWNUM=1 ", MAC);
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable CHECK_NN_DB(DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"select * from sfis1.c_parameter_ini WHERE PRG_NAME = 'SHOPFLOOR-PM_IMPORT_MAC' AND VR_ITEM = 'SHOPFLOOR-PM_IMPORT_MAC' AND VR_NAME='CHECK_NN_DB' AND VR_VALUE='TRUE' ");
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable wpakey_wpspin_TABLE(string MAC, string wpakey, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"SELECT * FROM SFISM4.r_wpakey_wpspin_t where (WPAKEY1='{1}' OR SERIAL_NUMBER='{0}') AND ROWNUM=1 ", MAC, wpakey);
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable PRINT_PM_IMPORT_MAC(string MODEL, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"SELECT MO_NUMBER UIMODEL,COUNT(MAC1) QTY FROM SFISM4.R_PRINT_INPUT_T where MODEL_NAME=MO_NUMBER AND GROUP_NAME='PM_IMPORT_MAC' AND PRINT_FLAG='N' AND MO_NUMBER='{0}' GROUP BY MO_NUMBER", MODEL);
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable PRINT_IN_STATION_TIME(string MODEL,string begintime,string endtime, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"SELECT ROWNUM,SSN1,MAC1,IN_STATION_TIME FROM SFISM4.R_PRINT_INPUT_T where MO_NUMBER='{0}' AND MODEL_NAME=MO_NUMBER AND GROUP_NAME='PM_IMPORT_MAC' AND PRINT_FLAG='N' AND IN_STATION_TIME BETWEEN TO_DATE('{1}','YYYYMMDD HH24:MI:SS') AND TO_DATE('{2}','YYYYMMDD HH24:MI:SS') ", MODEL, begintime, endtime);
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable PRINT_MOSSN11(string MODEL, string begintime, string endtime, string MACPrafix, string empNo, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"SELECT DISTINCT SSN11 FROM SFISM4.R_PRINT_INPUT_T where MO_NUMBER='{0}' AND MODEL_NAME=MO_NUMBER AND GROUP_NAME='PM_IMPORT_MAC' AND PRINT_FLAG='N' and MAC1 like'{3}%'  AND IN_STATION_TIME BETWEEN TO_DATE('{1}','YYYYMMDD HH24:MI:SS') AND TO_DATE('{2}','YYYYMMDD HH24:MI:SS') and INSTR(ssn12, '{4}') >0 ", MODEL, begintime, endtime, MACPrafix, empNo);
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable PRINT_MOSSN11newodl(string MODEL, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"SELECT * FROM SFISM4.R_PRINT_INPUT_T where MO_NUMBER='{0}' AND MODEL_NAME=MO_NUMBER AND GROUP_NAME='PM_IMPORT_MAC' AND PRINT_FLAG='N' ", MODEL);
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        
        public static DataTable PRINT_IN_STATION_TIMEMACPrafix(string MODEL, string begintime, string endtime,string MACPrafix,string empNo, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"SELECT ROWNUM,SSN1,MAC1,IN_STATION_TIME FROM SFISM4.R_PRINT_INPUT_T where MO_NUMBER='{0}' AND MODEL_NAME=MO_NUMBER AND GROUP_NAME='PM_IMPORT_MAC' AND PRINT_FLAG='N' and MAC1 like'{3}%'  AND IN_STATION_TIME BETWEEN TO_DATE('{1}','YYYYMMDD HH24:MI:SS') AND TO_DATE('{2}','YYYYMMDD HH24:MI:SS') and INSTR(ssn12, '{4}') >0 ", MODEL, begintime, endtime, MACPrafix, empNo);
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static int PRINTupdate_IN_STATION_TIMEMACPrafix(string odlmodel, string begintime, string endtime, string MACPrafix, string empNo,string strwo, string newmodel, DBHelper db)
        {
            int result = 0;
            try
            {
                string sql = string.Format(@"UPDATE  SFISM4.R_PRINT_INPUT_T  SET MODEL_NAME='{6}',MO_NUMBER='{6}',ssn12=ssn12||'{4}',SSN11=TO_CHAR(SYSDATE,'YYYYMMDDHH24MI') where MO_NUMBER='{0}' AND MODEL_NAME=MO_NUMBER AND GROUP_NAME='PM_IMPORT_MAC' AND PRINT_FLAG='N' and MAC1 like'{3}%'  AND IN_STATION_TIME BETWEEN TO_DATE('{1}','YYYYMMDD HH24:MI:SS') AND TO_DATE('{2}','YYYYMMDD HH24:MI:SS') and INSTR(ssn12, '{4}') >0 and SSN11='{5}'", odlmodel, begintime, endtime, MACPrafix, empNo, strwo,newmodel);
                result = db.ExecuteNonQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return result;
        }
        public static int PRINTupdate_IN_STATION_TIMEMACPrafixnewodl(string odlmodel, string newmodel, string empNo, DBHelper db)
        {
            int result = 0;
            try
            {
                string sql = string.Format(@"UPDATE  SFISM4.R_PRINT_INPUT_T  SET MODEL_NAME='{1}',MO_NUMBER='{1}',ssn12=ssn12||'{2}',SSN11=TO_CHAR(SYSDATE,'YYYYMMDDHH24MI') where MO_NUMBER='{0}' AND MODEL_NAME=MO_NUMBER AND GROUP_NAME='PM_IMPORT_MAC' AND PRINT_FLAG='N'", odlmodel, newmodel, empNo);
                result = db.ExecuteNonQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return result;
        }
        public static int update_waibaoctn(string c_ctn, string Status, DBHelper db)
        {
            int result = 0;
            try
            {
                string sql = string.Format(@"update SFISM4.R_WIP_TRACKING_T set IMEI='Receive' WHERE MCARTON_NO='{0}' AND IMEI='{1}'", c_ctn, Status);
                result = db.ExecuteNonQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return result;
        }
        public static int UnlinklinkSN(string c_ctn, string Status, DBHelper db)
        {
            int result = 0;
            try
            {
                string sql = string.Format(@"update SFISM4.R_WIP_TRACKING_T set IMEI='N/A',MCARTON_NO='N/A',CARTON_NO='N/A' WHERE MCARTON_NO='{0}' AND IMEI='PRINT_CTN' AND WIP_GROUP='PCB_STOCKIN'", c_ctn, Status);
                result = db.ExecuteNonQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return result;
        }
        public static DataTable MACPrafixupdate(string MODEL, string begintime, string endtime, string MACPrafix, string empNo, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"SELECT ROWNUM,SSN1,MAC1,IN_STATION_TIME FROM SFISM4.R_PRINT_INPUT_T where MO_NUMBER='{0}' AND MODEL_NAME=MO_NUMBER AND GROUP_NAME='PM_IMPORT_MAC' AND PRINT_FLAG='N' and MAC1 like'{3}%'  AND IN_STATION_TIME BETWEEN TO_DATE('{1}','YYYYMMDD HH24:MI:SS') AND TO_DATE('{2}','YYYYMMDD HH24:MI:SS') and INSTR(ssn12, '{4}') >0 ", MODEL, begintime, endtime, MACPrafix, empNo);
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable r_wpakey_wpspin_t_MO(string MO, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"SELECT MAC1,WPAKEY,WPAKEY1 FROM SFISM4.r_wpakey_wpspin_t where MO_NUMBER='{0}'", MO);
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable r_wpakey_wpspin_t_wpakey( DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"SELECT SFIS1.RANDOM_STRING('23467acefhjkmnpqrtuvwyzACEFHJKMNPQRTUVWXYZ',6) as wpakey FROM DUAL");
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable shippinglistimei(string dn, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"SELECT DISTINCT ROWNUM,A.INVOICE,C.SSN2 FROM SFISM4.R_BPCS_INVOICE_T A,SFISM4.Z107 B,SFISM4.R_CUSTSN_T C
WHERE A.TCOM=B.SHIP_NO AND B.SHIPPING_SN=C.SERIAL_NUMBER  AND A.INVOICE='{0}'  ORDER BY ROWNUM ASC", dn);
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable shippinglistimeiHEDN(string dn,string strdn, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"SELECT DISTINCT  ROWNUM,'{1}' INVOICE,C.SSN2 FROM SFISM4.R_BPCS_INVOICE_T A,SFISM4.Z107 B,SFISM4.R_CUSTSN_T C
WHERE A.TCOM=B.SHIP_NO AND B.SHIPPING_SN=C.SERIAL_NUMBER  AND A.INVOICE='{0}'  ORDER BY ROWNUM ASC", dn, strdn);
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable PC_Query(string dn, DBHelper db, string DATA,string table)
        {
            DataTable dt = null;
            string sql = "";
            try
            {
                sql = string.Format(@"SELECT REPLACE (REPLACE (SQL_TEXT, 'INPUNT',''{0}''), 'ShopFloor_TABEL','{2}') SQL_TEXT  FROM  sfis1.c_model_ship_data_T WHERE MODEL_NAME='ShopFloor' and FILE_FORMAT='PC_Query' AND FTP_ADDRESS='{1}'", dn, DATA, table);
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable DUAL_Query(string dn, DBHelper db,string DATA)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"select DISTINCT SERIAL_NUMBER,MO_NUMBER,MODEL_NAME,TEST_TIME,TEST_CODE,TEST_STATION,TEST_GROUP,REASON_CODE,DUTY_STATION,DUTY_TYPE,ERROR_ITEM_CODE,LOCATION_CODE from sfism4.r109 where serial_number in ({0})", dn,DATA);
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }

        public static DataTable DUAL(string dn, DBHelper db, string DATA)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"SELECT '' SERIAL_NUMBER,'' MO_NUMBER,'' MODEL_NAME,'' TEST_TIME,'' TEST_CODE,'' TEST_STATION,'' TEST_GROUP,'' REASON_CODE,'' DUTY_STATION,'' DUTY_TYPE,'' ERROR_ITEM_CODE，'' LOCATION_CODE FROM DUAL", dn, DATA);
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable MACACQuery(string DATA, string MODEL,string groupName, string dateTimeString, string selectedHour, string dateTimeENDString, string selectedMinute, DBHelper db)
        {
            DataTable dt = null;
            string sql = "";
            try
            {
                if (MODEL == "Query Import Mac")
                {
                    sql = string.Format(@"SELECT DISTINCT  A.MODEL_NAME AS UI_MODEL,(SELECT COUNT(*)  FROM SFISM4.R_PRINT_INPUT_T B  WHERE  B.MODEL_NAME = A.MODEL_NAME  AND A.PRINT_FLAG =B.PRINT_FLAG  AND B.GROUP_NAME = 'PM_IMPORT_MAC') AS QTY,A.PRINT_FLAG
FROM   SFISM4.R_PRINT_INPUT_T A
WHERE   A.MODEL_NAME IN({0})
ORDER BY  UI_MODEL  DESC", DATA);
                    //sql = sql.Trim().Replace("999999999", DATA);
                }
                else if (MODEL == "UI MODEL")
                {
                    sql = string.Format(@"SELECT MO_NUMBER,MAC1,SSN1,SSN12,IN_STATION_TIME FROM SFISM4.R_PRINT_INPUT_T A where A.MODEL_NAME=A.MO_NUMBER 
AND A.GROUP_NAME='PM_IMPORT_MAC' AND A.PRINT_FLAG='N' AND A.MO_NUMBER IN({0})  order by MAC1 desc", DATA);
                }
                else if (MODEL == "Z107_SHIPPING")
                {
                    sql = string.Format(@"select * from sfism4.z107 where mo_number in ({0}) and WIP_GROUP='SHIPPING'", DATA);
                }
                else if (MODEL == "Z107_FG")
                {
                    sql = string.Format(@"select * from sfism4.z107 where mo_number in ({0}) and WIP_GROUP='FG'", DATA);
                }
                else if (MODEL == "R107_LINE")
                {
                    sql = string.Format(@"select * from sfism4.r107 where mo_number in ({0}) and SERIAL_NUMBER not in(
select SERIAL_NUMBER from sfism4.z107 where mo_number in ({0})) ", DATA);
                }
                else if (MODEL == "MAC_MO_Query_SHIPPING")
                {
                    sql = string.Format(@"select b.CUST_PO,a.* from sfism4.z107 a ,sfism4.r_bpcs_invoice_t b where b.tcom =a.SHIP_NO and a.SERIAL_NUMBER in(
select SERIAL_NUMBER from sfism4.r108 where KEY_PART_SN in(
select SERIAL_NUMBER from sfism4.R107 where mo_number in ({0})) and KEY_PART_NO<>'MACID')", DATA);
                }
                else if (MODEL == "MAC_MO_Query_FG")
                {
                    sql = string.Format(@"select * from sfism4.z107 where SERIAL_NUMBER in(
select SERIAL_NUMBER from sfism4.r108 where KEY_PART_SN in(
select SERIAL_NUMBER from sfism4.R107 where mo_number in ({0})) and KEY_PART_NO<>'MACID') AND  INSTR (WIP_GROUP, 'FG') > 0", DATA);
                }
                else if (MODEL == "MAC_MO_Query_LINE")
                {
                    sql = string.Format(@"select * from sfism4.R107 where SERIAL_NUMBER in(
select SERIAL_NUMBER from sfism4.r108 where KEY_PART_SN in(
select SERIAL_NUMBER from sfism4.R107 where mo_number in ({0})) and KEY_PART_NO<>'MACID') AND SERIAL_NUMBER NOT IN(
select SERIAL_NUMBER from sfism4.z107 where SERIAL_NUMBER in(
select SERIAL_NUMBER from sfism4.r108 where KEY_PART_SN in(
select SERIAL_NUMBER from sfism4.R107 where mo_number in ({0})) and KEY_PART_NO<>'MACID'))", DATA);
                }
                else if (MODEL == "Yield Data")
                {
                    if (DATA.Trim() == "")
                    {
                        return null;
                    }
                    sql = string.Format(@"Select r.Model_name,r.GROUP_NAME,station_name,SUM(R.WIP_QTY) WIP_QTY, sum(R.FIRST_FAIL_QTY) FIRST_Fail_qty,sum(R.REPAIR_QTY) 
REPAIR_QTY,  sum(R.PASS_QTY) Pass_qty,SUM(R.FAIL_QTY) FAIL_QTY, DECODE(SUM (r.wip_qty),0,0, to_number(to_char(((SUM(R.WIP_QTY) 
- sum(R.FIRST_FAIL_QTY))/SUM(R.WIP_QTY))*100,'990.99')))||'%' FPRATE,DECODE(SUM (r.wip_qty),0,0,
to_number(to_char(sum(R.PASS_QTY)/SUM(R.WIP_QTY)*100,'990.99')))||'%' PWRATE,DECODE(SUM (r.wip_qty),0,0,
to_number(to_char((1-sum(R.PASS_QTY)/SUM(R.WIP_QTY))*100,'990.99')))||'%' FWRATE,DECODE(SUM (r.wip_qty),0,0,
to_number(to_char((sum(R.FIRST_FAIL_QTY)-sum(REPAIR_QTY))/SUM(R.WIP_QTY)*100,'990.99')))||'%'  FRWRATE  FROM ( SELECT WORK_DATE,
 WORK_SECTION, MO_NUMBER, MODEL_NAME, VERSION_CODE, LINE_NAME, SECTION_NAME, GROUP_NAME, STATION_NAME, WIP_QTY, PASS_QTY,
 FAIL_QTY, FIRST_FAIL_QTY, REPAIR_QTY, RETEST_QTY, REPASS_QTY FROM SFISM4.R_STATION_ATE_T) R WHERE R.WORK_DATE 
||trim(to_char(Work_Section,'00')) >= ('{1}' || '{2}') AND R.WORK_DATE ||trim(to_char(work_Section,'00')) < ('{3}'|| 
'{4}') and (r.model_name in({0})) Group by  station_name, r.Model_name, R.GROUP_NAME ORDER by  r.Model_name, 
R.GROUP_NAME", DATA, dateTimeString, selectedHour, dateTimeENDString, selectedMinute);
                }
                else if (MODEL == "Check quality rate by time")
                {
                    sql = string.Format(@"Select DISTINCT r.Model_name,r.GROUP_NAME,DECODE(SUM (r.wip_qty),0,0,
to_number(to_char(sum(R.PASS_QTY)/SUM(R.WIP_QTY)*100,'990.99')))||'%' PWRATE  FROM ( SELECT WORK_DATE,
 WORK_SECTION, MO_NUMBER, MODEL_NAME, VERSION_CODE, LINE_NAME, SECTION_NAME, GROUP_NAME, STATION_NAME, WIP_QTY, PASS_QTY,
 FAIL_QTY, FIRST_FAIL_QTY, REPAIR_QTY, RETEST_QTY, REPASS_QTY FROM SFISM4.R_STATION_ATE_T) R WHERE R.WORK_DATE 
||trim(to_char(Work_Section,'00')) >= ('{1}' || '{2}') AND R.WORK_DATE ||trim(to_char(work_Section,'00')) < ('{3}'|| 
'{4}') and (r.model_name in({0})) Group by  station_name, r.Model_name, R.GROUP_NAME ORDER by  r.Model_name, 
R.GROUP_NAME", DATA, dateTimeString, selectedHour, dateTimeENDString, selectedMinute);
                }
                else if (MODEL == "SHIPPINGDATA_DN_AC")
                {
                    //                    sql = string.Format(@"SELECT  DISTINCT
                    //    E.TO_NO, 
                    //    LISTAGG(B.INVOICE, ', ') WITHIN GROUP (ORDER BY B.INVOICE) AS DN_NO,
                    //    E.SO_NUMBER,
                    //    E.CUST_PO,
                    //    A.SERIAL_NUMBER,
                    //    A.model_name as FXN_MODEL,
                    //    E.MODEL_DESC AS UI_MODEL, 
                    //    A.MO_NUMBER,
                    //    F.MAC1 AS MAC,
                    //    F.WPAKEY1 AS MAC_AC,
                    //    C.SSN2 AS IMEI,
                    //    F.BOM_VERSION,
                    //    F.FCD_VERSION,
                    //    F.WPAKEY
                    //FROM 
                    //    sfism4.z107 A
                    //JOIN 
                    //    sfism4.r_bpcs_invoice_t B ON A.SHIP_NO = B.TCOM
                    //JOIN 
                    //    SFISM4.R_WIP_KEYPARTS_T D ON A.SERIAL_NUMBER = D.SERIAL_NUMBER  
                    //JOIN 
                    //    sfism4.r_custsn_t C ON D.KEY_PART_SN = C.SERIAL_NUMBER  
                    //JOIN 
                    //    sfism4.R_SAP_DN_DETAIL_T E ON B.INVOICE = E.DN_NO  
                    //JOIN 
                    //    sfism4.R_WPAKEY_WPSPIN_T F ON D.KEY_PART_SN = F.SERIAL_NUMBER 
                    //WHERE 
                    //    B.TCOM IN (SELECT TCOM FROM sfism4.r_bpcs_invoice_t WHERE INVOICE IN ({0}))
                    //GROUP BY 
                    //    E.TO_NO, 
                    //    E.SO_NUMBER,
                    //    E.CUST_PO,
                    //    A.SERIAL_NUMBER,
                    //    A.model_name,
                    //    E.MODEL_DESC, 
                    //    A.MO_NUMBER,
                    //    F.MAC1,
                    //    F.WPAKEY1,
                    //    C.SSN2,
                    //     F.BOM_VERSION,
                    //    F.FCD_VERSION,
                    //    F.WPAKEY
                    //ORDER BY 
                    //    A.SERIAL_NUMBER", DATA);
                    sql = string.Format(@"SELECT  DISTINCT
    E.TO_NO, 
    LISTAGG(B.INVOICE, ', ') WITHIN GROUP (ORDER BY B.INVOICE) AS DN_NO,
    A.SERIAL_NUMBER,
    A.model_name as FXN_MODEL,
    E.MODEL_DESC AS UI_MODEL, 
    E.SO_NUMBER,
    E.CUST_PO,
    E.CREATE_DATE AS CREATE_DN_DATE,
    B.FINISH_DATE AS SHIPPING_TIME,
    B.TCOM AS SHIP_NO,
    DECODE(B.SHIPPING_QTY,NULL,'NOT SHIP','SHIPPED') AS STATUS,
    A.MO_NUMBER AS PK_MO_NUMBER,
    F.MO_NUMBER AS ASSY_MO_NUMBER,
    F.MODEL_NAME AS FXN_ASSY_MODEL,
    F.OS_VERSION AS ME_BOM_VERSION,
    F.MAC1 AS MAC,
    F.WPAKEY1 AS MAC_AC,
    C.SSN2 AS IMEI,
    G.KEY_PART_NO AS FXN_MB_MODEL,
    F.BOM_VERSION,
    F.FCD_VERSION,
    F.WPAKEY
FROM 
    sfism4.z107 A
JOIN 
    sfism4.r_bpcs_invoice_t B ON A.SHIP_NO = B.TCOM
JOIN 
    SFISM4.R_WIP_KEYPARTS_T D ON A.SERIAL_NUMBER = D.SERIAL_NUMBER  
JOIN 
    sfism4.r_custsn_t C ON D.KEY_PART_SN = C.SERIAL_NUMBER  
JOIN 
    sfism4.R_SAP_DN_DETAIL_T E ON B.INVOICE = E.DN_NO  
JOIN 
    sfism4.R_WPAKEY_WPSPIN_T F ON D.KEY_PART_SN = F.SERIAL_NUMBER
JOIN 
    sfism4.R_WIP_KEYPARTS_T G ON F.MAC1 = G.SERIAL_NUMBER  AND  G.KEY_PART_NO<>'MACID'  
WHERE 
    B.TCOM IN (SELECT TCOM FROM sfism4.r_bpcs_invoice_t WHERE INVOICE IN ({0}))
GROUP BY 
    E.TO_NO, 
    B.INVOICE,
    A.SERIAL_NUMBER,
    A.model_name,
    E.MODEL_DESC, 
    E.SO_NUMBER,
    E.CUST_PO,
    E.CREATE_DATE,
    B.FINISH_DATE,
    B.TCOM,
    B.SHIPPING_QTY,
    A.MO_NUMBER ,
    F.MO_NUMBER,
    F.MODEL_NAME,
    F.OS_VERSION, 
    F.MAC1,
    F.WPAKEY1,
    C.SSN2,
    G.KEY_PART_NO,
    F.BOM_VERSION,
    F.FCD_VERSION,
    F.WPAKEY
ORDER BY 
    A.SERIAL_NUMBER", DATA);
                }
                else if (MODEL == "FEN_HE_DN")
                {
                    sql = string.Format(@"SELECT  DISTINCT
    E.TO_NO, 
   (select LISTAGG(invoice, ', ') WITHIN GROUP (ORDER BY invoice) AS invoice from sfism4.r_bpcs_invoice_t where tcom =B.TCOM) AS DN_NO,
    A.SERIAL_NUMBER,
    A.model_name as FXN_MODEL,
    E.MODEL_DESC AS UI_MODEL, 
    CASE 
    WHEN (select COUNT(DISTINCT SO_NUMBER) from sfism4.R_SAP_DN_DETAIL_T where  DN_NO IN (select invoice from sfism4.r_bpcs_invoice_t where tcom =B.TCOM) )=1 THEN E.SO_NUMBER
    ELSE (select LISTAGG(SO_NUMBER, ', ') WITHIN GROUP (ORDER BY SO_NUMBER) AS SO_NUMBER from sfism4.R_SAP_DN_DETAIL_T where  DN_NO IN (select invoice from sfism4.r_bpcs_invoice_t where tcom =B.TCOM) )
    END AS SO_NUMBER,
    CASE 
    WHEN (select COUNT(DISTINCT CUST_PO) from sfism4.R_SAP_DN_DETAIL_T where  DN_NO IN (select invoice from sfism4.r_bpcs_invoice_t where tcom =B.TCOM))=1 THEN E.CUST_PO
    ELSE (select LISTAGG(CUST_PO, ', ') WITHIN GROUP (ORDER BY CUST_PO) AS CUST_PO from sfism4.R_SAP_DN_DETAIL_T where  DN_NO IN (select invoice from sfism4.r_bpcs_invoice_t where tcom =B.TCOM) )
    END AS CUST_PO,
    B.FINISH_DATE AS SHIPPING_TIME,
    B.TCOM AS SHIP_NO,
    DECODE(B.SHIPPING_QTY,NULL,'NOT SHIP','SHIPPED') AS STATUS,
    A.MO_NUMBER AS PK_MO_NUMBER,
    F.MO_NUMBER AS ASSY_MO_NUMBER,
    F.MODEL_NAME AS FXN_ASSY_MODEL,
    F.OS_VERSION AS ME_BOM_VERSION,
    F.MAC1 AS MAC,
    F.WPAKEY1 AS MAC_AC,
    C.SSN2 AS IMEI,
       CASE 
    WHEN (select  COUNT(DISTINCT KEY_PART_NO) from sfism4.R_WIP_KEYPARTS_T where F.MAC1 = SERIAL_NUMBER AND KEY_PART_NO<>'MACID' )=1 THEN G.KEY_PART_NO
    ELSE (select LISTAGG(KEY_PART_NO, ', ') WITHIN GROUP (ORDER BY KEY_PART_NO) AS KEY_PART_NO from sfism4.R_WIP_KEYPARTS_T where F.MAC1 = SERIAL_NUMBER  AND KEY_PART_NO<>'MACID')
    END AS FXN_MB_MODEL,
    F.BOM_VERSION,
    F.FCD_VERSION,
    F.WPAKEY
FROM 
    sfism4.z107 A
JOIN 
    sfism4.r_bpcs_invoice_t B ON A.SHIP_NO = B.TCOM
JOIN 
    SFISM4.R_WIP_KEYPARTS_T D ON A.SERIAL_NUMBER = D.SERIAL_NUMBER  
JOIN 
    sfism4.r_custsn_t C ON D.KEY_PART_SN = C.SERIAL_NUMBER  
JOIN 
    sfism4.R_SAP_DN_DETAIL_T E ON B.INVOICE = E.DN_NO  
JOIN 
    sfism4.R_WPAKEY_WPSPIN_T F ON D.KEY_PART_SN = F.SERIAL_NUMBER
JOIN 
    sfism4.R_WIP_KEYPARTS_T G ON F.MAC1 = G.SERIAL_NUMBER   AND  G.KEY_PART_NO<>'MACID'  
WHERE 
    B.TCOM IN (SELECT TCOM FROM sfism4.r_bpcs_invoice_t WHERE INVOICE IN ({0}))
GROUP BY 
    E.TO_NO, 
    B.INVOICE,
    A.SERIAL_NUMBER,
    A.model_name,
    E.MODEL_DESC, 
    E.SO_NUMBER,
    E.CUST_PO,
    B.FINISH_DATE,
    B.TCOM,
    B.SHIPPING_QTY,
    A.MO_NUMBER ,
    F.MO_NUMBER,
    F.MODEL_NAME,
    F.OS_VERSION, 
    F.MAC1,
    F.WPAKEY1,
    C.SSN2,
    G.KEY_PART_NO,
    F.BOM_VERSION,
    F.FCD_VERSION,
    F.WPAKEY
ORDER BY 
    A.SERIAL_NUMBER", DATA);
                }
                else if (MODEL == "DN_PO")
                {
                    sql = string.Format(@" SELECT nvl(sum(SHIPPING_QTY),'0') as SHIPPING_QTY FROM SFISM4.R_BPCS_INVOICE_T WHERE TCOM IN (select TCOM from sfism4.r_bpcs_invoice_t where INVOICE in ({0})) ", DATA);
                }
                else if (MODEL == "WaveChart")
                {
                    sql = string.Format(@" select WORK_SECTION,DECODE(SUM (wip_qty),0,0,
to_number(to_char(sum(PASS_QTY)/SUM(WIP_QTY)*100,'990.99'))) PWRATE from SFISM4.R_STATION_ATE_T 
WHERE  model_name in('{0}') and GROUP_NAME='{1}' and WORK_DATE 
 ||trim(to_char(Work_Section,'00')) >= ('{2}' || '{3}') AND WORK_DATE ||trim(to_char(work_Section,'00')) < ('{4}'|| 
 '{5}') GROUP BY WORK_SECTION order by  WORK_SECTION ASC", DATA, groupName, dateTimeString, selectedHour, dateTimeENDString, selectedMinute);
                }
                else if (MODEL == "Query No Inputd")
                {
                    sql = string.Format(@"select * from sfism4.R_PRINT_INPUT_T where mo_number in ({0}) and ssn1 not in(select SERIAL_NUMBER from sfism4.r107 where mo_number in ({0})) ", DATA);
                }
                else if (MODEL == "MACAC_LINE")
                {
                    sql = string.Format(@"SELECT SERIAL_NUMBER,MO_NUMBER,SSN5||'/'||SSN12 as FCD_VERSION,SSN11 BOM_VERSION,SSN14 OS_VERSION ,SSN15   FROM SFISM4.R_CUSTSN_T  where SERIAL_NUMBER in ({0}) ", DATA);
                }
                else if (MODEL == "MACAC_LABELROOM")
                {
                    sql = string.Format(@"SELECT  SERIAL_NUMBER,MAC1,MO_NUMBER,WPAKEY,MODEL_NAME,WPAKEY1,WPAKEY2,VERSION_CODE,BOM_VERSION,FCD_VERSION,COUNTRY_CODE,OS_VERSION FROM SFISM4.R_WPAKEY_WPSPIN_T  where  SERIAL_NUMBER in ({0}) ", DATA);
                }
                else if (MODEL == "MEBOM_LABELROOM")
                {
                    sql = string.Format(@"SELECT distinct MO_NUMBER,BOM_VERSION,FCD_VERSION,COUNTRY_CODE,OS_VERSION ME_BOM FROM SFISM4.R_WPAKEY_WPSPIN_T  where  MO_NUMBER in ({0}) ", DATA);
                }
                else if (MODEL == "Query_MO_MEBOM")
                {
                    sql = string.Format(@"SELECT distinct MO_NUMBER,SSN10||'/'||SSN12 as FCD_OS,SSN11 bom_version,SSN14 MEBOM ,ssn5 as  FTU   FROM SFISM4.R_CUSTSN_T  where MO_NUMBER in ({0}) AND SSN14 IS NOT NULL AND ssn5 IS NOT NULL ", DATA);
                }
                else if (MODEL == "Query Online Mo")
                {
                    if (!string.IsNullOrEmpty(DATA) && !string.IsNullOrEmpty(dateTimeString))
                    {
                        sql = string.Format(@" select * FROM sfism4.r105
WHERE  model_name in({0}) and  CLOSE_FLAG not in('3','1')  AND   to_char(MO_CREATE_DATE,'YYYYMMDD')  >= ('{2}') AND  to_char(MO_CREATE_DATE,'YYYYMMDD')  < ('{4}')  order by  MO_CREATE_DATE ASC", DATA, groupName, dateTimeString, selectedHour, dateTimeENDString, selectedMinute);
                    }
                    else if (string.IsNullOrEmpty(DATA) && string.IsNullOrEmpty(dateTimeString))
                    {
                        sql = string.Format(@"select  * from sfism4.r105 where CLOSE_FLAG not in('3','1') order by MO_START_DATE desc", DATA);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(dateTimeString))
                        {
                            sql = string.Format(@" select * FROM sfism4.r105
WHERE  to_char(MO_CREATE_DATE,'YYYYMMDD')  >= ('{2}') AND  to_char(MO_CREATE_DATE,'YYYYMMDD')  < ('{4}') AND  CLOSE_FLAG not in('3','1')   order by  MO_CREATE_DATE ASC", DATA, groupName, dateTimeString, selectedHour, dateTimeENDString, selectedMinute);
                        }
                        else
                        {
                            sql = string.Format(@"select  * from sfism4.r105 where model_name in({0}) AND  CLOSE_FLAG not in('3','1') order by MO_START_DATE desc", DATA);
                        }
                    }

                }
                else if (MODEL == "Query ALL Mo")
                {
                    if (!string.IsNullOrEmpty(dateTimeString))
                    {
                        sql = string.Format(@" select * FROM sfism4.r105
WHERE  to_char(MO_CREATE_DATE,'YYYYMMDD')  >= ('{2}') AND  to_char(MO_CREATE_DATE,'YYYYMMDD')  < ('{4}') order by  MO_CREATE_DATE ASC", DATA, groupName, dateTimeString, selectedHour, dateTimeENDString, selectedMinute);
                    }
                    else
                    {
                        sql = string.Format(@"select  * from sfism4.r105", DATA);
                    }
                }
                else if (MODEL == "Query SAP Download Mo")
                {
                    if (!string.IsNullOrEmpty(DATA) && !string.IsNullOrEmpty(dateTimeString))
                    {
                        sql = string.Format(@" select * FROM sfism4.R_BPCS_MOPLAN_T
WHERE  model_name in({0})   AND   to_char(MO_SCHEDULE_DATE,'YYYYMMDD')  >= ('{2}') AND  to_char(MO_SCHEDULE_DATE,'YYYYMMDD')  < ('{4}') order by  MO_SCHEDULE_DATE ASC", DATA, groupName, dateTimeString, selectedHour, dateTimeENDString, selectedMinute);
                    }
                    else if (string.IsNullOrEmpty(DATA) && string.IsNullOrEmpty(dateTimeString))
                    {
                        sql = string.Format(@"select  * from sfism4.R_BPCS_MOPLAN_T", DATA);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(dateTimeString))
                        {
                            sql = string.Format(@" select * FROM sfism4.R_BPCS_MOPLAN_T
WHERE  to_char(MO_SCHEDULE_DATE,'YYYYMMDD')  >= ('{2}') AND  to_char(MO_SCHEDULE_DATE,'YYYYMMDD')  < ('{4}')   order by  MO_SCHEDULE_DATE ASC", DATA, groupName, dateTimeString, selectedHour, dateTimeENDString, selectedMinute);
                        }
                        else
                        {
                            sql = string.Format(@"select  * from sfism4.R_BPCS_MOPLAN_T where model_name in({0}) order by MO_SCHEDULE_DATE desc", DATA);
                        }
                    }
                }
                else
                {
                    
                    return dt;
                }
                dt = db.DoSelectQuery(sql);
            }
            catch (Exception ex)
            {
                //throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable Whs_Query(string DATA, string MODEL, DBHelper db)
        {
            DataTable dt = null;
            string sql = "";
            try
            {
                if (MODEL.Trim() == "ALL")
                {
                    sql = string.Format(@" SELECT DISTINCT
    A.MODEL_NAME,
    A.WIP_GROUP,
    A.SERIAL_NUMBER,
    A.MCARTON_NO,
    A.IMEI,
     COUNT(*) OVER (PARTITION BY A.MODEL_NAME) AS SN_QTY,
    COUNT(*) OVER (PARTITION BY A.MODEL_NAME, A.WIP_GROUP) AS WIP_QTY,
    COUNT(*) OVER (PARTITION BY A.MODEL_NAME, A.IMEI) AS PALLET_QTY,
    COUNT(*) OVER (PARTITION BY A.MODEL_NAME, A.IMEI,A.MCARTON_NO) AS CTN_QTY,
    A.LOCATION,
    A.MO_NUMBER,
    A.IN_STATION_TIME,
    A.VERSION_CODE
FROM 
    sfism4.z107 A
WHERE 
    INSTR(A.WIP_GROUP, 'FG') > 0
ORDER BY 
    A.MODEL_NAME, 
    A.IN_STATION_TIME", DATA);
                }
                else
                {
                    if (MODEL.Trim() == "MODEL_NAME")
                    {
                        sql = string.Format(@"SELECT 
   DISTINCT A.MODEL_NAME,
    A.WIP_GROUP,
    A.SERIAL_NUMBER,
    A.MCARTON_NO,
    A.IMEI,
    COUNT(*) OVER (PARTITION BY A.MODEL_NAME) AS SN_QTY,
    COUNT(*) OVER (PARTITION BY A.MODEL_NAME, A.WIP_GROUP) AS WIP_QTY,
    COUNT(*) OVER (PARTITION BY A.MODEL_NAME, A.IMEI) AS PALLET_QTY,
    COUNT(*) OVER (PARTITION BY A.MODEL_NAME, A.IMEI,A.MCARTON_NO) AS CTN_QTY,
    A.LOCATION,
    A.MO_NUMBER,
    A.IN_STATION_TIME,
    A.VERSION_CODE
FROM 
    sfism4.z107 A
WHERE 
     MODEL_NAME IN({0}) AND INSTR(A.WIP_GROUP, 'FG') > 0
ORDER BY 
    A.MODEL_NAME, 
    A.IN_STATION_TIME", DATA);
                    }
                    else if (MODEL.Trim() == "MO_NUMBER")
                    {
                        sql = string.Format(@"SELECT 
   DISTINCT A.MODEL_NAME,
    A.WIP_GROUP,
    A.SERIAL_NUMBER,
    A.MCARTON_NO,
    A.IMEI,
    COUNT(*) OVER (PARTITION BY A.MODEL_NAME) AS SN_QTY,
    COUNT(*) OVER (PARTITION BY A.MODEL_NAME, A.WIP_GROUP) AS WIP_QTY,
    COUNT(*) OVER (PARTITION BY A.MODEL_NAME, A.IMEI) AS PALLET_QTY,
    COUNT(*) OVER (PARTITION BY A.MODEL_NAME, A.IMEI,A.MCARTON_NO) AS CTN_QTY,
    A.LOCATION,
    A.MO_NUMBER,
    A.IN_STATION_TIME,
    A.VERSION_CODE
FROM 
    sfism4.z107 A
WHERE 
     MO_NUMBER IN({0}) AND INSTR(A.WIP_GROUP, 'FG') > 0
ORDER BY 
    A.MODEL_NAME, 
    A.IN_STATION_TIME", DATA);
                    }
                    else if (MODEL.Trim() == "FG")
                    {
                        sql = string.Format(@"SELECT 
   DISTINCT A.MODEL_NAME,
    A.WIP_GROUP,
    A.SERIAL_NUMBER,
    A.MCARTON_NO,
    A.IMEI,
    COUNT(*) OVER (PARTITION BY A.MODEL_NAME) AS SN_QTY,
    COUNT(*) OVER (PARTITION BY A.MODEL_NAME, A.WIP_GROUP) AS WIP_QTY,
    COUNT(*) OVER (PARTITION BY A.MODEL_NAME, A.IMEI) AS PALLET_QTY,
    COUNT(*) OVER (PARTITION BY A.MODEL_NAME, A.IMEI,A.MCARTON_NO) AS CTN_QTY,
    A.LOCATION,
    A.MO_NUMBER,
    A.IN_STATION_TIME,
    A.VERSION_CODE
FROM 
    sfism4.z107 A
WHERE 
     A.WIP_GROUP='FG'
ORDER BY 
    A.MODEL_NAME, 
    A.IN_STATION_TIME", DATA);
                    }
                    else if (MODEL.Trim() == "HOLD")
                    {
                        sql = string.Format(@"SELECT 
   DISTINCT A.MODEL_NAME,
    A.WIP_GROUP,
    A.SERIAL_NUMBER,
    A.MCARTON_NO,
    A.IMEI,
    COUNT(*) OVER (PARTITION BY A.MODEL_NAME) AS SN_QTY,
    COUNT(*) OVER (PARTITION BY A.MODEL_NAME, A.WIP_GROUP) AS WIP_QTY,
    COUNT(*) OVER (PARTITION BY A.MODEL_NAME, A.IMEI) AS PALLET_QTY,
    COUNT(*) OVER (PARTITION BY A.MODEL_NAME, A.IMEI,A.MCARTON_NO) AS CTN_QTY,
    A.LOCATION,
    A.MO_NUMBER,
    A.IN_STATION_TIME,
    A.VERSION_CODE
FROM 
    sfism4.z107 A
WHERE  INSTR(A.WIP_GROUP, 'HOLD') > 0
ORDER BY 
    A.MODEL_NAME, 
    A.IN_STATION_TIME", DATA);
                    }
                    else if (MODEL.Trim() == "SHIPPINGDATA_MO")
                    {
                        sql = string.Format(@"SELECT   
    A.SERIAL_NUMBER,
    A.mo_number,
    A.IMEI,
    A.MCARTON_NO,
    A.TRAY_NO,
    A.SHIPPING_SN AS MACID,
    C.SSN2,
    C.SSN10,
    C.SSN11,
    C.SSN12,
    A.GROUP_NAME_CQC,
    A.WIP_GROUP,A.IN_STATION_TIME,A.SHIP_NO,A.VERSION_CODE
FROM 
    sfism4.z107 A
JOIN 
    SFISM4.R_WIP_KEYPARTS_T B ON A.SERIAL_NUMBER = B.SERIAL_NUMBER  
JOIN 
    sfism4.r_custsn_t C ON B.KEY_PART_SN = C.SERIAL_NUMBER  
WHERE 
    a.mo_number IN({0})
GROUP BY 
    A.SERIAL_NUMBER, A.mo_number, A.IMEI, A.MCARTON_NO, A.TRAY_NO, A.SHIPPING_SN, C.SSN2, C.SSN10, C.SSN11, C.SSN12, A.WIP_GROUP, A.GROUP_NAME_CQC,A.IN_STATION_TIME,A.SHIP_NO,A.VERSION_CODE", DATA);
                    }
                    else if (MODEL.Trim() == "SHIPPINGDATA_DN")
                    {
                        sql = string.Format(@"SELECT   
    LISTAGG(B.INVOICE, ', ') WITHIN GROUP (ORDER BY B.INVOICE) AS INVOICES,
    A.SERIAL_NUMBER,
    A.mo_number,
    A.IMEI,
    A.MCARTON_NO,
    A.TRAY_NO,
    A.SHIPPING_SN AS MACID,
    C.SSN2,
    C.SSN10,
    C.SSN11,
    C.SSN12,
    A.GROUP_NAME_CQC,
    A.WIP_GROUP,B.CUST_NAME,A.SHIP_NO,A.VERSION_CODE
FROM 
    sfism4.z107 A
JOIN 
    sfism4.r_bpcs_invoice_t B ON A.SHIP_NO = B.TCOM
JOIN 
    SFISM4.R_WIP_KEYPARTS_T D ON A.SERIAL_NUMBER = D.SERIAL_NUMBER  
JOIN 
    sfism4.r_custsn_t C ON D.KEY_PART_SN = C.SERIAL_NUMBER  
WHERE 
    B.tcom in(select tcom from sfism4.r_bpcs_invoice_t where INVOICE IN({0}))
GROUP BY 
    A.SERIAL_NUMBER, A.mo_number, A.IMEI, A.MCARTON_NO, A.TRAY_NO, A.SHIPPING_SN, C.SSN2, C.SSN10, C.SSN11, C.SSN12, A.WIP_GROUP, A.GROUP_NAME_CQC,B.CUST_NAME,A.SHIP_NO,A.VERSION_CODE
ORDER BY 
    A.SERIAL_NUMBER", DATA);
                    }
                    else if (MODEL.Trim() == "UIMODELQTY_MODEL")
                    {
                        sql = string.Format(@"SELECT MO_NUMBER AS UIMODEL, 
       TO_CHAR(COUNT(MAC1)) AS QTY_AND_MODEL  
FROM SFISM4.R_PRINT_INPUT_T 
WHERE MODEL_NAME = MO_NUMBER 
AND GROUP_NAME = 'PM_IMPORT_MAC' 
AND PRINT_FLAG = 'N' 
GROUP BY MO_NUMBER 
UNION ALL 
SELECT VR_VALUE AS UIMODEL, 
       VR_CLASS AS QTY_AND_MODEL 
FROM sfis1.c_parameter_ini 
WHERE PRG_NAME = 'ShopFloor-PM_Import_Mac' 
AND VR_ITEM = 'PM_Import_Mac' 
GROUP BY VR_VALUE, VR_CLASS 
ORDER BY UIMODEL DESC", DATA);
                    }
                    else if (MODEL.Trim() == "Query CMC IP")
                    {
                        if (DATA.Trim().Length > 2)
                        {
                            sql = string.Format(@"SELECT * FROM (
 SELECT DISTINCT HOST_NAME,IP SMO_IP,NODE_IP
 FROM SFIS1.C_HOST_NAME_T A,SFIS1.C_QWAY_CONFIG_T B WHERE A.HOSTID=B.HOSTID AND B.NODE_IP  LIKE {0}
UNION
SELECT SCADA_ID HOST_NAME,STATION_NAME SMO_IP,IP NODE_IP FROM MES1.C_GW28_CONFIG@VNAPF12 WHERE IP  LIKE {0} )ORDER BY NODE_IP DESC ", DATA);
                        }
                        else
                        {
                            sql = string.Format(@"SELECT * FROM (
 SELECT DISTINCT HOST_NAME,IP SMO_IP,NODE_IP
 FROM SFIS1.C_HOST_NAME_T A,SFIS1.C_QWAY_CONFIG_T B WHERE A.HOSTID=B.HOSTID AND B.NODE_IP LIKE '10.72.104%'
UNION
SELECT SCADA_ID HOST_NAME,STATION_NAME SMO_IP,IP NODE_IP FROM MES1.C_GW28_CONFIG@VNAPF12 WHERE IP LIKE'10.72.104%' )ORDER BY NODE_IP DESC ", DATA);
                        }
                    }
                    else if (MODEL.Trim() == "Query CMC IP Range")
                    {
                        sql = string.Format(@"SELECT '10.72.104.60~10.72.104.80' SMT,'10.72.104.56~10.72.104.59' PTH,
'10.72.104.81~10.72.104.100' PTH_SMT_KITTING,'10.72.104.2~10.72.104.55' SI_Lắp_ráp,'10.72.104.101~10.72.104.200' SI_PACK,'10.72.104.201~10.72.104.254' OBA_SIPACK FROM DUAL ", DATA);
                    }
                }
                dt = db.DoSelectQuery(sql);
            }
            catch (Exception ex)
            {
                //throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable Whs_fgQuery(string DATA, string MODEL, DBHelper db)
        {
            DataTable dt = null;
            string sql = "";
            try
            {
                if (DATA.Trim() == "" && MODEL.Trim() == "ALL")
                {
                    sql = string.Format(@" SELECT DISTINCT
    A.MODEL_NAME,
    A.WIP_GROUP,
    A.SERIAL_NUMBER,
    A.MCARTON_NO,
    A.IMEI,
    COUNT(*) OVER (PARTITION BY A.MODEL_NAME, A.WIP_GROUP) AS QTY,
    COUNT(*) OVER (PARTITION BY A.MODEL_NAME,A.MO_NUMBER, A.IMEI) AS PALLETQTY,
    A.LOCATION,
    A.MO_NUMBER,
    A.IN_STATION_TIME,
    A.VERSION_CODE
FROM 
    sfism4.z107 A
WHERE 
    INSTR(A.WIP_GROUP, 'FG') > 0
ORDER BY 
    A.MODEL_NAME, 
    A.IN_STATION_TIME", DATA);
                }
                else
                {
                    if (MODEL.Trim() == "MODEL_NAME")
                    {
                        sql = string.Format(@"SELECT 
   DISTINCT A.MODEL_NAME,
    A.WIP_GROUP,
    A.SERIAL_NUMBER,
    A.MCARTON_NO,
    A.IMEI,
    COUNT(*) OVER (PARTITION BY A.MODEL_NAME, A.WIP_GROUP) AS QTY,
    COUNT(*) OVER (PARTITION BY A.MODEL_NAME,A.MO_NUMBER, A.IMEI) AS PALLETQTY,
    A.LOCATION,
    A.MO_NUMBER,
    A.IN_STATION_TIME,
    A.VERSION_CODE
FROM 
    sfism4.z107 A
WHERE 
     MODEL_NAME IN({0}) AND INSTR(A.WIP_GROUP, 'FG') > 0
ORDER BY 
    A.MODEL_NAME, 
    A.IN_STATION_TIME", DATA);
                    }
                    else if (MODEL.Trim() == "MO_NUMBER")
                    {
                        sql = string.Format(@"SELECT 
   DISTINCT A.MODEL_NAME,
    A.WIP_GROUP,
    A.SERIAL_NUMBER,
    A.MCARTON_NO,
    A.IMEI,
    COUNT(*) OVER (PARTITION BY A.MODEL_NAME, A.WIP_GROUP) AS QTY,
    COUNT(*) OVER (PARTITION BY A.MODEL_NAME,A.MO_NUMBER, A.IMEI) AS PALLETQTY,
    A.LOCATION,
    A.MO_NUMBER,
    A.IN_STATION_TIME,
    A.VERSION_CODE
FROM 
    sfism4.z107 A
WHERE 
     MO_NUMBER IN({0}) AND INSTR(A.WIP_GROUP, 'FG') > 0
ORDER BY 
    A.MODEL_NAME, 
    A.IN_STATION_TIME", DATA);
                    }
                }
                dt = db.DoSelectQuery(sql);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable shippinglistdn(string dn, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"select * from sfism4.r_bpcs_invoice_t where INVOICE ='{0}'", dn);
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }

        public static DataTable shippinglisthedn(string dn, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"select * from sfism4.r_bpcs_invoice_t where tcom in(select tcom from sfism4.r_bpcs_invoice_t where INVOICE ='{0}')", dn);
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable shippinglisthednCOUNT(string dn, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"select SUM(SHIPPING_QTY) SHIPPING_QTY from sfism4.r_bpcs_invoice_t where tcom in(select tcom from sfism4.r_bpcs_invoice_t where INVOICE ='{0}')", dn);
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }

        public static DataTable TRAY_NO(string tray_no, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"SELECT * FROM SFISM4.R_WIP_TRACKING_T WHERE TRAY_NO='{0}' AND ROWNUM=1", tray_no);
                dt = DBHelper_NN.GetDataTable(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }

        public static DataTable C_PACK_PARAM_T(string model,string VERSION, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"SELECT TRAY_QTY FROM SFIS1.C_PACK_PARAM_T WHERE MODEL_NAME ='{0}' and VERSION_CODE='{1}'", model, VERSION);
                dt =  DBHelper_NN.GetDataTable(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable KEY_PART_SN(string SN, string keypartsn, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"select * from sfism4.r108 where SERIAL_NUMBER =(SELECT SERIAL_NUMBER FROM SFISM4.R_WIP_TRACKING_T WHERE TRAY_NO='{0}' AND ROWNUM=1) AND KEY_PART_NO<>'MACID' AND KEY_PART_SN='{1}'", SN, keypartsn);
                dt = DBHelper_NN.GetDataTable(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable InputCartoon(string c_ctn, string C_PRINT_CTN, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"SELECT * FROM SFISM4.R_WIP_TRACKING_T WHERE MCARTON_NO='{0}' AND IMEI='{1}'", c_ctn, C_PRINT_CTN);
                dt = DBHelper_NN.GetDataTable(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static DataTable CLOSE_FLAGTRAY(string tray_no, DBHelper db)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"SELECT * FROM SFIS1.C_PALLET_T WHERE CLOSE_FLAG='BOXID' AND PALLET_NO='{0}'", tray_no);
                dt = DBHelper_NN.GetDataTable(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }

        public static int BEGINUPDATE(string SQL, DBHelper db)
        {
            int result = 0;
            try
            {
                result = db.ExecuteNonQuery(SQL, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return result;
        }
        public static DataTable Query(DBHelper db, string DATA)
        {
            DataTable dt = null;
            try
            {
                string sql = string.Format(@"{0}", DATA);
                dt = db.DoSelectQuery(sql, null);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            return dt;
        }
        public static string ExecCheckRouteProcedure(string line, string myGroup, string sn)
        {
            string result = null;
            try
            {
                OracleParameter[] parameter = new OracleParameter[4]
                {
                    new OracleParameter("LINE",OracleDbType.Varchar2, 25),
                    new OracleParameter("MYGROUP",OracleDbType.Varchar2, 25),
                    new OracleParameter("DATA",OracleDbType.Varchar2, 100),
                    new OracleParameter("RES",OracleDbType.Varchar2, 250)
                };

                for (int i = 0; i < parameter.Length - 1; i++)
                {
                    parameter[i].Direction = ParameterDirection.Input;
                }
                parameter[3].Direction = ParameterDirection.Output;

                parameter[0].Value = line;
                parameter[1].Value = myGroup;
                parameter[2].Value = sn;

                result = DBHelper_NN.RunProcedure("SFIS1.CHECK_ROUTE", parameter);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            finally
            {
                DBHelper_NN.getConnection.Close();
            }
            return result;
        }
        public static string sprocTestInput(string line, string section, string myGroup, string station, string sn, string EMPNO, string EC)
        {
            string result = null;
            try
            {
                OracleParameter[] parameter = new OracleParameter[11]
                {
                    new OracleParameter("LINE",OracleDbType.Varchar2, 25),
                    new OracleParameter("SECTION",OracleDbType.Varchar2, 25),
                    new OracleParameter("W_STATION",OracleDbType.Varchar2, 25),
                    new OracleParameter("DATETIME",OracleDbType.Date),
                    new OracleParameter("EC",OracleDbType.Varchar2, 25),
                    new OracleParameter("DATA",OracleDbType.Varchar2, 100),
                    new OracleParameter("MO_DATE",OracleDbType.Varchar2, 25),
                    new OracleParameter("W_SECTION",OracleDbType.Int16, 25),
                    new OracleParameter("MYGROUP",OracleDbType.Varchar2, 25),
                    new OracleParameter("EMP",OracleDbType.Varchar2, 25),
                   new OracleParameter("RES",OracleDbType.Varchar2, 2000)
                };

                for (int i = 0; i < parameter.Length - 1; i++)
                {
                    parameter[i].Direction = ParameterDirection.Input;
                }
                parameter[10].Direction = ParameterDirection.Output;

                parameter[0].Value = line;
                parameter[1].Value = section;
                parameter[2].Value = station;
                parameter[3].Value = System.DateTime.Now;
                parameter[4].Value = EC;
                parameter[5].Value = sn;
                parameter[6].Value = System.DateTime.Now.ToString("yyyMMdd");
                parameter[7].Value = Convert.ToInt16(System.DateTime.Now.ToString("hh"));
                parameter[8].Value = myGroup;
                parameter[9].Value = EMPNO.Trim();

                result = DBHelper_NN.RunProcedure("SFIS1.TEST_INPUT_NEW", parameter);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            finally
            {
                DBHelper_NN.getConnection.Close();
            }
            return result;
        }
    }
}
