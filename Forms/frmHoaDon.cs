using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;
using QuanLyBanXeMay.Data;
using QuanLyBanXeMay.Reports;

namespace QuanLyBanXeMay.Forms
{
    public partial class frmHoaDon : Form
    {
        QLBanXeMayDbContext context = new QLBanXeMayDbContext();
        int id;
        public frmHoaDon()
        {
            InitializeComponent();
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            dataGridView.AutoGenerateColumns = false;
            List<DanhSachHoaDon> hd = new List<DanhSachHoaDon>();
            hd = context.HoaDon.Select(r => new DanhSachHoaDon
            {
                ID = r.ID,
                NhanVienID = r.NhanVienID,
                HoVaTenNhanVien = r.NhanVien.HoVaTen,
                KhachHangID = r.KhachHangID,
                HoVaTenKhachHang = r.KhachHang.HoVaTen,
                NgayLap = r.NgayLap,
                GhiChuHoaDon = r.GhiChuHoaDon,
                TongTienHoaDon = r.HoaDon_ChiTiet.Sum(r => (double)r.SoLuongBan * r.DonGiaBan),
                XemChiTiet = "Xem chi tiết"
            }).ToList();
            dataGridView.DataSource = hd;
        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet())
            {
                chiTiet.ShowDialog();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet(id))
            {
                chiTiet.ShowDialog();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận xóa hóa đơn số " + dataGridView.CurrentRow.Cells["ID"].Value.ToString() + "?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
                HoaDon hd = context.HoaDon.Find(id);
                if (hd != null)
                {
                    context.HoaDon.Remove(hd);
                }
                context.SaveChanges();
                frmHoaDon_Load(sender, e);
            }
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Nhập dữ liệu từ tập tin Excel";
            openFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            openFileDialog.Multiselect = false;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook workbook = new XLWorkbook(openFileDialog.FileName))
                    {
                        // Sheet 1: HoaDon
                        IXLWorksheet wsHoaDon = workbook.Worksheet("HoaDon");
                        foreach (IXLRow row in wsHoaDon.RowsUsed().Skip(1)) // b? dòng tiêu d?
                        {
                            HoaDon hd = new HoaDon();
                            hd.ID = int.Parse(row.Cell(1).Value.ToString());
                            hd.NgayLap = DateTime.Parse(row.Cell(2).Value.ToString());
                            hd.KhachHangID = int.Parse(row.Cell(3).Value.ToString());
                            hd.NhanVienID = int.Parse(row.Cell(4).Value.ToString());
                            context.HoaDon.Add(hd);
                        }

                        // Sheet 2: HoaDon_ChiTiet
                        IXLWorksheet wsChiTiet = workbook.Worksheet("HoaDon_ChiTiet");
                        foreach (IXLRow row in wsChiTiet.RowsUsed().Skip(1))
                        {
                            HoaDon_ChiTiet ct = new HoaDon_ChiTiet();
                            ct.ID = int.Parse(row.Cell(1).Value.ToString());
                            ct.HoaDonID = int.Parse(row.Cell(2).Value.ToString());
                            ct.XeMayID = int.Parse(row.Cell(3).Value.ToString());
                            ct.SoLuongBan = int.Parse(row.Cell(4).Value.ToString());
                            ct.DonGiaBan = int.Parse(row.Cell(5).Value.ToString());
                            context.HoaDon_ChiTiet.Add(ct);
                        }

                        context.SaveChanges();
                        MessageBox.Show("Ðã nh?p d? li?u Hóa don và Chi ti?t thành công.",
                                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        frmHoaDon_Load(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "L?i", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu ra tập tin Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "HoaDon_" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable tableHoaDon = new DataTable();
                    tableHoaDon.Columns.AddRange(new DataColumn[] {
                new DataColumn("ID", typeof(int)),
                new DataColumn("NgayLap", typeof(DateTime)),
                new DataColumn("KhachHangID", typeof(int)),
                new DataColumn("NhanVienID", typeof(int))
            });

                    var hoaDon = context.HoaDon.ToList();
                    foreach (var hd in hoaDon)
                        tableHoaDon.Rows.Add(hd.ID, hd.NgayLap, hd.KhachHangID, hd.NhanVienID);

                    DataTable tableChiTiet = new DataTable();
                    tableChiTiet.Columns.AddRange(new DataColumn[] {
                new DataColumn("ID", typeof(int)),
                new DataColumn("HoaDonID", typeof(int)),
                new DataColumn("XeMayID", typeof(int)),
                new DataColumn("SoLuong", typeof(int)),
                new DataColumn("DonGia", typeof(int))
            });

                    var chiTiet = context.HoaDon_ChiTiet.ToList();
                    foreach (var ct in chiTiet)
                        tableChiTiet.Rows.Add(ct.ID, ct.HoaDonID, ct.XeMayID, ct.SoLuongBan, ct.DonGiaBan);

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        wb.Worksheets.Add(tableHoaDon, "HoaDon");
                        wb.Worksheets.Add(tableChiTiet, "HoaDon_ChiTiet");
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Ðã xuất dữ liệu Hóa đơn và Chi tiết ra Excel thành công.",
                                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
            using (frmInHoaDon inHoaDon = new frmInHoaDon(id))
            {
                inHoaDon.ShowDialog();
            }
        }
    }
}


