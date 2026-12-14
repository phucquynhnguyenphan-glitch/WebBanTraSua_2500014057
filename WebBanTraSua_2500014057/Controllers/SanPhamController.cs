using System.Linq;
using System.Web.Mvc;
using WebBanTraSua_2500014057;
using WebBanTraSua_2500014057.Models;

namespace WebBanTraSua_2500014057.Controllers
{
    public class SanPhamController : Controller
    {
        private readonly Entities db = new Entities();
        public ActionResult Index()
        {
            if (Session["MaND"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var dsSanPham = db.SanPham
                .OrderBy(sp => sp.MaSP)
                .ToList();
            return View(dsSanPham);
        }

        public ActionResult ChiTiet(int? id)
        {
            if (Session["MaND"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (id == null) return RedirectToAction("Index");

            var sp = db.SanPham.FirstOrDefault(x => x.MaSP == id.Value);
            if (sp == null)
            {
                return HttpNotFound();
            }

            return View(sp);
        

        
        }
    }
}