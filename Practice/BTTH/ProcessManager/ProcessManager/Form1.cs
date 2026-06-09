using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace ProcessManager
{
    public partial class Form1 : Form
    {
        void DisplayProcess()
        {
            //Xóa nội dung cũ của ListBox
            lbOutput.Items.Clear();
            //tìm danh sách các process đang chạy
            Process[] plist = Process.GetProcesses();
            //hiển thị tên, ID của từng process
            foreach(Process process in plist)
            {
                lbOutput.Items.Add(process.ProcessName + "," + process.Id);
            }    
        }
        public Form1()
        {
            InitializeComponent();
            //hiển thị danh sách các process đang chạy
            DisplayProcess();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Tạo from duyệt chọn file khả thi cần chạy
            OpenFileDialog dlg = new OpenFileDialog();
            //Hiển thị form duyệt chọn file khả thi cần chạy
            DialogResult ret = dlg.ShowDialog();
            //Kiểm tra quyết định của người dùng, nếu người dùng chọn OK thì ghi nhận tên file
            if (ret == DialogResult.OK)
                txtPath.Text = dlg.FileName;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            //tạo mới đối tượng quản lý Process
            Process myProcess = new Process();
            try
            {
                //thiết lập đường dẫn file cần chạy
                myProcess.StartInfo.FileName = txtPath.Text;
                //kích hoạt Process
                myProcess.Start();
                //hiển thị danh sách các process đang chạy
                DisplayProcess();
            }
            catch( Exception ex )
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            //xác định tên, ID của process đang được chọn để xóa 
            String[] param = lbOutput.SelectedItem.ToString().Split(',');
            //Tìm đối tượng quản lý Process có ID xác định
            Process proc = Process.GetProcessById(Int32.Parse(param[1]));
            //xóa Process
            proc.Kill();
        }

        private void btnRefrest_Click(object sender, EventArgs e)
        {
            DisplayProcess();
        }
    }
}
