using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace Dont_Sleep
{
    class Program
    {
        // Dùng Windows API để ngăn màn hình tắt / ngủ
        [DllImport("kernel32.dll")]
        static extern uint SetThreadExecutionState(uint esFlags);

        const uint ES_CONTINUOUS = 0x80000000;
        const uint ES_DISPLAY_REQUIRED = 0x00000002;
        const uint ES_SYSTEM_REQUIRED = 0x00000001;
        static void Main(string[] args)
        {
            Console.WriteLine("Ứng dụng chạy: màn hình sẽ không tắt và máy không ngủ.");
            Console.WriteLine("Nhấn Ctrl+C để dừng.");

            while (true)
            {
                // Ngăn hệ thống ngủ và màn hình tắt
                SetThreadExecutionState(ES_CONTINUOUS | ES_DISPLAY_REQUIRED | ES_SYSTEM_REQUIRED);
                Thread.Sleep(60000); // Lặp lại mỗi 60 giây
            }
        }
    }
}
