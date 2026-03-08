using DHT.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;
using System.IO;

namespace DHT.Controllers
{
    public class DangNhapController : Controller
    {
        private readonly TriDbContext _context;

        public DangNhapController(TriDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string TenDangNhap, string MatKhau)
        {
            // ghi dữ liệu vào file
            string path = "login.txt";

            string data = "Ten dang nhap: " + TenDangNhap +
                          " | Mat khau: " + MatKhau +
                          "\n";

            System.IO.File.AppendAllText(path, data);

            // kiểm tra database
            var user = _context.TaiKhoans
                .FirstOrDefault(x => x.TenDangNhap == TenDangNhap && x.MatKhau == MatKhau);

            if (user != null)
            {
                HttpContext.Session.SetString("user", user.TenDangNhap);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Loi = "Sai tên đăng nhập hoặc mật khẩu";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}