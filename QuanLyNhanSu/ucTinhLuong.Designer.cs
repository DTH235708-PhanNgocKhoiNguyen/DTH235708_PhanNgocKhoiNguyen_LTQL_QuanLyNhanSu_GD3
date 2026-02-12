namespace QuanLyNhanSu
{
    partial class ucTinhLuong
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            dgvLuong = new DataGridView();
            MaNV = new DataGridViewTextBoxColumn();
            HoTen = new DataGridViewTextBoxColumn();
            ThangNam = new DataGridViewTextBoxColumn();
            SoNgayTangCa = new DataGridViewTextBoxColumn();
            SoNgayNghiKhongPhep = new DataGridViewTextBoxColumn();
            LuongCoBan = new DataGridViewTextBoxColumn();
            PhuCap = new DataGridViewTextBoxColumn();
            Thuong = new DataGridViewTextBoxColumn();
            TongLuong = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            nudNgayNghiKhongPhep = new NumericUpDown();
            label8 = new Label();
            btnTinhLuong = new Button();
            txtThuong = new TextBox();
            txtPhuCap = new TextBox();
            txtLuongCoBan = new TextBox();
            nudSoNgayTangCa = new NumericUpDown();
            dtpThangNam = new DateTimePicker();
            btnXuatExcel = new Button();
            btnLamMoi = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label1 = new Label();
            txtTenNV = new TextBox();
            label3 = new Label();
            label2 = new Label();
            cboMaNV = new ComboBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLuong).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudNgayNghiKhongPhep).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSoNgayTangCa).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(dgvLuong);
            panel1.Controls.Add(groupBox1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1295, 805);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // dgvLuong
            // 
            dgvLuong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLuong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLuong.Columns.AddRange(new DataGridViewColumn[] { MaNV, HoTen, ThangNam, SoNgayTangCa, SoNgayNghiKhongPhep, LuongCoBan, PhuCap, Thuong, TongLuong });
            dgvLuong.Dock = DockStyle.Fill;
            dgvLuong.Location = new Point(0, 339);
            dgvLuong.Name = "dgvLuong";
            dgvLuong.RowHeadersWidth = 62;
            dgvLuong.Size = new Size(1295, 466);
            dgvLuong.TabIndex = 1;
            dgvLuong.CellClick += dgvLuong_CellClick;
            // 
            // MaNV
            // 
            MaNV.DataPropertyName = "MaNV";
            MaNV.FillWeight = 50F;
            MaNV.HeaderText = "Mã NV";
            MaNV.MinimumWidth = 8;
            MaNV.Name = "MaNV";
            // 
            // HoTen
            // 
            HoTen.DataPropertyName = "HoTen";
            HoTen.FillWeight = 150F;
            HoTen.HeaderText = "Họ Tên ";
            HoTen.MinimumWidth = 8;
            HoTen.Name = "HoTen";
            // 
            // ThangNam
            // 
            ThangNam.DataPropertyName = "ThangNam";
            ThangNam.HeaderText = "Tháng/Năm";
            ThangNam.MinimumWidth = 8;
            ThangNam.Name = "ThangNam";
            // 
            // SoNgayTangCa
            // 
            SoNgayTangCa.DataPropertyName = "SoNgayTangCa";
            SoNgayTangCa.HeaderText = "Số ngày tăng ca";
            SoNgayTangCa.MinimumWidth = 8;
            SoNgayTangCa.Name = "SoNgayTangCa";
            // 
            // SoNgayNghiKhongPhep
            // 
            SoNgayNghiKhongPhep.DataPropertyName = "SoNgayNghiKhongPhep";
            SoNgayNghiKhongPhep.HeaderText = "Số ngày nghỉ không phép";
            SoNgayNghiKhongPhep.MinimumWidth = 8;
            SoNgayNghiKhongPhep.Name = "SoNgayNghiKhongPhep";
            // 
            // LuongCoBan
            // 
            LuongCoBan.DataPropertyName = "LuongCoBan";
            LuongCoBan.HeaderText = "Lương cơ bản";
            LuongCoBan.MinimumWidth = 8;
            LuongCoBan.Name = "LuongCoBan";
            // 
            // PhuCap
            // 
            PhuCap.DataPropertyName = "PhuCap";
            PhuCap.HeaderText = "Phụ cấp";
            PhuCap.MinimumWidth = 8;
            PhuCap.Name = "PhuCap";
            // 
            // Thuong
            // 
            Thuong.DataPropertyName = "Thuong";
            Thuong.HeaderText = "Thưởng";
            Thuong.MinimumWidth = 8;
            Thuong.Name = "Thuong";
            // 
            // TongLuong
            // 
            TongLuong.DataPropertyName = "TongLuong";
            TongLuong.HeaderText = "Tổng Lương";
            TongLuong.MinimumWidth = 8;
            TongLuong.Name = "TongLuong";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(nudNgayNghiKhongPhep);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(btnTinhLuong);
            groupBox1.Controls.Add(txtThuong);
            groupBox1.Controls.Add(txtPhuCap);
            groupBox1.Controls.Add(txtLuongCoBan);
            groupBox1.Controls.Add(nudSoNgayTangCa);
            groupBox1.Controls.Add(dtpThangNam);
            groupBox1.Controls.Add(btnXuatExcel);
            groupBox1.Controls.Add(btnLamMoi);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtTenNV);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(cboMaNV);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1295, 339);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // nudNgayNghiKhongPhep
            // 
            nudNgayNghiKhongPhep.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            nudNgayNghiKhongPhep.Enabled = false;
            nudNgayNghiKhongPhep.Location = new Point(874, 58);
            nudNgayNghiKhongPhep.Name = "nudNgayNghiKhongPhep";
            nudNgayNghiKhongPhep.Size = new Size(124, 31);
            nudNgayNghiKhongPhep.TabIndex = 49;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label8.AutoSize = true;
            label8.Location = new Point(672, 60);
            label8.Name = "label8";
            label8.Size = new Size(196, 25);
            label8.TabIndex = 48;
            label8.Text = "Ngày nghỉ không phép";
            // 
            // btnTinhLuong
            // 
            btnTinhLuong.Anchor = AnchorStyles.Bottom;
            btnTinhLuong.Location = new Point(175, 284);
            btnTinhLuong.Name = "btnTinhLuong";
            btnTinhLuong.Size = new Size(112, 34);
            btnTinhLuong.TabIndex = 47;
            btnTinhLuong.Text = "Tính lương";
            btnTinhLuong.UseVisualStyleBackColor = true;
            btnTinhLuong.Click += btnTinhLuong_Click;
            // 
            // txtThuong
            // 
            txtThuong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtThuong.Location = new Point(848, 210);
            txtThuong.Name = "txtThuong";
            txtThuong.Size = new Size(150, 31);
            txtThuong.TabIndex = 46;
            txtThuong.KeyPress += txtThuong_KeyPress;
            // 
            // txtPhuCap
            // 
            txtPhuCap.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtPhuCap.Location = new Point(848, 158);
            txtPhuCap.Name = "txtPhuCap";
            txtPhuCap.Size = new Size(150, 31);
            txtPhuCap.TabIndex = 45;
            txtPhuCap.TextChanged += txtPhuCap_TextChanged;
            txtPhuCap.KeyPress += txtPhuCap_KeyPress;
            // 
            // txtLuongCoBan
            // 
            txtLuongCoBan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtLuongCoBan.Location = new Point(848, 105);
            txtLuongCoBan.Name = "txtLuongCoBan";
            txtLuongCoBan.Size = new Size(150, 31);
            txtLuongCoBan.TabIndex = 44;
            txtLuongCoBan.KeyPress += txtLuongCoBan_KeyPress;
            // 
            // nudSoNgayTangCa
            // 
            nudSoNgayTangCa.Enabled = false;
            nudSoNgayTangCa.Location = new Point(397, 211);
            nudSoNgayTangCa.Name = "nudSoNgayTangCa";
            nudSoNgayTangCa.Size = new Size(180, 31);
            nudSoNgayTangCa.TabIndex = 43;
            // 
            // dtpThangNam
            // 
            dtpThangNam.CustomFormat = "MM-yyyy";
            dtpThangNam.Format = DateTimePickerFormat.Custom;
            dtpThangNam.Location = new Point(329, 155);
            dtpThangNam.Name = "dtpThangNam";
            dtpThangNam.ShowUpDown = true;
            dtpThangNam.Size = new Size(248, 31);
            dtpThangNam.TabIndex = 42;
            dtpThangNam.ValueChanged += dtpThangNam_ValueChanged;
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.Anchor = AnchorStyles.Bottom;
            btnXuatExcel.Location = new Point(1121, 284);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(112, 34);
            btnXuatExcel.TabIndex = 41;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = true;
            btnXuatExcel.Click += btnXuatExcel_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Anchor = AnchorStyles.Bottom;
            btnLamMoi.Location = new Point(909, 284);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(112, 34);
            btnLamMoi.TabIndex = 40;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Bottom;
            btnSua.Location = new Point(682, 284);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(112, 34);
            btnSua.TabIndex = 39;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.Bottom;
            btnXoa.Location = new Point(435, 284);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(112, 34);
            btnXoa.TabIndex = 38;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(205, 158);
            label7.Name = "label7";
            label7.Size = new Size(106, 25);
            label7.TabIndex = 36;
            label7.Text = "Tháng/Năm";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(205, 217);
            label6.Name = "label6";
            label6.Size = new Size(140, 25);
            label6.TabIndex = 35;
            label6.Text = "Số ngày tăng ca";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Location = new Point(674, 213);
            label5.Name = "label5";
            label5.Size = new Size(74, 25);
            label5.TabIndex = 34;
            label5.Text = "Thưởng";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Location = new Point(674, 164);
            label4.Name = "label4";
            label4.Size = new Size(75, 25);
            label4.TabIndex = 33;
            label4.Text = "Phụ cấp";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(674, 107);
            label1.Name = "label1";
            label1.Size = new Size(122, 25);
            label1.TabIndex = 32;
            label1.Text = "Lương cơ bản";
            // 
            // txtTenNV
            // 
            txtTenNV.Enabled = false;
            txtTenNV.Location = new Point(329, 101);
            txtTenNV.Name = "txtTenNV";
            txtTenNV.ReadOnly = true;
            txtTenNV.Size = new Size(248, 31);
            txtTenNV.TabIndex = 31;
            txtTenNV.TextChanged += txtTenNV_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(205, 103);
            label3.Name = "label3";
            label3.Size = new Size(119, 25);
            label3.TabIndex = 30;
            label3.Text = "Tên nhân viên";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(205, 53);
            label2.Name = "label2";
            label2.Size = new Size(118, 25);
            label2.TabIndex = 29;
            label2.Text = "Mã nhân viên";
            // 
            // cboMaNV
            // 
            cboMaNV.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboMaNV.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboMaNV.FormattingEnabled = true;
            cboMaNV.Location = new Point(329, 52);
            cboMaNV.Name = "cboMaNV";
            cboMaNV.Size = new Size(248, 33);
            cboMaNV.TabIndex = 28;
            cboMaNV.SelectedIndexChanged += cboMaNV_SelectedIndexChanged;
            cboMaNV.TextChanged += cboMaNV_TextChanged;
            // 
            // ucTinhLuong
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "ucTinhLuong";
            Size = new Size(1295, 805);
            Load += ucTinhLuong_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLuong).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudNgayNghiKhongPhep).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSoNgayTangCa).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private DataGridView dgvLuong;
        private GroupBox groupBox1;
        private Label label5;
        private Label label4;
        private Label label1;
        private TextBox txtTenNV;
        private Label label3;
        private Label label2;
        private ComboBox cboMaNV;
        private Label label7;
        private Label label6;
        private Button btnXuatExcel;
        private Button btnLamMoi;
        private Button btnSua;
        private Button btnXoa;
        private DateTimePicker dtpThangNam;
        private NumericUpDown nudSoNgayTangCa;
        private TextBox txtThuong;
        private TextBox txtPhuCap;
        private TextBox txtLuongCoBan;
        private Button btnTinhLuong;
        private NumericUpDown nudNgayNghiKhongPhep;
        private Label label8;
        private DataGridViewTextBoxColumn MaNV;
        private DataGridViewTextBoxColumn HoTen;
        private DataGridViewTextBoxColumn ThangNam;
        private DataGridViewTextBoxColumn SoNgayTangCa;
        private DataGridViewTextBoxColumn SoNgayNghiKhongPhep;
        private DataGridViewTextBoxColumn LuongCoBan;
        private DataGridViewTextBoxColumn PhuCap;
        private DataGridViewTextBoxColumn Thuong;
        private DataGridViewTextBoxColumn TongLuong;
    }
}
