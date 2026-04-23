namespace QuanLyBanXeMay.Forms
{
    partial class frmMain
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuDangNhap = new ToolStripMenuItem();
            mnuDangXuat = new ToolStripMenuItem();
            mnuDoiMatKhau = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            mnuQuanLy = new ToolStripMenuItem();
            mnuLoaiXe = new ToolStripMenuItem();
            mnuHangXe = new ToolStripMenuItem();
            mnuXe = new ToolStripMenuItem();
            mnuKhachHang = new ToolStripMenuItem();
            mnuNhanVien = new ToolStripMenuItem();
            mnuHoaDon = new ToolStripMenuItem();
            báoCáoToolStripMenuItem = new ToolStripMenuItem();
            mnuThongKeXeMay = new ToolStripMenuItem();
            mnuThongKeDoanhThu = new ToolStripMenuItem();
            trợGiúpToolStripMenuItem = new ToolStripMenuItem();
            mnuHuongDanSuDung = new ToolStripMenuItem();
            mnuThongTinPhanMem = new ToolStripMenuItem();
            statusStrip = new StatusStrip();
            lblTrangThai = new ToolStripStatusLabel();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            lblLienKet = new ToolStripStatusLabel();
            panel1 = new Panel();
            btnQLHoaDon = new Button();
            btnQLNhanVien = new Button();
            btnTKDoanhThu = new Button();
            btnTKXeMay = new Button();
            btnQLKhachHang = new Button();
            btnQLXe = new Button();
            btnTrangChu = new Button();
            panelHienThi = new Panel();
            menuStrip.SuspendLayout();
            statusStrip.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(20, 20);
            menuStrip.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuQuanLy, báoCáoToolStripMenuItem, trợGiúpToolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(1297, 28);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip1";
            // 
            // mnuHeThong
            // 
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuDangNhap, mnuDangXuat, mnuDoiMatKhau, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Size = new Size(85, 24);
            mnuHeThong.Text = "Hệ thống";
            // 
            // mnuDangNhap
            // 
            mnuDangNhap.Name = "mnuDangNhap";
            mnuDangNhap.Size = new Size(183, 26);
            mnuDangNhap.Text = "Đăng nhập";
            mnuDangNhap.Click += mnuDangNhap_Click;
            // 
            // mnuDangXuat
            // 
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Size = new Size(183, 26);
            mnuDangXuat.Text = "Đăng xuất";
            mnuDangXuat.Click += mnuDangXuat_Click;
            // 
            // mnuDoiMatKhau
            // 
            mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            mnuDoiMatKhau.Size = new Size(183, 26);
            mnuDoiMatKhau.Text = "Đổi mật khẩu";
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.ShortcutKeys = Keys.Alt | Keys.F4;
            mnuThoat.Size = new Size(183, 26);
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            // 
            // mnuQuanLy
            // 
            mnuQuanLy.DropDownItems.AddRange(new ToolStripItem[] { mnuLoaiXe, mnuHangXe, mnuXe, mnuKhachHang, mnuNhanVien, mnuHoaDon });
            mnuQuanLy.Name = "mnuQuanLy";
            mnuQuanLy.Size = new Size(73, 24);
            mnuQuanLy.Text = "Quản lý";
            // 
            // mnuLoaiXe
            // 
            mnuLoaiXe.Name = "mnuLoaiXe";
            mnuLoaiXe.Size = new Size(216, 26);
            mnuLoaiXe.Text = "Loại xe";
            mnuLoaiXe.Click += mnuLoaiXe_Click;
            // 
            // mnuHangXe
            // 
            mnuHangXe.Name = "mnuHangXe";
            mnuHangXe.Size = new Size(216, 26);
            mnuHangXe.Text = "Hãng xe";
            mnuHangXe.Click += mnuHangXe_Click;
            // 
            // mnuXe
            // 
            mnuXe.Name = "mnuXe";
            mnuXe.Size = new Size(216, 26);
            mnuXe.Text = "Xe";
            mnuXe.Click += mnuXe_Click;
            // 
            // mnuKhachHang
            // 
            mnuKhachHang.Name = "mnuKhachHang";
            mnuKhachHang.Size = new Size(216, 26);
            mnuKhachHang.Text = "Khách hàng";
            mnuKhachHang.Click += mnuKhachHang_Click;
            // 
            // mnuNhanVien
            // 
            mnuNhanVien.Name = "mnuNhanVien";
            mnuNhanVien.Size = new Size(216, 26);
            mnuNhanVien.Text = "Nhân viên";
            mnuNhanVien.Click += mnuNhanVien_Click;
            // 
            // mnuHoaDon
            // 
            mnuHoaDon.Name = "mnuHoaDon";
            mnuHoaDon.Size = new Size(216, 26);
            mnuHoaDon.Text = "Hóa đơn bán hàng";
            mnuHoaDon.Click += mnuHoaDon_Click;
            // 
            // báoCáoToolStripMenuItem
            // 
            báoCáoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKeXeMay, mnuThongKeDoanhThu });
            báoCáoToolStripMenuItem.Name = "báoCáoToolStripMenuItem";
            báoCáoToolStripMenuItem.Size = new Size(152, 24);
            báoCáoToolStripMenuItem.Text = "Báo cáo - Thống kê";
            // 
            // mnuThongKeXeMay
            // 
            mnuThongKeXeMay.Name = "mnuThongKeXeMay";
            mnuThongKeXeMay.Size = new Size(224, 26);
            mnuThongKeXeMay.Text = "Thống kê xe máy";
            mnuThongKeXeMay.Click += mnuThongKeXeMay_Click;
            // 
            // mnuThongKeDoanhThu
            // 
            mnuThongKeDoanhThu.Name = "mnuThongKeDoanhThu";
            mnuThongKeDoanhThu.Size = new Size(224, 26);
            mnuThongKeDoanhThu.Text = "Thống kê doanh thu";
            mnuThongKeDoanhThu.Click += mnuThongKeDoanhThu_Click;
            // 
            // trợGiúpToolStripMenuItem
            // 
            trợGiúpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuHuongDanSuDung, mnuThongTinPhanMem });
            trợGiúpToolStripMenuItem.Name = "trợGiúpToolStripMenuItem";
            trợGiúpToolStripMenuItem.Size = new Size(78, 24);
            trợGiúpToolStripMenuItem.Text = "Trợ giúp";
            // 
            // mnuHuongDanSuDung
            // 
            mnuHuongDanSuDung.Name = "mnuHuongDanSuDung";
            mnuHuongDanSuDung.ShortcutKeys = Keys.Control | Keys.F1;
            mnuHuongDanSuDung.Size = new Size(281, 26);
            mnuHuongDanSuDung.Text = "Hướng dẫn sử dụng";
            // 
            // mnuThongTinPhanMem
            // 
            mnuThongTinPhanMem.Name = "mnuThongTinPhanMem";
            mnuThongTinPhanMem.Size = new Size(281, 26);
            mnuThongTinPhanMem.Text = "Thông tin phần mềm";
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblTrangThai, toolStripStatusLabel1, lblLienKet });
            statusStrip.Location = new Point(0, 602);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1297, 26);
            statusStrip.TabIndex = 1;
            statusStrip.Text = "statusStrip1";
            // 
            // lblTrangThai
            // 
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(118, 20);
            lblTrangThai.Text = "Chưa đăng nhập";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(1083, 20);
            toolStripStatusLabel1.Spring = true;
            // 
            // lblLienKet
            // 
            lblLienKet.IsLink = true;
            lblLienKet.Name = "lblLienKet";
            lblLienKet.Size = new Size(81, 20);
            lblLienKet.Text = "© 2026 FIT";
            // 
            // panel1
            // 
            panel1.Controls.Add(btnQLHoaDon);
            panel1.Controls.Add(btnQLNhanVien);
            panel1.Controls.Add(btnTKDoanhThu);
            panel1.Controls.Add(btnTKXeMay);
            panel1.Controls.Add(btnQLKhachHang);
            panel1.Controls.Add(btnQLXe);
            panel1.Controls.Add(btnTrangChu);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 28);
            panel1.Name = "panel1";
            panel1.Size = new Size(155, 574);
            panel1.TabIndex = 3;
            // 
            // btnQLHoaDon
            // 
            btnQLHoaDon.BackColor = SystemColors.Highlight;
            btnQLHoaDon.Dock = DockStyle.Top;
            btnQLHoaDon.ForeColor = SystemColors.ButtonHighlight;
            btnQLHoaDon.Location = new Point(0, 342);
            btnQLHoaDon.Name = "btnQLHoaDon";
            btnQLHoaDon.Size = new Size(155, 57);
            btnQLHoaDon.TabIndex = 6;
            btnQLHoaDon.Text = "Quản lý hóa đơn";
            btnQLHoaDon.UseVisualStyleBackColor = false;
            btnQLHoaDon.Click += btnQLHoaDon_Click;
            // 
            // btnQLNhanVien
            // 
            btnQLNhanVien.BackColor = SystemColors.Highlight;
            btnQLNhanVien.Dock = DockStyle.Top;
            btnQLNhanVien.ForeColor = SystemColors.ButtonHighlight;
            btnQLNhanVien.Location = new Point(0, 285);
            btnQLNhanVien.Name = "btnQLNhanVien";
            btnQLNhanVien.Size = new Size(155, 57);
            btnQLNhanVien.TabIndex = 5;
            btnQLNhanVien.Text = "Quản lý nhân viên";
            btnQLNhanVien.UseVisualStyleBackColor = false;
            btnQLNhanVien.Click += btnQLNhanVien_Click;
            // 
            // btnTKDoanhThu
            // 
            btnTKDoanhThu.BackColor = SystemColors.Highlight;
            btnTKDoanhThu.Dock = DockStyle.Top;
            btnTKDoanhThu.ForeColor = SystemColors.ButtonHighlight;
            btnTKDoanhThu.Location = new Point(0, 228);
            btnTKDoanhThu.Name = "btnTKDoanhThu";
            btnTKDoanhThu.Size = new Size(155, 57);
            btnTKDoanhThu.TabIndex = 4;
            btnTKDoanhThu.Text = "Thống kê doanh thu";
            btnTKDoanhThu.UseVisualStyleBackColor = false;
            btnTKDoanhThu.Click += btnTKDoanhThu_Click;
            // 
            // btnTKXeMay
            // 
            btnTKXeMay.BackColor = SystemColors.Highlight;
            btnTKXeMay.Dock = DockStyle.Top;
            btnTKXeMay.ForeColor = SystemColors.ButtonHighlight;
            btnTKXeMay.Location = new Point(0, 171);
            btnTKXeMay.Name = "btnTKXeMay";
            btnTKXeMay.Size = new Size(155, 57);
            btnTKXeMay.TabIndex = 3;
            btnTKXeMay.Text = "Thống kê xe máy";
            btnTKXeMay.UseVisualStyleBackColor = false;
            btnTKXeMay.Click += btnTKXeMay_Click;
            // 
            // btnQLKhachHang
            // 
            btnQLKhachHang.BackColor = SystemColors.Highlight;
            btnQLKhachHang.Dock = DockStyle.Top;
            btnQLKhachHang.ForeColor = SystemColors.ButtonHighlight;
            btnQLKhachHang.Location = new Point(0, 114);
            btnQLKhachHang.Name = "btnQLKhachHang";
            btnQLKhachHang.Size = new Size(155, 57);
            btnQLKhachHang.TabIndex = 2;
            btnQLKhachHang.Text = "Quản lý khách hàng";
            btnQLKhachHang.UseVisualStyleBackColor = false;
            btnQLKhachHang.Click += btnQLKhachHang_Click;
            // 
            // btnQLXe
            // 
            btnQLXe.BackColor = SystemColors.Highlight;
            btnQLXe.Dock = DockStyle.Top;
            btnQLXe.ForeColor = SystemColors.ButtonHighlight;
            btnQLXe.Location = new Point(0, 57);
            btnQLXe.Name = "btnQLXe";
            btnQLXe.Size = new Size(155, 57);
            btnQLXe.TabIndex = 1;
            btnQLXe.Text = "Quản lý xe";
            btnQLXe.UseVisualStyleBackColor = false;
            btnQLXe.Click += btnQLXe_Click;
            // 
            // btnTrangChu
            // 
            btnTrangChu.BackColor = SystemColors.Highlight;
            btnTrangChu.Dock = DockStyle.Top;
            btnTrangChu.ForeColor = SystemColors.ButtonHighlight;
            btnTrangChu.Location = new Point(0, 0);
            btnTrangChu.Name = "btnTrangChu";
            btnTrangChu.Size = new Size(155, 57);
            btnTrangChu.TabIndex = 0;
            btnTrangChu.Text = "Trang chủ";
            btnTrangChu.UseVisualStyleBackColor = false;
            btnTrangChu.Click += btnTrangChu_Click;
            // 
            // panelHienThi
            // 
            panelHienThi.Dock = DockStyle.Fill;
            panelHienThi.Location = new Point(155, 28);
            panelHienThi.Name = "panelHienThi";
            panelHienThi.Size = new Size(1142, 574);
            panelHienThi.TabIndex = 5;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1297, 628);
            Controls.Add(panelHienThi);
            Controls.Add(panel1);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý bán xe máy";
            WindowState = FormWindowState.Maximized;
            Load += frmMain_Load;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuQuanLy;
        private ToolStripMenuItem báoCáoToolStripMenuItem;
        private ToolStripMenuItem trợGiúpToolStripMenuItem;
        private StatusStrip statusStrip;
        private ToolStripMenuItem mnuDangNhap;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuDoiMatKhau;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuLoaiXe;
        private ToolStripMenuItem mnuHangXe;
        private ToolStripMenuItem mnuXe;
        private ToolStripMenuItem mnuKhachHang;
        private ToolStripMenuItem mnuNhanVien;
        private ToolStripMenuItem mnuHoaDon;
        private ToolStripMenuItem mnuThongKeXeMay;
        private ToolStripMenuItem mnuThongKeDoanhThu;
        private ToolStripMenuItem mnuHuongDanSuDung;
        private ToolStripMenuItem mnuThongTinPhanMem;
        private ToolStripStatusLabel lblTrangThai;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel lblLienKet;
        private Panel panel1;
        private Button btnQLXe;
        private Button btnTrangChu;
        private Button btnQLHoaDon;
        private Button btnQLNhanVien;
        private Button btnTKDoanhThu;
        private Button btnTKXeMay;
        private Button btnQLKhachHang;
        private Panel panelHienThi;
    }
}