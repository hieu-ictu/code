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



namespace WHS_Report
{
    /// <summary>
    /// Interaction logic for MAC_AC.xaml
    /// </summary>
    public partial class MAC_AC : UserControl
    {
        SfcHttpClientV2 sfcClient;
        DBHelper db;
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
        public ObservableCollection<OptionItem> Options { get; set; }
        DBHelper_NN db1 = new DBHelper_NN();
        DataTable dt1 = null;
        string dateTimeString = ""; string selectedHour = ""; string dateTimeENDString = ""; string selectedMinute = "";
        public MAC_AC(string tag)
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
            //   DBHelper_NN db1 = new DBHelper_NN();
            ExportButton.Visibility = Visibility.Collapsed; // 隐藏导出按钮
            QQTY.Text = tag;
            Options = new ObservableCollection<OptionItem>();
            LoadOptions(tag); // 加載選項
            OptionsComboBox.ItemsSource = Options; // 綁定 ComboBox
            if (tag == "MAC+AC Inventory")
            {
                HourComboBox.Visibility = Visibility.Collapsed;
                MinuteComboBox.Visibility = Visibility.Collapsed;
                DatePicker.Visibility = Visibility.Collapsed;
                DatePickerand.Visibility = Visibility.Collapsed;
            }
            else if (tag == "QuerySmt")
            {
                HourComboBox.Visibility = Visibility.Collapsed;
                MinuteComboBox.Visibility = Visibility.Collapsed;
                DatePicker.Visibility = Visibility.Collapsed;
                DatePickerand.Visibility = Visibility.Collapsed;
            }
            else if (tag == "Query SFIS MO")
            {
                HourComboBox.Visibility = Visibility.Collapsed;
                MinuteComboBox.Visibility = Visibility.Collapsed;
                //DatePicker.Visibility = Visibility.Collapsed;
                //DatePickerand.Visibility = Visibility.Collapsed;
            }
        }
        private void LoadOptions(string tag)
        {
            if (tag == "MAC+AC Inventory")
            {
                // 假設這裡從數據庫或其他來源獲取數據
                Options.Add(new OptionItem { Id = 1, Name = "Query Import Mac" });
                Options.Add(new OptionItem { Id = 2, Name = "UI MODEL" });
                Options.Add(new OptionItem { Id = 3, Name = "SHIPPINGDATA_DN_AC" });
                Options.Add(new OptionItem { Id = 3, Name = "Z107_SHIPPING" });
                Options.Add(new OptionItem { Id = 3, Name = "Z107_FG" });
                Options.Add(new OptionItem { Id = 3, Name = "R107_LINE" });
                Options.Add(new OptionItem { Id = 3, Name = "MAC_MO_Query_SHIPPING" });
                Options.Add(new OptionItem { Id = 3, Name = "MAC_MO_Query_FG" });
                Options.Add(new OptionItem { Id = 3, Name = "MAC_MO_Query_LINE" });
                // 更多選項...
            }
            else if (tag == "Yield Data")
            {
                Options.Add(new OptionItem { Id = 1, Name = "Yield Data" });
                Options.Add(new OptionItem { Id = 2, Name = "Check quality rate by time" });
            }
            else if (tag == "QuerySmt")
            {
                Options.Add(new OptionItem { Id = 1, Name = "Query No Inputd" });
                Options.Add(new OptionItem { Id = 2, Name = "MAC+AC+BOM" });
            }
            else if (tag == "Query SFIS MO")
            {
                Options.Add(new OptionItem { Id = 1, Name = "Query Online Mo" });
                Options.Add(new OptionItem { Id = 2, Name = "Query ALL Mo" });
                Options.Add(new OptionItem { Id = 2, Name = "Query SAP Download Mo" });
            }
        }
        public class OptionItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }
        private void InputTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (InputTextBox.Text == "")
            {
                InputTextBoPlaceholder.Visibility = Visibility.Collapsed; // 隱藏提示文本
            }
        }

        private void InputTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(InputTextBox.Text))
            {
                InputTextBoPlaceholder.Visibility = Visibility.Visible; // 顯示提示文本
            }
        }

        private void QueryButton_Click(object sender, RoutedEventArgs e)
        {

            // 清空 ResultsDataGrid 的信息
            // 清空 ResultsDataGrid 的信息
            ResultsDataGrid.ItemsSource = null;
            ResultsDataGrid.Items.Clear();
            ResultsDataGrid.Visibility = Visibility.Visible; // 显示结果 DataGrid
            ResultTextBlock.Text = "Searching.......";

            // 获取当前选中的值
            string selectedValue = "";
            try
            {
                var selectedOption = OptionsComboBox.SelectedItem as OptionItem;

                if (selectedOption.Name.Trim() != null)
                {
                    selectedValue = selectedOption.Name.Trim(); // 使用 Name 屬性
                }
                else
                {
                    MessageBox.Show("No option selected.");
                    return;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("No option selected.");
                return;
            }
            if (QQTY.Text == "Yield Data")
            {


                // 获取选择的日期
                DateTime? selectedDate = DatePicker.SelectedDate;
                if (!selectedDate.HasValue)
                {
                    MessageBox.Show("Please select a date.");
                    return;
                }
                DateTime? selectedDateEND = DatePickerand.SelectedDate;
                if (!selectedDateEND.HasValue)
                {
                    MessageBox.Show("Please select END a date.");
                    return;
                }
                // 获取选择的小时和分钟
                selectedHour = (HourComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
                selectedMinute = (MinuteComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

                if (string.IsNullOrWhiteSpace(selectedHour) || string.IsNullOrWhiteSpace(selectedMinute))
                {
                    MessageBox.Show("Please select a time.");
                    return;
                }

                // 构建日期时间字符串
                //string dateTimeString = $"{selectedDate.Value.ToString("yyyy-MM-dd")} {selectedHour}:{selectedMinute}";
                dateTimeString = $"{selectedDate.Value.ToString("yyyyMMdd")}";
                dateTimeENDString = $"{selectedDateEND.Value.ToString("yyyyMMdd")}";
            }
            else if(QQTY.Text == "Query SFIS MO")
            {
                DateTime? selectedDate = DatePicker.SelectedDate;
                DateTime? selectedDateEND = DatePickerand.SelectedDate;
                try
                {
                    dateTimeString = $"{selectedDate.Value.ToString("yyyyMMdd")}";
                    dateTimeENDString = $"{selectedDateEND.Value.ToString("yyyyMMdd")}";
                }
                catch
                {
                    dateTimeString = "";
                    dateTimeENDString = "";
                }
            }
            string input = InputTextBox.Text.Trim();
            // 构建 SQL 查询
            string[] inputs = input.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            string tmpsql = string.Join(",", inputs.Select(i => $"'{i}'"));
            // 查询数据库
            try
            {
                dt1 = R107Service.MACACQuery(tmpsql, selectedValue,"", dateTimeString, selectedHour, dateTimeENDString, selectedMinute, db);
                if (QQTY.Text == "MAC+AC Inventory" && selectedValue == "SHIPPINGDATA_DN_AC")
                {
                    DataTable dt = R107Service.MACACQuery(tmpsql, "DN_PO","", dateTimeString, selectedHour, dateTimeENDString, selectedMinute, db);

                    bool flag4 = dt1.Rows.Count != Convert.ToInt32(dt.Rows[0]["SHIPPING_QTY"].ToString());
                    if (flag4)
                    {
                        MessageBoxResult result = MessageBox.Show(
              "DN: " + tmpsql + "QTY1:" + dt1.Rows.Count + "<> DN SHIPPINGQTY:" + dt.Rows[0]["SHIPPING_QTY"].ToString() + " 分合過DN,是否繼續？(Combined DN, Whether to continue execution?)",
              "是否繼續？(Whether to continue execution?)",
              MessageBoxButton.YesNo,
              MessageBoxImage.Question);

                        // 检查用户的响应
                        if (result == MessageBoxResult.No)
                        {
                            // 用户选择 No，返回
                            return;
                        }
                        else
                        {
                            result = MessageBox.Show(
                                     "由於DN/SO/PO重複導致查詢數據異常！分合DN 數量CHECK FAIL!請確認清楚那些DN分合DN的分開查詢，程序會把合併DN拼接一起顯示！查詢拿掉SO/PO(Due to the duplication of DN/SO/PO, there is an anomaly in the query data! The check for the split and combined DN quantity has failed! Please ensure you clearly identify which DNs are split or combined for separate queries, as the system will display merged DNs together! Should we proceed with the query without SO/PO?),是否繼續？(Combined DN, Whether to continue execution?)",
                                     "是否繼續？(Whether to continue execution?)",
                                     MessageBoxButton.YesNo,
                                     MessageBoxImage.Question);
                            if (result == MessageBoxResult.No)
                            {
                                // 用户选择 No，返回
                               // return;
                            }
                            else
                            {
                                dt1 = R107Service.MACACQuery(tmpsql, "FEN_HE_DN","", dateTimeString, selectedHour, dateTimeENDString, selectedMinute, db);
                            }
                        }
                    }

                }

                // 显示结果 Grid       
                if (dt1.Rows.Count > 0)
                {

                    ResultTextBlock.Text = "QTY:" + dt1.Rows.Count.ToString();
                }
                else
                {
                    ResultTextBlock.Text = "QTY:0";
                    return;
                }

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
            catch(Exception ex)
            {
                MessageBox.Show("The query number must not exceed 999.");
            }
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
                            //var fields = row.ItemArray.Select(field => field != DBNull.Value ? field.ToString() : "0");
                            var fields = row.ItemArray.Select(field =>
                            {
                                // 检查字段是否为 DBNull.Value
                                //if (field == DBNull.Value)
                                //{
                                //    return " ";   // 替换 NULL 为 "0"
                                //}

                                // 转换为字符串
                                string fieldValue = field == DBNull.Value ? " " : field.ToString();                      
                                fieldValue = fieldValue.Replace(",", ";");
                                // 检查是否包含分号，并替换为指定字符（例如空字符串或其他字符）
                                ////if (fieldValue.Contains(","))
                                ////{
                                ////    fieldValue = fieldValue.Replace(",", ";"); // 将分号替换为下划线 "_"
                                ////}
                                // 检查第一位是否为 0，如果是，则在前面加上逗号
                                //if (fieldValue.StartsWith("0"))
                                //{
                                //    //fieldValue = "'" + fieldValue; // 在前面加上逗号

                                //    fieldValue = "=\"" + fieldValue + "\"";
                                //}
                                //else
                                //{
                                //    bool isnumber = Regex.IsMatch(fieldValue, @"^\d+$");
                                //    if (isnumber)
                                //    {
                                //        fieldValue = "=\"" + fieldValue + "\"";
                                //    }
                                //}
                                fieldValue = "=\"" + fieldValue + "\"";
                                //fieldValue = fieldValue.Replace("\"", "\"\"");
                                //bool need = fieldValue.StartsWith("0") || fieldValue.Contains(",") || fieldValue.Contains("\n");
                                //if (need)
                                //{
                                //    fieldValue = "\""+fieldValue.Replace("\"","\"\"")+"\"";
                                //}
                                // return fieldValue;
                                // 如果是数字并且需要保留前导零，使用引号括起来
                                return fieldValue;
                                // 返回处理后的字段值，并加引号
                            });

                            // 将处理后的字段拼接成一行，用逗号分隔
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
        public void ExportDataGridViewToCSV(SaveFileDialog save)
        {
            if (save.ShowDialog() == true) // 显示保存对话框
            {
                using (Stream myStream = save.OpenFile())
                using (StreamWriter sw = new StreamWriter(myStream, System.Text.Encoding.UTF8))
                {
                    // 写入标题行
                    var header = ResultsDataGrid.Columns
                        .Cast<DataGridColumn>()
                        .Select(column => column.Header.ToString())
                        .ToArray();
                    sw.WriteLine(string.Join(",", header));

                    // 写入数据行
                    foreach (var item in ResultsDataGrid.Items)
                    {
                        // 直接使用 item，因为您已经设置了 AutoGenerateColumns
                        var values = new List<string>();
                        var row = item; // 获取当前行

                        foreach (var column in ResultsDataGrid.Columns)
                        {
                            // 获取当前列的值
                            var binding = column as DataGridBoundColumn; // 确保是绑定列
                            if (binding != null)
                            {
                                // 获取绑定的属性名称
                                var propertyPath = (binding as DataGridBoundColumn).Binding.ToString();
                                var propertyInfo = item.GetType().GetProperty(propertyPath);
                                if (propertyInfo != null)
                                {
                                    var value = propertyInfo.GetValue(row);
                                    values.Add(value?.ToString() ?? string.Empty); // 处理 null 值
                                }
                            }
                        }
                        sw.WriteLine(string.Join(",", values)); // 写入当前行的数据
                    }
                }
            }
        }
        public static void releaseObject(object obj)
        {
            try
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
                obj = null;
            }
            catch (Exception ex)
            {
                obj = null;
                MessageBox.Show("Exception Occured while releasing object " + ex.ToString());
            }
            finally
            {
                GC.Collect();
            }
        }
        private void ResultsDataGrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            // 獲取當前行的索引
            //int rowIndex = e.Row.GetIndex();
            //if (rowIndex >= 0 && rowIndex < dt1.Rows.Count)
            //{
            //    // 獲取當前行的 PRINT_FLAG 值
            //    string printFlag = dt1.Rows[rowIndex]["PRINT_FLAG"].ToString(); // 假設 PRINT_FLAG 是 DataTable 中的一列

            //    // 根據 PRINT_FLAG 設置行背景顏色
            //    if (printFlag == "Y")
            //    {
            //        e.Row.Background = Brushes.Red; // 設置行的背景顏色
            //    }
            //}
        }

        private void ResultsDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (QQTY.Text == "Yield Data")
            {       // 获取当前选中的值
                string selectedValue = "";
                try
                {
                    var selectedOption = OptionsComboBox.SelectedItem as OptionItem;

                    if (selectedOption.Name.Trim() != null)
                    {
                        selectedValue = selectedOption.Name.Trim(); // 使用 Name 屬性
                    }
                    else
                    {
                        MessageBox.Show("No option selected.");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No option selected.");
                    return;
                }
                string input = InputTextBox.Text.Trim();
                // 构建 SQL 查询
                string[] inputs = input.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                string tmpsql = string.Join(",", inputs.Select(i => $"'{i}'"));
                // 获取选中的行
                var selectedItem = ResultsDataGrid.SelectedItem;
                if (selectedItem != null)
                {
                    var dataRowView = selectedItem as DataRowView;

                    // 访问数据属性，例如 Model_name 和 GROUP_NAME
                    string modelName = dataRowView["Model_name"].ToString();
                    string groupName = dataRowView["GROUP_NAME"].ToString();
                    // string
                    // 创建 WaveChart 实例
                    WaveChart waveChart = new WaveChart(modelName, groupName, selectedValue, dateTimeString, selectedHour, dateTimeENDString, selectedMinute,db);

                    // 显示 WaveChart
                    Window waveChartWindow = new Window
                    {
                        Title = "Wave Chart",
                        Content = waveChart,
                    };
                    waveChartWindow.Show();
                }
            }
        }
    }
}
