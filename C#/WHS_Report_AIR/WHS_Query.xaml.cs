using System.Windows;
using System.Windows.Controls;

namespace LONGIN
{
    public partial class WHS_Query : Window
    {
        DBHelper_NN db1;
        public WHS_Query()
        {
            InitializeComponent();
            DBHelper_NN db1 = new DBHelper_NN();
        }

        private void MenuTreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            var selectedItem = MenuTreeView.SelectedItem as TreeViewItem;

            if (selectedItem != null)
            {
                string tag = selectedItem.Tag?.ToString();
                switch (tag)
                {
                    case "Query":
                        RightContent.Content = new QueryPage(); // 显示查询页面
                        break;
                    case "Settings":
                        RightContent.Content = new TextBlock { Text = "设置页面" }; // 示例设置页面
                        break;
                    case "Help":
                        RightContent.Content = new TextBlock { Text = "帮助页面" }; // 示例帮助页面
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
    }
}