using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Diagnostics;
using System.Data;
using Me.DataBase;
using System.Media;
using Newtonsoft.Json;
using System.Data.OleDb;
using System.Data.OracleClient;
using System.Text.RegularExpressions;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using Sfc.Library.HttpClient;
using Sfc.Library.HttpClient.V2;
using Sfc.Core.Extentsions;
using System.Reflection;
using Sfc.Core.Parameters;
using LONGIN;
using LONGIN.OracleHelper;
using Microsoft.Win32; // 确保添加这个命名空间
using Excel = Microsoft.Office.Interop.PowerPoint;
using System.Collections.ObjectModel;
using SFC_Library;
using System.Threading;

namespace LONGIN
{
    public partial class QueryPage : UserControl
    {
        DBHelper db;
        DataTable dt1 = null;
        SfcHttpClientV2 sfcClient;
        public string checkSum = "";
        public string loginInfor = "";
        public string loginApiUri = "";
        public string loginDB = "";
        public string sql;
        public static string empNo = "";
        public static string empPass = "";
        public string inputLogin = "";
        public static string pwdPass = "";
        public string sn, wpakey1, version, bomVer, bomVerLabel, bomVerPQE, fcdVer, fcdLabel, fcdPQE, countryCode, countryLabel, countryPQE, meBom, meBomLabel, meBomPQE, TOPLEVELBOM, TOPLEVELBOMLabel, TOPLEVELBOMPQE;
        Label lblError = new Label();
        public QueryPage()
        {
            InitializeComponent();
            string[] Args = Environment.GetCommandLineArgs();
            if (Args.Length == 1)
            {
                MessageBox.Show("ONLY OPEN FROM SFIS_5.0 PROGRAM", "WARRING");
                Environment.Exit(0);
            }
            foreach (string s in Args)
            {
                inputLogin = s.ToString();
            }
            // Label lblError = new Label(); // 用于显示错误信
            string[] argsInfor = Regex.Split(inputLogin, @";");
            checkSum = argsInfor[0].ToString();
            loginApiUri = argsInfor[1].ToString();
            loginDB = argsInfor[2].ToString();
            empNo = argsInfor[3].ToString();
            empPass = argsInfor[4].ToString();
            sfcClient = new SfcHttpClientV2(loginApiUri, loginDB, "helloApp", "123456");
            sfcClient.Logging = false;
            db = new DBHelper(sfcClient);
            if (db.TestConnect())
            {
                //tsLblConnectStatus.Text = string.Format(" Connected to database: {0}:{1}/{2}", CommonString.host, CommonString.port, CommonString.service);
            }
            else
            {
                SFCMessage.Show("Connect fail", string.Format("Can not connect to API SERVER: {0}\nContact IT to support!", loginApiUri), string.Format("Không th? k?t n?i t?i server API: {0}\nLiên h? IT ki?m tra!\nError:\n{1}", loginApiUri, lblError));
                Environment.Exit(0);
            }
            ExportButton.Visibility = Visibility.Collapsed; // 隐藏导出按钮

        }

        private void QueryButton_Click(object sender, RoutedEventArgs e)
        {      // 清空 ResultsDataGrid 的信息
               // 清空 ResultsDataGrid 的信息
            ResultsDataGrid.ItemsSource = null;
            ResultsDataGrid.Items.Clear();

            // 获取当前选中的值
            string selectedValue = "";
            var selectedOption = OptionsComboBox.SelectedItem as ComboBoxItem;

            if (selectedOption != null)
            {
                selectedValue = selectedOption.Content.ToString().Trim();
            }
            else
            {
                MessageBox.Show("No option selected.");
                return;
            }

            string input = InputTextBox.Text.Trim();
            if (selectedValue.Trim() == "Query CMC IP")
            {
                if (input.Trim().Length>1)
                {
                    input = input + "%";
                }
            }
            if (string.IsNullOrEmpty(input) && (selectedValue.Trim() != "ALL" && selectedValue.Trim() != "FG" && selectedValue.Trim() != "HOLD" && selectedValue.Trim() != "UIMODELQTY_MODEL" && selectedValue.Trim() != "Query CMC IP" && selectedValue.Trim() != "Query CMC IP Range"))
            {
                MessageBox.Show("Please enter valid search criteria.");
                return;
            }

            // 构建 SQL 查询
            string[] inputs = input.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            string tmpsql = string.Join(",", inputs.Select(i => $"'{i}'"));

            // 查询数据库
            dt1 = R107Service.Whs_Query(tmpsql, selectedValue, db);
            if (dt1.Rows.Count > 0)
            {
                ResultTextBlock.Text = "QTY:" + dt1.Rows.Count.ToString();
            }
            else
            {
                ResultTextBlock.Text = "QTY:0";
                return;
            }
            // 显示结果 Grid
            if (dt1.Rows.Count > 0)
            {
                ResultsDataGrid.ItemsSource = dt1.DefaultView; // 绑定数据
                ResultsDataGrid.Visibility = Visibility.Visible; // 显示结果 DataGrid
                ExportButton.Visibility = Visibility.Visible; // 显示导出按钮
   
            }
            else
            {
                MessageBox.Show("No results found.。");
                ResultsDataGrid.Visibility = Visibility.Collapsed; // 隐藏 DataGrid
                ExportButton.Visibility = Visibility.Collapsed; // 隐藏导出按钮
            }
        }

        //private void UsernameTextBox_LostFocus(object sender, RoutedEventArgs e)
        //{
        //    // 如果文本框为空，则显示占位符
        //    if (string.IsNullOrWhiteSpace(InputTextBox.Text))
        //    {
        //        InputTextBoPlaceholder.Visibility = Visibility.Visible;
        //    }
        //}

        private void UsernameTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            // 隐藏占位符
           // UsernamePlaceholder.Visibility = Visibility.Collapsed;
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV Files|*.csv|Text Files|*.txt",
                Title = "Save a File",
                FileName = "Export-" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".csv"
            };

            // 显示对话框并检查用户是否点击了“OK”
            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    // 使用 FileStream 写入 CSV 文件
                    using (FileStream myStream = new FileStream(saveFileDialog.FileName, FileMode.Create, FileAccess.Write))
                    using (StreamWriter sw = new StreamWriter(myStream, Encoding.UTF8))
                    {
                        // 写入列标题
                        var columnNames = dt1.Columns.Cast<DataColumn>().Select(col => col.ColumnName);
                        sw.WriteLine(string.Join(",", columnNames));

                        // 写入行数据
                        foreach (DataRow row in dt1.Rows)
                        {
                            var fields = row.ItemArray.Select(field => field != DBNull.Value ? field.ToString() : "0");
                            sw.WriteLine(string.Join(",", fields));
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Export Data Error: {ex.Message}");
                }
            }
        }

        private void InputTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            InputTextBoPlaceholder.Visibility = Visibility.Collapsed;
        }

        private void InputTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(InputTextBox.Text))
            {
                InputTextBoPlaceholder.Visibility = Visibility.Visible;
            }
        }
    }

    internal class ExcelPackage
    {
    }
}