using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyTrungTamNgoaiNgu
{
    public partial class QLHocPhiForm : Form
    {
        // 📁 Đường dẫn file XML
        private string xmlFilePath = Path.Combine(Application.StartupPath, "CSDL", "HocPhi.xml");
        private DataTable dtHocPhi;
        private DataView dvHocPhi;

        // Bảng dữ liệu phụ để tải ComboBox
        private DataTable dtHocVien;
        private DataTable dtKhoaHoc;

        public QLHocPhiForm()
        {
            InitializeComponent();
        }

        // 📌 Load form
        private void QLHocPhiForm_Load(object sender, EventArgs e)
        {
            LoadTrangThaiToComboBox();
            LoadHocVienToComboBox();
            LoadKhoaHocToComboBox();
            LoadHocPhi();

            // Gán sự kiện
            cboKhoaHoc.SelectedIndexChanged += new EventHandler(cboKhoaHoc_SelectedIndexChanged);
            cboTrangThai.SelectedIndexChanged += new EventHandler(cboTrangThai_SelectedIndexChanged);

            // Mặc định ban đầu
            dtpNgayDong.Enabled = false;
            dgvHocPhi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            foreach (DataGridViewColumn col in dgvHocPhi.Columns)
            {
                col.FillWeight = 1;
            }
        }


        #region === Tải dữ liệu cho ComboBox ===

        // 🧩 Tải Trạng thái (Đã đóng/Chưa đóng)
        private void LoadTrangThaiToComboBox()
        {
            cboTrangThai.Items.Clear();
            cboTrangThai.Items.AddRange(new string[] { "Chưa đóng", "Đã đóng", "Miễn giảm" });
            cboTrangThai.SelectedItem = "Chưa đóng";
        }

        // 🧩 Tải danh sách Học viên
        private void LoadHocVienToComboBox()
        {
            try
            {
                string hocVienPath = Path.Combine(Application.StartupPath, "CSDL", "HocVien.xml");
                if (File.Exists(hocVienPath))
                {
                    DataSet ds = new DataSet();
                    ds.ReadXml(hocVienPath);
                    if (ds.Tables.Count > 0)
                    {
                        dtHocVien = ds.Tables[0];
                        cboHocVien.DataSource = dtHocVien;
                        cboHocVien.DisplayMember = "HoTen";
                        cboHocVien.ValueMember = "MaHV";
                        cboHocVien.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách học viên: " + ex.Message);
            }
        }

        // 🧩 Tải danh sách Khóa học
        private void LoadKhoaHocToComboBox()
        {
            try
            {
                string khoaHocPath = Path.Combine(Application.StartupPath, "CSDL", "KhoaHoc.xml");
                if (File.Exists(khoaHocPath))
                {
                    DataSet ds = new DataSet();
                    ds.ReadXml(khoaHocPath);
                    if (ds.Tables.Count > 0)
                    {
                        dtKhoaHoc = ds.Tables[0];
                        cboKhoaHoc.DataSource = dtKhoaHoc;
                        cboKhoaHoc.DisplayMember = "TenKH";
                        cboKhoaHoc.ValueMember = "MaKH";
                        cboKhoaHoc.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách khóa học: " + ex.Message);
            }
        }

        // ⭐ Tính năng: Tự động điền học phí khi chọn Khóa học
        private void cboKhoaHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboKhoaHoc.SelectedValue != null && dtKhoaHoc != null)
            {
                // Tìm dòng khóa học tương ứng
                var row = dtKhoaHoc.AsEnumerable()
                    .FirstOrDefault(r => r.Field<string>("MaKH") == cboKhoaHoc.SelectedValue.ToString());

                if (row != null && row["HocPhi"] != DBNull.Value)
                {
                    // Tự động điền số tiền
                    nudSoTien.Value = Convert.ToDecimal(row["HocPhi"]);
                }
            }
        }

        // ⭐ Tính năng: Bật/tắt ô Ngày đóng
        private void cboTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboTrangThai.SelectedItem.ToString() == "Đã đóng")
            {
                dtpNgayDong.Enabled = true;
                dtpNgayDong.Value = DateTime.Now; // Gán ngày hiện tại
            }
            else
            {
                dtpNgayDong.Enabled = false;
            }
        }

        #endregion

        #region === Xử lý CRUD Học phí ===

        // 🧩 Hàm tiện ích: Tạo cấu trúc bảng
        private DataTable CreateHocPhiTableStructure()
        {
            DataTable dt = new DataTable("HocPhi");
            dt.Columns.Add("MaHV", typeof(string));
            dt.Columns.Add("KhoaHoc", typeof(string));
            dt.Columns.Add("SoTien", typeof(decimal));
            dt.Columns.Add("NgayDong", typeof(DateTime));
            dt.Columns.Add("TrangThai", typeof(string));

            // Cho phép cột NgayDong được NULL
            dt.Columns["NgayDong"].AllowDBNull = true;

            return dt;
        }

        // 🧩 Hàm tải dữ liệu học phí từ XML
        private void LoadHocPhi()
        {
            try
            {
                if (!File.Exists(xmlFilePath))
                {
                    dtHocPhi = CreateHocPhiTableStructure();
                    Directory.CreateDirectory(Path.GetDirectoryName(xmlFilePath));
                    SaveToXml();
                }
                else
                {
                    DataSet ds = new DataSet();
                    if (new FileInfo(xmlFilePath).Length == 0)
                    {
                        dtHocPhi = CreateHocPhiTableStructure();
                        SaveToXml();
                    }
                    else
                    {
                        ds.ReadXml(xmlFilePath);
                        if (ds.Tables.Count > 0)
                        {
                            dtHocPhi = ds.Tables[0].Copy();
                            dtHocPhi.TableName = "HocPhi";
                        }
                        else
                        {
                            dtHocPhi = CreateHocPhiTableStructure();
                        }
                    }
                }

                dvHocPhi = new DataView(dtHocPhi);
                dgvHocPhi.DataSource = dvHocPhi;

                if (dgvHocPhi.Columns["MaHV"] != null)
                {
                    dgvHocPhi.Columns["MaHV"].HeaderText = "Mã Học Viên";
                    dgvHocPhi.Columns["KhoaHoc"].HeaderText = "Mã Khóa Học";
                    dgvHocPhi.Columns["SoTien"].HeaderText = "Số Tiền";
                    dgvHocPhi.Columns["NgayDong"].HeaderText = "Ngày Đóng";
                    dgvHocPhi.Columns["TrangThai"].HeaderText = "Trạng Thái";

                    dgvHocPhi.Columns["SoTien"].DefaultCellStyle.Format = "N0";
                    dgvHocPhi.Columns["NgayDong"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu học phí: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 💾 Lưu dữ liệu vào file XML
        private void SaveToXml()
        {
            try
            {
                if (dtHocPhi == null)
                {
                    dtHocPhi = CreateHocPhiTableStructure();
                }

                DataSet ds = new DataSet("HocPhi"); // Tên thẻ root
                DataTable dtSave = dtHocPhi.Copy();
                dtSave.TableName = "HocPhi"; // Tên thẻ của mỗi record
                ds.Tables.Add(dtSave);

                ds.WriteXml(xmlFilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 🔁 Làm mới form
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void LamMoi()
        {
            cboHocVien.SelectedIndex = -1;
            cboKhoaHoc.SelectedIndex = -1;
            nudSoTien.Value = 0;
            cboTrangThai.SelectedItem = "Chưa đóng";
            dtpNgayDong.Enabled = false;
            txtTimKiem.Clear();

            // Mở khóa 2 ComboBox
            cboHocVien.Enabled = true;
            cboKhoaHoc.Enabled = true;

            if (dvHocPhi != null)
                dvHocPhi.RowFilter = "";
        }

        // 🖱️ Khi click vào 1 dòng trên DataGridView
        private void dgvHocPhi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvHocPhi.Rows[e.RowIndex];

                    // Gán giá trị cho ComboBox
                    cboHocVien.SelectedValue = row.Cells["MaHV"].Value?.ToString() ?? "";
                    cboKhoaHoc.SelectedValue = row.Cells["KhoaHoc"].Value?.ToString() ?? "";

                    // ✅ NẾU BẠN CÓ TEXTBOX ĐỂ HIỂN THỊ TÊN:
                    // txtTenHocVien.Text = cboHocVien.Text; // Hiển thị tên học viên
                    // txtTenKhoaHoc.Text = cboKhoaHoc.Text; // Hiển thị tên khóa học

                    // Số tiền
                    if (row.Cells["SoTien"].Value != null && row.Cells["SoTien"].Value != DBNull.Value)
                        nudSoTien.Value = Convert.ToDecimal(row.Cells["SoTien"].Value);

                    // Trạng thái
                    cboTrangThai.Text = row.Cells["TrangThai"].Value?.ToString() ?? "Chưa đóng";

                    // Xử lý ngày đóng
                    if (row.Cells["NgayDong"].Value != null && row.Cells["NgayDong"].Value != DBNull.Value)
                    {
                        dtpNgayDong.Value = Convert.ToDateTime(row.Cells["NgayDong"].Value);
                        dtpNgayDong.Enabled = true;
                    }
                    else
                    {
                        dtpNgayDong.Enabled = false;
                    }

                    // Khóa 2 ComboBox (Khóa chính) khi chọn sửa
                    cboHocVien.Enabled = false;
                    cboKhoaHoc.Enabled = false;
                }
                catch (Exception ex)
                {
                    // Xử lý lỗi an toàn
                }
            }
        }

        // ➕ Thêm học phí (Thêm 1 phiếu thu)
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cboHocVien.SelectedValue == null || cboKhoaHoc.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Học viên và Khóa học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maHV = cboHocVien.SelectedValue.ToString();
            string maKH = cboKhoaHoc.SelectedValue.ToString();

            // Kiểm tra trùng khóa chính (MaHV + KhoaHoc)
            var exists = dtHocPhi.AsEnumerable()
                .Any(r => r.Field<string>("MaHV") == maHV && r.Field<string>("KhoaHoc") == maKH);

            if (exists)
            {
                MessageBox.Show("Học viên này đã được tạo phiếu thu cho khóa học này!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                DataRow newRow = dtHocPhi.NewRow();
                newRow["MaHV"] = maHV;
                newRow["KhoaHoc"] = maKH;
                newRow["SoTien"] = nudSoTien.Value;
                newRow["TrangThai"] = cboTrangThai.Text;

                // Chỉ lưu ngày nếu "Đã đóng"
                if (cboTrangThai.Text == "Đã đóng")
                    newRow["NgayDong"] = dtpNgayDong.Value.Date;
                else
                    newRow["NgayDong"] = DBNull.Value; // Quan trọng

                dtHocPhi.Rows.Add(newRow);
                SaveToXml();
                MessageBox.Show("Thêm phiếu thu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm phiếu thu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ✏️ Sửa (Cập nhật trạng thái)
        private void btnSua_Click(object sender, EventArgs e)
        {
            // Vì khóa chính bị disable, ta phải lấy giá trị từ SelectedValue
            if (cboHocVien.SelectedValue == null || cboKhoaHoc.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn một phiếu thu để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maHV = cboHocVien.SelectedValue.ToString();
            string maKH = cboKhoaHoc.SelectedValue.ToString();

            try
            {
                // Tìm dòng cần sửa
                var row = dtHocPhi.AsEnumerable()
                    .FirstOrDefault(r => r.Field<string>("MaHV") == maHV && r.Field<string>("KhoaHoc") == maKH);

                if (row != null)
                {
                    row["SoTien"] = nudSoTien.Value;
                    row["TrangThai"] = cboTrangThai.Text;

                    if (cboTrangThai.Text == "Đã đóng")
                        row["NgayDong"] = dtpNgayDong.Value.Date;
                    else
                        row["NgayDong"] = DBNull.Value;

                    SaveToXml();
                    MessageBox.Show("Cập nhật phiếu thu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LamMoi();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ❌ Xóa phiếu thu
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (cboHocVien.SelectedValue == null || cboKhoaHoc.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn một phiếu thu để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maHV = cboHocVien.SelectedValue.ToString();
            string tenHV = cboHocVien.Text;
            string maKH = cboKhoaHoc.SelectedValue.ToString();

            if (MessageBox.Show($"Bạn có chắc muốn xóa phiếu thu của HV '{tenHV}' (Khóa {maKH})?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var row = dtHocPhi.AsEnumerable()
                        .FirstOrDefault(r => r.Field<string>("MaHV") == maHV && r.Field<string>("KhoaHoc") == maKH);

                    if (row != null)
                    {
                        dtHocPhi.Rows.Remove(row);
                        SaveToXml();
                        MessageBox.Show("Đã xóa phiếu thu!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LamMoi();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        #endregion

        #region === Tìm kiếm ===

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TimKiem();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            TimKiem(); // Tìm tự động
        }

        private void TimKiem()
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim();
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    dvHocPhi.RowFilter = "";
                }
                else
                {
                    keyword = keyword.Replace("'", "''")
                                     .Replace("[", "[[]")
                                     .Replace("%", "[%]")
                                     .Replace("*", "[*]");

                    // Tìm theo Mã HV hoặc Trạng Thái
                    dvHocPhi.RowFilter = $"MaHV LIKE '%{keyword}%' OR TrangThai LIKE '%{keyword}%'";
                }
            }
            catch (Exception ex)
            {
                // Bỏ qua lỗi
            }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            LoadHocPhi();
            LamMoi();
        }
        // 🖱️ Khi click vào 1 dòng trên DataGridView
        #endregion
    }
}