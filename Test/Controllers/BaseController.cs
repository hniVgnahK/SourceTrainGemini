using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using Test.Models; // Namespace model của bạn

namespace Test.Controllers
{
    // Tất cả Controller khác sẽ kế thừa từ đây
    public abstract class BaseController : Controller
    {
        protected Model1 db = new Model1();
        private User _currentUser;

        // Một thuộc tính tiện ích để lấy thông tin User đang đăng nhập
        protected User CurrentUser
        {
            get
            {
                if (_currentUser == null && User.Identity.IsAuthenticated)
                {
                    // Giải mã ticket để lấy ID
                    HttpCookie authCookie = Request.Cookies[FormsAuthentication.FormsCookieName];
                    if (authCookie != null)
                    {
                        try
                        {
                            FormsAuthenticationTicket authTicket = FormsAuthentication.Decrypt(authCookie.Value);
                            if (authTicket != null && !authTicket.Expired)
                            {
                                string[] userData = authTicket.UserData.Split('|');
                                if (userData.Length >= 1 && int.TryParse(userData[0], out int userId))
                                {
                                    // Truy vấn CSDL một lần và lưu lại
                                    _currentUser = db.Users.Find(userId);
                                }
                            }
                        }
                        catch
                        {
                            // Bỏ qua nếu cookie hỏng
                        }
                    }
                }
                return _currentUser;
            }
        }

        // Ghi đè phương thức Dispose để giải phóng DbContext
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