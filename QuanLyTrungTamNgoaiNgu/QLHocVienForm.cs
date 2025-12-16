using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Linq;

namespace QuanLyTrungTamNgoaiNgu
{
    public partial class QLHocVienForm : Form
    {
        // 📁 Đường dẫn file XML
        private string xmlFilePath = Path.Combine(Application.StartupPath, "CSDL", "HocVien.xml");
        private DataTable dtHocVien;
        private DataView dvHocVien;

        private DataTable dtToanBoLopHoc;

        public QLHocVienForm()
        {
            InitializeComponent();
        }

        // 📌 Load form
        private void QLHocVienForm_Load(object sender, EventArgs e)
        {
            cboGioiTinh.Items.AddRange(new string[] { "Nam", "Nữ" });
            LoadKhoaHoc();
            LoadLopHoc();
            LoadHocVien();

            cboKhoaHoc.SelectedIndexChanged += new EventHandler(cboKhoaHoc_SelectedIndexChanged);
            dgvHocVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            foreach (DataGridViewColumn col in dgvHocVien.Columns)
            {
                col.FillWeight = 1;
            }
        }

        #region === Tải ComboBox và Lọc ===

        // 🧩 Load danh sách khóa học từ XML
        private void LoadKhoaHoc()
        {
            try
            {
                string khoaHocPath = Path.Combine(Application.StartupPath, "CSDL", "KhoaHoc.xml");
                if (File.Exists(khoaHocPath) && new FileInfo(khoaHocPath).Length > 0)
                {
                    DataSet ds = new DataSet();
                    ds.ReadXml(khoaHocPath);
                    if (ds.Tables.Count > 0)
                    {
                        cboKhoaHoc.DataSource = ds.Tables[0];
                        cboKhoaHoc.DisplayMember = "TenKH";
                        cboKhoaHoc.ValueMember = "MaKH";
                        cboKhoaHoc.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải khóa học: " + ex.Message);
            }
        }

        // 🧩 Load danh sách lớp học từ XML
        private void LoadLopHoc()
        {
            try
            {
                string lopHocPath = Path.Combine(Application.StartupPath, "CSDL", "LopHoc.xml");
                if (File.Exists(lopHocPath) && new FileInfo(lopHocPath).Length > 0)
                {
                    DataSet ds = new DataSet();
                    ds.ReadXml(lopHocPath);
                    if (ds.Tables.Count > 0)
                    {
                        dtToanBoLopHoc = ds.Tables[0];
                        cboLopHoc.DataSource = dtToanBoLopHoc.DefaultView;
                        cboLopHoc.DisplayMember = "TenLop";
                        cboLopHoc.ValueMember = "MaLop";
                        cboLopHoc.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải lớp học: " + ex.Message);
            }
        }

        // ⭐ Lọc cboLopHoc khi chọn cboKhoaHoc
        private void cboKhoaHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboKhoaHoc.SelectedValue != null && dtToanBoLopHoc != null)
            {
                string maKH = cboKhoaHoc.SelectedValue.ToString();
                DataView dvLopHocFiltered = new DataView(dtToanBoLopHoc);
                // Cột khóa ngoại trong LopHoc.xml là "KhoaHoc"
                dvLopHocFiltered.RowFilter = $"KhoaHoc = '{maKH}'";

                cboLopHoc.DataSource = dvLopHocFiltered;
                cboLopHoc.DisplayMember = "TenLop";
                cboLopHoc.ValueMember = "MaLop";

                if (dvLopHocFiltered.Count == 0)
                {
                    cboLopHoc.SelectedIndex = -1;
                    cboLopHoc.Text = "";
                }
            }
            else
            {
                cboLopHoc.DataSource = dtToanBoLopHoc?.DefaultView;
                cboLopHoc.SelectedIndex = -1;
            }
        }

        #endregion

        #region === CRUD Học Viên (Đã sửa tên cột) ===

        // 🧩 Hàm tiện ích: Tạo cấu trúc bảng (SỬA TÊN CỘT)
        private DataTable CreateHocVienTableStructure()
        {
            DataTable dt = new DataTable("HocVien");
            dt.Columns.Add("MaHV", typeof(string));
            dt.Columns.Add("HoTen", typeof(string));
            dt.Columns.Add("GioiTinh", typeof(string));
            dt.Columns.Add("NgaySinh", typeof(DateTime));
            dt.Columns.Add("DiaChi", typeof(string));
            dt.Columns.Add("SDT", typeof(string));
            dt.Columns.Add("Email", typeof(string));
            dt.Columns.Add("KhoaHoc", typeof(string)); // Sửa từ MaKhoaHoc
            dt.Columns.Add("LopHoc", typeof(string));  // Sửa từ MaLop
            return dt;
        }

        // 🧩 Hàm tải dữ liệu học viên từ XML (SỬA TÊN CỘT)
        private void LoadHocVien()
        {
            try
            {
                if (!File.Exists(xmlFilePath))
                {
                    dtHocVien = CreateHocVienTableStructure();
                    Directory.CreateDirectory(Path.GetDirectoryName(xmlFilePath));
                    SaveToXml();
                }
                else
                {
                    DataSet ds = new DataSet();
                    if (new FileInfo(xmlFilePath).Length == 0)
                    {
                        dtHocVien = CreateHocVienTableStructure();
                        SaveToXml();
                    }
                    else
                    {
                        ds.ReadXml(xmlFilePath);
                        if (ds.Tables.Count > 0)
                        {
                            dtHocVien = ds.Tables[0].Copy();
                            dtHocVien.TableName = "HocVien";
                        }
                        else
                        {
                            dtHocVien = CreateHocVienTableStructure();
                        }
                    }
                }

                dvHocVien = new DataView(dtHocVien);
                dgvHocVien.DataSource = dvHocVien;

                // Đặt tiêu đề cột (SỬA TÊN CỘT)
                if (dgvHocVien.Columns["MaHV"] != null)
                {
                    dgvHocVien.Columns["MaHV"].HeaderText = "Mã HV";
                    dgvHocVien.Columns["HoTen"].HeaderText = "Họ tên";
                    dgvHocVien.Columns["GioiTinh"].HeaderText = "Giới tính";
                    dgvHocVien.Columns["NgaySinh"].HeaderText = "Ngày sinh";
                    dgvHocVien.Columns["DiaChi"].HeaderText = "Địa chỉ";
                    dgvHocVien.Columns["SDT"].HeaderText = "Số ĐT";
                    dgvHocVien.Columns["Email"].HeaderText = "Email";

                    // Kiểm tra null để phòng trường hợp file XML bị rỗng
                    if (dgvHocVien.Columns["KhoaHoc"] != null)
                    {
                        dgvHocVien.Columns["KhoaHoc"].HeaderText = "Mã Khóa";
                    }
                    if (dgvHocVien.Columns["LopHoc"] != null)
                    {
                        dgvHocVien.Columns["LopHoc"].HeaderText = "Mã Lớp";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu học viên: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 💾 Lưu dữ liệu vào file XML
        private void SaveToXml()
        {
            try
            {
                if (dtHocVien == null)
                {
                    dtHocVien = CreateHocVienTableStructure();
                }
                DataSet ds = new DataSet("HocViens");
                DataTable dtSave = dtHocVien.Copy();
                dtSave.TableName = "HocVien";
                ds.Tables.Add(dtSave);
                ds.WriteXml(xmlFilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ➕ Thêm học viên (SỬA TÊN CỘT)
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHV.Text) || string.IsNullOrWhiteSpace(txtTenHV.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã học viên và Họ tên!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboGioiTinh.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn giới tính!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var exists = dtHocVien.AsEnumerable()
                .Any(row => row.Field<string>("MaHV") == txtMaHV.Text.Trim());
            if (exists)
            {
                MessageBox.Show("Mã học viên đã tồn tại!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                DataRow newRow = dtHocVien.NewRow();
                newRow["MaHV"] = txtMaHV.Text.Trim();
                newRow["HoTen"] = txtTenHV.Text.Trim();
                newRow["GioiTinh"] = cboGioiTinh.Text;
                newRow["NgaySinh"] = dtpNgaySinh.Value.Date;
                newRow["DiaChi"] = txtDiaChi.Text.Trim();
                newRow["SDT"] = txtSDT.Text.Trim();
                newRow["Email"] = txtEmail.Text.Trim();
                newRow["KhoaHoc"] = cboKhoaHoc.SelectedValue?.ToString() ?? ""; // Sửa từ MaKhoaHoc
                newRow["LopHoc"] = cboLopHoc.SelectedValue?.ToString() ?? "";  // Sửa từ MaLop

                dtHocVien.Rows.Add(newRow);
                SaveToXml();
                MessageBox.Show("Thêm học viên thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm học viên: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ✏️ Sửa học viên (SỬA TÊN CỘT)
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHV.Text))
            {
                MessageBox.Show("Vui lòng chọn học viên cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTenHV.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var row = dtHocVien.AsEnumerable()
                    .FirstOrDefault(r => r.Field<string>("MaHV") == txtMaHV.Text.Trim());

                if (row != null)
                {
                    row["HoTen"] = txtTenHV.Text.Trim();
                    row["GioiTinh"] = cboGioiTinh.Text;
                    row["NgaySinh"] = dtpNgaySinh.Value.Date;
                    row["DiaChi"] = txtDiaChi.Text.Trim();
                    row["SDT"] = txtSDT.Text.Trim();
                    row["Email"] = txtEmail.Text.Trim();
                    row["KhoaHoc"] = cboKhoaHoc.SelectedValue?.ToString() ?? ""; // Sửa từ MaKhoaHoc
                    row["LopHoc"] = cboLopHoc.SelectedValue?.ToString() ?? "";  // Sửa từ MaLop

                    SaveToXml();
                    MessageBox.Show("Cập nhật học viên thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LamMoi();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật học viên: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ❌ Xóa học viên
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHV.Text))
            {
                MessageBox.Show("Vui lòng chọn học viên cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa học viên '{txtTenHV.Text}'?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var row = dtHocVien.AsEnumerable()
                        .FirstOrDefault(r => r.Field<string>("MaHV") == txtMaHV.Text.Trim());
                    if (row != null)
                    {
                        dtHocVien.Rows.Remove(row);
                        SaveToXml();
                        MessageBox.Show("Đã xóa học viên!", "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LamMoi();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa học viên: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region === Sự kiện phụ ===

        // 🔁 Làm mới form
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void LamMoi()
        {
            txtMaHV.Clear();
            txtMaHV.ReadOnly = false;
            txtTenHV.Clear();
            txtDiaChi.Clear();
            txtEmail.Clear();
            txtSDT.Clear();
            cboGioiTinh.SelectedIndex = -1;
            cboKhoaHoc.SelectedIndex = -1;
            cboLopHoc.DataSource = dtToanBoLopHoc?.DefaultView;
            cboLopHoc.SelectedIndex = -1;
            dtpNgaySinh.Value = DateTime.Now;
            txtTimKiem.Clear();

            if (dvHocVien != null)
                dvHocVien.RowFilter = "";
        }

        // 🖱️ Khi click vào 1 dòng trên DataGridView (SỬA TÊN CỘT)
        private void dgvHocVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvHocVien.Rows[e.RowIndex];
                txtMaHV.Text = row.Cells["MaHV"].Value?.ToString() ?? "";
                txtTenHV.Text = row.Cells["HoTen"].Value?.ToString() ?? "";
                cboGioiTinh.Text = row.Cells["GioiTinh"].Value?.ToString() ?? "";

                if (row.Cells["NgaySinh"].Value != null && row.Cells["NgaySinh"].Value != DBNull.Value)
                    dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);

                txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString() ?? "";
                txtSDT.Text = row.Cells["SDT"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";

                // Gán Khóa học (SỬA TÊN CỘT)
                cboKhoaHoc.SelectedValue = row.Cells["KhoaHoc"].Value?.ToString() ?? "";

                // Gán Lớp học (SỬA TÊN CỘT)
                cboLopHoc.SelectedValue = row.Cells["LopHoc"].Value?.ToString() ?? "";

                txtMaHV.ReadOnly = true;
            }
        }

        // 🔍 Tìm kiếm
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            TimKiem();
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TimKiem();
        }
        private void TimKiem()
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim();
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    dvHocVien.RowFilter = "";
                }
                else
                {
                    keyword = keyword.Replace("'", "''")
                                     .Replace("[", "[[]")
                                     .Replace("%", "[%]")
                                     .Replace("*", "[*]");
                    dvHocVien.RowFilter = $"MaHV LIKE '%{keyword}%' OR HoTen LIKE '%{keyword}%' OR SDT LIKE '%{keyword}%'";
                }
            }
            catch (Exception ex) { /* Bỏ qua lỗi */ }
        }

        // 🔁 Tải lại
        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            LoadHocVien();
            LamMoi();
        }

        #endregion

        private void label11_Click(object sender, EventArgs e)
        {

        }
    }
}