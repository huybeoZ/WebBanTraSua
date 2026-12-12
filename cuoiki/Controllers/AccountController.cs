using cuoiki.Models;
using System.Linq;
using System.Web.Mvc;
using WebBanTraSua.Models;

namespace WebBanTraSua.Controllers
{
    public class AccountController : Controller
    {
        private Entities db = new Entities(); // Lưu ý: Kiểm tra tên Entities trong file Model.Context.cs

        // GET: /Account/Login
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            // Sử dụng LINQ kiểm tra đăng nhập
            var user = db.TaiKhoans.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user != null)
            {
                Session["User"] = user;
                return RedirectToAction("Index", "Product");
            }
            ViewBag.Error = "Sai tài khoản hoặc mật khẩu!";
            return View();
        }

        public ActionResult Logout()
        {
            Session["User"] = null;
            return RedirectToAction("Login");
        }
    }
}