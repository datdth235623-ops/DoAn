using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace QuanLyBanXeMay.Data
{
    public class HangXe
    {
        public int ID { get; set; }

        public string TenHangXe { get; set; }

        public virtual ObservableCollectionListSource<XeMay> XeMay { get; } = new();
    }
}
