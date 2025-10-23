using System.Windows;
using System.Windows.Controls;
using WHS_Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
    public partial class WHS_Query : Window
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
        public WHS_Query()
        {
            InitializeComponent();
            //string[] Args = Environment.GetCommandLineArgs();
            //if (Args.Length == 1)
            //{
            //    MessageBox.Show("ONLY OPEN FROM SFIS_5.0 PROGRAM", "WARRING");
            //    Environment.Exit(0);
            //}
            //foreach (string s in Args)
            //{
            //    inputLogin = s.ToString();
            //}
            //// Label lblError = new Label(); // 用于显示错误信
            //string[] argsInfor = Regex.Split(inputLogin, @";");
            //checkSum = argsInfor[0].ToString();
            //loginApiUri = argsInfor[1].ToString();
            //loginDB = argsInfor[2].ToString();
            //empNo = argsInfor[3].ToString();
            //empPass = argsInfor[4].ToString();
            //sfcClient = new SfcHttpClientV2(loginApiUri, loginDB, "helloApp", "123456");
            //sfcClient.Logging = false;
            //db = new DBHelper(sfcClient);
            //if (db.TestConnect())
            //{
            //    //tsLblConnectStatus.Text = string.Format(" Connected to database: {0}:{1}/{2}", CommonString.host, CommonString.port, CommonString.service);
            //}
            //else
            //{
            //    SFCMessage.Show("Connect fail", string.Format("Can not connect to API SERVER: {0}\nContact IT to support!", loginApiUri), string.Format("Không th? k?t n?i t?i server API: {0}\nLiên h? IT ki?m tra!\nError:\n{1}", loginApiUri, lblError));
            //    Environment.Exit(0);
            //}
            Loaded += Window_Loaded; // 订阅 Loaded 事件
        }

        private void MenuTreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            var selectedItem = MenuTreeView.SelectedItem as TreeViewItem;

            if (selectedItem != null)
            {
                string tag = selectedItem.Tag?.ToString();
                string Header1 = selectedItem.Header.ToString();
                switch (tag)
                {
                    case "Query":
                        RightContent.Content = new QueryPage(); // 显示查询页面
                        break;
                    case "QueryMACAC":
                        RightContent.Content = new MAC_AC(Header1); // 显示查询页面
                        break;
                    case "Yield Data":
                        RightContent.Content = new MAC_AC(Header1); // 显示查询页面
                        break;
                    case "QuerySmt":
                        RightContent.Content = new MAC_AC(Header1); // 显示查询页面
                        break;
                    case "Download_Sfis_Mo":
                        RightContent.Content = new MAC_AC(Header1); // 显示查询页面
                        break;
                    case "MAC_AC_LINE":
                        RightContent.Content = new MAC_AC_LINE(Header1); // 显示查询页面
                        break;
                    case "Full Screen":
                        // 设置窗口为全屏
                        try
                        {
                            this.WindowStyle = WindowStyle.None; // 去掉窗口边框
                            this.WindowState = WindowState.Maximized; // 最大化窗口
                        }
                        catch
                        { }
                        break;
                    case "Exit Full Screen":
                        try
                        {
                            //RightContent.Content = new TextBlock { Text = "帮助页面" }; // 示例帮助页面
                            this.WindowStyle = WindowStyle.SingleBorderWindow; // 恢复窗口边框
                            //this.WindowState = WindowState.Normal; // 恢复窗口状态
                            this.WindowState = WindowState.Maximized; // 最大化窗口
                        }
                        catch { }
                        break;
                    case "Exit":
                       // Application.Current.Shutdown(); // 关闭应用程序
                        MainWindow mainWindow = new MainWindow();
                        // 显示新窗口
                        mainWindow.Show();
                        // 关闭当前窗口（可选）
                        this.Close(); // 如果您希望在打开新窗口时关闭当前窗口
                        break;
                    default:
                        RightContent.Content = null;
                        break;
                }
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // 设置窗口为全屏
            //this.WindowStyle = WindowStyle.None; // 去掉窗口边框
            //this.WindowState = WindowState.Maximized; // 最大化窗口
            this.WindowStyle = WindowStyle.SingleBorderWindow; // 恢复窗口边框
                                                               //this.WindowState = WindowState.Normal; // 恢复窗口状态
            this.WindowState = WindowState.Maximized; // 最大化窗口
        }
    }
}