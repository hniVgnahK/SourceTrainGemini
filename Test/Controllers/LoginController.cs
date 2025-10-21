using System;
using System.Data.Entity;
using System.Linq;
using System.Web; // Cần cho HttpCookie
using System.Web.Mvc;
using System.Web.Security; // Cần cho FormsAuthentication
using Test.Models;

namespace Test.Controllers
{
    public class LoginController : Controller
    {
        private Model1 db = new Model1();

        // GET: Login
        [AllowAnonymous] // Cho phép truy cập ngay cả khi chưa đăng nhập
        public ActionResult Index()
        {
            // Nếu đã đăng nhập rồi thì chuyển hướng
            if (User.Identity.IsAuthenticated)
            {
                // Bạn có thể thêm logic điều hướng theo role ở đây nếu muốn
                // Ví dụ: return RedirectToAction("Index", "AdminHome", new { area = "Admin" });
            }
            return View();
        }

        [HttpPost]
        [AllowAnonymous] // Cho phép truy cập ngay cả khi chưa đăng nhập
        [ValidateAntiForgeryToken] // Thêm bảo mật chống CSRF
        public ActionResult CheckAccount(User model, bool rememberMe = false, string returnUrl = "")
        {
            // BỎ KIỂM TRA ModelState.IsValid TẠI ĐÂY
            // Vì form đăng nhập chỉ gửi 2 trường,
            // ModelState.IsValid sẽ luôn là false do model User yêu cầu nhiều trường hơn.

            // Tìm user theo username
            var user = db.Users.FirstOrDefault(u =>
                    u.username == model.username &&
                    u.is_active == true); // Chỉ tìm user đang hoạt động

            // Giả sử model.password_hash là mật khẩu thô được gửi từ form
            if (user != null && user.password_hash == model.password_hash) // TODO: sau này nên hash password
            {
                // --- PHẦN CHỈNH SỬA QUAN TRỌNG NHẤT ---
                // Chúng ta cần lưu ID và Role vào cookie
                // để Global.asax.cs có thể đọc và phân quyền.
                string userData = user.id + "|" + user.role;

                FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
                    1,                          // Version
                    user.username,              // Tên user
                    DateTime.Now,               // Ngày tạo
                    DateTime.Now.AddHours(8),   // Thời gian hết hạn
                    rememberMe,                 // Ghi nhớ ?
                    userData                    // Dữ liệu quan trọng: "UserID|Role"
                );

                // Mã hóa ticket
                string encryptedTicket = FormsAuthentication.Encrypt(ticket);

                // Tạo cookie
                HttpCookie authCookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket);

                // Nếu người dùng chọn "rememberMe", cookie sẽ tồn tại lâu dài
                if (rememberMe)
                {
                    authCookie.Expires = ticket.Expiration;
                }

                // Thêm cookie vào response
                Response.Cookies.Add(authCookie);
                // --- KẾT THÚC PHẦN CHỈNH SỬA ---

                // Xử lý returnUrl (chuyển hướng về trang trước đó nếu có)
                if (Url.IsLocalUrl(returnUrl) && returnUrl.Length > 1 && returnUrl.StartsWith("/")
                    && !returnUrl.StartsWith("//") && !returnUrl.StartsWith("/\\"))
                {
                    return Redirect(returnUrl);
                }

                // Điều hướng theo role (giữ nguyên logic của bạn)
                if (user.role == "Manager")
                {
                    return RedirectToAction("Index", "AdminHome", new { area = "Admin" });
                }
                else if (user.role == "Technician" || user.role == "Receptionist")
                {
                    // Chuyển hướng đến trang Lịch hẹn của Lễ tân (theo yêu cầu trước)
                    return RedirectToAction("Index", "Appointment", new { area = "Staff" });
                    // Hoặc giữ code cũ của bạn:
                    // return RedirectToAction("Index", "Test", new { area = "Staff" });
                }

                // Default
                return RedirectToAction("Index", "Home");
            }

            // Sai tài khoản/mật khẩu
            ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
            // Trả về model để giữ lại username đã nhập
            return View("Index", model);
        }

        // --- THÊM ACTION LOGOUT ---
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut(); // Xóa cookie xác thực
            return RedirectToAction("Index", "Login"); // Chuyển về trang đăng nhập
        }

        // Thêm Dispose để giải phóng DbContext
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}