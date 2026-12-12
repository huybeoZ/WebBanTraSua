using cuoiki.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using WebBanTraSua.Models;

namespace WebBanTraSua.Controllers
{
    public class ProductController : Controller
    {
        private Entities db = new Entities();

        // 1. Màn hình danh sách sản phẩm
        public ActionResult Index()
        {
            if (Session["User"] == null) return RedirectToAction("Login", "Account");
            var listSP = db.SanPhams.ToList(); // LINQ lấy danh sách
            return View(listSP);
        }

        // 2. Màn hình chi tiết sản phẩm
        public ActionResult Details(int id)
        {
            if (Session["User"] == null) return RedirectToAction("Login", "Account");
            var sp = db.SanPhams.FirstOrDefault(s => s.MaSP == id);
            if (sp == null) return HttpNotFound();
            return View(sp);
        }

        // Lấy giỏ hàng từ Session
        private List<CartItem> GetCart()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["Cart"] = cart;
            }
            return cart;
        }

        // Chức năng: Cho vào giỏ hàng
        public ActionResult AddToCart(int id)
        {
            var sp = db.SanPhams.FirstOrDefault(s => s.MaSP == id);
            if (sp != null)
            {
                var cart = GetCart();
                var item = cart.FirstOrDefault(c => c.MaSP == id);
                if (item != null)
                    item.SoLuong++;
                else
                    cart.Add(new CartItem { MaSP = sp.MaSP, TenSP = sp.TenSP, GiaTien = sp.GiaTien, SoLuong = 1 });
            }
            return RedirectToAction("Cart");
        }

        // 3. Màn hình giỏ hàng
        public ActionResult Cart()
        {
            if (Session["User"] == null) return RedirectToAction("Login", "Account");
            var cart = GetCart();
            ViewBag.TongTien = cart.Sum(c => c.ThanhTien);
            return View(cart);
        }

        // Chức năng: Gỡ bỏ từng sản phẩm ra khỏi giỏ hàng
        public ActionResult RemoveFromCart(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.MaSP == id);
            if (item != null) cart.Remove(item);
            return RedirectToAction("Cart");
        }

        // Chức năng: Thanh toán & lưu xuống SQL Server
        [HttpPost]
        public ActionResult Checkout()
        {
            var user = Session["User"] as TaiKhoan;
            var cart = GetCart();
            if (user == null || !cart.Any()) return RedirectToAction("Index");

            // Tạo hóa đơn mới
            HoaDon hd = new HoaDon
            {
                Username = user.Username,
                NgayLap = DateTime.Now,
                TongTien = cart.Sum(c => c.ThanhTien)
            };
            db.HoaDons.Add(hd);
            db.SaveChanges(); // Lưu để lấy MaHD tự tăng

            // Lưu chi tiết hóa đơn
            foreach (var item in cart)
            {
                ChiTietHoaDon ct = new ChiTietHoaDon
                {
                    MaHD = hd.MaHD,
                    MaSP = item.MaSP,
                    SoLuong = item.SoLuong,
                    DonGia = item.GiaTien
                };
                db.ChiTietHoaDons.Add(ct);
            }
            db.SaveChanges();

            // Xóa giỏ hàng hiện tại và chuyển sang màn hình Hóa đơn
            Session["Cart"] = null;
            return RedirectToAction("Invoice", new { id = hd.MaHD });
        }

        // 4. Màn hình hóa đơn (sau khi thanh toán)
        public ActionResult Invoice(int id)
        {
            var hd = db.HoaDons.FirstOrDefault(h => h.MaHD == id);
            if (hd == null) return HttpNotFound();
            return View(hd);
        }
    }
}