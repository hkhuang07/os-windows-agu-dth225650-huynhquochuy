using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using System.Resources;
using System.IO;

namespace ThreadDemo
{
    public partial class Form1 : Form
    {
        Stream myStream;
        MyThread[] threadLst = new MyThread[26];
        const int xCell = 30;
        const int yCell = 30;
        const int xMax = 25;
        const int yMax = 20;
        //tạo đối tượng sinh số ngẫu nhiên
        public Random rnd = new Random();
        //định nghĩa hàm giả lập hành vi của thread 
        void MySleep(long count)
        {
            long i, j, k = 0;
            for (i = 0; i < count; i++)
            {
                for (j = 0; j < 64000; j++)
                    k = k + 1;
            }
        }
        //dịnh nghĩa hàm mà mỗi thread sẽ chạy
        void Running(object obj)
        {
            //ép kiểu tham số về MyThread theo yêu cầu xử lý
            MyThread p = (MyThread)obj;
            //tạo đối tượng vẽ 
            Graphics g = this.CreateGraphics();
            //tạo chổi màu đen để xóa cell cũ
            Brush brush = new SolidBrush(Color.FromArgb(0, 0, 0));
            int x1, y1;
            int x2, y2;
            int x, y;
            bool kq = true;
            try
            {
                while (p.start)
                {
                    //lập tromg khi chưa có yêu cầu kết thúc 
                    //xác định tạo độ hiện hành của thread
                    x1 = p.Pos.X; y1 = p.Pos.Y;
                    //hiển thị logo của Thread ở (x1,y1)
                    g.DrawImage(p.Pic, xCell * x1, yCell * y1);
                    Color c = p.Pic.GetPixel(1, 1);
                    int yR, yG, yB;
                    if (c.R > 128) yR = 0; else yR = 255;
                    if (c.G > 128) yG = 0; else yG = 255;
                    if (c.B > 128) yB = 0; else yB = 255;
                    Pen pen = new Pen(Color.FromArgb(yR, yG, yB), 2);
                    if (p.tx >= 0 && p.ty >= 0)
                    {
                        //hiện mũi tên góc dưới phải
                        x = xCell * x1 + xCell - 2;
                        y = yCell * y1 + yCell - 2;
                        g.DrawLine(pen, x, y, x - 10, y);
                        g.DrawLine(pen, x, y, x, y - 10);
                    }
                    else if (p.tx >= 0 && p.ty < 0)
                    {
                        //hiện mũi tên góc trên phải
                        x = xCell * x1 + xCell - 2;
                        y = yCell * y1 + 2;
                        g.DrawLine(pen, x, y, x - 10, y);
                        g.DrawLine(pen, x, y, x, y + 10);
                    }
                    else if (p.tx < 0 && p.ty >= 0)
                    {
                        //hiện mũi tên góc dưới trái
                        x = xCell * x1 + 2;
                        y = yCell * y1 + yCell - 2;
                        g.DrawLine(pen, x, y, x + 10, y);
                        g.DrawLine(pen, x, y, x, y - 10);
                    }
                    else
                    {
                        //hiện mũi tên góc trên trái
                        x = xCell * x1 + 2;
                        y = yCell * y1 + 2;
                        g.DrawLine(pen, x, y, x + 10, y);
                        g.DrawLine(pen, x, y, x, y + 10);
                    }
                    //giả lập thực hiện công việc của Thread tốn 500ms
                    MySleep(500);
                    //xác định vị trí mới của thread
                    p.HieuchinhVitri();
                    x2 = p.Pos.X;
                    y2 = p.Pos.Y;
                    //xóa vị trí cũ
                    g.FillRectangle(brush, xCell * x1, yCell * y1, xCell, yCell);
                    if (kq == false && p.start == false)
                    {
                        //xoa thread
                        //dung thread
                        p.t.Abort();
                        p.stop = true;
                        return;
                    }
                }
            }
            catch (Exception e) { p.t.Abort(); }
            //dọn dẹp trước khi ngừng
            x1 = p.Pos.X; y1 = p.Pos.Y;
            g.FillRectangle(brush, xCell * x1, yCell * y1, xCell, yCell);
            //dừng Thread
            p.stop = true;
            p.t.Abort();
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //tạo đối tượng quản lý việc truy xuất tài nguyên trong project
            System.Reflection.Assembly myAssembly = System.Reflection.Assembly.GetExecutingAssembly();
            //Lập thiết lập trạng thái ban đầu cho 26 thread từ A-Z
            for (int i = 0; i < 26; i++)
            {
                threadLst[i] = new MyThread(rnd, xMax, yMax);
                threadLst[i].stop = threadLst[i].suspend = threadLst[i].start = false;
                char c = (char)(i + 65);
                //đọc bitmap  miêu tả thread c từ file
                myStream = myAssembly.GetManifestResourceStream("ThreadDemo.Resources." + c.ToString() + ".png");
                threadLst[i].Pic = new Bitmap(myStream);
                threadLst[i].Xmax = 25;
                threadLst[i].Ymax = 20;
            }
            ClientSize = new Size(25 * 30, 20 * 30);
            this.Location = new Point(0, 0);
            this.BackColor = Color.Black;

        }
        //hàm xử lý gỏ phím của user để quản lý thread
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            //xác định mã phím ẩn, nếu không phải từ A-Z thì phớt lờ
            int newch = e.KeyValue;
            if (newch < 0x41 || newch > 0x5a) return;
            //xác định chức năng mà user muốn thực hiện
            if (e.Control && e.Shift)
            {
                //kill thread
                //dừng thread
                threadLst[newch - 65].start = false;
            }
            else if (e.Control)
            {
                //giảm độ ưu tiên tối thiểu
                threadLst[newch - 65].t.Priority = ThreadPriority.Lowest;
                MessageBox.Show(threadLst[newch - 65].t.Priority.ToString());
            }
            else if (e.Control && e.Alt)
            {
                //tạm dừng Thread
                if (threadLst[newch - 65].start && !threadLst[newch - 65].suspend)
                {
                    threadLst[newch - 65].t.Suspend();
                    threadLst[newch - 65].suspend = true;
                }

            }
            else if (e.Alt)
            {
                //cho Thread chay lai
                if (threadLst[newch - 65].start && threadLst[newch - 65].suspend)
                {
                    threadLst[newch - 65].t.Resume();
                    threadLst[newch - 65].suspend = false;
                }
            }
            else if (e.Shift)
            {
                //tăng độ ưu tiên tối đa
                threadLst[newch - 65].t.Priority = ThreadPriority.Highest;
                MessageBox.Show(threadLst[newch - 65].t.Priority.ToString());
            }
            else
            {
                //tạo mới thread và bắt đầu chạy
                if (!threadLst[newch - 65].start)
                {
                    threadLst[newch - 65].start = true;
                    threadLst[newch - 65].suspend = false;
                    threadLst[newch - 65].t = new Thread(new ParameterizedThreadStart(Running));
                    if (newch == 65) threadLst[newch - 65].t.Priority = ThreadPriority.Highest;
                    else threadLst[newch - 65].t.Priority = ThreadPriority.Lowest;
                    threadLst[newch - 65].t.Start(threadLst[newch - 65]);

                }
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            int i;
            for (i = 0; i < 26; i++)
                if (threadLst[i].start)
                {
                    threadLst[i].start = false;
                    while (!threadLst[i].stop) ;
                }
        }
    }
}
