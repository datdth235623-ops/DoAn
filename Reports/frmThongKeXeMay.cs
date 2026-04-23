using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyBanXeMay.Data;
using Microsoft.Reporting.WinForms;

namespace QuanLyBanXeMay.Reports
{
    public partial class frmThongKeXeMay : Form
    {
        QLBanXeMayDbContext context = new QLBanXeMayDbContext();
        QLBanXeMayDataSet.DanhSachXeMayDataTable danhSachXeMayDataTable = new QLBanXeMayDataSet.DanhSachXeMayDataTable();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net8.0-windows", "Reports");
        public frmThongKeXeMay()
        {
            InitializeComponent();
        }

        private void frmThongKeXeMay_Load(object sender, EventArgs e)
        {
            LayHangXeVaoComboBox();
            LayLoaiXeVaoComboBox();
            var danhSachXeMay = context.XeMay.Select(r => new DanhSachXeMay
            {
                ID = r.ID,
                HangXeID = r.HangXeID,
                LoaiXeID = r.LoaiXeID,
                TenLoaiXe = r.LoaiXe.TenLoai,
                TenXe = r.TenXe,
                GiaBan = r.GiaBan,
                SoLuong = r.SoLuong,
                HinhAnh = r.HinhAnh,
                MoTa = r.MoTa,
                TenHangXe = r.HangXe.TenHangXe
            }).ToList();

            danhSachXeMayDataTable.Clear();
            foreach (var row in danhSachXeMay)
            {
                danhSachXeMayDataTable.AddDanhSachXeMayRow(row.ID,
                 row.HangXeID,
                 row.LoaiXeID,
                 row.TenLoaiXe,
                 row.TenXe,
                 row.GiaBan,
                 row.SoLuong,
                 row.HinhAnh,
                 row.MoTa,
                 row.TenHangXe);
            }

            ReportDataSource reportDataSource = new ReportDataSource();
            reportDataSource.Name = "DanhSachXeMay";
            reportDataSource.Value = danhSachXeMayDataTable;

            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(reportDataSource);
            reportViewer.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptThongKeXeMay.rdlc");

            ReportParameter reportParameter = new ReportParameter("MoTaKetQuaHienThi", "(Tất cả xe máy)");
            reportViewer.LocalReport.SetParameters(reportParameter);

            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 100;

            reportViewer.RefreshReport();
        }
        public void LayLoaiXeVaoComboBox()
        {
            var dsLoaiXe = context.LoaiXe.ToList();

            cboLoaiXe.DataSource = dsLoaiXe;
            cboLoaiXe.DisplayMember = "TenLoai"; // Ki?m tra l?i tên c?t trong DB c?a b?n
            cboLoaiXe.ValueMember = "ID";        // Thu?ng là ID ho?c MaLoai tùy DB

            cboLoaiXe.SelectedIndex = -1;
        }
        public void LayHangXeVaoComboBox()
        {
            var dsHangXe = context.HangXe.ToList();

            cboHangXe.DataSource = dsHangXe;
            cboHangXe.DisplayMember = "TenHangXe"; // Ki?m tra l?i tên c?t trong DB c?a b?n
            cboHangXe.ValueMember = "ID";        // Thu?ng là ID ho?c MaLoai tùy DB

            cboHangXe.SelectedIndex = -1;
        }

        private void btnLocKetQua_Click(object sender, EventArgs e)
        {
            if (cboLoaiXe.Text == "" && cboHangXe.Text == "")
            {
                frmThongKeXeMay_Load(sender, e);
            }
            else
            {
                var danhSachXeMay = context.XeMay.Select(r => new DanhSachXeMay
                {
                    ID = r.ID,
                    HangXeID = r.HangXeID,
                    LoaiXeID = r.LoaiXeID,
                    TenLoaiXe = r.LoaiXe.TenLoai,
                    TenXe = r.TenXe,
                    GiaBan = r.GiaBan,
                    SoLuong = r.SoLuong,
                    HinhAnh = r.HinhAnh,
                    MoTa = r.MoTa,
                    TenHangXe = r.HangXe.TenHangXe
                });
                string hangXe = null;
                string loaiXe = null;

                if (cboHangXe.Text != "")
                {
                    int hangXeID = Convert.ToInt32(cboHangXe.SelectedValue.ToString());
                    hangXe = "Hãng xe: " + cboHangXe.Text;
                    danhSachXeMay = danhSachXeMay.Where(r => r.HangXeID == hangXeID);
                }
                if (cboLoaiXe.Text != "")
                {
                    int loaiXeID = Convert.ToInt32(cboLoaiXe.SelectedValue.ToString());
                    loaiXe = "Lo?i xe: " + cboLoaiXe.Text;
                    danhSachXeMay = danhSachXeMay.Where(r => r.LoaiXeID == loaiXeID);
                }
                danhSachXeMayDataTable.Clear();
                foreach (var row in danhSachXeMay)
                {
                    danhSachXeMayDataTable.AddDanhSachXeMayRow(row.ID,
                     row.HangXeID,
                     row.LoaiXeID,
                     row.TenLoaiXe,
                     row.TenXe,
                     row.GiaBan,
                     row.SoLuong,
                     row.HinhAnh,
                     row.MoTa,
                     row.TenHangXe);
                }
                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name = "DanhSachXeMay";
                reportDataSource.Value = danhSachXeMayDataTable;

                reportViewer.LocalReport.DataSources.Clear();
                reportViewer.LocalReport.DataSources.Add(reportDataSource);
                reportViewer.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptThongKeXeMay.rdlc");
                ReportParameter reportParameter = new ReportParameter("MoTaKetQuaHienThi", "(" + hangXe + " - " + loaiXe + ")");
                reportViewer.LocalReport.SetParameters(reportParameter);
                reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
                reportViewer.ZoomMode = ZoomMode.Percent;
                reportViewer.ZoomPercent = 100;
                reportViewer.RefreshReport();
            }
        }
    }
}
    



