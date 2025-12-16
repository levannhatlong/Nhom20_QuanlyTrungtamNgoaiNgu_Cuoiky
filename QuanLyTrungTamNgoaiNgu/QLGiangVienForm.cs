using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Linq;

namespace QuanLyTrungTamNgoaiNgu
{
    public partial class QLGiangVienForm : Form
    {
        // 📁 Đường dẫn file XML
        private string xmlFilePath = Path.Combine(Application.StartupPath, "CSDL", "GiangVien.xml");
        private DataSet dsGiangVien;
        private DataTable dtGiangVien;
        private DataView dvGiangVien;
        private bool isEditing = false;

        public QLGiangVienForm()
        {
            InitializeComponent();
        }

        // 📌 Load form
        private void QLGiangVienForm_Load(object sender, EventArgs e)
        {
            cboGioiTinh.Items.AddRange(new string[] { "Nam", "Nữ" });
            LoadGiangVien();
        }

        // 🧩 Hàm tải dữ liệu giảng viên từ XML
        private void LoadGiangVien()
        {
            try
            {
                // Kiểm tra file có tồn tại không
                if (!File.Exists(xmlFilePath))
                {
                    // Tạo DataSet và DataTable mới
                    dsGiangVien = new DataSet("GiangViens");
                    dtGiangVien = new DataTable("GiangVien");

                    dtGiangVien.Columns.Add("MaGV", typeof(string));
                    dtGiangVien.Columns.Add("HoTen", typeof(string));
                    dtGiangVien.Columns.Add("NgaySinh", typeof(DateTime));
                    dtGiangVien.Columns.Add("GioiTinh", typeof(string));
                    dtGiangVien.Columns.Add("ChuyenMon", typeof(string));
                    dtGiangVien.Columns.Add("Email", typeof(string));
                    dtGiangVien.Columns.Add("SDT", typeof(string));

                    dsGiangVien.Tables.Add(dtGiangVien);

                    // Tạo thư mục CSDL nếu chưa có
                    Directory.CreateDirectory(Path.GetDirectoryName(xmlFilePath));

                    // Lưu file XML rỗng
                    dsGiangVien.WriteXml(xmlFilePath);
                }
                else
                {
                    // Đọc dữ liệu từ file XML
                    dsGiangVien = new DataSet();
                    dsGiangVien.ReadXml(xmlFilePath);
                    dtGiangVien = dsGiangVien.Tables["GiangVien"];
                }

                // Gán vào DataGridView
                dvGiangVien = new DataView(dtGiangVien);
                dgvGiangVien.DataSource = dvGiangVien;


                // Đặt tiêu đề cột tiếng Việt
                if (dgvGiangVien.Columns.Count > 0)
                {
                    dgvGiangVien.Columns["MaGV"].HeaderText = "Mã GV";
                    dgvGiangVien.Columns["HoTen"].HeaderText = "Họ tên";
                    dgvGiangVien.Columns["NgaySinh"].HeaderText = "Ngày sinh";
                    dgvGiangVien.Columns["GioiTinh"].HeaderText = "Giới tính";
                    dgvGiangVien.Columns["ChuyenMon"].HeaderText = "Chuyên môn";
                    dgvGiangVien.Columns["Email"].HeaderText = "Email";
                    dgvGiangVien.Columns["SDT"].HeaderText = "Số ĐT";

                    // Định dạng cột ngày sinh
                    dgvGiangVien.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
                dgvGiangVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                foreach (DataGridViewColumn col in dgvGiangVien.Columns)
                {
                    col.FillWeight = 1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 💾 Lưu dữ liệu vào file XML
        private void SaveToXml()
        {
            try
            {
                dsGiangVien.WriteXml(xmlFilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ➕ Thêm giảng viên
        private void btnThem_Click(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtMaGV.Text) || string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã giảng viên và Họ tên!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboGioiTinh.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn giới tính!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra trùng mã giảng viên
            var exists = dtGiangVien.AsEnumerable()
                .Any(row => row.Field<string>("MaGV") == txtMaGV.Text.Trim());

            if (exists)
            {
                MessageBox.Show("Mã giảng viên đã tồn tại!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Thêm dòng mới
                DataRow newRow = dtGiangVien.NewRow();
                newRow["MaGV"] = txtMaGV.Text.Trim();
                newRow["HoTen"] = txtHoTen.Text.Trim();
                newRow["NgaySinh"] = dtpNgaySinh.Value.Date;
                newRow["GioiTinh"] = cboGioiTinh.Text;
                newRow["ChuyenMon"] = txtChuyenMon.Text.Trim();
                newRow["Email"] = txtEmail.Text.Trim();
                newRow["SDT"] = txtSDT.Text.Trim();

                dtGiangVien.Rows.Add(newRow);

                // Lưu vào file XML
                SaveToXml();

                MessageBox.Show("Thêm giảng viên thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm giảng viên: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ✏️ Sửa giảng viên
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaGV.Text))
            {
                MessageBox.Show("Vui lòng chọn giảng viên cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Tìm dòng cần sửa
                var row = dtGiangVien.AsEnumerable()
                    .FirstOrDefault(r => r.Field<string>("MaGV") == txtMaGV.Text.Trim());

                if (row != null)
                {
                    row["HoTen"] = txtHoTen.Text.Trim();
                    row["NgaySinh"] = dtpNgaySinh.Value.Date;
                    row["GioiTinh"] = cboGioiTinh.Text;
                    row["ChuyenMon"] = txtChuyenMon.Text.Trim();
                    row["Email"] = txtEmail.Text.Trim();
                    row["SDT"] = txtSDT.Text.Trim();

                    // Lưu vào file XML
                    SaveToXml();

                    MessageBox.Show("Cập nhật giảng viên thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LamMoi();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy giảng viên cần sửa!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật giảng viên: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ❌ Xóa giảng viên
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaGV.Text))
            {
                MessageBox.Show("Vui lòng chọn giảng viên cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa giảng viên '{txtHoTen.Text}'?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    // Tìm và xóa dòng
                    var row = dtGiangVien.AsEnumerable()
                        .FirstOrDefault(r => r.Field<string>("MaGV") == txtMaGV.Text.Trim());

                    if (row != null)
                    {
                        dtGiangVien.Rows.Remove(row);

                        // Lưu vào file XML
                        SaveToXml();

                        MessageBox.Show("Đã xóa giảng viên!", "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LamMoi();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy giảng viên cần xóa!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa giảng viên: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 🔁 Làm mới form
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void LamMoi()
        {
            txtMaGV.Clear();
            txtMaGV.ReadOnly = false;
            txtHoTen.Clear();
            txtChuyenMon.Clear();
            txtEmail.Clear();
            txtSDT.Clear();
            cboGioiTinh.SelectedIndex = -1;
            dtpNgaySinh.Value = DateTime.Now;
            txtTimKiem.Clear();

            if (dvGiangVien != null)
                dvGiangVien.RowFilter = "";

            isEditing = false;
        }

        // 🖱️ Khi click vào 1 dòng trên DataGridView
        // 🖱️ SỰ KIỆN: NHẤN VÀO BẢNG HIỆN DỮ LIỆU LÊN TEXTBOX
        // 🖱️ SỰ KIỆN: NHẤN VÀO BẢNG HIỆN DỮ LIỆU LÊN TEXTBOX
        private void dgvGiangVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra dòng hợp lệ (tránh click vào tiêu đề cột có chỉ số -1)
            if (e.RowIndex >= 0)
            {
                try
                {
                    // Lấy dòng hiện tại đang chọn
                    DataGridViewRow row = dgvGiangVien.Rows[e.RowIndex];

                    // 1. Gán dữ liệu vào các ô TextBox
                    txtMaGV.Text = row.Cells["MaGV"].Value?.ToString() ?? "";
                    txtHoTen.Text = row.Cells["HoTen"].Value?.ToString() ?? "";
                    cboGioiTinh.Text = row.Cells["GioiTinh"].Value?.ToString() ?? "";
                    txtChuyenMon.Text = row.Cells["ChuyenMon"].Value?.ToString() ?? "";
                    txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                    txtSDT.Text = row.Cells["SDT"].Value?.ToString() ?? "";

                    // 2. Xử lý Ngày Sinh an toàn
                    if (row.Cells["NgaySinh"].Value != null && row.Cells["NgaySinh"].Value != DBNull.Value)
                    {
                        DateTime ngaySinh;
                        if (DateTime.TryParse(row.Cells["NgaySinh"].Value.ToString(), out ngaySinh))
                        {
                            dtpNgaySinh.Value = ngaySinh;
                        }
                    }

                    // 3. Khóa ô Mã GV lại (Chế độ Sửa/Xóa)
                    txtMaGV.ReadOnly = true;
                }
                catch (Exception ex)
                {
                    // Xử lý lỗi an toàn
                }
            }
        }
        // 🔍 Tìm kiếm giảng viên tự động khi gõ
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            TimKiem();
        }

        // 🔍 Nút "Tìm kiếm"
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
                    dvGiangVien.RowFilter = "";
                }
                else
                {
                    // Escape ký tự đặc biệt
                    keyword = keyword.Replace("'", "''")
                                     .Replace("[", "[[]")
                                     .Replace("%", "[%]")
                                     .Replace("*", "[*]");

                    dvGiangVien.RowFilter = $"MaGV LIKE '%{keyword}%' OR HoTen LIKE '%{keyword}%' OR ChuyenMon LIKE '%{keyword}%'";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 🔁 Tải lại toàn bộ danh sách
        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            LoadGiangVien();
            LamMoi();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}