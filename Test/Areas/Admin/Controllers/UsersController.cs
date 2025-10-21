using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using Test.Controllers;
using Test.Models;

namespace Test.Areas.Admin.Controllers
{
    [Authorize(Roles = "Manager")] // Chỉ Manager mới được vào
    public class UsersController : BaseController
    {
        private Model1 db = new Model1();

        // Hàm helper để lấy ID Manager đang đăng nhập
        private int GetCurrentManagerId()
        {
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
                            return userId;
                        }
                    }
                }
                catch { return -1; }
            }
            return -1;
        }

        // Hàm helper tạo danh sách Role
        private SelectList GetRoleList(string selectedRole = "")
        {
            var roles = new List<SelectListItem>
            {
                new SelectListItem { Value = "Manager", Text = "Quản lý" },
                new SelectListItem { Value = "Receptionist", Text = "Lễ tân" },
                new SelectListItem { Value = "Technician", Text = "Kỹ thuật viên" }
            };

            if (string.IsNullOrEmpty(selectedRole))
            {
                return new SelectList(roles, "Value", "Text");
            }
            else
            {
                return new SelectList(roles, "Value", "Text", selectedRole);
            }
        }


        // GET: Admin/Users (Hiển thị danh sách nhân viên)
        public ActionResult Index()
        {
            var users = db.Users.Where(u => u.is_active == true).ToList();
            return View(users);
        }

        // GET: Admin/Users/Details/5 (Xem chi tiết)
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            User user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }
            return View(user);
        }

        // GET: Admin/Users/Create
        public ActionResult Create()
        {
            ViewBag.RoleList = GetRoleList();
            return View();
        }

        // POST: Admin/Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "full_name,role,username,password_hash,hourly_rate")] User user)
        {
            if (ModelState.IsValid)
            {
                int managerId = GetCurrentManagerId();

                // TODO: BẠN PHẢI HASH MẬT KHẨU Ở ĐÂY
                // Tạm thời lưu text (KHÔNG AN TOÀN)
                // user.password_hash = YourPasswordHashingFunction(user.password_hash);

                user.created_at = DateTime.Now;
                user.updated_at = DateTime.Now;
                user.created_by_user_id = managerId;
                user.updated_by_user_id = managerId;

                db.Users.Add(user);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.RoleList = GetRoleList(user.role);
            return View(user);
        }

        // GET: Admin/Users/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            User user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }
            ViewBag.RoleList = GetRoleList(user.role);
            return View(user);
        }

        // POST: Admin/Users/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(User user)
        {
            // Chỉ cập nhật các trường được phép
            if (ModelState.IsValid)
            {
                var userInDb = db.Users.Find(user.id);
                if (userInDb == null) return HttpNotFound();

                userInDb.full_name = user.full_name;
                userInDb.username = user.username;
                userInDb.role = user.role;
                userInDb.hourly_rate = user.hourly_rate;

                // Nếu mật khẩu được nhập (không rỗng), thì mới cập nhật
                if (!string.IsNullOrWhiteSpace(user.password_hash))
                {
                    // TODO: HASH MẬT KHẨU MỚI
                    userInDb.password_hash = user.password_hash;
                }

                userInDb.updated_at = DateTime.Now;
                userInDb.updated_by_user_id = GetCurrentManagerId();

                db.Entry(userInDb).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.RoleList = GetRoleList(user.role);
            return View(user);
        }

        // GET: Admin/Users/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            User user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }
            return View(user);
        }

        // POST: Admin/Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            User user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }

            // THAY VÌ XÓA CỨNG:
            // db.Users.Remove(user);

            // HÃY "XÓA MỀM":
            user.is_active = false; // Đánh dấu là đã xóa (ẩn)
            user.updated_at = DateTime.Now;
            user.updated_by_user_id = GetCurrentManagerId(); // Ghi nhận ai đã xóa

            db.Entry(user).State = EntityState.Modified;
            db.SaveChanges();

            return RedirectToAction("Index");
        }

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