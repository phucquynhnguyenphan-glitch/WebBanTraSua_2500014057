using System.Linq;
using System.Web.Mvc;
using WebBanTraSua_2500014057;
using WebBanTraSua_2500014057.Models;

namespace WebBanTraSua_2500014057.Controllers
{
    public class HoaDonController : Controller
    {
        private readonly Entities db = new Entities();

        public ActionResult ChiTiet(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("Index", "SanPham");
            }

            var hd = db.HoaDon.FirstOrDefault(x => x.MaHD == id.Value);
            if (hd == null)
            {
                return HttpNotFound();
            }

            var chiTiet = (from ct in db.ChiTietHoaDon
                           join sp in db.SanPham on ct.MaSP equals sp.MaSP
                           where ct.MaHD == hd.MaHD
                           select new GioHangItem
                           {
                               MaSP = sp.MaSP,
                               TenSP = sp.TenSP,
                               GiaTien = ct.DonGia,
                               SoLuong = ct.SoLuong
                           }).ToList();

            var vm = new HoaDonViewModel
            {
                MaHD = hd.MaHD,
                NgayLap = hd.NgayLap,
                ChiTiet = chiTiet,
                TongTien = hd.TongTien
            };

            return View(vm);
        }
    }
}