using System;
using System.Data;
using System.Drawing;
using System.Linq; // Thư viện LINQ
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.IO;

namespace QuanLyTrungTamNgoaiNgu
{
    public partial class BaoCaoForm : Form
    {
        // 📁 ĐƯỜNG DẪN FILE XML (Thư mục CSDL)
        private string fileHocPhi = Path.Combine(Application.StartupPath, "CSDL", "HocPhi.xml");
        private string fileKhoaHoc = Path.Combine(Application.StartupPath, "CSDL", "KhoaHoc.xml");
        private string fileHocVien = Path.Combine(Application.StartupPath, "CSDL", "HocVien.xml");
        private string fileLopHoc = Path.Combine(Application.StartupPath, "CSDL", "LopHoc.xml");

        public BaoCaoForm()
        {
            InitializeComponent();
        }

        private void BaoCaoForm_Load(object sender, EventArgs e)
        {
            // 1. Cài đặt ngày mặc định
            DateTime today = DateTime.Now;
            dtpTuNgay.Value = new DateTime(today.Year, today.Month, 1);
            dtpDenNgay.Value = today;

            // 2. Thêm 4 loại báo cáo vào ComboBox
            cboLoaiBaoCao.Items.Clear();
            cboLoaiBaoCao.Items.Add("Doanh thu theo Khóa học");
            cboLoaiBaoCao.Items.Add("Thống kê Số lượng Học viên");
            cboLoaiBaoCao.Items.Add("Danh sách Công nợ");
            cboLoaiBaoCao.Items.Add("Tình trạng Sĩ số Lớp học");

            cboLoaiBaoCao.SelectedIndex = 0; // Chọn mặc định
        }

        // Hàm đọc file XML an toàn
        // --- THAY THẾ HÀM DocDuLieuXML CŨ BẰNG HÀM NÀY ---
        private DataTable DocDuLieuXML(string duongDanFile)
        {
            // Cách cũ: Dùng DataTable -> Dễ bị lỗi 0 dòng nếu cấu trúc XML phức tạp
            // DataTable dt = new DataTable(); 

            // Cách mới: Dùng DataSet -> "Ăn tạp", đọc được mọi cấu trúc
            DataSet ds = new DataSet();

            if (File.Exists(duongDanFile))
            {
                try
                {
                    // 1. Đọc toàn bộ file XML vào DataSet
                    ds.ReadXml(duongDanFile);

                    // 2. Kiểm tra xem DataSet có lấy được bảng nào không
                    if (ds.Tables.Count > 0)
                    {
                        // Trả về bảng đầu tiên tìm thấy (Đây chính là bảng dữ liệu bạn cần)
                        return ds.Tables[0];
                    }
                }
                catch (Exception ex)
                {
                    // Mẹo Debug: Nếu lỗi, hiện luôn đường dẫn file để kiểm tra
                    MessageBox.Show($"Lỗi đọc file tại: {duongDanFile}\nChi tiết: {ex.Message}");
                }
            }

            // Nếu không đọc được gì thì trả về bảng rỗng để tránh crash
            return new DataTable();
        }

        private void btnXemBaoCao_Click(object sender, EventArgs e)
        {
            // --- 1. KIỂM TRA NGÀY HỢP LỆ ---
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- 2. KIỂM TRA LOẠI BÁO CÁO ---
            string loaiBaoCao = cboLoaiBaoCao.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(loaiBaoCao))
            {
                MessageBox.Show("Vui lòng chọn loại báo cáo cần xem!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // --- 3. TẢI DỮ LIỆU TỪ XML (Không hiện thông báo rườm rà nữa) ---
            DataTable dtHocPhi = DocDuLieuXML(fileHocPhi);
            DataTable dtKhoaHoc = DocDuLieuXML(fileKhoaHoc);
            DataTable dtHocVien = DocDuLieuXML(fileHocVien);
            DataTable dtLopHoc = DocDuLieuXML(fileLopHoc);

            // --- 4. KIỂM TRA DỮ LIỆU RỖNG ---
            // Nếu file chưa có gì thì báo nhẹ nhàng để người dùng biết
            if (dtKhoaHoc.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu Khóa học! Vui lòng nhập liệu trước.", "Dữ liệu trống", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- 5. XỬ LÝ HIỂN THỊ ---
            try
            {
                // Xóa sạch biểu đồ cũ trước khi vẽ cái mới
                chartBaoCao.Series.Clear();
                chartBaoCao.Titles.Clear();

                if (loaiBaoCao == "Doanh thu theo Khóa học")
                {
                    XuLyDoanhThu(dtHocPhi, dtKhoaHoc);
                }
                else if (loaiBaoCao == "Thống kê Số lượng Học viên")
                {
                    XuLySoLuongHocVien(dtHocVien, dtKhoaHoc);
                }
                else if (loaiBaoCao == "Danh sách Công nợ")
                {
                    XuLyCongNo(dtHocPhi, dtHocVien);
                }
                else if (loaiBaoCao == "Tình trạng Sĩ số Lớp học")
                {
                    XuLySiSoLop(dtHocVien, dtLopHoc);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi khi tính toán báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // --- 1. BÁO CÁO DOANH THU ---
        private void XuLyDoanhThu(DataTable dtHocPhi, DataTable dtKhoaHoc)
        {
            if (dtHocPhi.Rows.Count == 0 || dtKhoaHoc.Rows.Count == 0) return;

            var query = from hp in dtHocPhi.AsEnumerable()
                        join kh in dtKhoaHoc.AsEnumerable()
                        on hp.Field<string>("KhoaHoc") equals kh.Field<string>("MaKH")
                        let ngayDongStr = hp.Field<string>("NgayDong")
                        where
                             hp.Field<string>("TrangThai") == "Đã đóng" &&
                             !string.IsNullOrEmpty(ngayDongStr) &&
                             Convert.ToDateTime(ngayDongStr) >= dtpTuNgay.Value.Date &&
                             Convert.ToDateTime(ngayDongStr) <= dtpDenNgay.Value.Date
                        group hp by new { Ten = kh.Field<string>("TenKH") } into g
                        select new
                        {
                            TenHienThi = g.Key.Ten,
                            GiaTri = g.Sum(x => Convert.ToDecimal(x["SoTien"]))
                        };

            HienThiKetQua(query.ToList(), "Tổng Doanh Thu (VNĐ)", "N0", SeriesChartType.Column, "BIỂU ĐỒ DOANH THU");
        }

        // --- 2. THỐNG KÊ SỐ LƯỢNG HỌC VIÊN THEO KHÓA ---
        private void XuLySoLuongHocVien(DataTable dtHocVien, DataTable dtKhoaHoc)
        {
            if (dtHocVien.Rows.Count == 0 || dtKhoaHoc.Rows.Count == 0) return;

            var query = from hv in dtHocVien.AsEnumerable()
                        join kh in dtKhoaHoc.AsEnumerable()
                        on hv.Field<string>("KhoaHoc") equals kh.Field<string>("MaKH")
                        group hv by new { Ten = kh.Field<string>("TenKH") } into g
                        select new
                        {
                            TenHienThi = g.Key.Ten,
                            GiaTri = (decimal)g.Count()
                        };

            HienThiKetQua(query.ToList(), "Số Lượng HV", "N0", SeriesChartType.Pie, "TỶ LỆ HỌC VIÊN");
        }

        // --- 3. DANH SÁCH CÔNG NỢ ---
        private void XuLyCongNo(DataTable dtHocPhi, DataTable dtHocVien)
        {
            if (dtHocPhi.Rows.Count == 0 || dtHocVien.Rows.Count == 0) return;

            // Logic: Tìm những người trạng thái 'Chưa đóng'
            var query = from hp in dtHocPhi.AsEnumerable()
                        join hv in dtHocVien.AsEnumerable()
                        on hp.Field<string>("MaHV") equals hv.Field<string>("MaHV")
                        where hp.Field<string>("TrangThai") == "Chưa đóng"
                        select new
                        {
                            TenHienThi = hv.Field<string>("HoTen"), // Hiện tên người nợ
                            GiaTri = Convert.ToDecimal(hp["SoTien"]) // Số tiền nợ
                        };

            HienThiKetQua(query.ToList(), "Số Tiền Nợ (VNĐ)", "N0", SeriesChartType.Bar, "DANH SÁCH CÔNG NỢ");
            dgvChiTiet.Columns["TenHienThi"].HeaderText = "Tên Học Viên"; // Đổi tên cột cho hợp lý
        }

        // --- 4. TÌNH TRẠNG SĨ SỐ LỚP HỌC (Đã sửa theo XML LopHoc mới) ---
        private void XuLySiSoLop(DataTable dtHocVien, DataTable dtLopHoc)
        {
            if (dtHocVien.Rows.Count == 0 || dtLopHoc.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu Lớp hoặc Học viên!"); return;
            }

            // B1: Đếm số học viên thực tế đang học trong từng lớp (Từ bảng HocVien)
            var soLuongThucTe = from hv in dtHocVien.AsEnumerable()
                                group hv by hv.Field<string>("LopHoc") into g
                                select new { MaLop = g.Key, SoLuong = g.Count() };

            // B2: Kết hợp với bảng LopHoc để lấy tên lớp hiển thị
            var query = from lop in dtLopHoc.AsEnumerable()
                        join sl in soLuongThucTe on lop.Field<string>("MaLop") equals sl.MaLop into joined
                        from subSl in joined.DefaultIfEmpty() // Left Join để lấy cả lớp chưa có ai học
                        select new
                        {
                            TenHienThi = lop.Field<string>("TenLop"), // Lấy từ thẻ <TenLop>
                            GiaTri = subSl != null ? (decimal)subSl.SoLuong : 0 // Số lượng thực tế
                        };

            HienThiKetQua(query.ToList(), "Sĩ Số Thực Tế", "N0", SeriesChartType.Column, "SĨ SỐ LỚP HỌC");
            dgvChiTiet.Columns["TenHienThi"].HeaderText = "Tên Lớp Học";
        }

        // --- HÀM HIỂN THỊ CHUNG (Clean Code) ---
        private void HienThiKetQua(dynamic danhSachDuLieu, string tenCotGiaTri, string dinhDangSo, SeriesChartType loaiBieuDo, string tenBieuDo)
        {
            // 1. Đổ dữ liệu vào DataTable
            DataTable dtKetQua = new DataTable();
            dtKetQua.Columns.Add("TenHienThi", typeof(string));
            dtKetQua.Columns.Add("GiaTri", typeof(decimal));

            foreach (var item in danhSachDuLieu)
            {
                dtKetQua.Rows.Add(item.TenHienThi, item.GiaTri);
            }

            // 2. Hiển thị lên DataGridView
            dgvChiTiet.DataSource = dtKetQua;
            if (dgvChiTiet.Columns["GiaTri"] != null)
            {
                dgvChiTiet.Columns["GiaTri"].HeaderText = tenCotGiaTri;
                dgvChiTiet.Columns["GiaTri"].DefaultCellStyle.Format = dinhDangSo;
                dgvChiTiet.Columns["TenHienThi"].HeaderText = "Danh Mục"; // Tên mặc định
                dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }

            // 3. Vẽ Biểu đồ
            chartBaoCao.Series.Clear();
            chartBaoCao.Titles.Clear();

            Series series = new Series("Data");
            series.ChartType = loaiBieuDo;
            series.IsValueShownAsLabel = true;

            foreach (DataRow row in dtKetQua.Rows)
            {
                series.Points.AddXY(row["TenHienThi"], row["GiaTri"]);
            }

            chartBaoCao.Series.Add(series);
            chartBaoCao.Titles.Add(tenBieuDo);
        }
    }
}