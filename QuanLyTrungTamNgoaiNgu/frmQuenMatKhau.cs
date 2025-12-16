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
    public partial class frmQuenMatKhau : Form
    {
        private TaiKhoanService _service = new TaiKhoanService();
        private string _maOTPLuuTru;
        private string _emailLuuTru;

        public frmQuenMatKhau()
        {
            InitializeComponent();
            panelXacNhan.Visible = false;
        }

        private async void btnGuiMaOTP_Click(object sender, EventArgs e)
        {
            string email = txtEmail_QMK.Text;
            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Vui lòng nhập email.");
                return;
            }

            TaiKhoan tk = _service.TimTaiKhoanBangEmail(email);
            if (tk == null)
            {
                MessageBox.Show("Email không tồn tại trong hệ thống!");
                return;
            }

            _maOTPLuuTru = new Random().Next(100000, 999999).ToString();
            _emailLuuTru = email;

            try
            {
                btnGuiMaOTP.Enabled = false;
                btnGuiMaOTP.Text = "Đang gửi...";
                await EmailService.SendOtpAsync(_emailLuuTru, _maOTPLuuTru);

                MessageBox.Show($"Đã gửi mã OTP đến {email}. Vui lòng kiểm tra email!");

                panelXacNhan.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gửi email: " + ex.Message);
                btnGuiMaOTP.Enabled = true;
                btnGuiMaOTP.Text = "Gửi mã OTP";
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            string otpNhap = txtOTP.Text;
            string mkMoi = txtMatKhauMoi.Text;
            string nhapLaiMKMoi = txtNhapLaiMKMoi.Text;

            if (otpNhap != _maOTPLuuTru)
            {
                MessageBox.Show("Mã OTP không chính xác!");
                return;
            }

            if (string.IsNullOrEmpty(mkMoi) || mkMoi != nhapLaiMKMoi)
            {
                MessageBox.Show("Mật khẩu mới không hợp lệ hoặc không khớp!");
                return;
            }

            if (_service.DatLaiMatKhau(_emailLuuTru, mkMoi))
            {
                MessageBox.Show("Cập nhật mật khẩu thành công!");
                this.Close();
            }
            else
            {
                MessageBox.Show("Có lỗi xảy ra khi cập nhật mật khẩu.");
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}