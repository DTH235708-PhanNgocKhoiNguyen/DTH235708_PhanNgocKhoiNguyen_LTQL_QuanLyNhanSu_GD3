using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public partial class ucTinhLuong : UserControl
    {
        string connectionString = @"Data Source=WINDOWS\SQLEXPRESS;Initial Catalog=QUANLYNHANSU;Integrated Security=True;TrustServerCertificate=True";
        bool isSelected = false;
        public ucTinhLuong()
        {
            InitializeComponent();
        }

        private void cboMaNV_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Nếu chưa chọn gì thì không làm gì cả
            if (cboMaNV.SelectedItem == null || cboMaNV.Text == "")
            {
                txtTenNV.Text = "";
                return;
            }

            string connectionString = @"Data Source=WINDOWS\SQLEXPRESS;Initial Catalog=QUANLYNHANSU;Integrated Security=True;TrustServerCertificate=True";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Tìm Tên nhân viên tương ứng với Mã vừa chọn
                    string query = "SELECT HoTen FROM NhanViens WHERE MaNV = @MaNV";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaNV", cboMaNV.SelectedItem.ToString());

                        // ExecuteScalar dùng để lấy duy nhất 1 ô dữ liệu (ở đây là cái tên)
                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            txtTenNV.Text = result.ToString(); // In tên ra ô TextBox
                        }
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải tên nhân viên: " + ex.Message);
            }
        }

        private void txtTenNV_TextChanged(object sender, EventArgs e)
        {

        }

        private void cboMaNV_TextChanged(object sender, EventArgs e)
        {
            string maNV = cboMaNV.Text.Trim();

            // Kiểm tra xem ô Mã nhân viên có chữ nào không
            if (!string.IsNullOrEmpty(maNV))
            {
                string connectionString = @"Data Source=WINDOWS\SQLEXPRESS;Initial Catalog=QUANLYNHANSU;Integrated Security=True;TrustServerCertificate=True";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    try
                    {
                        con.Open();
                        // Tìm Họ Tên dựa vào chữ đang gõ
                        string query = "SELECT HoTen FROM NhanViens WHERE MaNV = @MaNV";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@MaNV", maNV);

                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            // Nếu gõ đúng mã có trong SQL -> Hiển thị tên
                            txtTenNV.Text = result.ToString();
                            TinhSoNgayTangCa();
                            TinhSoNgayNghiKhongPhep();
                        }
                        else
                        {
                            // Nếu đang gõ dở dang hoặc gõ sai mã -> Xóa trắng ô tên
                            txtTenNV.Clear();
                            nudSoNgayTangCa.Value = 0;
                            nudNgayNghiKhongPhep.Value = 0;
                        }
                    }
                    catch
                    {
                        // Bỏ qua các lỗi lặt vặt trong lúc người dùng đang gõ liên tục
                    }
                }
            }
            else
            {
                // Nếu người dùng xóa hết chữ trong ô mã -> Xóa luôn ô tên
                txtTenNV.Clear();
            }
        }

        private void txtLuongCoBan_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho phép nhập số (IsDigit) và các phím điều khiển như Backspace (IsControl)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Chặn phím lại, không cho in ra màn hình
            }
        }

        private void txtPhuCap_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPhuCap_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho phép nhập số (IsDigit) và các phím điều khiển như Backspace (IsControl)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Chặn phím lại, không cho in ra màn hình
            }
        }

        private void txtThuong_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho phép nhập số (IsDigit) và các phím điều khiển như Backspace (IsControl)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Chặn phím lại, không cho in ra màn hình
            }
        }
        private void TinhSoNgayTangCa()
        {
            // Nếu chưa chọn Mã NV thì bỏ qua
            if (string.IsNullOrEmpty(cboMaNV.Text)) return;

            string connectionString = @"Data Source=WINDOWS\SQLEXPRESS;Initial Catalog=QUANLYNHANSU;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    // Lệnh SQL đếm số dòng có trạng thái 'Tăng ca' trong tháng và năm được chọn
                    string query = @"SELECT COUNT(*) FROM ChamCongs 
                             WHERE MaNV = @MaNV 
                             AND MONTH(Ngay) = @Thang 
                             AND YEAR(Ngay) = @Nam 
                             AND TrangThai = N'Tăng ca'";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@MaNV", cboMaNV.Text);
                    cmd.Parameters.AddWithValue("@Thang", dtpThangNam.Value.Month);
                    cmd.Parameters.AddWithValue("@Nam", dtpThangNam.Value.Year);

                    // ExecuteScalar trả về số lượng dòng đếm được
                    int soNgayTangCa = (int)cmd.ExecuteScalar();

                    // Gán kết quả vào ô NumericUpDown
                    nudSoNgayTangCa.Value = soNgayTangCa;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tính số ngày tăng ca: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void TinhSoNgayNghiKhongPhep()
        {
            if (string.IsNullOrEmpty(cboMaNV.Text)) return;

            string connectionString = @"Data Source=WINDOWS\SQLEXPRESS;Initial Catalog=QUANLYNHANSU;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    // Đếm các dòng có trạng thái là 'Không phép'
                    string query = @"SELECT COUNT(*) FROM ChamCongs 
                             WHERE MaNV = @MaNV 
                             AND MONTH(Ngay) = @Thang 
                             AND YEAR(Ngay) = @Nam 
                             AND TrangThai = N'Không phép'";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@MaNV", cboMaNV.Text);
                    cmd.Parameters.AddWithValue("@Thang", dtpThangNam.Value.Month);
                    cmd.Parameters.AddWithValue("@Nam", dtpThangNam.Value.Year);

                    int soNgayNghi = (int)cmd.ExecuteScalar();

                    // Hiển thị lên ô NumericUpDown vừa thêm
                    nudNgayNghiKhongPhep.Value = soNgayNghi;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tính số ngày nghỉ không phép: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void dtpThangNam_ValueChanged(object sender, EventArgs e)
        {
            TinhSoNgayTangCa();
            TinhSoNgayNghiKhongPhep();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void LoadMaNhanVien()
        {
            string connectionString = @"Data Source=WINDOWS\SQLEXPRESS;Initial Catalog=QUANLYNHANSU;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "SELECT MaNV FROM NhanViens";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataReader reader = cmd.ExecuteReader();

                    cboMaNV.Items.Clear(); // Xóa dữ liệu cũ nếu có
                    while (reader.Read())
                    {
                        cboMaNV.Items.Add(reader["MaNV"].ToString());
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi nạp danh sách nhân viên: " + ex.Message);
                }
            }
        }

        private void LoadDataToGridView()
        {
            string connectionString = @"Data Source=WINDOWS\SQLEXPRESS;Initial Catalog=QUANLYNHANSU;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    // Câu lệnh SQL JOIN hai bảng để lấy cả Mã NV và Tên NV
                    string query = @"SELECT b.MaNV, n.HoTen, b.ThangNam, b.SoNgayTangCa, 
                                    b.SoNgayNghiKhongPhep, b.LuongCoBan, b.PhuCap, 
                                    b.Thuong, b.TongLuong 
                             FROM BangLuongs b
                             INNER JOIN NhanViens n ON b.MaNV = n.MaNV";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Gán dữ liệu vào DataGridView
                    dgvLuong.DataSource = dt;

                    // Tùy chỉnh tiêu đề cột cho đẹp (nếu bạn chưa chỉnh trong Designer)
                    if (dgvLuong.Columns.Count > 0)
                    {
                        dgvLuong.Columns["MaNV"].HeaderText = "Mã NV";
                        dgvLuong.Columns["HoTen"].HeaderText = "Tên nhân viên";
                        dgvLuong.Columns["ThangNam"].HeaderText = "Tháng/Năm";
                        dgvLuong.Columns["TongLuong"].HeaderText = "Tổng lương";
                        // Định dạng hiển thị số tiền có dấu phẩy
                        dgvLuong.Columns["TongLuong"].DefaultCellStyle.Format = "N0";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải danh sách lương: " + ex.Message);
                }
            }
        }

        private void ucTinhLuong_Load(object sender, EventArgs e)
        {
            // 1. Gọi hàm nạp danh sách Mã nhân viên vào ComboBox
            LoadMaNhanVien();

            dtpThangNam.Value = DateTime.Now;

            // Thêm dòng này để vừa mở lên là thấy danh sách cũ ngay
            LoadDataToGridView();

            // 2. Thiết lập ngày mặc định là tháng hiện tại
            dtpThangNam.Value = DateTime.Now;

            // 3. Cấu hình AutoComplete bằng code cho chắc ăn (thay vì chỉnh Properties)
            cboMaNV.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboMaNV.AutoCompleteSource = AutoCompleteSource.ListItems;

            // 4. Reset các ô số về 0
            nudSoNgayTangCa.Value = 0;
            nudNgayNghiKhongPhep.Value = 0;
        }

        private void btnTinhLuong_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra đầu vào cơ bản
            if (string.IsNullOrEmpty(cboMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên để tính lương!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 2. Lấy dữ liệu từ giao diện
                int maNV = int.Parse(cboMaNV.Text);
                string thangNam = dtpThangNam.Value.ToString("MM/yyyy");

                // Dùng decimal cho các khoản tiền để đảm bảo độ chính xác tuyệt đối
                decimal luongCB = string.IsNullOrEmpty(txtLuongCoBan.Text) ? 0 : decimal.Parse(txtLuongCoBan.Text);
                decimal phuCap = string.IsNullOrEmpty(txtPhuCap.Text) ? 0 : decimal.Parse(txtPhuCap.Text);
                decimal thuong = string.IsNullOrEmpty(txtThuong.Text) ? 0 : decimal.Parse(txtThuong.Text);

                int soNgayTangCa = (int)nudSoNgayTangCa.Value;
                int soNgayNghi = (int)nudNgayNghiKhongPhep.Value;

                // 3. Tính toán Tổng lương
                decimal tongLuong = luongCB + phuCap + thuong + (soNgayTangCa * 200000m) - (soNgayNghi * 300000m);

                // Quy định không cho lương âm (nếu nghỉ quá nhiều)
                if (tongLuong < 0) tongLuong = 0;

                // 4. LƯU VÀO CƠ SỞ DỮ LIỆU
                string connectionString = @"Data Source=WINDOWS\SQLEXPRESS;Initial Catalog=QUANLYNHANSU;Integrated Security=True;TrustServerCertificate=True";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Lệnh Insert (Lưu ý: Bạn phải chạy script SQL thêm cột ở bước trước rồi nhé)
                    string query = @"INSERT INTO BangLuongs (MaNV, LuongCoBan, PhuCap, ThangNam, Thuong, SoNgayTangCa, SoNgayNghiKhongPhep, TongLuong) 
                             VALUES (@MaNV, @LuongCB, @PhuCap, @ThangNam, @Thuong, @SoNgayTangCa, @SoNgayNghi, @TongLuong)";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@MaNV", maNV);
                    cmd.Parameters.AddWithValue("@LuongCB", luongCB);
                    cmd.Parameters.AddWithValue("@PhuCap", phuCap);
                    cmd.Parameters.AddWithValue("@ThangNam", thangNam);
                    cmd.Parameters.AddWithValue("@Thuong", thuong);
                    cmd.Parameters.AddWithValue("@SoNgayTangCa", soNgayTangCa);
                    cmd.Parameters.AddWithValue("@SoNgayNghi", soNgayNghi);
                    cmd.Parameters.AddWithValue("@TongLuong", tongLuong);

                    // Thực thi lưu xuống Database
                    cmd.ExecuteNonQuery();
                }

                // 5. HIỂN THỊ LÊN DATAGRIDVIEW (Chỉ chạy khi bước 4 thành công, không bị lỗi)
                dgvLuong.Rows.Add(
                    cboMaNV.Text,
                    txtTenNV.Text,
                    thangNam,
                    soNgayTangCa,
                    soNgayNghi,
                    luongCB.ToString("N0"),
                    phuCap.ToString("N0"),
                    thuong.ToString("N0"),
                    tongLuong.ToString("N0")
                );

                // 6. Xóa các ô nhập tiền để chuẩn bị tính cho người tiếp theo (Reset UI)
                txtLuongCoBan.Clear();
                txtPhuCap.Clear();
                txtThuong.Clear();

                MessageBox.Show("Đã tính và lưu bảng lương thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException sqlEx)
            {
                // Lỗi liên quan đến Database (ví dụ như sai kiểu dữ liệu, thiếu cột)
                MessageBox.Show("Lỗi cơ sở dữ liệu: " + sqlEx.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Các lỗi khác (ví dụ format chữ thành số thất bại)
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvLuong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra xem người dùng có click vào dòng dữ liệu hợp lệ không (tránh click vào tiêu đề cột bị lỗi e.RowIndex = -1)
            if (e.RowIndex >= 0 && e.RowIndex < dgvLuong.Rows.Count - 1) // -1 để trừ dòng trống dưới cùng nếu có
            {
                isSelected = true;
                // Lấy dòng đang được chọn
                DataGridViewRow row = dgvLuong.Rows[e.RowIndex];

                try
                {
                    // 1. Đưa Mã NV và Tên NV lên
                    cboMaNV.Text = row.Cells["MaNV"].Value.ToString();
                    txtTenNV.Text = row.Cells["HoTen"].Value.ToString();

                    // 2. Xử lý đưa Tháng/Năm lên DateTimePicker
                    // Vì dữ liệu lưu trong SQL là chuỗi "MM/yyyy", ta cần ghép thêm ngày "01/" để C# hiểu được nó là kiểu Ngày tháng
                    string thangNamChuoi = row.Cells["ThangNam"].Value.ToString();
                    DateTime thangNamNgay;
                    if (DateTime.TryParseExact("01/" + thangNamChuoi, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out thangNamNgay))
                    {
                        dtpThangNam.Value = thangNamNgay;
                    }

                    // 3. Đưa dữ liệu lên NumericUpDown
                    nudSoNgayTangCa.Value = Convert.ToDecimal(row.Cells["SoNgayTangCa"].Value);
                    nudNgayNghiKhongPhep.Value = Convert.ToDecimal(row.Cells["SoNgayNghiKhongPhep"].Value);

                    // 4. Đưa dữ liệu lên các ô tiền
                    // Dùng .ToString("0") để bỏ đi dấu phẩy, giúp người dùng không bị lỗi nếu bấm tính lương lại
                    txtLuongCoBan.Text = Convert.ToDecimal(row.Cells["LuongCoBan"].Value).ToString("0");
                    txtPhuCap.Text = Convert.ToDecimal(row.Cells["PhuCap"].Value).ToString("0");
                    txtThuong.Text = Convert.ToDecimal(row.Cells["Thuong"].Value).ToString("0");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Có lỗi khi lấy dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            cboMaNV.SelectedIndex = -1;
            txtTenNV.Clear();
            dtpThangNam.Value = DateTime.Now;
            nudSoNgayTangCa.Value = 0;
            nudNgayNghiKhongPhep.Value = 0;
            txtLuongCoBan.Clear();
            txtPhuCap.Clear();
            txtThuong.Clear();
            isSelected = false; // Reset lại để nút Xóa không hoạt động cho đến khi click dòng mới
            // Tải lại bảng để đảm bảo dữ liệu mới nhất
            LoadDataToGridView();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (isSelected == false)
            {
                MessageBox.Show("Vui lòng chọn một bản ghi từ danh sách trước khi xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dgvLuong.CurrentRow == null) return;

            string maNV = dgvLuong.CurrentRow.Cells["MaNV"].Value.ToString();
            string thangNam = dgvLuong.CurrentRow.Cells["ThangNam"].Value.ToString();

            DialogResult dr = MessageBox.Show($"Bạn có chắc chắn muốn xóa bảng lương của NV {maNV} tháng {thangNam}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                string query = "DELETE FROM BangLuongs WHERE MaNV = @MaNV AND ThangNam = @ThangNam";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@MaNV", maNV);
                    cmd.Parameters.AddWithValue("@ThangNam", thangNam);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã xóa thành công!");
                    LoadDataToGridView();
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem đã chọn nhân viên chưa
            if (string.IsNullOrEmpty(cboMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn bản ghi cần sửa từ danh sách!");
                return;
            }

            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn cập nhật thay đổi cho bản ghi này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.No) return;

            // Tính toán lại tổng lương trước khi sửa
            double luongCB = double.Parse(txtLuongCoBan.Text);
            double phuCap = double.Parse(txtPhuCap.Text);
            double thuong = double.Parse(txtThuong.Text);
            double tongLuong = luongCB + phuCap + thuong; // Hoặc dùng công thức riêng của bạn

            string query = @"UPDATE BangLuongs SET 
                        SoNgayTangCa = @TangCa, 
                        SoNgayNghiKhongPhep = @Nghi,
                        LuongCoBan = @LCB, 
                        PhuCap = @PC, 
                        Thuong = @Thuong, 
                        TongLuong = @Tong 
                    WHERE MaNV = @MaNV AND ThangNam = @ThangNam";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@TangCa", nudSoNgayTangCa.Value);
                cmd.Parameters.AddWithValue("@Nghi", nudNgayNghiKhongPhep.Value);
                cmd.Parameters.AddWithValue("@LCB", luongCB);
                cmd.Parameters.AddWithValue("@PC", phuCap);
                cmd.Parameters.AddWithValue("@Thuong", thuong);
                cmd.Parameters.AddWithValue("@Tong", tongLuong);
                cmd.Parameters.AddWithValue("@MaNV", cboMaNV.Text);
                cmd.Parameters.AddWithValue("@ThangNam", dtpThangNam.Value.ToString("MM-yyyy"));

                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Cập nhật thông tin lương thành công!");
                LoadDataToGridView();
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvLuong.Rows.Count > 0)
            {
                Microsoft.Office.Interop.Excel.Application xcelApp = new Microsoft.Office.Interop.Excel.Application();
                xcelApp.Application.Workbooks.Add(Type.Missing);

                // Xuất tiêu đề cột
                for (int i = 1; i < dgvLuong.Columns.Count + 1; i++)
                {
                    xcelApp.Cells[1, i] = dgvLuong.Columns[i - 1].HeaderText;
                }

                // Xuất dữ liệu
                for (int i = 0; i < dgvLuong.Rows.Count; i++)
                {
                    for (int j = 0; j < dgvLuong.Columns.Count; j++)
                    {
                        xcelApp.Cells[i + 2, j + 1] = dgvLuong.Rows[i].Cells[j].Value?.ToString();
                    }
                }
                xcelApp.Columns.AutoFit();
                xcelApp.Visible = true;
            }
        }
    }
}
