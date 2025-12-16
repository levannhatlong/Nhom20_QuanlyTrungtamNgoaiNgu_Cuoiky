// Thêm các thư viện này
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System.Threading.Tasks; // Để chạy bất đồng bộ

public class EmailService
{
    private const string EmailGui = "lev675588@gmail.com";
    private const string MatKhauUngDung = "jdxg orrx irkb rzix"; 
    private const string TenNguoiGui = "Trung Tâm Ngoại Ngữ XML";

    public static async Task SendOtpAsync(string emailNhan, string otp)
    {
        // 1. Tạo nội dung email
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(TenNguoiGui, EmailGui));
        message.To.Add(new MailboxAddress("", emailNhan));
        message.Subject = "Mã OTP khôi phục mật khẩu";

        message.Body = new TextPart("plain")
        {
            Text = $"Chào bạn,\n\nMã OTP để khôi phục mật khẩu của bạn là: {otp}\n\nVui lòng không chia sẻ mã này.\n\nTrân trọng,"
        };

        // 2. Kết nối tới SMTP Server của Gmail
        using (var client = new SmtpClient())
        {
            // Kết nối tới server
            await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);

            // Xác thực bằng Mật khẩu ứng dụng
            await client.AuthenticateAsync(EmailGui, MatKhauUngDung);

            // Gửi email
            await client.SendAsync(message);

            // Ngắt kết nối
            await client.DisconnectAsync(true);
        }
    }
}