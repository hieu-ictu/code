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




namespace LONGIN
{
    public partial class QueryPage : UserControl
    {
        DBHelper_NN db1 = new DBHelper_NN();
        DataTable dt1 = null;
        public QueryPage()
        {
            InitializeComponent();
            DBHelper_NN db1 = new DBHelper_NN();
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
            if (string.IsNullOrEmpty(input) && (selectedValue.Trim() != "ALL" && selectedValue.Trim() != "FG" && selectedValue.Trim() != "HOLD"))
            {
                MessageBox.Show("Please enter valid search criteria.");
                return;
            }

            // 构建 SQL 查询
            string[] inputs = input.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            string tmpsql = string.Join(",", inputs.Select(i => $"'{i}'"));

            // 查询数据库
            dt1 = R107Service.Whs_Query(tmpsql, selectedValue, db1);

            ResultTextBlock.Text = "QTY:" + dt1.Rows.Count.ToString();

            // 显示结果 Grid
            if (dt1.Rows.Count > 0)
            {
                ResultsDataGrid.ItemsSource = dt1.DefaultView; // 绑定数据
                ResultsDataGrid.Visibility = Visibility.Visible; // 显示结果 DataGrid
                ExportButton.Visibility = Visibility.Visible; // 显示导出按钮
            }
            else
            {
                MessageBox.Show("没有找到任何结果。");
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