using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyTrungTamNgoaiNgu
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        // Hàm tạo hiệu ứng hover cho tất cả PictureBox
        private void AddHoverEffect(PictureBox pic)
        {
            pic.MouseEnter += (s, e) => pic.BackColor = Color.LightGray;
            pic.MouseLeave += (s, e) => pic.BackColor = Color.Transparent;
        }

        // Hàm chung để load form con vào panel
        private void LoadFormIntoPanel(Form childForm)
        {
            // Xóa control cũ trong panel
            panelMain.Controls.Clear();

            // Thiết lập form con
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            // Thêm vào panel và hiển thị
            panelMain.Controls.Add(childForm);
            childForm.Show();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Gán hiệu ứng hover cho từng PictureBox
            AddHoverEffect(picHocVien);
            AddHoverEffect(picGiangVien);
            AddHoverEffect(picKhoaHoc);
            AddHoverEffect(picLopHoc);
            AddHoverEffect(picLichHoc);
            AddHoverEffect(picHocPhi);
            AddHoverEffect(picBaoCao);
        }

        // ========== Các sự kiện Click ==========
        private void picHocVien_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new QLHocVienForm());
        }

        private void picGiangVien_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new QLGiangVienForm());
        }

        private void picKhoaHoc_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new QLKhoaHocForm());
        }

        private void picLopHoc_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new QLLopHocForm());
        }

        private void picLichHoc_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new QLLichHocForm());
        }

        private void picHocPhi_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new QLHocPhiForm());
        }

        private void picBaoCao_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new BaoCaoForm());
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}