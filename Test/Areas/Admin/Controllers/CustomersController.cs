using System;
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
    public class CustomersController : BaseController
    {

        // Hàm helper lấy ID Manager (tương tự UsersController)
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

        // Hàm helper để tải danh sách Hạng thành viên
        private void PopulateMembershipTiersDropDownList(object selectedTier = null)
        {
            var tiersQuery = from t in db.Membership_Tiers
                             orderby t.name
                             select t;
            ViewBag.MembershipTierId = new SelectList(tiersQuery, "id", "name", selectedTier);
        }


        // GET: Admin/Customers (Danh sách Khách hàng)
        public ActionResult Index()
        {
            // Tải kèm thông tin Hạng thành viên để hiển thị tên
            var customers = db.Customers.Include(c => c.Membership_Tiers);
            return View(customers.ToList());
        }

        // GET: Admin/Customers/Details/5 (Chi tiết Khách hàng)
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Customer customer = db.Customers.Include(c => c.Membership_Tiers).FirstOrDefault(c => c.id == id);
            if (customer == null)
            {
                return HttpNotFound();
            }
            return View(customer);
        }

        // GET: Admin/Customers/Create (Form Thêm mới)
        public ActionResult Create()
        {
            PopulateMembershipTiersDropDownList(); // Chuẩn bị dropdown
            return View();
        }

        // POST: Admin/Customers/Create (Lưu Khách hàng mới)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "full_name,phone_number,email,notes,membership_tier_id")] Customer customer)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int managerId = GetCurrentManagerId();
                    customer.total_spend = 0; // Khách mới mặc định là 0
                    customer.created_at = DateTime.Now;
                    customer.updated_at = DateTime.Now;
                    customer.created_by_user_id = managerId;
                    customer.updated_by_user_id = managerId;

                    db.Customers.Add(customer);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            catch (System.Data.DataException /* dex */)
            {
                //Log the error (uncomment dex variable name and add a line here to write a log.
                ModelState.AddModelError("", "Không thể lưu thay đổi. Hãy thử lại, nếu lỗi tiếp diễn hãy liên hệ quản trị viên.");
            }

            PopulateMembershipTiersDropDownList(customer.membership_tier_id);
            return View(customer);
        }

        // GET: Admin/Customers/Edit/5 (Form Chỉnh sửa)
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Customer customer = db.Customers.Find(id);
            if (customer == null)
            {
                return HttpNotFound();
            }
            PopulateMembershipTiersDropDownList(customer.membership_tier_id);
            return View(customer);
        }

        // POST: Admin/Customers/Edit/5 (Lưu Chỉnh sửa)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Customer customer)
        {
            if (ModelState.IsValid)
            {
                var customerInDb = db.Customers.Find(customer.id);
                if (customerInDb == null) return HttpNotFound();

                customerInDb.full_name = customer.full_name;
                customerInDb.phone_number = customer.phone_number;
                customerInDb.email = customer.email;
                customerInDb.notes = customer.notes;
                customerInDb.membership_tier_id = customer.membership_tier_id;
                // Không cho sửa total_spend ở đây, nó nên được cập nhật tự động khi thanh toán
                
                customerInDb.updated_at = DateTime.Now;
                customerInDb.updated_by_user_id = GetCurrentManagerId();

                db.Entry(customerInDb).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            PopulateMembershipTiersDropDownList(customer.membership_tier_id);
            return View(customer);
        }

        // GET: Admin/Customers/Delete/5 (Trang Xác nhận Xóa)
        public ActionResult Delete(int? id, bool? saveChangesError=false)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
             if (saveChangesError.GetValueOrDefault())
            {
                ViewBag.ErrorMessage = "Xóa thất bại. Hãy thử lại, nếu lỗi tiếp diễn hãy liên hệ quản trị viên.";
            }
            Customer customer = db.Customers.Find(id);
            if (customer == null)
            {
                return HttpNotFound();
            }
            return View(customer);
        }

        // POST: Admin/Customers/Delete/5 (Thực hiện Xóa)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                Customer customer = db.Customers.Find(id);
                db.Customers.Remove(customer);
                db.SaveChanges();
            }
            catch (System.Data.DataException/* dex */)
            {
                //Log the error (uncomment dex variable name and add a line here to write a log.
                return RedirectToAction("Delete", new { id = id, saveChangesError = true });
            }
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