using System;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using Test.Models; // Namespace model của bạn

namespace Test.Areas.Staff.Controllers
{
    [Authorize(Roles = "Receptionist, Manager")]
    public class CheckOutController : Controller
    {
        private Model1 db = new Model1();

        // Hàm lấy ID Lễ tân (Giống hệt AppointmentController)
        private int GetCurrentUserId()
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

        // --- HÀM CHÍNH: HIỂN THỊ DANH SÁCH ---
        // GET: Staff/CheckOut
        public ActionResult Index()
        {
            DateTime today = DateTime.Today;

            // Lấy tất cả lịch hẹn CỦA HÔM NAY 
            // thuộc 3 trạng thái: Sắp tới, Đang làm, Đã xong
            var statuses = new[] { "Confirmed", "CheckedIn", "Completed" };

            var appointments = db.Appointments
                .Include(a => a.Customer)
                .Include(a => a.Appointment_Services.Select(s => s.Service))
                .Include(a => a.Appointment_Services.Select(s => s.Technician))
                .Include(a => a.Appointment_Combos.Select(c => c.Combo))
                .Include(a => a.Invoices) // Tải Invoice để biết đã có hóa đơn chưa
                .Where(a => DbFunctions.TruncateTime(a.start_time) == today &&
                            statuses.Contains(a.status))
                .OrderBy(a => a.start_time)
                .ToList();

            return View(appointments); // Gửi List<Appointment> sang View
        }

        // --- HÀNH ĐỘNG CHECK-IN ---
        // POST: Staff/CheckOut/CheckIn/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CheckIn(int id)
        {
            var appointment = db.Appointments.Find(id);
            if (appointment != null && appointment.status == "Confirmed")
            {
                appointment.actual_check_in_time = DateTime.Now;
                appointment.status = "CheckedIn"; // Cập nhật trạng thái
                appointment.updated_at = DateTime.Now;
                appointment.updated_by_user_id = GetCurrentUserId();

                db.Entry(appointment).State = EntityState.Modified;
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // --- HÀNH ĐỘNG CHECK-OUT (TẠO HÓA ĐƠN) ---
        // POST: Staff/CheckOut/CheckOut/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CheckOut(int id)
        {
            var appointment = db.Appointments.Find(id);
            if (appointment != null && appointment.status == "CheckedIn")
            {
                int loggedInUserId = GetCurrentUserId();

                // 1. Cập nhật trạng thái Lịch hẹn
                appointment.actual_check_out_time = DateTime.Now;
                appointment.status = "Completed"; // Cập nhật trạng thái
                appointment.updated_at = DateTime.Now;
                appointment.updated_by_user_id = loggedInUserId;

                // 2. TỰ ĐỘNG TẠO HÓA ĐƠN
                GenerateInvoice(appointment, loggedInUserId);

                db.Entry(appointment).State = EntityState.Modified;
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // --- HÀM HỖ TRỢ TẠO HÓA ĐƠN ---
        private void GenerateInvoice(Appointment appointment, int createdById)
        {
            // Kiểm tra xem hóa đơn đã tồn tại chưa
            bool invoiceExists = db.Invoices.Any(i => i.appointment_id == appointment.id);
            if (invoiceExists)
            {
                return; // Không tạo nếu đã có
            }

            // Tải lại các dịch vụ và combo để tính tiền
            var appServices = db.Appointment_Services
                .Where(s => s.appointment_id == appointment.id).ToList();
            var appCombos = db.Appointment_Combos
                .Where(c => c.appointment_id == appointment.id).ToList();

            // Tính toán
            decimal subtotal = appServices.Sum(s => s.price_at_booking) +
                               appCombos.Sum(c => c.price_at_booking);

            decimal discount = 0; // TODO: Thêm logic khuyến mãi nếu cần
            decimal deposit = appointment.deposit_status == "Deposited" ? (appointment.deposit_amount ?? 0) : 0;
            decimal total = subtotal - discount - deposit;

            // Tạo Hóa đơn mới
            var newInvoice = new Invoice
            {
                appointment_id = appointment.id,
                subtotal = subtotal,
                discount_amount = discount,
                applied_promotion_id = null, // TODO: Thêm logic
                deposit_applied_amount = deposit,
                total_amount = total,
                tip_amount = 0,
                payment_method = null, // Sẽ cập nhật khi thanh toán
                status = "Unpaid",
                created_at = DateTime.Now,
                updated_at = DateTime.Now,
                created_by_user_id = createdById,
                updated_by_user_id = createdById
            };

            db.Invoices.Add(newInvoice);
            // db.SaveChanges() sẽ được gọi ở hàm CheckOut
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