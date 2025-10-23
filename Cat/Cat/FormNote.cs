using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Cat
{
    public partial class FormNote : Form
    {
        private Label noteLabel;
        private GraphicsPath bubblePath;
        private bool flipTail = false; // false = đuôi dưới, true = đuôi trên

        public string NoteText
        {
            set { noteLabel.Text = value; CenterLabel(); }
        }

        public FormNote(Form owner = null)
        {
            InitializeComponent();
            this.ShowInTaskbar = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.Manual;

            if (owner != null) this.Owner = owner; // gắn form chính làm owner

            this.Size = new Size(180, 70);

            noteLabel = new Label();
            noteLabel.AutoSize = true;
            noteLabel.Font = new Font("Microsoft YaHei", 9, FontStyle.Regular);
            noteLabel.MaximumSize = new Size(160, 0);
            noteLabel.TextAlign = ContentAlignment.MiddleCenter;

            this.Controls.Add(noteLabel);

            this.Load += (s, e) =>
            {
                ApplyBubbleShape();
                CenterLabel();
            };

            this.Resize += (s, e) =>
            {
                ApplyBubbleShape();
                CenterLabel();
            };
        }

        private void CenterLabel()
        {
            if (noteLabel == null) return;
            int tailOffset = 10;
            noteLabel.Left = (this.ClientSize.Width - noteLabel.Width) / 2;
            noteLabel.Top = (this.ClientSize.Height - noteLabel.Height - tailOffset) / 2;
        }

        private void ApplyBubbleShape()
        {
            int radius = 15;
            int tailSize = 12;

            bubblePath = new GraphicsPath();

            if (!flipTail)
            {
                // Đuôi dưới
                bubblePath.AddArc(0, 0, radius, radius, 180, 90);
                bubblePath.AddArc(this.Width - radius, 0, radius, radius, 270, 90);
                bubblePath.AddArc(this.Width - radius, this.Height - radius - tailSize, radius, radius, 0, 90);
                bubblePath.AddArc(0, this.Height - radius - tailSize, radius, radius, 90, 90);
                bubblePath.CloseFigure();

                Point[] tail = {
                    new Point(this.Width/2 - tailSize, this.Height - tailSize),
                    new Point(this.Width/2 + tailSize, this.Height - tailSize),
                    new Point(this.Width/2, this.Height)
                };
                bubblePath.AddPolygon(tail);
            }
            else
            {
                // Đuôi trên
                int totalHeight = this.Height;

                bubblePath.AddArc(0, tailSize, radius, radius, 180, 90);
                bubblePath.AddArc(this.Width - radius, tailSize, radius, radius, 270, 90);
                bubblePath.AddArc(this.Width - radius, totalHeight - radius, radius, radius, 0, 90);
                bubblePath.AddArc(0, totalHeight - radius, radius, radius, 90, 90);
                bubblePath.CloseFigure();

                Point[] tail = {
                    new Point(this.Width/2 - tailSize, tailSize),
                    new Point(this.Width/2 + tailSize, tailSize),
                    new Point(this.Width/2, 0)
                };
                bubblePath.AddPolygon(tail);
            }

            this.Region = new Region(bubblePath);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (bubblePath == null) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (SolidBrush brush = new SolidBrush(Color.LightYellow))
                e.Graphics.FillPath(brush, bubblePath);

            using (Pen pen = new Pen(Color.Orange, 2))
                e.Graphics.DrawPath(pen, bubblePath);
        }

        /// <summary>
        /// Đặt vị trí FormNote theo mèo, tự xoay đuôi lên/xuống
        /// </summary>
        public void Reposition(Point catLocation, Size catSize)
        {
            Rectangle screen = Screen.PrimaryScreen.WorkingArea;
            int tailSize = 12;

            int x = catLocation.X + catSize.Width / 2 - this.Width / 2;
            int y = catLocation.Y - this.Height - 2;
            flipTail = false; // mặc định: đuôi dưới

            if (y < screen.Top)
            {
                // chuyển xuống dưới mèo
                y = catLocation.Y + catSize.Height + 2;
                flipTail = true;

                // tăng thêm chiều cao để chứa đuôi ở trên
                this.Height = 70 + tailSize;
            }
            else
            {
                this.Height = 70;
            }

            if (x < screen.Left) x = screen.Left + 5;
            if (x + this.Width > screen.Right) x = screen.Right - this.Width - 5;

            this.Location = new Point(x, y);

            ApplyBubbleShape();
            Invalidate();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            const int SWP_NOACTIVATE = 0x0010;
            const int SWP_SHOWWINDOW = 0x0040;

            WinApi.SetWindowPos(this.Handle,
                new IntPtr(-1), // HWND_TOPMOST
                this.Left, this.Top, this.Width, this.Height,
                SWP_NOACTIVATE | SWP_SHOWWINDOW);
        }
    }

    internal static class WinApi
    {
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool SetWindowPos(
            IntPtr hWnd, IntPtr hWndInsertAfter,
            int X, int Y, int cx, int cy, uint uFlags);
    }
}
