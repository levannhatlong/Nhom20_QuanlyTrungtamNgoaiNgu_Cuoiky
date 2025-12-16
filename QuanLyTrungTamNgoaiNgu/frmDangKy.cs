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
    public partial class frmDangKy : Form
    {
        public frmDangKy()
        {
            InitializeComponent();
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            TaiKhoanService _service = new TaiKhoanService();

            string hoTen = txtHoTen.Text;
            string tenDangNhap = txtTenDangNhap_DK.Text;
            string email = txtEmail_DK.Text;
            string matKhau = txtMatKhau_DK.Text;
            string nhapLaiMK = txtNhapLaiMatKhau.Text;

            if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(tenDangNhap) ||
                string.IsNullOrEmpty(email) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập đủ thông tin.");
                return;
            }

            if (matKhau != nhapLaiMK)
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp!");
                return;
            }

            TaiKhoan tkMoi = new TaiKhoan
            {
                HoTen = hoTen,
                TenDangNhap = tenDangNhap,
                Email = email,
                MatKhau = matKhau
            };

            if (_service.DangKyTaiKhoan(tkMoi))
            {
                MessageBox.Show("Đăng ký thành công!");
                this.Close();
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmDangKy_Load(object sender, EventArgs e)
        {

        }

        private void txtNhapLaiMatKhau_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMatKhau_DK_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmail_DK_TextChanged(object sender, EventArgs e)
        {

        }
    }
}