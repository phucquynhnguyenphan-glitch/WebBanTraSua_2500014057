using System.Linq;
using System.Web.Mvc;
using WebBanTraSua_2500014057;
using WebBanTraSua_2500014057.Models;

namespace WebBanTraSua_2500014057.Controllers
{
    public class AccountController : Controller
    {
        private readonly Entities db = new Entities();

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string tenDangNhap, string matKhau)
        {
            var user = db.NguoiDung
                .FirstOrDefault(u => u.TenDangNhap == tenDangNhap && u.MatKhau == matKhau);

            if (user != null)
            {
                Session["MaND"] = user.MaND;
                Session["HoTen"] = user.HoTen;
                return RedirectToAction("Index", "SanPham");
            }

            ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu.";
            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}