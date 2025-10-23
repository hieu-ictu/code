using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Dont_Sleep_V2
{
    class HiddenPreventSleep : ApplicationContext
    {
        [DllImport("kernel32.dll")]
        static extern uint SetThreadExecutionState(uint esFlags);

        const uint ES_CONTINUOUS = 0x80000000;
        const uint ES_DISPLAY_REQUIRED = 0x00000002;
        const uint ES_SYSTEM_REQUIRED = 0x00000001;

        private Timer timer;

        public HiddenPreventSleep()
        {
            timer = new Timer();
            timer.Interval = 60000; // 60 giây
            timer.Tick += Timer_Tick;
            timer.Start();

            ApplyPreventSleep();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            ApplyPreventSleep();
        }

        private void ApplyPreventSleep()
        {
            SetThreadExecutionState(ES_CONTINUOUS | ES_DISPLAY_REQUIRED | ES_SYSTEM_REQUIRED);
        }
    }

    static class Program
    {
        /// <summary>
        /// Điểm vào chính của app
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // chạy app ngầm, không có form
            Application.Run(new HiddenPreventSleep());
        }
    }
}
