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

namespace QuanLyBanXeMay.Forms
{
    public partial class frmXeMay : Form
    {
        QLBanXeMayDbContext context = new QLBanXeMayDbContext();
        bool xuLyThem = false;
        int id;
        string imagesFolder = Application.StartupPath.Replace("bin\\Debug\\net8.0-windows", "Images\\");
        public frmXeMay()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            cboHangXe.Enabled = giaTri;
            cboLoaiXe.Enabled = giaTri;
            txtTenXe.Enabled = giaTri;
            numSoLuong.Enabled = giaTri;
            numDonGia.Enabled = giaTri;
            txtMoTa.Enabled = giaTri;
            picHinhAnh.Enabled = giaTri;
            btnThem.Enabled = !giaTri;
            btnDoiAnh.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnTimKiem.Enabled = !giaTri;
            btnNhap.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;
        }
        public void LayLoaiXeVaoComboBox()
        {
            cboLoaiXe.DataSource = context.LoaiXe.ToList();
            cboLoaiXe.ValueMember = "ID";
            cboLoaiXe.DisplayMember = "TenLoai";
        }
        public void LayHangXeVaoComboBox()
        {
            cboHangXe.DataSource = context.HangXe.ToList();
            cboHangXe.ValueMember = "ID";
            cboHangXe.DisplayMember = "TenHangXe";
        }

        private void frmXeMay_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            LayLoaiXeVaoComboBox();
            LayHangXeVaoComboBox();
            dataGridView.AutoGenerateColumns = false;
            List<DanhSachXeMay> sp = new List<DanhSachXeMay>();
            sp = context.XeMay.Select(r => new DanhSachXeMay
            {
                ID = r.ID,
                LoaiXeID = r.LoaiXeID,
                TenLoaiXe = r.LoaiXe.TenLoai,
                HangXeID = r.HangXeID,
                TenHangXe = r.HangXe.TenHangXe,
                TenXe = r.TenXe,
                SoLuong = r.SoLuong,
                GiaBan = r.GiaBan,
                HinhAnh = r.HinhAnh,
                MoTa = r.MoTa
            }).ToList();
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = sp;
            cboLoaiXe.DataBindings.Clear();
            cboLoaiXe.DataBindings.Add("SelectedValue", bindingSource, "LoaiXeID", false, DataSourceUpdateMode.Never);
            cboHangXe.DataBindings.Clear();
            cboHangXe.DataBindings.Add("SelectedValue", bindingSource, "HangXeID", false, DataSourceUpdateMode.Never);
            txtTenXe.DataBindings.Clear();
            txtTenXe.DataBindings.Add("Text", bindingSource, "TenXe", false, DataSourceUpdateMode.Never);
            txtMoTa.DataBindings.Clear();
            txtMoTa.DataBindings.Add("Text", bindingSource, "MoTa", false, DataSourceUpdateMode.Never);
            numSoLuong.DataBindings.Clear();
            numSoLuong.DataBindings.Add("Value", bindingSource, "SoLuong", false, DataSourceUpdateMode.Never);
            numDonGia.DataBindings.Clear();
            numDonGia.DataBindings.Add("Value", bindingSource, "GiaBan", false, DataSourceUpdateMode.Never);
            // Tương tự đối với numDonGia
            picHinhAnh.DataBindings.Clear();
            Binding hinhAnh = new Binding("ImageLocation", bindingSource, "HinhAnh");
            hinhAnh.Format += (s, e) =>
            {
                if (e.Value != null)
                    e.Value = Path.Combine(imagesFolder, e.Value.ToString());
                else
                    e.Value = null;
            };
            picHinhAnh.DataBindings.Add(hinhAnh);
            dataGridView.DataSource = bindingSource;
        }

        private void dataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView.Columns[e.ColumnIndex].Name == "HinhAnh")
            {
                if (e.Value != null)
                {
                    string imagePath = Path.Combine(imagesFolder, e.Value.ToString());
                    if (File.Exists(imagePath))
                    {
                        Image image = Image.FromFile(Path.Combine(imagesFolder, e.Value.ToString()));
                        image = new Bitmap(image, 24, 24);

                        e.Value = image;
                    }
                    else
                    {
                        e.Value = null;
                    }
                }
                else
                {
                    e.Value = null;
                }

            }

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            cboLoaiXe.Text = "";
            cboHangXe.Text = "";
            txtTenXe.Clear();
            txtMoTa.Clear();
            numSoLuong.Value = 0;
            numDonGia.Value = 0;
            picHinhAnh.Image = null;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboLoaiXe.Text))
                MessageBox.Show("Vui lòng chọn loại xe.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(cboHangXe.Text))
                MessageBox.Show("Vui lòng chọn hãng xe.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(txtTenXe.Text))
                MessageBox.Show("Vui lòng nhập tên xe.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numSoLuong.Value <= 0)
                MessageBox.Show("Số lượng phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numDonGia.Value <= 0)
                MessageBox.Show("Đơn giá sản phẩm phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                if (xuLyThem)
                {
                    XeMay xm = new XeMay();
                    xm.SoLuong = (int)numSoLuong.Value;
                    xm.GiaBan = (int)numDonGia.Value;
                    xm.MoTa = txtMoTa.Text;
                    xm.TenXe = txtTenXe.Text;
                    xm.LoaiXeID = (int)cboLoaiXe.SelectedValue;
                    xm.HangXeID = (int)cboHangXe.SelectedValue;
                    context.XeMay.Add(xm);
                    context.SaveChanges();
                }
                else
                {
                    XeMay xm = context.XeMay.Find(id);
                    if (xm != null)
                    {
                        xm.SoLuong = (int)numSoLuong.Value;
                        xm.GiaBan = (int)numDonGia.Value;
                        xm.MoTa = txtMoTa.Text;
                        xm.TenXe = txtTenXe.Text;
                        xm.LoaiXeID = (int)cboLoaiXe.SelectedValue;
                        xm.HangXeID = (int)cboHangXe.SelectedValue;
                        context.SaveChanges();
                    }
                }
                frmXeMay_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận xóa xe " + txtTenXe.Text + "?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) ==
DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
                XeMay xm = context.XeMay.Find(id);
                if (xm != null)
                {
                    context.XeMay.Remove(xm);
                }
                context.SaveChanges();
                frmXeMay_Load(sender, e);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmXeMay_Load(sender, e);
        }

        private void btnDoiAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Cập nhật hình ảnh xe máy";
            openFileDialog.Filter = "Tập tin hình ảnh|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog.Multiselect = false;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string fileName = Path.GetFileNameWithoutExtension(openFileDialog.FileName);
                string ext = Path.GetExtension(openFileDialog.FileName);
                string fileSavePath = Path.Combine(imagesFolder, fileName.GenerateSlug() + ext);
                File.Copy(openFileDialog.FileName, fileSavePath, true);
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
                XeMay xm = context.XeMay.Find(id);
                xm.HinhAnh = fileName.GenerateSlug() + ext;
                context.XeMay.Update(xm);
                context.SaveChanges();
                frmXeMay_Load(sender, e);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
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
                    DataTable table = new DataTable();
                    using (XLWorkbook workbook = new XLWorkbook(openFileDialog.FileName))
                    {
                        IXLWorksheet worksheet = workbook.Worksheet(1);
                        bool firstRow = true;
                        string readRange = "1:1";
                        foreach (IXLRow row in worksheet.RowsUsed())
                        {
                            if (firstRow)
                            {
                                readRange = string.Format("{0}:{1}", 1, row.LastCellUsed().Address.ColumnNumber);
                                foreach (IXLCell cell in row.Cells(readRange))
                                    table.Columns.Add(cell.Value.ToString());
                                firstRow = false;
                            }
                            else
                            {
                                table.Rows.Add();
                                int cellIndex = 0;
                                foreach (IXLCell cell in row.Cells(readRange))
                                {
                                    table.Rows[table.Rows.Count - 1][cellIndex] = cell.Value.ToString();
                                    cellIndex++;
                                }
                            }
                        }

                        if (table.Rows.Count > 0)
                        {
                            foreach (DataRow r in table.Rows)
                            {
                                XeMay xm = new XeMay();
                                xm.TenXe = r["TenXe"].ToString();
                                xm.MoTa = r["MoTa"].ToString();
                                xm.SoLuong = int.Parse(r["SoLuong"].ToString());
                                xm.GiaBan = int.Parse(r["GiaBan"].ToString());
                                xm.LoaiXeID = int.Parse(r["LoaiXeID"].ToString());
                                xm.HangXeID = int.Parse(r["HangXeID"].ToString());
                                xm.HinhAnh = r["HinhAnh"].ToString(); // tên file ảnh nếu có
                                context.XeMay.Add(xm);
                            }
                            context.SaveChanges();

                            MessageBox.Show("Đã nhập thành công " + table.Rows.Count + " xe máy.",
                                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            frmXeMay_Load(sender, e);
                        }
                        if (firstRow)
                            MessageBox.Show("Tập tin Excel rỗng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu ra tập tin Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "XeMay_" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[8] {
                new DataColumn("ID", typeof(int)),
                new DataColumn("TenXe", typeof(string)),
                new DataColumn("MoTa", typeof(string)),
                new DataColumn("SoLuong", typeof(int)),
                new DataColumn("GiaBan", typeof(decimal)),
                new DataColumn("LoaiXeID", typeof(int)),
                new DataColumn("HangXeID", typeof(int)),
                new DataColumn("HinhAnh", typeof(string))
            });

                    var xeMay = context.XeMay.ToList();
                    if (xeMay != null)
                    {
                        foreach (var xm in xeMay)
                            table.Rows.Add(xm.ID, xm.TenXe, xm.MoTa, xm.SoLuong, xm.GiaBan,
                                           xm.LoaiXeID, xm.HangXeID, xm.HinhAnh);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "XeMay");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu xe máy ra tập tin Excel thành công.",
                                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }
    }
}
