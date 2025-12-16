using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyTrungTamNgoaiNgu
{
    public partial class QLKhoaHocForm : Form
    {
        // 📁 Đường dẫn file XML
        private string xmlFilePath = Path.Combine(Application.StartupPath, "CSDL", "KhoaHoc.xml");
        private DataTable dtKhoaHoc;
        private DataView dvKhoaHoc;

        public QLKhoaHocForm()
        {
            InitializeComponent();
        }

        // 📌 Load form
        private void QLKhoaHocForm_Load(object sender, EventArgs e)
        {
            LoadTrinhDo();
            LoadKhoaHoc();
            dgvKhoaHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            foreach (DataGridViewColumn col in dgvKhoaHoc.Columns)
            {
                col.FillWeight = 1;
            }
        }

        // 🧩 Tải danh sách trình độ vào ComboBox
        private void LoadTrinhDo()
        {
            cboTrinhDo.Items.Clear();
            cboTrinhDo.Items.AddRange(new string[] { "A1", "A2", "B1", "B2", "C1", "C2", "IELTS", "TOEIC" });
        }

        // 🧩 Hàm tiện ích: Tạo cấu trúc bảng
        private DataTable CreateKhoaHocTableStructure()
        {
            DataTable dt = new DataTable("KhoaHoc"); // Tên bảng phải là "KhoaHoc"
            dt.Columns.Add("MaKH", typeof(string));
            dt.Columns.Add("TenKH", typeof(string));
            dt.Columns.Add("TrinhDo", typeof(string));
            dt.Columns.Add("ThoiLuong", typeof(long));
            dt.Columns.Add("HocPhi", typeof(decimal));
            dt.Columns.Add("MoTa", typeof(string));
            return dt;
        }

        // 🧩 Hàm tải dữ liệu khóa học từ XML (ĐÃ SỬA LỖI)
        private void LoadKhoaHoc()
        {
            try
            {
                // Kiểm tra file có tồn tại không
                if (!File.Exists(xmlFilePath))
                {
                    // Tạo file XML mới nếu chưa có
                    dtKhoaHoc = CreateKhoaHocTableStructure();
                    // Tạo thư mục CSDL nếu chưa có
                    Directory.CreateDirectory(Path.GetDirectoryName(xmlFilePath));
                    // Lưu file XML rỗng (dùng SaveToXml để đồng bộ cấu trúc)
                    SaveToXml();
                }
                else
                {
                    // === PHẦN SỬA LỖI BẮT ĐẦU TỪ ĐÂY ===

                    // Dùng DataSet để đọc file XML có cấu trúc <KhoaHocs><KhoaHoc>...
                    DataSet ds = new DataSet();

                    // Xử lý trường hợp file tồn tại nhưng rỗng (0 byte)
                    if (new FileInfo(xmlFilePath).Length == 0)
                    {
                        dtKhoaHoc = CreateKhoaHocTableStructure();
                        SaveToXml(); // Ghi lại cấu trúc chuẩn vào file rỗng
                    }
                    else
                    {
                        ds.ReadXml(xmlFilePath);
                        // Kiểm tra xem DataSet có đọc được bảng nào không
                        if (ds.Tables.Count > 0)
                        {
                            dtKhoaHoc = ds.Tables[0].Copy(); // Lấy bảng đầu tiên (chính là bảng "KhoaHoc")
                            dtKhoaHoc.TableName = "KhoaHoc"; // Đảm bảo tên bảng
                        }
                        else
                        {
                            // File có tồn tại nhưng cấu trúc không đúng
                            dtKhoaHoc = CreateKhoaHocTableStructure();
                        }
                    }
                    // === PHẦN SỬA LỖI KẾT THÚC ===
                }

                // Gán vào DataGridView
                dvKhoaHoc = new DataView(dtKhoaHoc);
                dgvKhoaHoc.DataSource = dvKhoaHoc;

                // Đặt tiêu đề cột tiếng Việt
                if (dgvKhoaHoc.Columns["MaKH"] != null)
                {
                    dgvKhoaHoc.Columns["MaKH"].HeaderText = "Mã KH";
                    dgvKhoaHoc.Columns["TenKH"].HeaderText = "Tên Khóa Học";
                    dgvKhoaHoc.Columns["TrinhDo"].HeaderText = "Trình Độ";
                    dgvKhoaHoc.Columns["ThoiLuong"].HeaderText = "Thời Lượng (giờ)";
                    dgvKhoaHoc.Columns["HocPhi"].HeaderText = "Học Phí";
                    dgvKhoaHoc.Columns["MoTa"].HeaderText = "Mô Tả";
                    dgvKhoaHoc.Columns["HocPhi"].DefaultCellStyle.Format = "N0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 💾 Lưu dữ liệu vào file XML (Giữ nguyên)
        private void SaveToXml()
        {
            try
            {
                // Phải đảm bảo dtKhoaHoc đã được khởi tạo
                if (dtKhoaHoc == null)
                {
                    dtKhoaHoc = CreateKhoaHocTableStructure();
                }

                DataSet ds = new DataSet("KhoaHocs"); // Tên thẻ root
                DataTable dtSave = dtKhoaHoc.Copy();
                dtSave.TableName = "KhoaHoc"; // Tên thẻ của mỗi record
                ds.Tables.Add(dtSave);

                ds.WriteXml(xmlFilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 🔁 Làm mới form
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void LamMoi()
        {
            txtMaKH.Clear();
            txtMaKH.ReadOnly = false;
            txtTenKH.Clear();
            cboTrinhDo.SelectedIndex = -1;
            nudThoiLuong.Value = 0;
            nudHocPhi.Value = 0;
            txtMoTa.Clear();
            txtTimKiem.Clear();

            if (dvKhoaHoc != null)
                dvKhoaHoc.RowFilter = "";
        }

        // 🖱️ Khi click vào 1 dòng trên DataGridView
        private void dgvKhoaHoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhoaHoc.Rows[e.RowIndex];
                txtMaKH.Text = row.Cells["MaKH"].Value?.ToString() ?? "";
                txtTenKH.Text = row.Cells["TenKH"].Value?.ToString() ?? "";
                cboTrinhDo.Text = row.Cells["TrinhDo"].Value?.ToString() ?? "";

                if (row.Cells["ThoiLuong"].Value != null && row.Cells["ThoiLuong"].Value != DBNull.Value)
                    nudThoiLuong.Value = Convert.ToDecimal(row.Cells["ThoiLuong"].Value);

                if (row.Cells["HocPhi"].Value != null && row.Cells["HocPhi"].Value != DBNull.Value)
                    nudHocPhi.Value = Convert.ToDecimal(row.Cells["HocPhi"].Value);

                txtMoTa.Text = row.Cells["MoTa"].Value?.ToString() ?? "";
                txtMaKH.ReadOnly = true;
            }
        }


        // ➕ Thêm khóa học
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKH.Text) || string.IsNullOrWhiteSpace(txtTenKH.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã và Tên khóa học!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var exists = dtKhoaHoc.AsEnumerable()
                .Any(r => r.Field<string>("MaKH") == txtMaKH.Text.Trim());

            if (exists)
            {
                MessageBox.Show("Mã khóa học đã tồn tại!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                DataRow newRow = dtKhoaHoc.NewRow();
                newRow["MaKH"] = txtMaKH.Text.Trim();
                newRow["TenKH"] = txtTenKH.Text.Trim();
                newRow["TrinhDo"] = cboTrinhDo.Text;
                newRow["ThoiLuong"] = nudThoiLuong.Value;
                newRow["HocPhi"] = nudHocPhi.Value;
                newRow["MoTa"] = txtMoTa.Text.Trim();

                dtKhoaHoc.Rows.Add(newRow);
                SaveToXml();

                MessageBox.Show("Thêm khóa học thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm khóa học: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ✏️ Sửa khóa học
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng chọn khóa học cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var row = dtKhoaHoc.AsEnumerable()
                    .FirstOrDefault(r => r.Field<string>("MaKH") == txtMaKH.Text.Trim());

                if (row != null)
                {
                    row["TenKH"] = txtTenKH.Text.Trim();
                    row["TrinhDo"] = cboTrinhDo.Text;
                    row["ThoiLuong"] = nudThoiLuong.Value;
                    row["HocPhi"] = nudHocPhi.Value;
                    row["MoTa"] = txtMoTa.Text.Trim();

                    SaveToXml();
                    MessageBox.Show("Cập nhật khóa học thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LamMoi();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật khóa học: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ❌ Xóa khóa học
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng chọn khóa học cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa khóa học '{txtTenKH.Text}'?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var row = dtKhoaHoc.AsEnumerable()
                        .FirstOrDefault(r => r.Field<string>("MaKH") == txtMaKH.Text.Trim());

                    if (row != null)
                    {
                        dtKhoaHoc.Rows.Remove(row);
                        SaveToXml();
                        MessageBox.Show("Đã xóa khóa học!", "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LamMoi();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa khóa học: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 🔍 Tìm kiếm
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TimKiem();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            TimKiem(); // Bật tìm kiếm tự động khi gõ
        }

        private void TimKiem()
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim();
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    dvKhoaHoc.RowFilter = "";
                }
                else
                {
                    keyword = keyword.Replace("'", "''")
                                     .Replace("[", "[[]")
                                     .Replace("%", "[%]")
                                     .Replace("*", "[*]");

                    dvKhoaHoc.RowFilter = $"MaKH LIKE '%{keyword}%' OR TenKH LIKE '%{keyword}%'";
                }
            }
            catch (Exception ex)
            {
                // Có thể bỏ qua lỗi khi đang gõ
                // MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message);
            }
        }

        // 🔁 Tải lại
        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            LoadKhoaHoc();
            LamMoi();
        }
    }
}