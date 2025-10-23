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


namespace LONGIN
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>

    public partial class MainWindow : Window
    {
        DBHelper_NN db1;
        SfcHttpClientV2 sfcClient;
        DBHelper db;
        string inputLogin = "", checkSum, loginApiUri, loginDB, empNo, empPass;
        public MainWindow()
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

            WHS_Query mainWindow = new WHS_Query();
            // 显示新窗口
            mainWindow.Show();
            // 关闭当前窗口（可选）
            this.Close(); // 如果您希望在打开新窗口时关闭当前窗口
            //DBHelper_NN db1 = new DBHelper_NN();
        }

        private void PasswordBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) // 检查是否按下 Enter 键
            {
                LoginButton_Click(sender, e); // 调用登录按钮的点击事件
            }
        }

        private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
            e.Handled = true;
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {

            string username = UsernameTextBox.Text.Trim();
            string password = PasswordBox.Password.Trim();

            string result=  C103Service.CheckLogin(username, password,db);
            if (result != "Wrong Password")
            {
                string[] login = result.Split('-');
                UserService.loginNO = login[0];
                UserService.loginName = login[1];
                UserService.userRank = login[2];
                UserService.loginpassword = password;
                UserService.loginDEPT_NAME = login[3];
                WHS_Query mainWindow = new WHS_Query();
                // 显示新窗口
                mainWindow.Show();
                // 关闭当前窗口（可选）
                this.Close(); // 如果您希望在打开新窗口时关闭当前窗口
            }
            else
            {
                MessageTextBlock.Text = "Invalid username or password.";
                return;
            }
            //// 模拟简单的用户验证（可以替换为实际的用户验证逻辑）
            //if (username == "admin" && password == "password")
            //{
            //    MessageBox.Show("Login successful!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            //}
            //else
            //{
            //    MessageTextBlock.Text = "Invalid username or password.";
            //}
        }



        private void UsernameTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            UsernamePlaceholder.Visibility = Visibility.Collapsed; // 隐藏占位符
        }

        private void UsernameTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UsernameTextBox.Text))
            {
                UsernamePlaceholder.Visibility = Visibility.Visible; // 显示占位符
            }
        }

        private void PasswordBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                PasswordPlaceholder.Visibility = Visibility.Visible; // 显示占位符
            }
        }

        private void PasswordBox_GotFocus(object sender, RoutedEventArgs e)
        {
            PasswordPlaceholder.Visibility = Visibility.Collapsed; // 隐藏占位符
        }
    }
}
