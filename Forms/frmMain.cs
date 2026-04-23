using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyBanXeMay.Data;
using QuanLyBanXeMay.Reports;
using BC = BCrypt.Net.BCrypt;

namespace QuanLyBanXeMay.Forms
{
    public partial class frmMain : Form
    {
        QLBanXeMayDbContext context = new QLBanXeMayDbContext();
        frmDangNhap dangNhap = null;
        string hoVaTenNhanVien = ""; // Lấy tên người dùng hiển thị vào thanh Status.
        private Form currentFormChild;
        public frmMain()
        {
            InitializeComponent();
        }
        private void OpenChildForm(Form childForm)
        {
            // Đóng form cũ nếu đang mở
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }

            currentFormChild = childForm;

            // Thiết lập form con để nhét vào panel
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            // Thêm vào panelHienThi (Đảm bảo bạn đã tạo Panel này trên giao diện)
            panelHienThi.Controls.Add(childForm);
            panelHienThi.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
        private void mnuLoaiXe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmLoaiXe());
        }

        private void mnuHangXe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmHangXe());
        }

        private void mnuXe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmXeMay());
        }

        private void mnuKhachHang_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmKhachHang());
        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmNhanVien());
        }

        private void mnuHoaDon_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmHoaDon());
        }
        private void DangNhap()
        {
        LamLai:
            if (dangNhap == null || dangNhap.IsDisposed)
                dangNhap = new frmDangNhap();

            if (dangNhap.ShowDialog() == DialogResult.OK)
            {
                string tenDangNhap = dangNhap.txtTenDangNhap.Text;
                string matKhau = dangNhap.txtMatKhau.Text;

                if (tenDangNhap.Trim() == "")
                {
                    MessageBox.Show("Tên đăng nhập không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dangNhap.txtTenDangNhap.Focus();
                    goto LamLai;
                }
                else if (matKhau.Trim() == "")
                {
                    MessageBox.Show("Mật khẩu không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dangNhap.txtMatKhau.Focus();
                    goto LamLai;
                }
                else
                {
                    var nhanVien = context.NhanVien.Where(r => r.TenDangNhap == tenDangNhap).SingleOrDefault();

                    if (nhanVien == null)
                    {
                        MessageBox.Show("Tên đăng nhập không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        dangNhap.txtTenDangNhap.Focus();
                        goto LamLai;
                    }
                    else
                    {
                        if (BC.Verify(matKhau, nhanVien.MatKhau))
                        {
                            hoVaTenNhanVien = nhanVien.HoVaTen;

                            if (nhanVien.QuyenHan == true)
                                QuyenQuanLy();
                            else if (nhanVien.QuyenHan == false)
                                QuyenNhanVien();
                            else
                                ChuaDangNhap();
                        }
                        else
                        {
                            MessageBox.Show("Mật khẩu không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            dangNhap.txtMatKhau.Focus();
                            goto LamLai;
                        }
                    }
                }
            }
        }
        public void ChuaDangNhap()
        {
            // Sáng đăng nhập 
            mnuDangNhap.Enabled = true;

            // Mờ tất cả 
            mnuDangXuat.Enabled = false;
            mnuDoiMatKhau.Enabled = false;

            mnuLoaiXe.Enabled = false;
            mnuHangXe.Enabled = false;
            mnuXe.Enabled = false;
            mnuKhachHang.Enabled = false;
            mnuNhanVien.Enabled = false;
            mnuHoaDon.Enabled = false;

            mnuThongKeXeMay.Enabled = false;
            mnuThongKeDoanhThu.Enabled = false;

            btnQLHoaDon.Enabled = false;
            btnQLKhachHang.Enabled = false;
            btnQLNhanVien.Enabled = false;
            btnQLXe.Enabled = false;
            btnTKDoanhThu.Enabled = false;
            btnTKXeMay.Enabled = false;

            // Hiển thị thông tin trên thanh trạng thái 
            lblTrangThai.Text = "Chưa đăng nhập.";
        }
        public void QuyenQuanLy()
        {
            // Mờ đăng nhập 
            mnuDangNhap.Enabled = false;

            // Mờ các chức năng quản lý không được phép 


            // Sáng đăng xuất và các chức năng quản lý được phép 
            mnuDangXuat.Enabled = true;
            mnuDoiMatKhau.Enabled = true;

            mnuLoaiXe.Enabled = true;
            mnuHangXe.Enabled = true;
            mnuXe.Enabled = true;
            mnuKhachHang.Enabled = true;
            mnuNhanVien.Enabled = true;
            mnuHoaDon.Enabled = true;

            mnuThongKeXeMay.Enabled = true;
            mnuThongKeDoanhThu.Enabled = true;

            btnQLHoaDon.Enabled = true;
            btnQLKhachHang.Enabled = true;
            btnQLNhanVien.Enabled = true;
            btnQLXe.Enabled = true;
            btnTKDoanhThu.Enabled = true;
            btnTKXeMay.Enabled = true;

            // Hiển thị thông tin trên thanh trạng thái 
            lblTrangThai.Text = "Quản lý: " + hoVaTenNhanVien;
        }
        public void QuyenNhanVien()
        {
            // Mờ đăng nhập 
            mnuDangNhap.Enabled = false;

            // Mờ các chức năng nhân viên không được phép 
            mnuLoaiXe.Enabled = false;
            mnuHangXe.Enabled = false;
            mnuXe.Enabled = false;
            mnuNhanVien.Enabled = false;

            btnQLXe.Enabled = false;
            btnQLNhanVien.Enabled = false;

            // Sáng đăng xuất và các chức năng nhân viên được phép 
            mnuDangXuat.Enabled = true;
            mnuDoiMatKhau.Enabled = true;

            mnuKhachHang.Enabled = true;
            mnuHoaDon.Enabled = true;

            mnuThongKeXeMay.Enabled = true;
            mnuThongKeDoanhThu.Enabled = true;

            btnQLHoaDon.Enabled = true;
            btnQLKhachHang.Enabled = true;
            btnTKDoanhThu.Enabled = true;
            btnTKXeMay.Enabled = true;
            // Hiển thị thông tin trên thanh trạng thái 
            lblTrangThai.Text = "Nhân viên: " + hoVaTenNhanVien;
        }

        private void mnuDangNhap_Click(object sender, EventArgs e)
        {
            DangNhap();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            ChuaDangNhap();
            DangNhap();

        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {

            foreach (Form child in MdiChildren)
            {
                child.Close();
            }
            ChuaDangNhap();
        }

        private void mnuThongKeXeMay_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmThongKeXeMay());
        }

        private void mnuThongKeDoanhThu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmThongKeDoanhThu());
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            DialogResult traloi;
            traloi = MessageBox.Show("Bạn có muốn đóng chương trình không?", "Thông báo",
            MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (traloi == DialogResult.OK)
                Application.Exit();
        }

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            if (currentFormChild != null)
            {
                // Nếu có thì đóng nó lại
                currentFormChild.Close();

                // Đặt biến về null để hệ thống biết hiện tại đang không có form nào mở
                currentFormChild = null;
            }
        }

        private void btnQLXe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmXeMay());
        }

        private void btnQLKhachHang_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmKhachHang());
        }

        private void btnTKXeMay_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmThongKeXeMay());
        }

        private void btnTKDoanhThu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmThongKeDoanhThu());
        }

        private void btnQLNhanVien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmNhanVien());
        }

        private void btnQLHoaDon_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmHoaDon());
        }
    }
}
