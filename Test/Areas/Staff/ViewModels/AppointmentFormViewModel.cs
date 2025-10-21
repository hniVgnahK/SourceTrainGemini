using System.Collections.Generic;
using System.Web.Mvc;
using Test.Models;

namespace Test.ViewModels
{
    public class AppointmentFormViewModel
    {
        public Appointment Appointment { get; set; }

        // Dùng để chọn dịch vụ và KTV
        public List<int> SelectedServiceIds { get; set; }
        public List<int> SelectedTechnicianIds { get; set; } // Tương ứng với SelectedServiceIds
        public List<int> SelectedComboIds { get; set; }

        // Dùng để đổ dữ liệu cho Dropdown
        public SelectList CustomerList { get; set; }
        public SelectList ServiceList { get; set; }
        public SelectList TechnicianList { get; set; } // Sẽ được lọc bằng JavaScript
        public SelectList ComboList { get; set; }
    }
}