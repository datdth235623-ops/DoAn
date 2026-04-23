using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace QuanLyBanXeMay.Data
{
    public class XeMay
    {
        public int ID { get; set; }

        public int HangXeID { get; set; }

        public int LoaiXeID { get; set; }

        public string TenXe { get; set; }

        public int GiaBan { get; set; }

        public int SoLuong { get; set; }

        public string? HinhAnh { get; set; }

        public string? MoTa { get; set; }
        public virtual ObservableCollectionListSource<HoaDon_ChiTiet> HoaDon_ChiTiet { get; } = new();
        public virtual LoaiXe LoaiXe { get; set; } = null!;
        public virtual HangXe HangXe { get; set; } = null!;
        
    }
    [NotMapped]
    public class DanhSachXeMay
    {
        public int ID { get; set; }

        public int HangXeID { get; set; }
        public string TenHangXe { get; set; }

        public int LoaiXeID { get; set; }
        public string TenLoaiXe { get; set; }

        public string TenXe { get; set; }

        public int GiaBan { get; set; }

        public int SoLuong { get; set; }

        public string? HinhAnh { get; set; }

        public string? MoTa { get; set; }

    }
}
