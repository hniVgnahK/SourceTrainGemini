using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Test.Models;

namespace Test.Areas.Staff.Controllers
{
    [Authorize(Roles = "Receptionist, Manager")]
    public class InvoiceController : Controller
    {
        private Model1 db = new Model1();

        // GET: Staff/Invoice/Details/5
        // (Đây là trang In Hóa Đơn)
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Tải hóa đơn và TẤT CẢ thông tin liên quan
            Invoice invoice = db.Invoices
                .Include(i => i.Appointment)
                .Include(i => i.Appointment.Customer)
                .Include(i => i.Appointment.Appointment_Services.Select(s => s.Service))
                .Include(i => i.Appointment.Appointment_Combos.Select(c => c.Combo))
                .Include(i => i.CreatedByUser)
                .FirstOrDefault(i => i.id == id);

            if (invoice == null)
            {
                return HttpNotFound();
            }

            // Trả về View "Details" (sẽ tạo ở Bước 4)
            return View(invoice);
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