using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyTrungTamNgoaiNgu
{
    public partial class QLLopHocForm : Form
    {
        // 📁 Đường dẫn file XML
        private string xmlFilePath = Path.Combine(Application.StartupPath, "CSDL", "LopHoc.xml");
        private DataTable dtLopHoc;
        private DataView dvLopHoc;

        public QLLopHocForm()
        {
            InitializeComponent();
        }

        // 📌 Load form
        private void QLLopHocForm_Load(object sender, EventArgs e)
        {
            LoadKhoaHocToComboBox();
            LoadGiangVienToComboBox();
            LoadLopHoc();
            dgvLopHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            foreach (DataGridViewColumn col in dgvLopHoc.Columns)
            {
                col.FillWeight = 1;
            }
        }

        #region === Tải dữ liệu cho ComboBox ===

        // 🧩 Tải danh sách khóa học vào ComboBox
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
                        cboKhoaHoc.DataSource = ds.Tables[0];
                        cboKhoaHoc.DisplayMember = "TenKH";
                        cboKhoaHoc.ValueMember = "MaKH";
                        cboKhoaHoc.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải khóa học: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 🧩 Tải danh sách giảng viên vào ComboBox
        private void LoadGiangVienToComboBox()
        {
            try
            {
                string giangVienPath = Path.Combine(Application.StartupPath, "CSDL", "GiangVien.xml");
                if (File.Exists(giangVienPath))
                {
                    DataSet ds = new DataSet();
                    ds.ReadXml(giangVienPath);

                    // Giả sử file GiangVien.xml có bảng tên "GiangVien"
                    if (ds.Tables.Count > 0)
                    {
                        cboGiangVien.DataSource = ds.Tables[0];
                        // Giả sử tên cột là "HoTen" và "MaGV"
                        cboGiangVien.DisplayMember = "HoTen";
                        cboGiangVien.ValueMember = "MaGV";
                        cboGiangVien.SelectedIndex = -1;
                    }
                }
                else
                {
                    // Nếu chưa có file GiangVien.xml, có thể tạm thời bỏ qua
                    // Hoặc thêm một item mặc định
                    cboGiangVien.Items.Add("Chưa có dữ liệu Giảng viên");
                    cboGiangVien.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải giảng viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region === Xử lý CRUD Lớp học ===

        // 🧩 Hàm tiện ích: Tạo cấu trúc bảng
        private DataTable CreateLopHocTableStructure()
        {
            DataTable dt = new DataTable("LopHoc"); // Tên bảng là "LopHoc"
            dt.Columns.Add("MaLop", typeof(string));
            dt.Columns.Add("TenLop", typeof(string));
            dt.Columns.Add("KhoaHoc", typeof(string)); // Lưu MaKH
            dt.Columns.Add("GiangVien", typeof(string)); // Lưu MaGV
            dt.Columns.Add("SoHocVien", typeof(long)); // Giống XML (25)
            dt.Columns.Add("ThoiGianHoc", typeof(string));
            dt.Columns.Add("PhongHoc", typeof(string));
            return dt;
        }

        // 🧩 Hàm tải dữ liệu lớp học từ XML
        private void LoadLopHoc()
        {
            try
            {
                if (!File.Exists(xmlFilePath))
                {
                    dtLopHoc = CreateLopHocTableStructure();
                    Directory.CreateDirectory(Path.GetDirectoryName(xmlFilePath));
                    SaveToXml();
                }
                else
                {
                    DataSet ds = new DataSet();
                    if (new FileInfo(xmlFilePath).Length == 0)
                    {
                        dtLopHoc = CreateLopHocTableStructure();
                        SaveToXml();
                    }
                    else
                    {
                        ds.ReadXml(xmlFilePath);
                        if (ds.Tables.Count > 0)
                        {
                            dtLopHoc = ds.Tables[0].Copy();
                            dtLopHoc.TableName = "LopHoc";
                        }
                        else
                        {
                            dtLopHoc = CreateLopHocTableStructure();
                        }
                    }
                }

                dvLopHoc = new DataView(dtLopHoc);
                dgvLopHoc.DataSource = dvLopHoc;

                // Đặt tiêu đề cột
                if (dgvLopHoc.Columns["MaLop"] != null)
                {
                    dgvLopHoc.Columns["MaLop"].HeaderText = "Mã Lớp";
                    dgvLopHoc.Columns["TenLop"].HeaderText = "Tên Lớp";
                    dgvLopHoc.Columns["KhoaHoc"].HeaderText = "Mã Khóa Học";
                    dgvLopHoc.Columns["GiangVien"].HeaderText = "Mã Giảng Viên";
                    dgvLopHoc.Columns["SoHocVien"].HeaderText = "Sĩ Số";
                    dgvLopHoc.Columns["ThoiGianHoc"].HeaderText = "Thời Gian";
                    dgvLopHoc.Columns["PhongHoc"].HeaderText = "Phòng";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu lớp học: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 💾 Lưu dữ liệu vào file XML
        private void SaveToXml()
        {
            try
            {
                if (dtLopHoc == null)
                {
                    dtLopHoc = CreateLopHocTableStructure();
                }

                DataSet ds = new DataSet("LopHocs"); // Tên thẻ root
                DataTable dtSave = dtLopHoc.Copy();
                dtSave.TableName = "LopHoc"; // Tên thẻ của mỗi record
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
            txtMaLop.Clear();
            txtMaLop.ReadOnly = false;
            txtTenLop.Clear();
            cboKhoaHoc.SelectedIndex = -1;
            cboGiangVien.SelectedIndex = -1;
            nudSoHocVien.Value = 0;
            txtThoiGianHoc.Clear();
            txtPhongHoc.Clear();
            txtTimKiem.Clear();

            if (dvLopHoc != null)
                dvLopHoc.RowFilter = "";
        }

        // 🖱️ Khi click vào 1 dòng trên DataGridView
        private void dgvLopHoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLopHoc.Rows[e.RowIndex];
                txtMaLop.Text = row.Cells["MaLop"].Value?.ToString() ?? "";
                txtTenLop.Text = row.Cells["TenLop"].Value?.ToString() ?? "";

                // Gán giá trị cho ComboBox
                cboKhoaHoc.SelectedValue = row.Cells["KhoaHoc"].Value?.ToString() ?? "";
                cboGiangVien.SelectedValue = row.Cells["GiangVien"].Value?.ToString() ?? "";

                if (row.Cells["SoHocVien"].Value != null && row.Cells["SoHocVien"].Value != DBNull.Value)
                    nudSoHocVien.Value = Convert.ToDecimal(row.Cells["SoHocVien"].Value);

                txtThoiGianHoc.Text = row.Cells["ThoiGianHoc"].Value?.ToString() ?? "";
                txtPhongHoc.Text = row.Cells["PhongHoc"].Value?.ToString() ?? "";

                txtMaLop.ReadOnly = true;
            }
        }

        // ➕ Thêm lớp học
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLop.Text) || string.IsNullOrWhiteSpace(txtTenLop.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã và Tên lớp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboKhoaHoc.SelectedValue == null || cboGiangVien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Khóa học và Giảng viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var exists = dtLopHoc.AsEnumerable()
                .Any(r => r.Field<string>("MaLop") == txtMaLop.Text.Trim());

            if (exists)
            {
                MessageBox.Show("Mã lớp đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                DataRow newRow = dtLopHoc.NewRow();
                newRow["MaLop"] = txtMaLop.Text.Trim();
                newRow["TenLop"] = txtTenLop.Text.Trim();
                newRow["KhoaHoc"] = cboKhoaHoc.SelectedValue.ToString();
                newRow["GiangVien"] = cboGiangVien.SelectedValue.ToString();
                newRow["SoHocVien"] = nudSoHocVien.Value;
                newRow["ThoiGianHoc"] = txtThoiGianHoc.Text.Trim();
                newRow["PhongHoc"] = txtPhongHoc.Text.Trim();

                dtLopHoc.Rows.Add(newRow);
                SaveToXml();

                MessageBox.Show("Thêm lớp học thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm lớp học: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ✏️ Sửa lớp học
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLop.Text))
            {
                MessageBox.Show("Vui lòng chọn lớp học cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var row = dtLopHoc.AsEnumerable()
                    .FirstOrDefault(r => r.Field<string>("MaLop") == txtMaLop.Text.Trim());

                if (row != null)
                {
                    row["TenLop"] = txtTenLop.Text.Trim();
                    row["KhoaHoc"] = cboKhoaHoc.SelectedValue.ToString();
                    row["GiangVien"] = cboGiangVien.SelectedValue.ToString();
                    row["SoHocVien"] = nudSoHocVien.Value;
                    row["ThoiGianHoc"] = txtThoiGianHoc.Text.Trim();
                    row["PhongHoc"] = txtPhongHoc.Text.Trim();

                    SaveToXml();
                    MessageBox.Show("Cập nhật lớp học thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LamMoi();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật lớp học: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ❌ Xóa lớp học
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLop.Text))
            {
                MessageBox.Show("Vui lòng chọn lớp học cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa lớp '{txtTenLop.Text}'?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var row = dtLopHoc.AsEnumerable()
                        .FirstOrDefault(r => r.Field<string>("MaLop") == txtMaLop.Text.Trim());

                    if (row != null)
                    {
                        dtLopHoc.Rows.Remove(row);
                        SaveToXml();
                        MessageBox.Show("Đã xóa lớp học!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LamMoi();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa lớp học: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region === Tìm kiếm ===

        // 🔍 Tìm kiếm
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TimKiem();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            TimKiem(); // Tìm kiếm tự động khi gõ
        }

        private void TimKiem()
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim();
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    dvLopHoc.RowFilter = "";
                }
                else
                {
                    keyword = keyword.Replace("'", "''")
                                     .Replace("[", "[[]")
                                     .Replace("%", "[%]")
                                     .Replace("*", "[*]");

                    // Tìm theo Mã lớp, Tên lớp, hoặc Phòng học
                    dvLopHoc.RowFilter = $"MaLop LIKE '%{keyword}%' OR TenLop LIKE '%{keyword}%' OR PhongHoc LIKE '%{keyword}%'";
                }
            }
            catch (Exception ex)
            {
                // Bỏ qua lỗi khi gõ nhanh
            }
        }

        // 🔁 Tải lại
        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            LoadLopHoc();
            LamMoi();
        }

        #endregion

        private void txtPhongHoc_TextChanged(object sender, EventArgs e)
        {

        }
    }
}