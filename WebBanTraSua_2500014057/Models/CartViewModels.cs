using System;
using System.Collections.Generic;

namespace WebBanTraSua_2500014057.Models
{
    public class GioHangItem
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public decimal GiaTien { get; set; }
        public int SoLuong { get; set; }
        public decimal ThanhTien
        {
            get { return GiaTien * SoLuong; }
        }
    }

    public class HoaDonViewModel
    {
        public int MaHD { get; set; }
        public DateTime NgayLap { get; set; }
        public List<GioHangItem> ChiTiet { get; set; }
        public decimal TongTien { get; set; }
    }
}