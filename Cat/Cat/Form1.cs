using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Text;
using System.Runtime.InteropServices;


namespace Cat
{
    public partial class Form1 : Form
    {

        private List<string> notes = new List<string>();
        private int currentNoteIndex = 0;
        private Timer noteTimer;
        private int displayTimeSeconds = 10; // mặc định
        private FormNote currentNoteForm;
        private bool notesEnabled = true;
        private List<string> reviewNotes = new List<string>();
        private DateTime lastLoadedDate;


        // Windows API
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, Keys vk);
        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private const int HOTKEY_ID = 9000; // id bất kỳ
        private const uint MOD_CONTROL = 0x2;

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            // 0x0312 = WM_HOTKEY
            if (m.Msg == 0x0312 && m.WParam.ToInt32() == HOTKEY_ID)
            {
                ToggleNotes(); // gọi trực tiếp khi nhấn Ctrl+1
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            RegisterHotKey(this.Handle, HOTKEY_ID, MOD_CONTROL, Keys.D1);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            UnregisterHotKey(this.Handle, HOTKEY_ID);
            base.OnHandleDestroyed(e);
        }

        //private void LoadReviewNotes(int today)
        //{
        //    reviewNotes.Clear();
        //    for (int i = 1; i < today; i++) // các ngày trước hôm nay
        //    {
        //        string file = Path.Combine(Application.StartupPath, $"note{i}.txt");
        //        if (File.Exists(file))
        //        {
        //            var lines = File.ReadAllLines(file, Encoding.UTF8).Skip(1).ToList();
        //            reviewNotes.AddRange(lines);
        //        }
        //    }
        //}

        private void LoadNotesFromTxt(string path)
        {
            notes.Clear();
            if (!File.Exists(path)) return;

            var lines = File.ReadAllLines(path, Encoding.UTF8).ToList();
            if (lines.Count == 0) return;

            // dòng đầu tiên = thời gian hiển thị
            if (int.TryParse(lines[0], out int sec))
            {
                displayTimeSeconds = sec;
            }
            else
            {
                displayTimeSeconds = 10; // fallback
            }

            // các dòng sau = note
            notes.AddRange(lines.Skip(1));
        }

        private void SetupReviewScheduler()
        {
            Timer reviewScheduler = new Timer();
            reviewScheduler.Interval = 60000; // check mỗi phút
            reviewScheduler.Tick += (s, e) =>
            {
                var now = DateTime.Now;
                string current = now.ToString("HH:mm");

                // Nếu đúng 09:00, 14:00, hoặc 20:00 -> bắt đầu ôn tập
                if (current == "09:00" || current == "14:00" || current == "20:00")
                {
                    StartReviewSession();
                }
            };
            reviewScheduler.Start();
        }


        private void StartReviewSession()
        {
            // Lưu lại trạng thái hiện tại
            bool wasEnabled = notesEnabled;

            // Dừng các timer đang chạy
            if (noteTimer != null) noteTimer.Stop();
            if (showTimer != null) showTimer.Stop();

            // Xác định ngày hôm nay
            int today = (int)DateTime.Now.DayOfWeek;
            if (today == 0) today = 7;

            int reviewDay = today - 2;
            if (reviewDay <= 0) reviewDay += 7;

            string reviewFile = $"note{reviewDay}.txt";
            string reviewPath = Path.Combine(Application.StartupPath, reviewFile);

            if (!File.Exists(reviewPath)) return;

            var reviewNotes = File.ReadAllLines(reviewPath, Encoding.UTF8).ToList();
            if (reviewNotes.Count == 0) return;

            int displaySec = 10;
            if (int.TryParse(reviewNotes[0], out int parsed))
            {
                displaySec = parsed;
                reviewNotes.RemoveAt(0);
            }

            int idx = 0;
            int loop = 0;
            int repeatCount = rand.Next(3, 6);

            Timer reviewTimer = new Timer();
            reviewTimer.Interval = displaySec * 1000;
            reviewTimer.Tick += (s, e) =>
            {
                if (idx >= reviewNotes.Count)
                {
                    idx = 0;
                    loop++;

                    if (loop >= repeatCount)
                    {
                        reviewTimer.Stop();
                        reviewTimer.Dispose();

                        if (currentNoteForm != null && !currentNoteForm.IsDisposed)
                        {
                            currentNoteForm.Close();
                            currentNoteForm.Dispose();
                            currentNoteForm = null;
                        }

                        // 🔑 Sau khi ôn xong: chỉ bật lại nếu trước đó đang bật
                        if (wasEnabled)
                        {
                            SetupNoteTimer();
                        }

                        return;
                    }
                }

                if (currentNoteForm != null && !currentNoteForm.IsDisposed)
                {
                    currentNoteForm.Close();
                    currentNoteForm.Dispose();
                }

                currentNoteForm = new FormNote();
                currentNoteForm.NoteText = "[Ôn tập] " + reviewNotes[idx];
                currentNoteForm.StartPosition = FormStartPosition.Manual;
                currentNoteForm.Reposition(this.Location, this.Size);
                currentNoteForm.TopMost = true;
                currentNoteForm.Show();

                idx++;
            };
            reviewTimer.Start();
        }




        private void LoadNotesForToday()
        {
            int dayOfWeek = (int)DateTime.Now.DayOfWeek;
            // Sunday = 0, Monday = 1, ... Saturday = 6

            if (dayOfWeek == 0) dayOfWeek = 7; // đổi Chủ nhật thành 7
            string path = Path.Combine(Application.StartupPath, $"note{dayOfWeek}.txt");

            LoadNotesFromTxt(path);
        }

        private Timer showTimer;

        private void SetupNoteTimer()
        {
            if (showTimer != null)
            {
                showTimer.Stop();
                showTimer.Dispose();
            }

            if (notes.Count == 0) return;

            showTimer = new Timer();
            showTimer.Interval = 5000; // nghỉ 5s
            showTimer.Tick += (s, e) =>
            {
                if (!notesEnabled)
                {
                    showTimer.Stop();
                    return;
                }

                showTimer.Stop();

                // Đóng form cũ nếu còn mở
                if (currentNoteForm != null && !currentNoteForm.IsDisposed)
                {
                    currentNoteForm.Close();
                    currentNoteForm.Dispose();
                }

                // Tạo form mới hiển thị note hôm nay
                currentNoteForm = new FormNote();
                currentNoteForm.NoteText = notes[currentNoteIndex];
                currentNoteForm.StartPosition = FormStartPosition.Manual;
                currentNoteForm.Reposition(this.Location, this.Size);
                currentNoteForm.TopMost = true;
                currentNoteForm.Show();

                // Timer hiển thị từng note
                noteTimer = new Timer();
                noteTimer.Interval = displayTimeSeconds * 1000; // dòng đầu trong file note
                noteTimer.Tick += (s2, e2) =>
                {
                    if (currentNoteForm != null && !currentNoteForm.IsDisposed)
                    {
                        currentNoteForm.Close();
                        currentNoteForm.Dispose();
                    }

                    noteTimer.Stop();

                    // Sang note tiếp theo
                    currentNoteIndex++;
                    if (currentNoteIndex >= notes.Count)
                        currentNoteIndex = 0;

                    showTimer.Start();
                };
                noteTimer.Start();
            };

            // Hiển thị note đầu tiên ngay khi SetupNoteTimer chạy
            currentNoteForm = new FormNote();
            currentNoteForm.NoteText = notes[currentNoteIndex];
            currentNoteIndex++;
            if (currentNoteIndex >= notes.Count)
                currentNoteIndex = 0;

            currentNoteForm.StartPosition = FormStartPosition.Manual;
            currentNoteForm.Reposition(this.Location, this.Size);
            currentNoteForm.TopMost = true;
            currentNoteForm.Show();

            showTimer.Start();
        }


        // Thêm phương thức xử lý bật/tắt notes
        private void ToggleNotes()
        {
            notesEnabled = !notesEnabled;

            if (notesEnabled)
            {
                // Bật lại timer nếu đang tắt
                if (showTimer != null && !showTimer.Enabled)
                {
                    showTimer.Start();
                }
                MessageBox.Show("Chức năng hiện note đã được BẬT", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                // Tắt timer và đóng form note nếu đang mở
                if (showTimer != null && showTimer.Enabled)
                {
                    showTimer.Stop();
                }

                if (currentNoteForm != null && !currentNoteForm.IsDisposed)
                {
                    currentNoteForm.Close();
                    currentNoteForm.Dispose();
                }
                MessageBox.Show("Chức năng hiện note đã được TẮT", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }




        private class Animation
        {
            public Bitmap SpriteSheet;
            public int FrameWidth;
            public int FrameHeight;
            public int FrameCount;
            public int Scale;
            private int frameIndex = 0;
            private bool forward = true;
           

            public Animation(Bitmap sheet, int frameWidth, int frameHeight, int frameCount, int scale)
            {
                SpriteSheet = sheet;
                FrameWidth = frameWidth;
                FrameHeight = frameHeight;
                FrameCount = frameCount;
                Scale = scale;
            }
            public void Update()
            {
                if (forward)
                {
                    frameIndex++;
                    if (frameIndex >= FrameCount - 1)
                        frameIndex = 0;
                }
                else
                {
                    frameIndex--;
                    if (frameIndex <= 0)
                    {
                        frameIndex = 0;
                        forward = true;
                    }
                }
            }

            public void Draw(Graphics g, Rectangle destRect)
            {
                Rectangle srcRect = new Rectangle(frameIndex * FrameWidth, 0, FrameWidth, FrameHeight);
                g.DrawImage(SpriteSheet, destRect, srcRect, GraphicsUnit.Pixel);
            }
        }

        // Ngăn màn hình khóa
        // -------------------------
        [System.Runtime.InteropServices.DllImport("kernel32.dll")]
        static extern uint SetThreadExecutionState(uint esFlags);

        const uint ES_CONTINUOUS = 0x80000000;
        const uint ES_DISPLAY_REQUIRED = 0x00000002;
        const uint ES_SYSTEM_REQUIRED = 0x00000001;

        private void PreventSleep()
        {
            // gọi API giữ cho máy không sleep và màn hình không tắt
            SetThreadExecutionState(ES_CONTINUOUS | ES_DISPLAY_REQUIRED | ES_SYSTEM_REQUIRED);
        }

        private enum CatState
        {
            Idle,
            WalkRight,
            WalkLeft,
            WalkUp,
            WalkDown,
            WalkUpRight,
            WalkUpLeft,
            WalkDownRight,
            WalkDownLeft,
            Rest,
            AttackLeft,
            AttackRight,
            AttackUp,
            AttackDown,
            AttackUpLeft,
            AttackUpRight,
            AttackDownLeft,
            AttackDownRight
        }

        private Dictionary<CatState, Animation> animations;
        private CatState currentState = CatState.Idle;

        private int frameIndex = 0;
        private Timer timer;
        private Random rand = new Random();
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.D1 && e.Control)
            {
                ToggleNotes();
                e.Handled = true;
                e.SuppressKeyPress = true; // THÊM DÒNG NÀY
            }
        }
        public Form1()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.TopMost = true;
            this.BackColor = Color.Gray;
            this.TransparencyKey = Color.Gray;
            this.MouseClick += CatForm_MouseClick;
            this.KeyPreview = true; // Quan trọng: cho phép form nhận sự kiện phím
            this.KeyDown += Form1_KeyDown;

            // Tạo các animation (nhớ add sprite vào Resources nhé)
            animations = new Dictionary<CatState, Animation>()
            {
                { CatState.Idle, new Animation(Properties.Resources.knight, 64, 64, 6, 1) },
                { CatState.WalkRight, new Animation(Properties.Resources.walk_right, 64, 64, 8, 1) },
                { CatState.WalkLeft, new Animation(Properties.Resources.walk_left, 64, 64, 8, 1) },
                { CatState.WalkUp, new Animation(Properties.Resources.walk_up, 64, 64, 8, 1) },
                { CatState.WalkDown, new Animation(Properties.Resources.walk_down, 64, 64, 8, 1) },
                { CatState.WalkUpRight, new Animation(Properties.Resources.walk_2, 64, 64, 8, 1) },
                { CatState.WalkUpLeft, new Animation(Properties.Resources.walk_8, 64, 64, 8, 1) },
                { CatState.WalkDownRight, new Animation(Properties.Resources.walk_4, 64, 64, 8, 1) },
                { CatState.WalkDownLeft, new Animation(Properties.Resources.walk_6, 64, 64, 8, 1) },
                { CatState.Rest, new Animation(Properties.Resources.knight, 64, 64, 6, 1) },

                // Attack
                { CatState.AttackRight, new Animation(Properties.Resources.attack_3, 64, 64, 4, 1) },
                { CatState.AttackLeft, new Animation(Properties.Resources.attack_7, 64, 64, 4, 1) },
                { CatState.AttackUp, new Animation(Properties.Resources.attack_1, 64, 64, 4, 1) },
                { CatState.AttackDown, new Animation(Properties.Resources.attack_5, 64, 64, 4, 1) },

                { CatState.AttackUpRight, new Animation(Properties.Resources.attack_2, 64, 64, 4, 1) },
                { CatState.AttackUpLeft, new Animation(Properties.Resources.attack_8, 64, 64, 4, 1) },
                { CatState.AttackDownRight, new Animation(Properties.Resources.attack_4, 64, 64, 4, 1) },
                { CatState.AttackDownLeft, new Animation(Properties.Resources.attack_6, 64, 64, 4, 1) },
             };

            // Kích thước ban đầu
            var anim = animations[currentState];
            this.Width = anim.FrameWidth * anim.Scale;
            this.Height = anim.FrameHeight * anim.Scale;

            // Timer update
            timer = new Timer();
            timer.Interval = 120;
            timer.Tick += Timer_Tick;
            timer.Start();
            LoadNotesForToday();  // tự chọn file theo ngày trong tuần
            SetupNoteTimer();
            SetupReviewScheduler();


            // ⭐ Lưu lại ngày hôm nay
            lastLoadedDate = DateTime.Now.Date;

            // ⭐ Tạo timer kiểm tra ngày mới
            Timer dayCheckTimer = new Timer();
            dayCheckTimer.Interval = 600000; // 1 phút
            dayCheckTimer.Tick += (s, e) =>
            {
                if (DateTime.Now.Date != lastLoadedDate)
                {
                    lastLoadedDate = DateTime.Now.Date;

                    LoadNotesForToday();
                    currentNoteIndex = 0;
                    SetupNoteTimer();
                }
            };
            dayCheckTimer.Start();

        }

        private void CatForm_MouseClick(object sender, MouseEventArgs e)
        {
            if (!currentState.ToString().StartsWith("Attack"))
            {
                currentState = DirectionToAttack(lastMoveDirection);
                frameIndex = 0;
            }
        }

        private CatState DirectionToAttack(CatState moveDir)
        {
            switch (moveDir)
            {
                case CatState.WalkRight: return CatState.AttackRight;
                case CatState.WalkLeft: return CatState.AttackLeft;
                case CatState.WalkUp: return CatState.AttackUp;
                case CatState.WalkDown: return CatState.AttackDown;

                case CatState.WalkUpRight: return CatState.AttackUpRight;
                case CatState.WalkUpLeft: return CatState.AttackUpLeft;
                case CatState.WalkDownRight: return CatState.AttackDownRight;
                case CatState.WalkDownLeft: return CatState.AttackDownLeft;

                default: return CatState.AttackDown; // nếu đang Idle thì đánh xuống
            }
        }
        private CatState GetRandomState()
        {
            int r = rand.Next(0, 100);

            if (r < 40)
            {
                return CatState.Idle; // đứng yên
            }
            else if (r < 70) // 30% nghỉ hẳn
            {
                restCounter = rand.Next(1200, 2400);
                return CatState.Rest;
            }
            else if (r < 90) // 20% đi thẳng
            {
                int dir = rand.Next(0, 4);
                switch (dir)
                {
                    case 0: return CatState.WalkUp;
                    case 1: return CatState.WalkDown;
                    case 2: return CatState.WalkLeft;
                    default: return CatState.WalkRight;
                }
            }
            else // 10% đi chéo
            {
                int dir = rand.Next(0, 4);
                switch (dir)
                {
                    case 0: return CatState.WalkUpLeft;
                    case 1: return CatState.WalkUpRight;
                    case 2: return CatState.WalkDownLeft;
                    default: return CatState.WalkDownRight;
                }
            }
        }



        private CatState GetRandomStateExcluding(params CatState[] excluded)
        {
            List<CatState> validStates = Enum.GetValues(typeof(CatState))
                .Cast<CatState>()
                .Where(s => !excluded.Contains(s))
                .ToList();

            return validStates[rand.Next(validStates.Count)];
        }

        private void StartAttack()
        {
            switch (currentState)
            {
                case CatState.WalkRight: currentState = CatState.AttackRight; break;
                case CatState.WalkLeft: currentState = CatState.AttackLeft; break;
                case CatState.WalkUp: currentState = CatState.AttackUp; break;
                case CatState.WalkDown: currentState = CatState.AttackDown; break;
                case CatState.WalkUpRight: currentState = CatState.AttackUpRight; break;
                case CatState.WalkUpLeft: currentState = CatState.AttackUpLeft; break;
                case CatState.WalkDownRight: currentState = CatState.AttackDownRight; break;
                case CatState.WalkDownLeft: currentState = CatState.AttackDownLeft; break;
                default: currentState = CatState.AttackDown; break;
            }
            frameIndex = 0;
        }

        private int restCounter = 0; // đếm thời gian nghỉ

        private DateTime? restUntil = null; // thời điểm kết thúc nghỉ
        private CatState lastMoveDirection = CatState.Idle;

        private void Timer_Tick(object sender, EventArgs e)
        {
            var anim = animations[currentState];

            // next frame
            frameIndex++;
            if (frameIndex >= anim.FrameCount)
            {
                frameIndex = 0;

                // Sau khi Attack xong → về Idle
                if (currentState.ToString().StartsWith("Attack") && frameIndex == 0)
                {
                    currentState = CatState.Idle;
                }
                else if (currentState == CatState.Idle)
                {
                    currentState = GetRandomState();
                }
            }


            // Xử lý trạng thái Rest
            if (currentState == CatState.Rest)
            {
                // Nếu chưa có thời điểm kết thúc → set luôn
                if (restUntil == null)
                {
                    int restSeconds = rand.Next(10, 30); // nghỉ từ 1 đến 2 phút
                    restUntil = DateTime.Now.AddSeconds(restSeconds);
                }

                // Nếu đã hết thời gian nghỉ → random lại trạng thái mới
                if (DateTime.Now >= restUntil.Value)
                {
                    restUntil = null;
                    currentState = GetRandomState();
                }

                Invalidate(); // vẫn vẽ idle/rest animation
                return; // bỏ qua di chuyển
            }

            // Xử lý di chuyển (chỉ chạy nếu KHÔNG Rest)
            int speed = 3;
            if (currentState == CatState.WalkRight) { this.Left += speed; lastMoveDirection = CatState.WalkRight; }
            if (currentState == CatState.WalkLeft) { this.Left -= speed; lastMoveDirection = CatState.WalkLeft; }
            if (currentState == CatState.WalkUp) { this.Top -= speed; lastMoveDirection = CatState.WalkUp; }
            if (currentState == CatState.WalkDown) { this.Top += speed; lastMoveDirection = CatState.WalkDown; }

            if (currentState == CatState.WalkUpRight) { this.Left += speed; this.Top -= speed; lastMoveDirection = CatState.WalkUpRight; }
            if (currentState == CatState.WalkUpLeft) { this.Left -= speed; this.Top -= speed; lastMoveDirection = CatState.WalkUpLeft; }
            if (currentState == CatState.WalkDownRight) { this.Left += speed; this.Top += speed; lastMoveDirection = CatState.WalkDownRight; }
            if (currentState == CatState.WalkDownLeft) { this.Left -= speed; this.Top += speed; lastMoveDirection = CatState.WalkDownLeft; }

            // Lấy kích thước màn hình
            var screen = Screen.PrimaryScreen.Bounds;

            // Nếu chạm mép màn hình → random hướng mới (loại trừ hướng đang đâm vào)
            if (this.Left < 0)
            {
                this.Left = 0;
                currentState = GetRandomStateExcluding(CatState.WalkLeft, CatState.WalkUpLeft, CatState.WalkDownLeft);
            }
            if (this.Right > screen.Width)
            {
                this.Left = screen.Width - this.Width;
                currentState = GetRandomStateExcluding(CatState.WalkRight, CatState.WalkUpRight, CatState.WalkDownRight);
            }
            if (this.Top < 0)
            {
                this.Top = 0;
                currentState = GetRandomStateExcluding(CatState.WalkUp, CatState.WalkUpLeft, CatState.WalkUpRight);
            }
            if (this.Bottom > screen.Height)
            {
                this.Top = screen.Height - this.Height;
                currentState = GetRandomStateExcluding(CatState.WalkDown, CatState.WalkDownLeft, CatState.WalkDownRight);
            }
            
            Invalidate();
            if (currentNoteForm != null && !currentNoteForm.IsDisposed)
            {
                currentNoteForm.Reposition(this.Location, this.Size);
            }
            PreventSleep();
            
        }


        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var anim = animations[currentState];
            Rectangle srcRect = new Rectangle(frameIndex * anim.FrameWidth, 0, anim.FrameWidth, anim.FrameHeight);
            Rectangle destRect = new Rectangle(0, 0, anim.FrameWidth * anim.Scale, anim.FrameHeight * anim.Scale);
            e.Graphics.DrawImage(anim.SpriteSheet, destRect, srcRect, GraphicsUnit.Pixel);
        }

        // Kéo thả mèo bằng chuột
        private bool dragging = false;
        private Point dragCursorPoint;
        private Point dragFormPoint;

        // ⭐ Click vào mèo → Attack
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Rectangle catRect = new Rectangle(0, 0, this.Width, this.Height);
            if (catRect.Contains(e.Location))
            {
                StartAttack();
            }
            dragging = true;
            dragCursorPoint = Cursor.Position;
            dragFormPoint = this.Location;
        }

        private DateTime lastHoverAttack = DateTime.MinValue;
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            // Nếu đang kéo thì xử lý drag
            if (dragging)
            {
                Point diff = Point.Subtract(Cursor.Position, new Size(dragCursorPoint));
                this.Location = Point.Add(dragFormPoint, new Size(diff));
            }

            // Kiểm tra hover vào mèo
            Rectangle catRect = new Rectangle(0, 0, this.Width, this.Height);
            if (catRect.Contains(e.Location))
            {
                // Ngăn không cho spam attack liên tục
                if ((DateTime.Now - lastHoverAttack).TotalMilliseconds > 800) // delay 0.8s
                {
                    StartAttack();
                    lastHoverAttack = DateTime.Now;
                }
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            dragging = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
