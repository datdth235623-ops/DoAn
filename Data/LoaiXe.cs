using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace QuanLyBanXeMay.Data
{
    public class LoaiXe
    {
        public int ID { get; set; }

        public string TenLoai { get; set; }

        public virtual ObservableCollectionListSource<XeMay> XeMay { get; } = new();
    }
}
