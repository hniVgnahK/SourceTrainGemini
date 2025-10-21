using System;
using System.Data.Entity; // Cần cho Include và DbFunctions
using System.Linq;
using System.Security.Claims; // Cần để lấy ID
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using Test.Controllers;
using Test.Models;
using Test.ViewModels;

namespace Test.Areas.Staff.Controllers
{
    [Authorize(Roles = "Receptionist, Manager")] // Chỉ Lễ tân hoặc Quản lý mới vào được
    public class AppointmentController : BaseController
    {

        // Helper để lấy ID người dùng đã đăng nhập

        private void PopulateDropdownLists(AppointmentFormViewModel viewModel)
        {
            // Kiểm tra xem viewModel có Appointment không, nếu không thì lấy customer_id = 0
            int customerId = viewModel.Appointment?.customer_id ?? 0;

            viewModel.CustomerList = new SelectList(db.Customers, "id", "full_name", customerId);
            viewModel.ServiceList = new SelectList(db.Services, "id", "name");
            viewModel.TechnicianList = new SelectList(db.Users.Where(u => u.role == "Technician"), "id", "full_name");
            viewModel.ComboList = new SelectList(db.Combos, "id", "name");
        }

        private int GetCurrentUserId()
        {
            HttpCookie authCookie = Request.Cookies[FormsAuthentication.FormsCookieName];
            if (authCookie != null)
            {
                try
                {
                    // Giải mã "vé"
                    FormsAuthenticationTicket authTicket = FormsAuthentication.Decrypt(authCookie.Value);
                    if (authTicket != null && !authTicket.Expired)
                    {
                        // Lấy UserData đã lưu: "UserID|Role" (ví dụ "2|Receptionist")
                        string[] userData = authTicket.UserData.Split('|');

                        // Lấy phần tử đầu tiên (ID) và chuyển sang số
                        if (userData.Length >= 1 && int.TryParse(userData[0], out int userId))
                        {
                            return userId; // Đây là ID hợp lệ (ví dụ: 2)
                        }
                    }
                }
                catch
                {
                    // Lỗi giải mã cookie (cookie hỏng)
                    return -1;
                }
            }
            return -1; // Không tìm thấy cookie hoặc ID
        }

        // GET: Appointment (Dashboard hôm nay)
        public ActionResult Index()
        {
            DateTime today = DateTime.Today;

            var appointments = db.Appointments
                .Include(a => a.Customer)
                .Include(a => a.Appointment_Services.Select(s => s.Service))
                .Include(a => a.Appointment_Services.Select(s => s.Technician))
                .Include(a => a.Appointment_Combos.Select(c => c.Combo))
                .Where(a => DbFunctions.TruncateTime(a.start_time) == today)
                .OrderBy(a => a.start_time)
                .ToList(); // Lấy dữ liệu về

            // Chuyển đổi sang ViewModel
            var viewModel = appointments.Select(a => new AppointmentDashboardViewModel
            {
                AppointmentId = a.id,
                CustomerName = a.Customer.full_name,
                StartTime = a.start_time,
                EndTime = a.end_time,
                Status = a.status,
                // Lấy tên dịch vụ từ cả service lẻ và combo
                ServiceNames = a.Appointment_Services.Select(s => s.Service.name)
                                .Concat(a.Appointment_Combos.Select(c => c.Combo.name + " (Combo)"))
                                .ToList(),
                TechnicianNames = a.Appointment_Services.Select(s => s.Technician.full_name).Distinct().ToList()
            }).ToList();

            return View(viewModel); // Gửi List<AppointmentDashboardViewModel> sang View
        }

        // GET: Appointment/Details/5
        public ActionResult Details(int id)
        {
            // ... (Tải chi tiết lịch hẹn, tương tự như Edit GET)
            // ... (Bạn có thể dùng chung AppointmentFormViewModel)
            return View();
        }

        // GET: Appointment/Create
        public ActionResult Create(DateTime? start, DateTime? end)
        {
            var viewModel = new AppointmentFormViewModel
            {
                Appointment = new Appointment(),
                CustomerList = new SelectList(db.Customers, "id", "full_name"),
                ServiceList = new SelectList(db.Services, "id", "name"),
                TechnicianList = new SelectList(db.Users.Where(u => u.role == "Technician"), "id", "full_name"),
                ComboList = new SelectList(db.Combos, "id", "name")
            };

            // Gán thời gian nếu có
            if (start.HasValue) viewModel.Appointment.start_time = start.Value;
            if (end.HasValue) viewModel.Appointment.end_time = end.Value;

            // Trả về PartialView để tải vào Modal
            return PartialView("_AppointmentForm", viewModel);
        }

        // POST: Appointment/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AppointmentFormViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                int loggedInUserId = GetCurrentUserId();
                // ... (code xử lý lỗi loggedInUserId) ...

                viewModel.Appointment.created_at = DateTime.Now;
                viewModel.Appointment.updated_at = DateTime.Now;
                viewModel.Appointment.created_by_user_id = loggedInUserId;
                viewModel.Appointment.updated_by_user_id = loggedInUserId;

                // ... (Xử lý lưu Services/Combos) ...

                db.Appointments.Add(viewModel.Appointment);
                db.SaveChanges();

                return Json(new { success = true });
            }

            // --- THÊM PHẦN NÀY ĐỂ SỬA LỖI 500 ---
            // Nếu thất bại (lỗi validation), tải lại list
            PopulateDropdownLists(viewModel);
            // ------------------------------------

            return PartialView("_AppointmentForm", viewModel);
        }

        // GET: Appointment/Edit/5
        public ActionResult Edit(int id)
        {
            var appointment = db.Appointments.Find(id);
            if (appointment == null) return HttpNotFound();

            var viewModel = new AppointmentFormViewModel
            {
                Appointment = appointment,
                // Tải lại các SelectList
                CustomerList = new SelectList(db.Customers, "id", "full_name", appointment.customer_id),
                ServiceList = new SelectList(db.Services, "id", "name"),
                TechnicianList = new SelectList(db.Users.Where(u => u.role == "Technician"), "id", "full_name"),
                ComboList = new SelectList(db.Combos, "id", "name")

                // TODO: Tải các SelectedServiceIds/ComboIds...
            };

            // Trả về PartialView để tải vào Modal
            return PartialView("_AppointmentForm", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(AppointmentFormViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                int loggedInUserId = GetCurrentUserId();
                // ... (code xử lý lỗi loggedInUserId) ...

                var appointmentInDb = db.Appointments.Find(viewModel.Appointment.id);
                // ... (code cập nhật appointmentInDb) ...

                db.Entry(appointmentInDb).State = EntityState.Modified;
                db.SaveChanges();

                return Json(new { success = true });
            }

            // --- THÊM PHẦN NÀY ĐỂ SỬA LỖI 500 ---
            // Nếu thất bại (lỗi validation), tải lại list
            PopulateDropdownLists(viewModel);
            // ------------------------------------

            return PartialView("_AppointmentForm", viewModel);
        }

        // GET: Appointment/Cancel/5 (Chức năng Hủy lịch & Hoàn tiền)
        public ActionResult Cancel(int id)
        {
            var appointment = db.Appointments.Find(id);
            if (appointment == null) return HttpNotFound();

            // Gửi thông tin lịch hẹn sang View để xác nhận
            return View(appointment);
        }

        // POST: Appointment/Cancel/5
        [HttpPost, ActionName("Cancel")]
        [ValidateAntiForgeryToken]
        public ActionResult CancelConfirmed(int id)
        {
            int loggedInUserId = GetCurrentUserId(); // LẤY ID NGƯỜI ĐĂNG NHẬP

            var appointment = db.Appointments.Find(id);

            appointment.status = "Cancelled"; // Cập nhật trạng thái
            appointment.updated_at = DateTime.Now;
            appointment.updated_by_user_id = loggedInUserId;

            // Xử lý logic hoàn tiền (nếu có)
            if (appointment.deposit_status == "Deposited" && appointment.deposit_amount > 0)
            {
                appointment.deposit_status = "Refunded"; // Đổi trạng thái cọc
                appointment.refund_date = DateTime.Now;
                appointment.refund_processed_by_user_id = loggedInUserId; // Ghi nhận Lễ tân đã xử lý
            }

            db.Entry(appointment).State = EntityState.Modified;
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

        [AllowAnonymous] // Hoặc [Authorize]
        public JsonResult GetAppointmentsJson(DateTime start, DateTime end)
        {
            var appointments = db.Appointments
                .Include(a => a.Customer)
                .Where(a => a.start_time >= start && a.end_time <= end && a.status != "Cancelled")
                .ToList();

            var eventData = appointments.Select(a => new {
                id = a.id,
                title = a.Customer.full_name,
                start = a.start_time.ToString("s"), // Định dạng ISO 8601
                end = a.end_time.ToString("s")
                // (Bạn có thể thêm màu sắc ở đây)
                // color = (a.status == "Confirmed" ? "green" : "blue") 
            });

            return Json(eventData, JsonRequestBehavior.AllowGet);
        }
    }
}