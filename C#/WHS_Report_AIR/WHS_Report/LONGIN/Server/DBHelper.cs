using Newtonsoft.Json;
using Sfc.Core.Extentsions;
using Sfc.Core.Parameters;
using Sfc.Library.HttpClient.V2;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;
using System.Linq;
using System.Windows.Forms;

public class DBHelper
{

    public string ConnectString;
    SfcHttpClientV2 sfc;
    public DBHelper(SfcHttpClientV2 _sfc)
    {
        sfc = _sfc;
    }

    public void CloseConnection()
    {
        //Close connection
        try
        {
            //conn.Dispose();
            /*
            if (conn != null && conn.State != ConnectionState.Closed)
            {
                conn.Close();
                OracleConnection.ClearPool(conn);
            }
            */
        }
        catch (Exception ex) { }
    }
    /// <summary>
    /// Execute select query
    /// </summary>
    /// <param name="_sqlString">SQL string to select data</param>
    /// <param name="_lblError">Winform.Label, If have an exception while select data, exception message will set into Label.Text </param>
    /// <returns>System.Data.DataTable result</returns>
    public DataTable DoSelectQuery(string _sqlString, Label _lblError = null)
    {
        if (_lblError != null)
            _lblError.Text = string.Empty;
        DataTable dt = new DataTable();
        if (string.IsNullOrEmpty(_sqlString))
        {
            if (_lblError != null)
            {
                _lblError.Text = "OracleCommand.CommandText is invalid";
                _lblError.Visible = true;
            }
        }
        else
            try
            {
                /*
                //Old connection, update to connect via api at 2022/10/13
                ReOpenConnection();
                OracleCommand command = new OracleCommand(_sqlString, conn);
                command.CommandType = CommandType.Text;
                OracleDataReader dr = command.ExecuteReader();
                dt.Load(dr);
                */
                var result = sfc.QueryList(new Sfc.Core.Parameters.QuerySingleParameterModel()
                {
                    CommandText = _sqlString,
                    SfcCommandType = Sfc.Core.Parameters.SfcCommandType.Text
                });
                if (result.Result == Sfc.Core.Models.ResponseModelResult.OK)
                {
                    if (result.Data != null)
                        dt = result.Data.ToDataTable();
                }
                else
                    _lblError.Text = result.Message;
            }
            catch (Exception exc)
            {
                if (_lblError != null)
                    _lblError.Text = exc.Message;
            }
        //CloseConnection();
        return dt;
    }

    public bool TestConnect(Label _lblError = null)
    {
        if (_lblError != null)
            _lblError.Text = string.Empty;
        try
        {
            var result = sfc.QueryList(new Sfc.Core.Parameters.QuerySingleParameterModel()
            {
                CommandText = "SELECT SYSDATE FROM DUAL",
                SfcCommandType = Sfc.Core.Parameters.SfcCommandType.Text
            });
            if (result.Result != Sfc.Core.Models.ResponseModelResult.OK)
            {
                _lblError.Text = result.Message;
            }
            return true;
        }
        catch (Exception exc)
        {
            if (_lblError != null)
                _lblError.Text = exc.Message;
        }
        //CloseConnection();
        return false;
    }

    public void ExecuteStoredProcedure(string _procedureName, ref OracleParameterCollection _parameters, Label _lblError = null, bool _isDebugMode = false, TextBox _txtLog = null)
    {
        if (_lblError != null)
            _lblError.Text = string.Empty;
        if (string.IsNullOrEmpty(_procedureName))
        {
            if (_lblError != null)
            {
                _lblError.Text = "OracleCommand.StoredProcedureName is invalid";
                _lblError.Visible = true;
            }
        }
        else
            try
            {
                /*
                ReOpenConnection();
                OracleCommand command = conn.CreateCommand();
                command.CommandText = _procedureName;
                command.CommandType = CommandType.StoredProcedure;
                if (_isDebugMode && _txtLog != null)
                {
                    _txtLog.Invoke(new MethodInvoker(delegate ()
                    {
                        _txtLog.AppendText("StoredProcedure " + _procedureName + Environment.NewLine);
                    }));
                }
                foreach (OracleParameter param in _parameters)
                {
                    command.Parameters.Add(param.ParameterName, param.OracleType, param.Size == 0 ? 200 : param.Size).Direction = param.Direction;
                    if (!ParameterDirection.Output.Equals(param.Direction))
                        command.Parameters[param.ParameterName].Value = param.Value;
                    command.Parameters[param.ParameterName].Direction = param.Direction;
                    if (_isDebugMode && _txtLog != null)
                        _txtLog.Invoke(new MethodInvoker(delegate ()
                        {
                            _txtLog.AppendText(":" + param.ParameterName + " " + param.Value + Environment.NewLine);
                        }));
                }
                //command.ExecuteNonQuery();
                //_parameters = command.Parameters;
                OracleDataReader dr = command.ExecuteReader();
                _parameters = command.Parameters;
                DataTable dt = new DataTable();
                dt.Load(dr);
                foreach (OracleParameter param in _parameters)
                {
                    if (param.Direction == ParameterDirection.Output || param.Direction == ParameterDirection.InputOutput)
                    {
                        switch (param.OracleType)
                        {
                            case OracleType.Cursor:
                                param.Value = dt;
                                break;
                            case OracleType.Clob:
                            case OracleType.NClob:
                                try
                                {
                                    OracleLob abc = (OracleLob)param.Value;
                                    param.Value = abc.Value;
                                }
                                catch (Exception excc) { }
                                break;
                            default:
                                //param.Value = "";
                                break;
                        }
                    }
                }
                */
                if (_isDebugMode && _txtLog != null)
                {
                    _txtLog.Invoke(new MethodInvoker(delegate ()
                    {
                        _txtLog.AppendText("StoredProcedure " + _procedureName + Environment.NewLine);
                    }));
                }
                List<SfcParameter> lsParam = new List<SfcParameter>();
                foreach (OracleParameter p in _parameters)
                {
                    if (_isDebugMode && _txtLog != null)
                        _txtLog.Invoke(new MethodInvoker(delegate ()
                        {
                            _txtLog.AppendText(":" + p.ParameterName + " " + p.Value + Environment.NewLine);
                        }));
                    lsParam.Add(new SfcParameter()
                    {
                        Name = p.ParameterName,
                        SfcParameterDataType = ConvertOracleType(p.OracleType),
                        SfcParameterDirection = (SfcParameterDirection)p.Direction,
                        Value = p.Value
                    });
                }
                var result = sfc.ExecuteRefcursor(new Sfc.Core.Parameters.QuerySingleParameterModel()
                {
                    CommandText = _procedureName,
                    SfcCommandType = Sfc.Core.Parameters.SfcCommandType.StoredProcedure,
                    SfcParameters = lsParam
                });

                if (result.Result == Sfc.Core.Models.ResponseModelResult.OK)
                {
                    foreach (var p in result.Data)
                    {
                        OracleParameter param = _parameters[_parameters.IndexOf(p.Keys.First())];
                        switch (param.OracleType)
                        {
                            case OracleType.Cursor:
                                param.Value = JsonConvert.DeserializeObject<IEnumerable<IDictionary<string, object>>>(p.Values.First().ToString()).ToDataTable();
                                break;
                            default:
                                param.Value = p.Values.First();
                                break;
                        }
                    }
                }
                else
                    _lblError.Text = result.Message;
            }
            catch (Exception exc)
            {
                if (_lblError != null)
                    _lblError.Text = exc.Message;
            }
        //CloseConnection();
    }

    public SfcParameterDataType ConvertOracleType(OracleType type)
    {
        SfcParameterDataType res = SfcParameterDataType.Varchar2;

        switch (type)
        {
            case OracleType.BFile:
                res = SfcParameterDataType.BFile;
                break;
            case OracleType.Blob:
                res = SfcParameterDataType.Blob;
                break;
            case OracleType.Char:
                res = SfcParameterDataType.Char;
                break;
            case OracleType.Clob:
                res = SfcParameterDataType.Clob;
                break;
            case OracleType.Cursor:
                res = SfcParameterDataType.RefCursor;
                break;
            case OracleType.DateTime:
                res = SfcParameterDataType.Date;
                break;
            case OracleType.IntervalDayToSecond:
                res = SfcParameterDataType.IntervalDS;
                break;
            case OracleType.IntervalYearToMonth:
                res = SfcParameterDataType.IntervalYM;
                break;
            case OracleType.LongRaw:
                res = SfcParameterDataType.LongRaw;
                break;
            case OracleType.LongVarChar:
                res = SfcParameterDataType.NVarchar2;
                break;
            case OracleType.NChar:
                res = SfcParameterDataType.NChar;
                break;
            case OracleType.NClob:
                res = SfcParameterDataType.NClob;
                break;
            case OracleType.Number:
                res = SfcParameterDataType.Int16;
                break;
            case OracleType.NVarChar:
                res = SfcParameterDataType.NVarchar2;
                break;
            case OracleType.Raw:
                res = SfcParameterDataType.Raw;
                break;
                break;
            case OracleType.Timestamp:
                res = SfcParameterDataType.TimeStamp;
                break;
            case OracleType.TimestampLocal:
                res = SfcParameterDataType.TimeStampLTZ;
                break;
            case OracleType.TimestampWithTZ:
                res = SfcParameterDataType.TimeStampTZ;
                break;
            case OracleType.VarChar:
                res = SfcParameterDataType.Varchar2;
                break;
            case OracleType.Byte:
                res = SfcParameterDataType.Byte;
                break;
            case OracleType.Int16:
                res = SfcParameterDataType.Int16;
                break;
            case OracleType.Int32:
                res = SfcParameterDataType.Int32;
                break;
            case OracleType.Float:
                res = SfcParameterDataType.Decimal;
                break;
            case OracleType.Double:
                res = SfcParameterDataType.Double;
                break;
            default:
                res = SfcParameterDataType.Varchar2;
                break;
        }
        return res;
    }
    public object DoSelectSingleValueQuery(string _sqlString, Label _lblError = null)
    {
        if (_lblError != null)
            _lblError.Text = string.Empty;
        object result = null;
        if (string.IsNullOrEmpty(_sqlString))
        {
            if (_lblError != null)
            {
                _lblError.Text = "OracleCommand.CommandText is invalid";
                _lblError.Visible = true;
            }
        }
        else
            try
            {
                /*
                ReOpenConnection();
                OracleCommand command = new OracleCommand(_sqlString, conn);
                command.CommandType = CommandType.Text;
                OracleDataReader dr = command.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);
                if (dt.Rows.Count > 0)
                    result = dt.Rows[0][0];
                */
                var res = sfc.QuerySingle(new Sfc.Core.Parameters.QuerySingleParameterModel()
                {
                    CommandText = _sqlString,
                    SfcCommandType = Sfc.Core.Parameters.SfcCommandType.Text
                });
                if (res.Result == Sfc.Core.Models.ResponseModelResult.OK)
                {
                    if (res.Data != null)
                        result = res.Data.ElementAt(0).Value;
                }
                else
                    _lblError.Text = res.Message;
            }
            catch (Exception exc)
            {
                if (_lblError != null)
                    _lblError.Text = exc.Message;
            }
        //CloseConnection();
        return result;
    }
    /// <summary>
    /// Select first value in query result (Rows[0][0])
    /// </summary>
    /// <param name="_sqlString">Query sql string to select data</param>
    /// <param name="_lblError">Winform.Label, If have an exception while select data, exception message will set into Label.Text</param>
    /// <returns>(object) result string in row 0 column 0</returns>
    public string DoSelectSingleValueQueryString(string _sqlString, Label _lblError = null)
    {
        if (_lblError != null)
            _lblError.Text = string.Empty;
        string result = string.Empty;
        if (string.IsNullOrEmpty(_sqlString))
        {
            if (_lblError != null)
            {
                _lblError.Text = "OracleCommand.CommandText is invalid";
                _lblError.Visible = true;
            }
        }
        else
            try
            {
                /*
                ReOpenConnection();
                OracleCommand command = new OracleCommand(_sqlString, conn);
                command.CommandType = CommandType.Text;
                OracleDataReader dr = command.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);
                if (dt.Rows.Count > 0)
                    result = dt.Rows[0][0].ToString();
                */
                var res = sfc.QuerySingle(new Sfc.Core.Parameters.QuerySingleParameterModel()
                {
                    CommandText = _sqlString,
                    SfcCommandType = Sfc.Core.Parameters.SfcCommandType.Text
                });
                if (res.Result == Sfc.Core.Models.ResponseModelResult.OK)
                {
                    if (res.Data != null)
                        result = res.Data.ElementAt(0).Value.ToString();
                }
                else
                    _lblError.Text = res.Message;
            }
            catch (Exception exc)
            {
                if (_lblError != null)
                    _lblError.Text = exc.Message;
            }
        //CloseConnection();
        return result;
    }
    /// <summary>
    /// Get number of result when select query
    /// </summary>
    /// <param name="_sqlString">Query sql string to select data</param>
    /// <param name="_lblError">Winform.Label, If have an exception while select data, exception message will set into Label.Text</param>
    /// <returns>Number row of result</returns>
    public int GetNumberRowSelectQuery(string _sqlString, Label _lblError = null)
    {
        if (_lblError != null)
            _lblError.Text = string.Empty;
        int numberRow = 0;
        if (string.IsNullOrEmpty(_sqlString))
        {
            if (_lblError != null)
            {
                _lblError.Text = "OracleCommand.CommandText is invalid";
                _lblError.Visible = true;
            }
        }
        else
            try
            {
                /*
                ReOpenConnection();
                DataTable dt = new DataTable();
                _sqlString = "SELECT COUNT(*) NUMROWS FROM( " + _sqlString + " )";
                OracleCommand command = new OracleCommand(_sqlString, conn);
                command.CommandType = CommandType.Text;
                OracleDataReader dr = command.ExecuteReader();
                dt.Load(dr);
                */
                _sqlString = "SELECT COUNT(*) NUMROWS FROM( " + _sqlString + " )";
                var res = sfc.QuerySingle(new Sfc.Core.Parameters.QuerySingleParameterModel()
                {
                    CommandText = _sqlString,
                    SfcCommandType = Sfc.Core.Parameters.SfcCommandType.Text
                });
                string result = "0";
                if (res.Result == Sfc.Core.Models.ResponseModelResult.OK)
                {
                    if (res.Data != null) result = res.Data.ElementAt(0).Value.ToString();
                }
                else
                    _lblError.Text = res.Message;
                numberRow = Int16.Parse(result);
            }
            catch (Exception exc)
            {
                if (_lblError != null)
                    _lblError.Text = exc.Message;
            }
        //CloseConnection();
        return numberRow;
    }
    /// <summary>
    /// Execute sql string without select query
    /// </summary>
    /// <param name="_sqlString">Query sql string to select data</param>
    /// <param name="_lblError">Winform.Label, If have an exception while select data, exception message will set into Label.Text</param>
    /// <returns>Number of rows affected</returns>
    public int ExecuteNonQuery(string _sqlString, Label _lblError = null)
    {
        if (_lblError != null)
            _lblError.Text = string.Empty;
        int numberRowsAffected = 0;
        if (string.IsNullOrEmpty(_sqlString))
        {
            if (_lblError != null)
            {
                _lblError.Text = "OracleCommand.CommandText is invalid";
                _lblError.Visible = true;
            }
        }
        else
            try
            {
                /*
                ReOpenConnection();
                OracleCommand command = new OracleCommand(_sqlString, conn);
                command.CommandType = CommandType.Text;
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        command.Transaction = transaction;
                        numberRowsAffected = command.ExecuteNonQuery();
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        if (_lblError != null)
                            _lblError.Text = ex.Message;
                        throw;
                    }
                }
                */
                var res = sfc.Execute(new Sfc.Core.Parameters.QuerySingleParameterModel()
                {
                    CommandText = _sqlString,
                    SfcCommandType = Sfc.Core.Parameters.SfcCommandType.Text
                });
                if (res.Result == Sfc.Core.Models.ResponseModelResult.OK)
                {
                    int.TryParse(res.Message.Split(' ').First(), out numberRowsAffected);
                }
                else
                    _lblError.Text = res.Message;
            }
            catch (Exception exc)
            {
                if (_lblError != null)
                    _lblError.Text = exc.Message;
            }
        //CloseConnection();
        return numberRowsAffected;
    }

    public int[] ExecuteMultipleQuery(string[] _sqlStringList, Label _lblError = null, bool _isDebugMode = false, TextBox _txtLog = null)
    {
        if (_lblError != null)
            _lblError.Text = string.Empty;
        int[] result = new int[_sqlStringList.Length];
        bool checkSQLOK = true;
        if (_sqlStringList.Length > 0)
        {
            foreach (string sql in _sqlStringList)
            {
                if (string.IsNullOrEmpty(sql))
                {
                    checkSQLOK = false;
                    break;
                }
            }
        }
        else
            checkSQLOK = false;

        if (!checkSQLOK)
        {
            if (_lblError != null)
            {
                _lblError.Text = "OracleCommand.CommandText is invalid";
                _lblError.Visible = true;
            }
        }
        else
            try
            {
                /*
                ReOpenConnection();
                OracleCommand command = conn.CreateCommand();
                command.CommandType = CommandType.Text;
                using (var transaction = conn.BeginTransaction())
                {
                    string runningSQL = "";
                    int runningStep = 0;
                    try
                    {
                        command.Transaction = transaction;
                        for (int i = 0; i < _sqlStringList.Length; i++)
                        {
                            runningStep = i;
                            if (_isDebugMode && _txtLog != null)
                            {
                                _txtLog.Invoke(new MethodInvoker(delegate ()
                                {
                                    _txtLog.AppendText(_sqlStringList[i] + Environment.NewLine + Environment.NewLine);
                                }));
                            }
                            command.CommandText = runningSQL = _sqlStringList[i];
                            result[i] = command.ExecuteNonQuery();
                            if (result[i] > 0)
                            {
                                if (i == _sqlStringList.Length - 1)
                                    transaction.Commit();
                            }
                            else
                            {
                                if (_lblError != null)
                                    _lblError.Text = string.Format("FAIL in step {0} SQL: {1}", runningStep, runningSQL);
                                transaction.Rollback();
                                break;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        if (_lblError != null)
                            _lblError.Text = string.Format("FAIL in step {0} SQL: {1}", runningStep, runningSQL) + Environment.NewLine + ex.Message;
                    }
                }
                */
                List<Sfc.Core.Parameters.QuerySingleParameterModel> lsQueryModel = new List<QuerySingleParameterModel>();
                foreach (string sql in _sqlStringList)
                {
                    lsQueryModel.Add(new QuerySingleParameterModel()
                    {
                        CommandText = sql,
                        SfcCommandType = SfcCommandType.Text
                    });
                }
                var res = sfc.ExecuteThrowExceptionWhenNoRowsAffected(lsQueryModel);
                if (res.Result == Sfc.Core.Models.ResponseModelResult.OK)
                {
                    for (int i = 0; i < _sqlStringList.Length; i++)
                    {
                        //"[0] => 24 row affected"
                        int.TryParse(res.Data.ElementAt(i).Message.Split('>').Last().Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries).First(), out result[i]);
                    }
                }
                else
                    _lblError.Text = res.Message;
            }
            catch (Exception exc)
            {
                if (_lblError != null)
                    _lblError.Text = exc.Message;
            }
        //CloseConnection();
        return result;
    }



}