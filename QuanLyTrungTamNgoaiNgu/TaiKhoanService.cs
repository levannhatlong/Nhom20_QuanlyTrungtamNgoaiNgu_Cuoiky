using System;
using System.Linq;
using System.Security.Cryptography; // Để mã hóa mật khẩu
using System.Text;
using System.Windows.Forms; // Để lấy đường dẫn Application.StartupPath
using System.Xml.Linq;

public class TaiKhoan
{
    // Một class nhỏ để chứa dữ liệu, dễ dùng hơn XML
    public string TenDangNhap { get; set; }
    public string MatKhau { get; set; }
    public string Email { get; set; }
    public string HoTen { get; set; }
}

public class TaiKhoanService
{
    // Lấy đường dẫn tuyệt đối đến file XML
    // File này sẽ nằm trong thư mục bin/Debug/CSDL/Taikhoan.xml
    private string xmlFilePath = Application.StartupPath + "\\CSDL\\Taikhoan.xml";

    // Hàm mã hóa mật khẩu (Rất nên dùng)
    private string HashPassword(string password)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                builder.Append(bytes[i].ToString("x2")); // convert to hex
            }
            return builder.ToString();
        }
    }

    // 1. Chức năng Đăng nhập
    public bool KiemTraDangNhap(string tenDangNhap, string matKhau)
    {
        string matKhauMaHoa = HashPassword(matKhau);
        XDocument doc = XDocument.Load(xmlFilePath);

        var taiKhoan = doc.Descendants("TaiKhoan")
            .FirstOrDefault(tk =>
                tk.Element("TenDangNhap").Value == tenDangNhap &&
                tk.Element("MatKhau").Value == matKhauMaHoa
            );

        return taiKhoan != null; // Trả về true nếu tìm thấy
    }

    // 2. Chức năng Đăng ký
    public bool DangKyTaiKhoan(TaiKhoan tkMoi)
    {
        XDocument doc = XDocument.Load(xmlFilePath);

        // Kiểm tra xem TenDangNhap hoặc Email đã tồn tại chưa
        bool daTonTai = doc.Descendants("TaiKhoan")
            .Any(tk =>
                tk.Element("TenDangNhap").Value == tkMoi.TenDangNhap ||
                tk.Element("Email").Value == tkMoi.Email
            );

        if (daTonTai)
        {
            MessageBox.Show("Tên đăng nhập hoặc Email đã tồn tại!");
            return false;
        }

        // Tạo element mới
        XElement newAccount = new XElement("TaiKhoan",
            new XElement("TenDangNhap", tkMoi.TenDangNhap),
            new XElement("MatKhau", HashPassword(tkMoi.MatKhau)), // Nhớ mã hóa
            new XElement("Email", tkMoi.Email),
            new XElement("HoTen", tkMoi.HoTen)
        );

        // Thêm vào cây XML và lưu
        doc.Root.Add(newAccount);
        doc.Save(xmlFilePath);
        return true;
    }

    // 3. Chức năng Quên mật khẩu
    // Tìm tài khoản bằng Email
    public TaiKhoan TimTaiKhoanBangEmail(string email)
    {
        XDocument doc = XDocument.Load(xmlFilePath);
        var taiKhoanElement = doc.Descendants("TaiKhoan")
                                 .FirstOrDefault(tk => tk.Element("Email").Value == email);

        if (taiKhoanElement != null)
        {
            return new TaiKhoan
            {
                TenDangNhap = taiKhoanElement.Element("TenDangNhap").Value,
                Email = taiKhoanElement.Element("Email").Value,
                HoTen = taiKhoanElement.Element("HoTen").Value
            };
        }
        return null;
    }

    // Cập nhật mật khẩu mới (sau khi xác thực OTP)
    public bool DatLaiMatKhau(string email, string matKhauMoi)
    {
        XDocument doc = XDocument.Load(xmlFilePath);
        var taiKhoanElement = doc.Descendants("TaiKhoan")
                                 .FirstOrDefault(tk => tk.Element("Email").Value == email);

        if (taiKhoanElement != null)
        {
            // Cập nhật phần tử MatKhau
            taiKhoanElement.SetElementValue("MatKhau", HashPassword(matKhauMoi));
            doc.Save(xmlFilePath);
            return true;
        }
        return false;
    }
}