using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;

namespace Test
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        // --- SAO CHÉP VÀ DÁN PHƯƠNG THỨC NÀY VÀO ---
        protected void Application_PostAuthenticateRequest(Object sender, EventArgs e)
        {
            HttpCookie authCookie = Request.Cookies[FormsAuthentication.FormsCookieName];
            if (authCookie != null)
            {
                try
                {
                    FormsAuthenticationTicket authTicket = FormsAuthentication.Decrypt(authCookie.Value);
                    if (authTicket != null && !authTicket.Expired)
                    {
                        // Lấy UserData mà chúng ta đã lưu ở LoginController
                        // Nó có dạng: "UserID|Role" (ví dụ: "2|Receptionist")
                        string[] userData = authTicket.UserData.Split('|');

                        // Kiểm tra xem có đủ 2 phần không
                        if (userData.Length >= 2)
                        {
                            string userId = userData[0];
                            string userRole = userData[1];

                            // Tạo một Principal tùy chỉnh
                            var identity = new GenericIdentity(authTicket.Name);

                            // Gán danh sách Role (chỉ có 1 role trong trường hợp này)
                            var principal = new GenericPrincipal(identity, new string[] { userRole });

                            // Gán principal cho User hiện tại
                            HttpContext.Current.User = principal;
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log lỗi (nếu có)
                    // Hoặc đơn giản là bỏ qua nếu cookie bị hỏng
                }
            }
        }
    }
}
