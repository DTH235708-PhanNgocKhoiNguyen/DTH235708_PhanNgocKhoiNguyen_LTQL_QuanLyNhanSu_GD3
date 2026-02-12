using QuanLyNhanSu.Data;

namespace QuanLyNhanSu.Forms
{
    public partial class frmQuanLyNhanVien : Form
    {
        public frmQuanLyNhanVien()
        {
            InitializeComponent();
            dgvNhanVien.AutoGenerateColumns = false;
        }


        // 1. SỰ KIỆN LOAD FORM: Nơi thiết lập ban đầu
        private void frmQuanLyNhanVien_Load(object sender, EventArgs e)
        {
            SetupNgaySinh(); // Chặn ngày sinh vô lý
            LoadCombos();
            LoadData();
        }

        private ucTinhLuong ucLuong;
        private void SetupNgaySinh()
        {
            // Thiết lập MinDate về năm 1900 để an toàn cho mọi lứa tuổi
            dtpNgaySinh.MinDate = new DateTime(1900, 1, 1);
            dtpNgaySinh.MaxDate = DateTime.Now;
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
        }

        // 2. LỌC CHỨC VỤ THEO PHÒNG BAN
        private void cboPhongBan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPhongBan.SelectedValue != null && cboPhongBan.SelectedValue is int idPhongBan)
            {
                LoadChucVuTheoPhongBan(idPhongBan);
                cboChucVu.Enabled = true;
            }
        }

        private void LoadChucVuTheoPhongBan(int maPB)
        {
            using (var db = new NhanSuDbContext())
            {
                var dsChucVu = db.ChucVus
                                 .Where(cv => cv.MaPB == maPB || cv.MaPB == null)
                                 .OrderBy(cv => cv.TenCV)
                                 .ToList();

                cboChucVu.DataSource = dsChucVu;
                cboChucVu.DisplayMember = "TenCV";
                cboChucVu.ValueMember = "MaCV";
                cboChucVu.SelectedIndex = -1;
            }
        }

        // 3. LOAD DỮ LIỆU BAN ĐẦU
        private void LoadCombos()
        {
            using (var db = new NhanSuDbContext())
            {
                cboPhongBan.DataSource = db.PhongBans.OrderBy(p => p.TenPB).ToList();
                cboPhongBan.DisplayMember = "TenPB";
                cboPhongBan.ValueMember = "MaPB";
                cboPhongBan.SelectedIndex = -1;

                cboChucVu.Enabled = true;
            }
        }

        private void LoadData()
        {
            using (var db = new NhanSuDbContext())
            {
                var danhSach = from nv in db.NhanViens
                               join pb in db.PhongBans on nv.MaPB equals pb.MaPB
                               join cv in db.ChucVus on nv.MaCV equals cv.MaCV
                               select new
                               {
                                   MaNV = nv.MaNV,
                                   HoTen = nv.HoTen,
                                   NgaySinh = nv.NgaySinh,
                                   GioiTinh = nv.GioiTinh,
                                   DiaChi = nv.DiaChi,
                                   SoDienThoai = nv.SoDienThoai,
                                   Email = nv.Email,
                                   CCCD = nv.CCCD,
                                   NgayVaoLam = nv.NgayVaoLam,
                                   TrangThaiLamViec = nv.TrangThaiLamViec,
                                   TenPB = pb.TenPB,
                                   TenCV = cv.TenCV,
                                   MaPB = nv.MaPB,
                                   MaCV = nv.MaCV
                               };
                dgvNhanVien.DataSource = danhSach.ToList();
            }
        }

        private byte[] ChuyenAnhThanhByte(PictureBox pic)
        {
            if (pic.Image == null) return null;
            using (MemoryStream ms = new MemoryStream())
            {
                pic.Image.Save(ms, pic.Image.RawFormat);
                return ms.ToArray();
            }
        }

        // 4. CÁC NÚT CHỨC NĂNG (Thêm, Sửa, Xóa, Tìm)
        private void btnThem_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem người dùng có đang chọn nhân viên trên bảng không
            if (btnSua.Tag != null)
            {
                MessageBox.Show("Bạn đang chọn một nhân viên có sẵn.\nHệ thống sẽ xóa trắng các ô nhập liệu để bạn có thể nhập nhân viên mới!", "Chuyển sang chế độ Thêm", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInput(); // Dọn sạch các ô cũ
                return;       // Dừng lại, chờ người dùng nhập thông tin mới rồi bấm "Thêm" lần nữa
            }

            // try { using(var db = ...) { ... } }
            if (!ValidateInput()) return;

            try
            {
                using (var db = new NhanSuDbContext())
                {
                    var nv = new NhanVien
                    {
                        HoTen = txtHoTen.Text.Trim(),
                        DiaChi = txtDiaChi.Text.Trim(),
                        NgaySinh = dtpNgaySinh.Value,
                        GioiTinh = rdoNam.Checked ? "Nam" : "Nữ",
                        MaPB = (int)cboPhongBan.SelectedValue,
                        MaCV = (int)cboChucVu.SelectedValue,
                        SoDienThoai = string.IsNullOrWhiteSpace(txtSoDienThoai.Text) ? null : txtSoDienThoai.Text.Trim(),
                        Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                        CCCD = string.IsNullOrWhiteSpace(txtCCCD.Text) ? null : txtCCCD.Text.Trim(),
                        NgayVaoLam = dtpNgayVaoLam.Value,
                        TrangThaiLamViec = string.IsNullOrWhiteSpace(cboTrangThaiLamViec.Text) ? null : cboTrangThaiLamViec.Text,

                        // THÊM ĐOẠN LƯU ẢNH VÀO ĐÂY:
                        HinhAnh = ChuyenAnhThanhByte(picAvatar)
                    };

                    db.NhanViens.Add(nv);
                    db.SaveChanges();
                    MessageBox.Show("Thêm thành công!");
                    LoadData();
                    ClearInput();
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (btnSua.Tag == null) return;
            int maNV = (int)btnSua.Tag;

            if (MessageBox.Show("Xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (var db = new NhanSuDbContext())
                {
                    var nv = db.NhanViens.Find(maNV);
                    if (nv != null)
                    {
                        db.NhanViens.Remove(nv);
                        db.SaveChanges();
                        LoadData();
                        ClearInput();
                    }
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (btnSua.Tag == null || !ValidateInput()) return;
            int MaNV = (int)btnSua.Tag;

            using (var db = new NhanSuDbContext())
            {
                var nv = db.NhanViens.Find(MaNV);
                if (nv != null)
                {
                    nv.HoTen = txtHoTen.Text.Trim();
                    nv.DiaChi = txtDiaChi.Text.Trim();
                    nv.NgaySinh = dtpNgaySinh.Value;
                    nv.GioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
                    nv.MaPB = (int)cboPhongBan.SelectedValue;
                    nv.MaCV = (int)cboChucVu.SelectedValue;
                    int tuoi = DateTime.Now.Year - dtpNgaySinh.Value.Year;
                    nv.SoDienThoai = string.IsNullOrWhiteSpace(txtSoDienThoai.Text) ? null : txtSoDienThoai.Text.Trim();
                    nv.Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim();
                    nv.CCCD = string.IsNullOrWhiteSpace(txtCCCD.Text) ? null : txtCCCD.Text.Trim();
                    nv.NgayVaoLam = dtpNgayVaoLam.Value;
                    nv.TrangThaiLamViec = string.IsNullOrWhiteSpace(cboTrangThaiLamViec.Text) ? null : cboTrangThaiLamViec.Text;

                    // THÊM ĐOẠN LƯU ẢNH VÀO ĐÂY:
                    nv.HinhAnh = ChuyenAnhThanhByte(picAvatar);

                    // Kiểm tra nếu chưa đủ 18 tuổi
                    db.SaveChanges();
                    LoadData();
                    ClearInput();
                }
            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            using (var db = new NhanSuDbContext())
            {
                var query = from nv in db.NhanViens
                            join pb in db.PhongBans on nv.MaPB equals pb.MaPB
                            join cv in db.ChucVus on nv.MaCV equals cv.MaCV
                            where nv.HoTen.Contains(keyword)
                            select new
                            {
                                nv.MaNV,
                                nv.HoTen,
                                nv.DiaChi,
                                nv.NgaySinh,
                                nv.GioiTinh,
                                nv.SoDienThoai,
                                nv.Email,
                                nv.CCCD,
                                nv.NgayVaoLam,
                                nv.TrangThaiLamViec,
                                TenPB = pb.TenPB,
                                TenCV = cv.TenCV
                            };
                dgvNhanVien.DataSource = query.ToList();
            }
        }

        // 5. HÀM HỖ TRỢ (Validate, Clear, Click Grid)
        private bool ValidateInput()
        {
            // Kiểm tra các trường cơ bản
            if (string.IsNullOrWhiteSpace(txtHoTen.Text)) { MessageBox.Show("Vui lòng nhập họ tên!"); txtHoTen.Focus(); return false; }
            if (cboPhongBan.SelectedValue == null) { MessageBox.Show("Vui lòng chọn phòng ban!"); return false; }
            if (cboChucVu.SelectedValue == null) { MessageBox.Show("Vui lòng chọn chức vụ!"); return false; }

            // --- KIỂM TRA NGÀY VÀO LÀM VÀ TUỔI ---
            DateTime ngaySinh = dtpNgaySinh.Value;
            DateTime ngayVaoLam = dtpNgayVaoLam.Value;

            // 1. Ràng buộc tương lai: Không được quá 6 tháng kể từ hôm nay
            DateTime mienToiDa = DateTime.Now.AddMonths(6);
            if (ngayVaoLam > mienToiDa)
            {
                MessageBox.Show("Ngày vào làm không hợp lý! Không được vượt quá 6 tháng trong tương lai.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpNgayVaoLam.Focus();
                return false;
            }

            // 2. Ràng buộc tuổi lao động: Tính đến "Ngày vào làm", nhân viên phải đủ 18 tuổi trở lên
            int tuoiKhiVaoLam = ngayVaoLam.Year - ngaySinh.Year;
            // Nếu ngày sinh (trong năm vào làm) vẫn lớn hơn ngày vào làm thì trừ đi 1 tuổi (chưa qua sinh nhật)
            if (ngaySinh.Date > ngayVaoLam.AddYears(-tuoiKhiVaoLam))
            {
                tuoiKhiVaoLam--;
            }

            if (tuoiKhiVaoLam < 18)
            {
                MessageBox.Show("Tính đến ngày vào làm, nhân viên chưa đủ 18 tuổi! Vui lòng kiểm tra lại Ngày sinh hoặc Ngày vào làm.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpNgayVaoLam.Focus();
                return false;
            }

            // Nếu qua được hết các bài kiểm tra trên thì trả về true (cho phép lưu)
            return true;
        }

        private void ClearInput()
        {
            txtHoTen.Clear();
            txtDiaChi.Clear();
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            txtSoDienThoai.Clear();
            txtEmail.Clear();
            txtCCCD.Clear();
            cboPhongBan.SelectedIndex = -1;
            cboChucVu.SelectedIndex = -1;
            btnSua.Tag = null;
            cboTrangThaiLamViec.SelectedIndex = -1;
            dtpNgayVaoLam.Value = DateTime.Now;
            btnSua.Tag = null;
            picAvatar.Image = null; // Xóa ảnh đang hiển thị trên giao diện
            picAvatar.Tag = null;   // Xóa đường dẫn tạm (nếu trước đó có dùng)
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // 1. Kiểm tra xem có click đúng vào dòng chứa dữ liệu không (bỏ qua tiêu đề cột)
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];

                // Lấy Mã nhân viên từ cột trong DataGridView. 
                // Lưu ý: Đổi chữ "MaNV" thành đúng tên cột Mã NV trong DataGridView của bạn nếu nó khác nhé!
                int maNV = Convert.ToInt32(row.Cells["MaNV"].Value);

                // (Nếu bạn đang dùng btnSua.Tag để lưu mã NV thì gán ở đây luôn)
                btnSua.Tag = maNV;

                // 2. Truy vấn xuống Database để lấy đầy đủ thông tin nhân viên (bao gồm cột HinhAnh)
                using (var db = new NhanSuDbContext())
                {
                    var nv = db.NhanViens.Find(maNV); // Đây, biến 'nv' chính thức xuất hiện hợp lệ ở đây!

                    if (nv != null)
                    {
                        // -- XỬ LÝ HÌNH ẢNH --
                        if (nv.HinhAnh != null)
                        {
                            using (MemoryStream ms = new MemoryStream(nv.HinhAnh))
                            {
                                picAvatar.Image = Image.FromStream(ms);
                            }
                        }
                        else
                        {
                            picAvatar.Image = null; // Hoặc bạn có thể tạo 1 cái ảnh mặc định vứt vào Resources
                        }
                        txtHoTen.Text = row.Cells["HoTen"].Value?.ToString();
                        txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString();
                        rdoNam.Checked = row.Cells["GioiTinh"].Value?.ToString() == "Nam";
                        rdoNu.Checked = !rdoNam.Checked;
                        if (row.Cells["MaPB"].Value != null)
                            cboPhongBan.SelectedValue = Convert.ToInt32(row.Cells["MaPB"].Value);

                        if (row.Cells["MaCV"].Value != null)
                            cboChucVu.SelectedValue = Convert.ToInt32(row.Cells["MaCV"].Value);
                        btnSua.Tag = row.Cells["MaNV"].Value;
                        txtSoDienThoai.Text = row.Cells["SoDienThoai"].Value?.ToString();
                        txtEmail.Text = row.Cells["Email"].Value?.ToString();
                        txtCCCD.Text = row.Cells["CCCD"].Value?.ToString();

                        // Xử lý Ngày vào làm (tương tự logic của Ngày sinh để tránh lỗi crash)
                        if (row.Cells["NgayVaoLam"].Value != null)
                        {
                            DateTime ngayVaoLamTuDB = Convert.ToDateTime(row.Cells["NgayVaoLam"].Value);
                            if (ngayVaoLamTuDB >= dtpNgayVaoLam.MinDate && ngayVaoLamTuDB <= dtpNgayVaoLam.MaxDate)
                            {
                                dtpNgayVaoLam.Value = ngayVaoLamTuDB;
                            }
                            else
                            {
                                dtpNgayVaoLam.Value = DateTime.Now; // Nếu lỗi ngày thì gán mặc định là hôm nay
                            }
                        }

                        // Gán trạng thái làm việc cho ComboBox
                        cboTrangThaiLamViec.Text = row.Cells["TrangThaiLamViec"].Value?.ToString();
                    }
                }
            }
        }


        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearInput(); // Gọi hàm xóa trắng Form và hủy trạng thái đang chọn nhân viên
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem bảng có dữ liệu không
            if (dgvNhanVien.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // Đổi biểu tượng chuột thành đồng hồ cát (chờ đợi) vì xuất Excel có thể tốn 1-2 giây
                this.Cursor = Cursors.WaitCursor;

                // 2. Khởi tạo ứng dụng Excel ngầm
                Microsoft.Office.Interop.Excel.Application excelApp = new Microsoft.Office.Interop.Excel.Application();
                excelApp.Application.Workbooks.Add(Type.Missing);

                // 3. Xuất tiêu đề của các cột từ DataGridView sang Excel
                for (int i = 0; i < dgvNhanVien.Columns.Count; i++)
                {
                    // Excel đánh số từ 1, DataGridView đánh số từ 0
                    excelApp.Cells[1, i + 1] = dgvNhanVien.Columns[i].HeaderText;
                }

                // 4. Xuất dữ liệu từng dòng
                for (int i = 0; i < dgvNhanVien.Rows.Count; i++)
                {
                    // Bỏ qua dòng trắng tự động ở cuối bảng (nếu có)
                    if (dgvNhanVien.Rows[i].IsNewRow) continue;

                    for (int j = 0; j < dgvNhanVien.Columns.Count; j++)
                    {
                        if (dgvNhanVien.Rows[i].Cells[j].Value != null)
                        {
                            // Thêm dấu "'" phía trước để Excel hiểu đây là chuỗi (đặc biệt hữu ích cho Số điện thoại/CCCD để không bị mất số 0 ở đầu)
                            excelApp.Cells[i + 2, j + 1] = "'" + dgvNhanVien.Rows[i].Cells[j].Value.ToString();
                        }
                    }
                }

                // 5. Tự động căn chỉnh độ rộng các cột cho đẹp mắt
                excelApp.Columns.AutoFit();

                // 6. Hiển thị file Excel lên màn hình để người dùng xem và tự lưu (File -> Save As)
                excelApp.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi khi xuất file Excel. Vui lòng đảm bảo máy tính của bạn đã cài đặt Microsoft Excel.\nChi tiết lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Trả lại con trỏ chuột bình thường
                this.Cursor = Cursors.Default;
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dgvNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void dgvNhanVien_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cboTrangThaiLamViec_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnChamCong_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem màn hình Chấm công đã được tạo chưa
            if (!this.Controls.ContainsKey("ucChamCong"))
            {
                ChamCong uc = new ChamCong();
                uc.Name = "ucChamCong"; // Đặt tên để sau này nút Quản lý tìm thấy

                // Thiết lập vị trí và kích thước
                uc.Location = new Point(283, 0);
                uc.Width = this.Width - 283;
                uc.Height = this.Height;
                uc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                uc.BackColor = Color.White;

                this.Controls.Add(uc);
            }

            // 2. Hiển thị và đưa lên trên cùng
            this.Controls["ucChamCong"].Visible = true;
            this.Controls["ucChamCong"].BringToFront();

            // 3. Ẩn màn hình Tính lương (nếu nó đang mở) để tránh chồng chéo
            if (this.Controls.ContainsKey("ucTinhLuong"))
            {
                this.Controls["ucTinhLuong"].Visible = false;
            }
        }



        private void btnQuanLy_Click(object sender, EventArgs e)
        {

            // Giả sử bạn đã kéo ucTinhLuong vào form và đặt tên nó là ucTinhLuong1
            // 1. Tìm và ẩn màn hình Chấm Công nếu nó đang mở
            if (this.Controls.ContainsKey("ucChamCong"))
            {
                this.Controls["ucChamCong"].Visible = false;
            }

            // 2. Tìm và ẩn màn hình Tính Lương nếu nó đang mở
            // (Lưu ý: Bạn cần kiểm tra xem ở nút Tính Lương bạn đặt Name là gì, mình giả sử là "ucTinhLuong")
            if (this.Controls.ContainsKey("ucTinhLuong"))
            {
                this.Controls["ucTinhLuong"].Visible = false;
            }

        }

    
        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            // Tạo hộp thoại chọn file
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Title = "Chọn ảnh nhân viên";

            // Chỉ cho phép chọn các file định dạng hình ảnh
            openFile.Filter = "Image Files(*.jpg; *.jpeg; *.png; *.bmp)|*.jpg; *.jpeg; *.png; *.bmp";

            // Nếu người dùng chọn OK
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                // Hiển thị bức ảnh đó lên PictureBox
                picAvatar.Image = Image.FromFile(openFile.FileName);

                // Mẹo: Gắn luôn đường dẫn ảnh vào thuộc tính Tag để lát lưu xuống SQL cho dễ
                picAvatar.Tag = openFile.FileName;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem màn hình Tính lương đã được tạo chưa
            if (!this.Controls.ContainsKey("ucTinhLuong"))
            {
                ucTinhLuong uc = new ucTinhLuong(); // Dùng đúng tên Class của bạn
                uc.Name = "ucTinhLuong";

                // Thiết lập vị trí (giống hệt Chấm công để khớp với menu bên trái)
                uc.Location = new Point(283, 0);
                uc.Width = this.Width - 283;
                uc.Height = this.Height;
                uc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                uc.BackColor = Color.White;

                this.Controls.Add(uc);
            }

            // 2. Hiển thị và đưa lên trên cùng
            this.Controls["ucTinhLuong"].Visible = true;
            this.Controls["ucTinhLuong"].BringToFront();

            // 3. Ẩn màn hình Chấm công (nếu nó đang mở)
            if (this.Controls.ContainsKey("ucChamCong"))
            {
                this.Controls["ucChamCong"].Visible = false;
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
