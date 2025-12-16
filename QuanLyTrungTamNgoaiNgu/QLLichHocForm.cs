using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyTrungTamNgoaiNgu
{
    public partial class QLLichHocForm : Form
    {
        // 📁 Đường dẫn file XML
        private string xmlFilePath = Path.Combine(Application.StartupPath, "CSDL", "LichHoc.xml");
        private DataTable dtLichHoc;
        private DataView dvLichHoc;

        // Dùng để lưu dữ liệu Lớp học cho ComboBox và tự động điền
        private DataTable dtLopHoc;

        public QLLichHocForm()
        {
            InitializeComponent();
        }

        // 📌 Load form
        private void QLLichHocForm_Load(object sender, EventArgs e)
        {
            LoadCaHocToComboBox();
            LoadLopHocToComboBox();
            LoadLichHoc();
            dgvLichHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            foreach (DataGridViewColumn col in dgvLichHoc.Columns)
            {
                col.FillWeight = 1;
            }
        }

        #region === Tải dữ liệu cho ComboBox ===

        // 🧩 Tải Ca học (Sáng/Chiều/Tối)
        private void LoadCaHocToComboBox()
        {
            cboCaHoc.Items.Clear();
            cboCaHoc.Items.AddRange(new string[] { "Sáng", "Chiều", "Tối" });
        }

        // 🧩 Tải danh sách Lớp học vào ComboBox
        private void LoadLopHocToComboBox()
        {
            try
            {
                string lopHocPath = Path.Combine(Application.StartupPath, "CSDL", "LopHoc.xml");
                if (File.Exists(lopHocPath))
                {
                    DataSet ds = new DataSet();
                    ds.ReadXml(lopHocPath);

                    if (ds.Tables.Count > 0)
                    {
                        dtLopHoc = ds.Tables[0]; // Lưu vào biến toàn cục

                        cboMaLop.DataSource = dtLopHoc;
                        cboMaLop.DisplayMember = "TenLop"; // Hiển thị Tên lớp
                        cboMaLop.ValueMember = "MaLop";   // Nhưng giá trị là Mã lớp
                        cboMaLop.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách lớp học: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ⭐ Tính năng: Tự động điền phòng học khi chọn Lớp
        private void cboMaLop_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMaLop.SelectedValue != null && dtLopHoc != null)
            {
                // Tìm dòng lớp học tương ứng
                var row = dtLopHoc.AsEnumerable()
                    .FirstOrDefault(r => r.Field<string>("MaLop") == cboMaLop.SelectedValue.ToString());

                if (row != null)
                {
                    // Tự động điền phòng học mặc định của lớp đó
                    txtPhongHoc.Text = row.Field<string>("PhongHoc");
                }
            }
        }

        #endregion

        #region === Xử lý CRUD Lịch học ===

        // 🧩 Hàm tiện ích: Tạo cấu trúc bảng
        private DataTable CreateLichHocTableStructure()
        {
            DataTable dt = new DataTable("LichHoc"); // Tên bảng là "LichHoc"
            dt.Columns.Add("MaLich", typeof(string));
            dt.Columns.Add("MaLop", typeof(string));
            dt.Columns.Add("NgayHoc", typeof(DateTime)); // Kiểu DateTime
            dt.Columns.Add("CaHoc", typeof(string));
            dt.Columns.Add("PhongHoc", typeof(string));
            return dt;
        }

        // 🧩 Hàm tải dữ liệu lịch học từ XML
        private void LoadLichHoc()
        {
            try
            {
                if (!File.Exists(xmlFilePath))
                {
                    dtLichHoc = CreateLichHocTableStructure();
                    Directory.CreateDirectory(Path.GetDirectoryName(xmlFilePath));
                    SaveToXml();
                }
                else
                {
                    DataSet ds = new DataSet();
                    if (new FileInfo(xmlFilePath).Length == 0)
                    {
                        dtLichHoc = CreateLichHocTableStructure();
                        SaveToXml();
                    }
                    else
                    {
                        ds.ReadXml(xmlFilePath);
                        if (ds.Tables.Count > 0)
                        {
                            dtLichHoc = ds.Tables[0].Copy();
                            dtLichHoc.TableName = "LichHoc";
                        }
                        else
                        {
                            dtLichHoc = CreateLichHocTableStructure();
                        }
                    }
                }

                dvLichHoc = new DataView(dtLichHoc);
                dgvLichHoc.DataSource = dvLichHoc;

                // Đặt tiêu đề cột
                if (dgvLichHoc.Columns["MaLich"] != null)
                {
                    dgvLichHoc.Columns["MaLich"].HeaderText = "Mã Lịch";
                    dgvLichHoc.Columns["MaLop"].HeaderText = "Mã Lớp";
                    dgvLichHoc.Columns["NgayHoc"].HeaderText = "Ngày Học";
                    dgvLichHoc.Columns["CaHoc"].HeaderText = "Ca Học";
                    dgvLichHoc.Columns["PhongHoc"].HeaderText = "Phòng Học";

                    // Định dạng ngày
                    dgvLichHoc.Columns["NgayHoc"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải lịch học: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 💾 Lưu dữ liệu vào file XML
        private void SaveToXml()
        {
            try
            {
                if (dtLichHoc == null)
                {
                    dtLichHoc = CreateLichHocTableStructure();
                }

                DataSet ds = new DataSet("LichHocs"); // Tên thẻ root
                DataTable dtSave = dtLichHoc.Copy();
                dtSave.TableName = "LichHoc"; // Tên thẻ của mỗi record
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
            txtMaLich.Clear();
            txtMaLich.ReadOnly = false;
            cboMaLop.SelectedIndex = -1;
            dtpNgayHoc.Value = DateTime.Now;
            cboCaHoc.SelectedIndex = -1;
            txtPhongHoc.Clear();
            txtTimKiem.Clear();

            if (dvLichHoc != null)
                dvLichHoc.RowFilter = "";
        }

        // 🖱️ Khi click vào 1 dòng trên DataGridView
        private void dgvLichHoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLichHoc.Rows[e.RowIndex];
                txtMaLich.Text = row.Cells["MaLich"].Value?.ToString() ?? "";
                cboMaLop.SelectedValue = row.Cells["MaLop"].Value?.ToString() ?? "";

                if (row.Cells["NgayHoc"].Value != null && row.Cells["NgayHoc"].Value != DBNull.Value)
                    dtpNgayHoc.Value = Convert.ToDateTime(row.Cells["NgayHoc"].Value);

                cboCaHoc.Text = row.Cells["CaHoc"].Value?.ToString() ?? "";
                txtPhongHoc.Text = row.Cells["PhongHoc"].Value?.ToString() ?? "";

                txtMaLich.ReadOnly = true;
            }
        }

        // ➕ Thêm lịch học
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLich.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã lịch!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboMaLop.SelectedValue == null || cboCaHoc.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn Lớp học và Ca học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var exists = dtLichHoc.AsEnumerable()
                .Any(r => r.Field<string>("MaLich") == txtMaLich.Text.Trim());

            if (exists)
            {
                MessageBox.Show("Mã lịch đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                DataRow newRow = dtLichHoc.NewRow();
                newRow["MaLich"] = txtMaLich.Text.Trim();
                newRow["MaLop"] = cboMaLop.SelectedValue.ToString();
                newRow["NgayHoc"] = dtpNgayHoc.Value.Date; // Chỉ lưu ngày, không lưu giờ
                newRow["CaHoc"] = cboCaHoc.Text;
                newRow["PhongHoc"] = txtPhongHoc.Text.Trim();

                dtLichHoc.Rows.Add(newRow);
                SaveToXml();

                MessageBox.Show("Thêm lịch học thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm lịch học: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ✏️ Sửa lịch học
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLich.Text))
            {
                MessageBox.Show("Vui lòng chọn lịch học cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var row = dtLichHoc.AsEnumerable()
                    .FirstOrDefault(r => r.Field<string>("MaLich") == txtMaLich.Text.Trim());

                if (row != null)
                {
                    row["MaLop"] = cboMaLop.SelectedValue.ToString();
                    row["NgayHoc"] = dtpNgayHoc.Value.Date;
                    row["CaHoc"] = cboCaHoc.Text;
                    row["PhongHoc"] = txtPhongHoc.Text.Trim();

                    SaveToXml();
                    MessageBox.Show("Cập nhật lịch học thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LamMoi();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật lịch học: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ❌ Xóa lịch học
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLich.Text))
            {
                MessageBox.Show("Vui lòng chọn lịch học cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa lịch học mã '{txtMaLich.Text}'?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var row = dtLichHoc.AsEnumerable()
                        .FirstOrDefault(r => r.Field<string>("MaLich") == txtMaLich.Text.Trim());

                    if (row != null)
                    {
                        dtLichHoc.Rows.Remove(row);
                        SaveToXml();
                        MessageBox.Show("Đã xóa lịch học!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LamMoi();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa lịch học: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    dvLichHoc.RowFilter = "";
                }
                else
                {
                    keyword = keyword.Replace("'", "''")
                                     .Replace("[", "[[]")
                                     .Replace("%", "[%]")
                                     .Replace("*", "[*]");

                    // Tìm theo Mã lớp, Ca học, hoặc Phòng học
                    dvLichHoc.RowFilter = $"MaLop LIKE '%{keyword}%' OR CaHoc LIKE '%{keyword}%' OR PhongHoc LIKE '%{keyword}%'";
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
            LoadLichHoc();
            LamMoi();
        }

        #endregion

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}