using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using LONGIN;
using Sfc.Core.Parameters;
using Sfc.Library.HttpClient;

namespace LONGIN.OracleHelper
{
    public class ShopFloorSQL
    {
        public SfcHttpClient _sfcHttpClient;
        public ShopFloorSQL(SfcHttpClient sfcHttpClient )
        {
            this._sfcHttpClient = sfcHttpClient;
        }
        public string strSQL = string.Empty;
        public string GetFileFormServer(string UrlLabelFile, string LabelName, string FilePath)
        {

            string a = UrlLabelFile + LabelName;
            WebClient wc = new WebClient();
            try
            {
                wc.DownloadFile(a, FilePath);
                return "OK";
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }

        public async Task<DataTable> ExecuteSQL(string sql)
        {
            DataTable data;
            data = null;
            try
            {
                var datacust = await _sfcHttpClient.QueryListAsync(new QuerySingleParameterModel
                {
                    CommandText = sql,
                    SfcCommandType = SfcCommandType.Text
                });


                if (datacust.Data != null)
                {
                    var vardatatabel = JsonConvert.SerializeObject(datacust.Data);
                    data = JsonConvert.DeserializeObject<DataTable>(vardatatabel);
                }
            }
            catch (Exception ex)
            {

            }
            return data;
        }
    }
}
