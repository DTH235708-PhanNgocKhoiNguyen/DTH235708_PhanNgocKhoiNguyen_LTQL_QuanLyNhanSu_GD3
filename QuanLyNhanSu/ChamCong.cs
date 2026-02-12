using Microsoft.Data.SqlClient;
using Microsoft.Office.Interop.Excel;
using QuanLyNhanSu.Data;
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
    public partial class ChamCong : UserControl
    {
        public ChamCong()
        {
            InitializeComponent();
        }
        // Khai báo chuỗi kết nối 
        string connectionString = @"Data Source=WINDOWS\SQLEXPRESS;Initial Catalog=QUANLYNHANSU;Integrated Security=True;TrustServerCertificate=True";
        private void ChamCong_Load(object sender, EventArgs e)
        {

            // Giới hạn ngày lớn nhất của ô Ngày chấm công là ngày giờ hiện tại của hệ thống
            // dtpNgayChamCong.MaxDate = DateTime.Now;

            // 1.Xử lý ComboBox Tháng(từ 1 đến 12)
            cboThang.Items.Clear();
            for (int i = 1; i <= 12; i++)
            {
                cboThang.Items.Add(i.ToString());
            }
            // Tự động chọn tháng hiện tại
            cboThang.Text = DateTime.Now.Month.ToString();

            // 2. Xử lý NumericUpDown Năm
            int namHienTai = DateTime.Now.Year;

            // Đặt giới hạn năm nhỏ nhất (VD: Năm thành lập công ty là 2000)
            numNam.Minimum = 2000;

            // Đặt giới hạn năm lớn nhất (Cho phép lớn hơn năm hiện tại một chút nếu cần dự kiến)
            numNam.Maximum = namHienTai + 5;

            // Gán giá trị mặc định khi mở form lên là năm hiện tại
            numNam.Value = namHienTai;


            LoadDanhSachNhanVien();
         }

        private void LoadDanhSachNhanVien()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // Truy vấn lấy Mã và Tên từ bảng NhanViens
                string query = "SELECT MaNV, HoTen FROM NhanViens";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                System.Data.DataTable dt = new System.Data.DataTable();
                da.Fill(dt);

                // Gán dữ liệu vào ComboBox cboMaNV
                cboMaNV.DataSource = dt;
                cboMaNV.DisplayMember = "MaNV"; // Cột sẽ hiển thị ra màn hình cho người dùng chọn
                cboMaNV.ValueMember = "HoTen";  // Giấu cột Tên ở phía sau để lát nữa mình lấy cho dễ

                cboMaNV.SelectedIndex = -1;     // Xóa lựa chọn mặc định ban đầu để nó trống
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void cboMaNV_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem người dùng có đang chọn một dòng hợp lệ không
            if (cboMaNV.SelectedIndex != -1)
            {
                // Vì ở trên đã giấu "HoTen" vào ValueMember, nên giờ chỉ cần lôi nó ra và gán vào TextBox
                DataRowView row = (DataRowView)cboMaNV.SelectedItem;
                txtTenNV.Text = row["HoTen"].ToString();
            }
            else
            {
                // Nếu không chọn gì (hoặc bị xóa) thì làm trống ô Tên
                txtTenNV.Text = "";
            }
        }

        private void btnChotCong_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem đã chọn nhân viên chưa
            if (cboMaNV.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần chốt công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Lấy các giá trị từ giao diện Form 
            // (Lưu ý: Bạn nhớ đổi tên các ô Tháng, Năm cho đúng với tên Control bạn đã đặt nhé)
            int maNV = Convert.ToInt32(cboMaNV.Text); // Lấy Mã NV đang hiển thị trên ComboBox
            int thang = Convert.ToInt32(cboThang.Text);
            int nam = Convert.ToInt32(numNam.Value); // Hoặc cboNam.Text tùy công cụ bạn dùng

            // 3. Câu lệnh SQL xử lý logic đếm và cập nhật/thêm mới
            string query = @"
        -- Bước 1: Đếm số ngày đi làm và số ngày nghỉ từ bảng ChamCongs (Cột ngày của bạn tên là 'Ngay')
        DECLARE @SoNgayLam FLOAT = (SELECT COUNT(*) FROM ChamCongs WHERE MaNV = @MaNV AND MONTH(Ngay) = @Thang AND YEAR(Ngay) = @Nam AND TrangThai = N'Đi làm');
        DECLARE @SoNgayNghi FLOAT = (SELECT COUNT(*) FROM ChamCongs WHERE MaNV = @MaNV AND MONTH(Ngay) = @Thang AND YEAR(Ngay) = @Nam AND TrangThai = N'Nghỉ phép');

        -- Nếu kết quả đếm bị NULL (tức là không có ngày nào) thì gán bằng 0
        SET @SoNgayLam = ISNULL(@SoNgayLam, 0);
        SET @SoNgayNghi = ISNULL(@SoNgayNghi, 0);

        -- Bước 2 & 3: Kiểm tra và Thêm/Sửa vào bảng TongCongThang
        IF EXISTS (SELECT 1 FROM TongCongThang WHERE MaNV = @MaNV AND Thang = @Thang AND Nam = @Nam)
        BEGIN
            -- Đã tồn tại -> Cập nhật số mới nhất
            UPDATE TongCongThang
            SET SoNgayNghi = @SoNgayNghi,
                CongThucTe = @SoNgayLam,
                CongTieuChuan = @CongTieuChuan
            WHERE MaNV = @MaNV AND Thang = @Thang AND Nam = @Nam
        END
        ELSE
        BEGIN
            -- Chưa tồn tại -> Thêm dòng tổng kết mới
            INSERT INTO TongCongThang (MaNV, Thang, Nam, CongTieuChuan, SoNgayNghi, CongThucTe)
            VALUES (@MaNV, @Thang, @Nam, @CongTieuChuan, @SoNgayNghi, @SoNgayLam)
        END
    ";

            // 4. Thực thi câu lệnh kết nối Database
            using (SqlConnection con = new SqlConnection(connectionString)) // connectionString bạn đã khai báo ở trên
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    // Truyền tham số để chống lỗi và bảo mật (SQL Injection)
                    cmd.Parameters.AddWithValue("@MaNV", maNV);
                    cmd.Parameters.AddWithValue("@Thang", thang);
                    cmd.Parameters.AddWithValue("@Nam", nam);

                    try
                    {
                        con.Open();
                        cmd.ExecuteNonQuery(); // Chạy câu lệnh SQL
                        MessageBox.Show("Chốt công tháng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi chốt công: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void TinhTrangThai()
        {
            // 1. Chỉ lấy phần Giờ (TimeOfDay), vứt bỏ hoàn toàn phần Ngày (Date) đang ẩn bên dưới
            TimeSpan thoiDiemVao = dtpGioVao.Value.TimeOfDay;
            TimeSpan thoiDiemRa = dtpGioRa.Value.TimeOfDay;

            // 2. ÉP BỎ MILI-GIÂY ĐỂ TRÁNH LỖI 
            thoiDiemVao = new TimeSpan(thoiDiemVao.Hours, thoiDiemVao.Minutes, thoiDiemVao.Seconds);
            thoiDiemRa = new TimeSpan(thoiDiemRa.Hours, thoiDiemRa.Minutes, thoiDiemRa.Seconds);

            // 3. Tính tổng giờ
            TimeSpan thoiGianLam = thoiDiemRa - thoiDiemVao;

            // Xử lý ca đêm vắt sang ngày hôm sau
            if (thoiGianLam.TotalHours < 0)
            {
                thoiGianLam += TimeSpan.FromHours(24);
            }

            double tongSoGio = thoiGianLam.TotalHours;

            // (Không cần dùng mấy biến moc8h, moc12h, moc17h30 nữa)

            // 4. BẮT ĐẦU XÉT ĐIỀU KIỆN THEO TỔNG SỐ GIỜ
            if (tongSoGio >= 13.5)
            {
                cboTrangThai.Text = "Tăng ca";
            }
            // 9.5 tiếng là đủ chuẩn 1 ngày làm việc (VD: 8h->17h30, hoặc 8h15->17h45)
            else if (tongSoGio >= 9.5)
            {
                cboTrangThai.Text = "Đi làm";
            }
            // 4 tiếng là đủ chuẩn làm nửa ngày (VD: 8h->12h, hoặc 13h30->17h30)
            else if (tongSoGio >= 4.0)
            {
                cboTrangThai.Text = "Làm nửa ngày";
            }
            else
            {
                // Làm dưới 4 tiếng thì bạn cho trạng thái tùy ý nhé
                cboTrangThai.Text = "Không hợp lệ";
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra an toàn dữ liệu đầu vào
            if (string.IsNullOrEmpty(cboThang.Text))
            {
                MessageBox.Show("Vui lòng chọn tháng cần lọc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy giá trị Tháng và Năm từ giao diện
            int thang = Convert.ToInt32(cboThang.Text);
            int nam = Convert.ToInt32(numNam.Value); // NumericUpDown trả về decimal nên cần ép kiểu nguyên (int)

            // Chuỗi kết nối của bạn (bạn đã cấu hình chuẩn trước đó)
            string connectionString = @"Data Source=WINDOWS\SQLEXPRESS;Initial Catalog=QUANLYNHANSU;Integrated Security=True;TrustServerCertificate=True";

            // 2. Kết nối và truy vấn CSDL
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    // Câu lệnh SQL: Lọc theo Tháng/Năm và JOIN lấy Họ Tên nhân viên
                    string query = @"
                SELECT 
                    c.MaCong, 
                    c.MaNV, 
                    n.HoTen, 
                    c.Ngay, 
                    c.GioVao, 
                    c.GioRa, 
                    c.TrangThai 
                FROM ChamCongs c
                INNER JOIN NhanViens n ON c.MaNV = n.MaNV
                WHERE MONTH(c.Ngay) = @Thang AND YEAR(c.Ngay) = @Nam";

                    SqlCommand cmd = new SqlCommand(query, con);

                    // Truyền tham số để tránh lỗi nháy đơn và bảo mật (SQL Injection)
                    cmd.Parameters.AddWithValue("@Thang", thang);
                    cmd.Parameters.AddWithValue("@Nam", nam);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    System.Data.DataTable dt = new System.Data.DataTable();
                    da.Fill(dt);

                    // 3. Gán dữ liệu vào DataGridView
                    // Lưu ý: Đổi 'dgvChamCong' thành tên cái DataGridView của bạn (nếu đang để mặc định thì nó là dataGridView1)
                    dgvChamCong.DataSource = dt;

                    // Căn chỉnh giao diện cột cho đẹp (Tùy chọn)
                    dgvChamCong.Columns["MaCong"].HeaderText = "Mã công";
                    dgvChamCong.Columns["MaNV"].HeaderText = "Mã NV";
                    dgvChamCong.Columns["HoTen"].HeaderText = "Họ và tên";
                    dgvChamCong.Columns["Ngay"].HeaderText = "Ngày chấm công";
                    dgvChamCong.Columns["GioVao"].HeaderText = "Giờ vào";
                    dgvChamCong.Columns["GioRa"].HeaderText = "Giờ ra";
                    dgvChamCong.Columns["TrangThai"].HeaderText = "Trạng thái";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải dữ liệu chấm công: " + ex.Message, "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvChamCong_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra không được để trống Mã nhân viên
            if (string.IsNullOrEmpty(cboMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn hoặc nhập Mã nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMaNV.Focus(); // Đưa con trỏ chuột về ô Mã NV để người dùng nhập luôn
                return;
            }

            // 2. KIỂM TRA KHÔNG ĐƯỢC ĐỂ TRỐNG TRẠNG THÁI
            // Kiểm tra nếu Text trống hoặc người dùng chưa chọn mục nào (SelectedIndex == -1)
            if (string.IsNullOrEmpty(cboTrangThai.Text) || cboTrangThai.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn Trạng thái (Ví dụ: Đúng giờ, Nghỉ phép...)", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboTrangThai.Focus(); // Đưa con trỏ chuột về ô Trạng thái
                return; // Dừng toàn bộ hàm Thêm, không chạy code SQL bên dưới
            }

            // KIỂM TRA NGÀY TƯƠNG LAI
            // So sánh phần .Date để chỉ xét ngày tháng năm, bỏ qua giờ phút giây
            if (dtpNgayChamCong.Value.Date > DateTime.Now.Date)
            {
                MessageBox.Show("Không thể chấm công cho ngày trong tương lai! Vui lòng chọn lại ngày.", "Cảnh báo logic", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpNgayChamCong.Focus();
                return; // Dừng lại, không cho thêm
            }



            // =================================================================
            // 3. KIỂM TRA GIỜ VÀO VÀ GIỜ RA (ĐÃ FIX LỖI MILI-GIÂY)
            // =================================================================
            if (cboTrangThai.Text != "Nghỉ phép" && cboTrangThai.Text != "Không phép")
            {
                // Tạo ra 2 mốc thời gian mới tinh, chỉ lấy đúng Giờ, Phút, Giây hiện tại trên ô
                TimeSpan thoiGianVao = new TimeSpan(dtpGioVao.Value.Hour, dtpGioVao.Value.Minute, dtpGioVao.Value.Second);
                TimeSpan thoiGianRa = new TimeSpan(dtpGioRa.Value.Hour, dtpGioRa.Value.Minute, dtpGioRa.Value.Second);

                // Kiểm tra giờ trùng nhau hoàn toàn (đến từng giây)
                if (thoiGianVao == thoiGianRa)
                {
                    MessageBox.Show("Giờ ra và Giờ vào không được trùng nhau!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtpGioRa.Focus();
                    return; // Chặn lại
                }

                // Kiểm tra trường hợp Giờ ra nhỏ hơn Giờ vào
                if (thoiGianRa < thoiGianVao)
                {
                    MessageBox.Show("Giờ ra về phải trễ hơn Giờ vào ca chứ!", "Cảnh báo logic", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtpGioRa.Focus();
                    return;
                }

                TimeSpan thoiGianLamViec = thoiGianRa - thoiGianVao;
                double soGioLam = thoiGianLamViec.TotalHours; // Gán vào biến này cho code ngắn gọn dễ nhìn

                // 1. Kiểm tra trạng thái "Làm nửa ngày" (Từ 4 đến tối đa 9.5 tiếng)
                if (cboTrangThai.Text == "Làm nửa ngày")
                {
                    if (soGioLam < 4)
                    {
                        MessageBox.Show($"Trạng thái 'Làm nửa ngày' yêu cầu ít nhất 4 tiếng làm việc!\nThời gian bạn nhập chỉ mới có {Math.Round(soGioLam, 1)} tiếng.", "Cảnh báo logic", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        dtpGioRa.Focus();
                        return;
                    }
                    else if (soGioLam > 9.5)
                    {
                        MessageBox.Show($"Trạng thái 'Làm nửa ngày' không được vượt quá 9.5 tiếng!\nThời gian bạn nhập đang là {Math.Round(soGioLam, 1)} tiếng. Hãy chuyển sang trạng thái 'Tăng ca'.", "Cảnh báo logic", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        dtpGioRa.Focus();
                        return;
                    }
                }

                // 2. Kiểm tra trạng thái "Đi làm" (Cả ngày - Thường >= 9.5 tiếng)
                if (cboTrangThai.Text == "Đi làm" && soGioLam < 9.5)
                {
                    MessageBox.Show($"Trạng thái 'Đi làm' (cả ngày) yêu cầu ít nhất 9.5 tiếng làm việc (Đã trừ giờ nghỉ trưa)!\nThời gian bạn nhập chỉ mới có {Math.Round(soGioLam, 1)} tiếng.", "Cảnh báo logic", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtpGioRa.Focus();
                    return;
                }
                else if (soGioLam > 9.5)
                {
                    MessageBox.Show($"Trạng thái 'Đi làm' không được vượt quá 9.5 tiếng!\nThời gian bạn nhập đang là {Math.Round(soGioLam, 1)} tiếng. Vui lòng chuyển sang trạng thái 'Tăng ca'.", "Cảnh báo logic", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtpGioRa.Focus();
                    return;
                }

                // 3. Kiểm tra trạng thái "Tăng ca" (Phải nhiều hơn 9.5 tiếng)
                if (cboTrangThai.Text == "Tăng ca" && soGioLam <= 9.5)
                {
                    MessageBox.Show($"Trạng thái 'Tăng ca' yêu cầu thời gian làm việc phải nhiều hơn 9.5 tiếng!\nThời gian bạn nhập chỉ mới có {Math.Round(soGioLam, 1)} tiếng.", "Cảnh báo logic", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtpGioRa.Focus();
                    return;
                }
                else if (soGioLam > 13.5)
                {
                    // Đã thêm câu thông báo chính xác như bạn yêu cầu
                    MessageBox.Show("Không được 'Tăng ca' quá 13.5 tiếng/ ngày", "Cảnh báo logic", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtpGioRa.Focus();
                    return;
                }

                // 4. Nếu các ô đã điền đầy đủ, bắt đầu thực hiện kết nối SQL để thêm dữ liệu
                string connectionString = @"Data Source=WINDOWS\SQLEXPRESS;Initial Catalog=QUANLYNHANSU;Integrated Security=True;TrustServerCertificate=True";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    try
                    {
                        con.Open();

                        // Bước kiểm tra trùng ngày (như đã làm ở bước trước)
                        string checkQuery = "SELECT COUNT(*) FROM ChamCongs WHERE MaNV = @MaNV AND Ngay = @Ngay";
                        SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                        checkCmd.Parameters.AddWithValue("@MaNV", cboMaNV.Text);
                        checkCmd.Parameters.AddWithValue("@Ngay", dtpNgayChamCong.Value.Date);
                        if ((int)checkCmd.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("Nhân viên này đã chấm công hôm nay rồi!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Lệnh INSERT chính thức
                        string query = @"INSERT INTO ChamCongs (MaNV, Ngay, GioVao, GioRa, TrangThai) 
                             VALUES (@MaNV, @Ngay, @GioVao, @GioRa, @TrangThai)";
                        SqlCommand cmd = new SqlCommand(query, con);

                        cmd.Parameters.AddWithValue("@MaNV", cboMaNV.Text);
                        cmd.Parameters.AddWithValue("@Ngay", dtpNgayChamCong.Value.Date);
                        cmd.Parameters.AddWithValue("@GioVao", dtpGioVao.Value.TimeOfDay);
                        cmd.Parameters.AddWithValue("@GioRa", dtpGioRa.Value.TimeOfDay);
                        cmd.Parameters.AddWithValue("@TrangThai", cboTrangThai.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Thêm dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        btnLamMoi_Click(sender, e);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // 1. Reset các công cụ nhập liệu
            cboMaNV.SelectedIndex = -1; // Xóa lựa chọn
            cboMaNV.Text = "";
            txtTenNV.Clear(); // Xóa tên
            cboTrangThai.SelectedIndex = -1;

            // Đặt ngày giờ về hiện tại
            dtpNgayChamCong.Value = DateTime.Now;
            dtpGioVao.Value = DateTime.Now;
            dtpGioRa.Value = DateTime.Now;

            dtpGioVao.Enabled = true;
            dtpGioRa.Enabled = true;
            // 2. Có thể gọi lại hàm Load dữ liệu cho DataGridView ở đây (ví dụ gọi hàm click của nút Lọc)
            // btnLoc_Click(sender, e);

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=WINDOWS\SQLEXPRESS;Initial Catalog=QUANLYNHANSU;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    // Cập nhật dữ liệu cho nhân viên A vào ngày B
                    string query = @"UPDATE ChamCongs 
                             SET GioVao = @GioVao, GioRa = @GioRa, TrangThai = @TrangThai 
                             WHERE MaNV = @MaNV AND Ngay = @Ngay";
                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@MaNV", cboMaNV.Text);
                    cmd.Parameters.AddWithValue("@Ngay", dtpNgayChamCong.Value.Date);
                    cmd.Parameters.AddWithValue("@GioVao", dtpGioVao.Value.TimeOfDay);
                    cmd.Parameters.AddWithValue("@GioRa", dtpGioRa.Value.TimeOfDay);
                    cmd.Parameters.AddWithValue("@TrangThai", cboTrangThai.Text);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                        MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show("Không tìm thấy dữ liệu để sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    btnLamMoi_Click(sender, e);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi sửa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Hỏi lại trước khi xóa
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa bản ghi chấm công này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                string connectionString = @"Data Source=WINDOWS\SQLEXPRESS;Initial Catalog=QUANLYNHANSU;Integrated Security=True;TrustServerCertificate=True";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    try
                    {
                        con.Open();
                        string query = "DELETE FROM ChamCongs WHERE MaNV = @MaNV AND Ngay = @Ngay";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@MaNV", cboMaNV.Text);
                        cmd.Parameters.AddWithValue("@Ngay", dtpNgayChamCong.Value.Date);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Đã xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnLamMoi_Click(sender, e);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvChamCong.Rows.Count > 0)
            {
                try
                {
                    // Mở ứng dụng Excel ngầm
                    Microsoft.Office.Interop.Excel.Application excelApp = new Microsoft.Office.Interop.Excel.Application();
                    excelApp.Application.Workbooks.Add(Type.Missing);

                    // 1. Xuất tiêu đề cột
                    for (int i = 1; i < dgvChamCong.Columns.Count + 1; i++)
                    {
                        excelApp.Cells[1, i] = dgvChamCong.Columns[i - 1].HeaderText;
                    }

                    // 2. Xuất dữ liệu từng dòng
                    for (int i = 0; i < dgvChamCong.Rows.Count; i++)
                    {
                        for (int j = 0; j < dgvChamCong.Columns.Count; j++)
                        {
                            if (dgvChamCong.Rows[i].Cells[j].Value != null)
                            {
                                excelApp.Cells[i + 2, j + 1] = dgvChamCong.Rows[i].Cells[j].Value.ToString();
                            }
                        }
                    }

                    // Hiển thị file Excel lên cho người dùng xem và tự lưu
                    excelApp.Visible = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất Excel: Có thể máy bạn chưa cài Microsoft Excel. Chi tiết: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Không có dữ liệu trong bảng để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void cboTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Lấy giá trị đang được chọn (nhớ dùng Trim() để đề phòng dư khoảng trắng)
            string trangThai = cboTrangThai.Text.Trim();

            if (trangThai == "Nghỉ phép" || trangThai == "Không phép")
            {
                // Khóa 2 ô Giờ vào và Giờ ra
                dtpGioVao.Enabled = false;
                dtpGioRa.Enabled = false;
            }
            else
            {
                // Nếu chọn các trạng thái khác (Đúng giờ, Đi trễ, Tăng ca...) thì mở lại 2 ô này
                dtpGioVao.Enabled = true;
                dtpGioRa.Enabled = true;
            }
        }

        private void cboMaNV_TextChanged(object sender, EventArgs e)
        {
            // Lấy mã nhân viên người dùng vừa gõ (hoặc chọn), cắt bỏ khoảng trắng thừa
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
                        }
                        else
                        {
                            // Nếu đang gõ dở dang hoặc gõ sai mã -> Xóa trắng ô tên
                            txtTenNV.Clear();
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

        private void dgvChamCong_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            // Cứ khi nào đổ xong dữ liệu là ẩn ngay cột Mã công
            if (dgvChamCong.Columns.Contains("MaCong")) // Kiểm tra nếu có cột tên MaCong
            {
                dgvChamCong.Columns["MaCong"].Visible = false;
            }
            else if (dgvChamCong.Columns.Count > 0)
            {
                dgvChamCong.Columns[0].Visible = false; // Hoặc ẩn cột đầu tiên
            }
        }

        private void dgvChamCong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Lấy toàn bộ thông tin của cái dòng vừa được click
            DataGridViewRow row = dgvChamCong.Rows[e.RowIndex];

            try
            {
                // 1. Đẩy Mã NV và Tên NV lên (Cột số 1 và 2)
                cboMaNV.Text = row.Cells[1].Value.ToString();
                txtTenNV.Text = row.Cells[2].Value.ToString();

                // 2. Đẩy Ngày chấm công lên (Cột số 3)
                dtpNgayChamCong.Value = Convert.ToDateTime(row.Cells[3].Value);

                // 4. Đẩy Giờ vào (Cột số 4) và Giờ ra (Cột số 5) lên
                // Lưu ý: Đôi khi nhân viên Nghỉ phép thì ô Giờ sẽ bị trống, nên ta cần kiểm tra kỹ
                if (row.Cells[4].Value != null && row.Cells[4].Value.ToString() != "")
                {
                    dtpGioVao.Value = Convert.ToDateTime(row.Cells[4].Value.ToString());
                }

                if (row.Cells[5].Value != null && row.Cells[5].Value.ToString() != "")
                {
                    dtpGioRa.Value = Convert.ToDateTime(row.Cells[5].Value.ToString());
                }
                // 3. Đẩy Trạng thái lên (Cột số 6)
                cboTrangThai.Text = row.Cells[6].Value.ToString();
            }
            catch (Exception ex)
            {
                // Trong trường hợp click vào dòng trống ở cuối bảng thì bỏ qua lỗi
                // Console.WriteLine(ex.Message);
            }
        }

        private void groupBox1_Enter_1(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {// Bật cái UserControl Cá nhân lên để nó che khuất đồ đạc của phần Chung
            ucChamCongCaNhan1.Visible = true;
            ucChamCongCaNhan1.BringToFront(); // Đảm bảo nó nổi lên trên cùng 
        }


        private void button1_Click(object sender, EventArgs e)
        {
            // Tắt cái UserControl Cá nhân đi. 
            // Tự động các GroupBox, DataGridView của phần Chung bên trong Panel sẽ lộ ra lại!
            ucChamCongCaNhan1.Visible = false;
        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void ucChamCongCaNhan1_Load(object sender, EventArgs e)
        {

        }

        private void dtpGioVao_ValueChanged(object sender, EventArgs e)
        {
            TinhTrangThai();
        }

        private void dtpGioRa_ValueChanged(object sender, EventArgs e)
        {
            TinhTrangThai();
        }
    }
}