using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using WebBanTraSua_2500014057;
using WebBanTraSua_2500014057.Models;

namespace WebBanTraSua_2500014057.Controllers
{
    public class GioHangController : Controller
    {
        private readonly Entities db = new Entities();
        private const string CartSessionKey = "GioHangTraSua";

        private List<GioHangItem> LayGioHang()
        {
            var cart = Session[CartSessionKey] as List<GioHangItem>;
            if (cart == null)
            {
                cart = new List<GioHangItem>();
                Session[CartSessionKey] = cart;
            }
            return cart;
        }

        public ActionResult Index()
        {
            var cart = LayGioHang();
            ViewBag.TongTien = cart.Sum(x => x.ThanhTien);
            return View(cart);
        }

        public ActionResult Them(int id)
        {
            var sp = db.SanPham.FirstOrDefault(x => x.MaSP == id);
            if (sp != null)
            {
                var cart = LayGioHang();
                var item = cart.FirstOrDefault(x => x.MaSP == id);
                if (item != null)
                {
                    item.SoLuong++;
                }
                else
                {
                    cart.Add(new GioHangItem
                    {
                        MaSP = sp.MaSP,
                        TenSP = sp.TenSP,
                        GiaTien = sp.GiaTien,
                        SoLuong = 1
                    });
                }
            }
            return RedirectToAction("Index");
        }

        public ActionResult Xoa(int id)
        {
            var cart = LayGioHang();
            var item = cart.FirstOrDefault(x => x.MaSP == id);
            if (item != null)
            {
                cart.Remove(item);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult ThanhToan()
        {
            var cart = LayGioHang();
            if (cart.Count == 0)
            {
                return RedirectToAction("Index");
            }

            var hoaDon = new HoaDon
            {
                MaND = Session["MaND"] as int?,
                NgayLap = DateTime.Now,
                TongTien = cart.Sum(x => x.ThanhTien)
            };
            db.HoaDon.Add(hoaDon);
            db.SaveChanges();

            foreach (var item in cart)
            {
                db.ChiTietHoaDon.Add(new ChiTietHoaDon
                {
                    MaHD = hoaDon.MaHD,
                    MaSP = item.MaSP,
                    SoLuong = item.SoLuong,
                    DonGia = item.GiaTien
                });
            }
            db.SaveChanges();

            Session[CartSessionKey] = new List<GioHangItem>();
            return RedirectToAction("ChiTiet", "HoaDon", new { id = hoaDon.MaHD });
        }
    }
}