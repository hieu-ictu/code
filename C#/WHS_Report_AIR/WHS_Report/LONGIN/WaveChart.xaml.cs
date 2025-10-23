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
using System.Windows.Controls.Primitives;
using System.Diagnostics;
using System.Data;
using Me.DataBase;
using System.Media;
using Newtonsoft.Json;
using System.Data.OleDb;
using System.Data.OracleClient;
using System.Text.RegularExpressions;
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




namespace WHS_Report
{
    /// <summary>
    /// Interaction logic for WaveChart.xaml
    /// </summary>
    public partial class WaveChart : UserControl
    {
    private double parsedValue;
        private double parsedValue1;
        DBHelper_NN db1 = new DBHelper_NN();
        DataTable dt1 = null;
        public WaveChart(string tmpsql,string groupName, string selectedValue, string dateTimeString, string selectedHour, string dateTimeENDString, string selectedMinute, DBHelper db)
        { 
            InitializeComponent();
            QQTY.Text = QQTY.Text + " - " + tmpsql + " - " + groupName;
            //    DBHelper_NN db1 = new DBHelper_NN();
            DrawCumulativeFrequencyChart( tmpsql, groupName, selectedValue,  dateTimeString,  selectedHour,  dateTimeENDString,  selectedMinute,  db);
        }
        private void DrawCumulativeFrequencyChart(string tmpsql, string groupName, string selectedValue, string dateTimeString, string selectedHour, string dateTimeENDString, string selectedMinute, DBHelper db)
        {
           
           // string tmpsql = "";
            double width = 1380; // 图表宽度
            double height = 600; // 图表高度
            dt1 = R107Service.MACACQuery(tmpsql, "WaveChart", groupName, dateTimeString, selectedHour, dateTimeENDString, selectedMinute, db);
            List<double> dataValues = new List<double>();
            List<double> dataValues2 = new List<double>();

            // 检查 dt1 是否有数据，并提取数据
            if (dt1.Rows.Count > 0)
            {
                foreach (DataRow row in dt1.Rows)
                {
                    if (string.IsNullOrEmpty(row[0].ToString())) break;


                    if (double.TryParse(row[0].ToString(), out  parsedValue))
                    {
                        dataValues.Add(parsedValue);
                    }
                    if (double.TryParse(row[1].ToString(), out parsedValue1))
                    {
                        dataValues2.Add(parsedValue1);
                    }
                    
                }
            }

            // 如果没有数据，可以考虑给出默认值
            if (dataValues.Count == 0)
            {
                // 这里可以添加一些默认值或处理逻辑
                dataValues.AddRange(new double[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }); // 示例默认值
            }
            // 假设数据值
          //  List<double> dataValues = new List<double> { 1,2, 3, 4, 5, 6, 7, 8, 9, 10, 11,12,13,14,15,16 };

            // 计算累积相对频率
            List<double> cumulativeFrequencies = CalculateCumulativeFrequencies(dataValues);
            //List<double> cumulativeFrequencies2 = CalculateCumulativeFrequencies(dataValues2);

            // 绘制折线
            Path path = new Path
            {
                Stroke = Brushes.Blue,
                StrokeThickness = 2
            };
            PathGeometry pathGeometry = new PathGeometry();
            PathFigure pathFigure = new PathFigure();

            // 计算折线上的点
            Point startPoint = new Point(0, height - (cumulativeFrequencies[0] * height / 100)); // Y值按比例缩放
            pathFigure.StartPoint = startPoint;

            // 为每个数据点创建 TextBlock
            for (int i = 0; i < dataValues2.Count; i++)
            {
                double x = (i * width) / (dataValues2.Count - 1); // X坐标
                double y = height - (dataValues2[i] * height / 100); // Y坐标，按比例缩放

                // 添加 LineSegment 以创建折线
                LineSegment lineSegment = new LineSegment(new Point(x, y), true);
                pathFigure.Segments.Add(lineSegment);
                // 创建 Ellipse 显示红色圈
                Ellipse circle = new Ellipse
                {
                    Fill = Brushes.Red,
                    Width = 10, // 圈的宽度
                    Height = 10 // 圈的高度
                };

                // 设置 Ellipse 的位置
                Canvas.SetLeft(circle, x - circle.Width / 2); // 将圆圈居中于数据点
                Canvas.SetTop(circle, y - circle.Height / 2); // 将圆圈居中于数据点

                // 将 Ellipse 添加到 Canvas
                ChartCanvas.Children.Add(circle);
                // 创建 TextBlock 显示累积频率值
                string Text11 = dataValues2[i].ToString();
                TextBlock valueText = new TextBlock
                {
              
                    Text = dataValues2[i].ToString() + "%", // 显示为百分比
                    Foreground = Brushes.Red,
                    FontSize = 10
                };

                // 设置 TextBlock 的位置
                Canvas.SetLeft(valueText, x - 15); // 调整 X 位置
                Canvas.SetTop(valueText, y - 20);   // 调整 Y 位置，使其在点的上方

                // 将 TextBlock 添加到 Canvas
                ChartCanvas.Children.Add(valueText);
            }

            pathGeometry.Figures.Add(pathFigure);
            path.Data = pathGeometry;
            ChartCanvas.Children.Add(path);

            // 绘制 X 轴
            Line xAxis = new Line
            {
                X1 = 0,
                Y1 = height - 1,
                X2 = width,
                Y2 = height - 1,
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };
            ChartCanvas.Children.Add(xAxis);

            // 绘制 Y 轴
            Line yAxis = new Line
            {
                X1 = 0,
                Y1 = 0,
                X2 = 0,
                Y2 = height,
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };
            ChartCanvas.Children.Add(yAxis);
            // 在 X 轴下方显示数值
            for (int i = 0; i < dataValues.Count; i++)
            {
                double x = (i * width) / (dataValues.Count - 1);
                TextBlock xValueText = new TextBlock
                {
                    Text = dataValues[i].ToString(),
                    Foreground = Brushes.Black,
                    FontSize = 10
                };
                Canvas.SetLeft(xValueText, x - 20); // 位置调整
                Canvas.SetTop(xValueText, height - 1); // X轴下方显示
                ChartCanvas.Children.Add(xValueText);
            }

            // 在 Y 轴左侧显示累积相对频率
            for (int i = 0; i <= 100; i += 10) // 假设 Y 值范围是 0 到 100
            {
                // 绘制水平线
                Line horizontalLine = new Line
                {
                    X1 = 0,
                    Y1 = height - (i * height / 100),
                    X2 = width,
                    Y2 = height - (i * height / 100),
                    Stroke = Brushes.LightGray,
                    StrokeThickness = 1,
                    Opacity = 0.5 // 设置透明度
                };
                ChartCanvas.Children.Add(horizontalLine);

                // 显示 Y 值
                TextBlock yValueText = new TextBlock
                {
                    Text = i.ToString(),
                    Foreground = Brushes.Black,
                    FontSize = 10
                };
                Canvas.SetLeft(yValueText, -20); // 在 Y 轴左侧显示
                Canvas.SetTop(yValueText, height - (i * height / 100)-10); // Y 值位置调整

                ChartCanvas.Children.Add(yValueText);
            }
        }

        private List<double> CalculateCumulativeFrequencies(List<double> dataValues)
        {
            double total = dataValues.Sum();
            List<double> cumulativeFrequencies = new List<double>();
            double cumulativeSum = 0;

            foreach (var value in dataValues)
            {
                cumulativeSum += value;
                cumulativeFrequencies.Add(cumulativeSum / total * 100); // 转换为百分比
            }

            return cumulativeFrequencies;
        }
    }
}
