using System;
using System.Collections.Generic;

namespace Test.ViewModels
{
    public class AppointmentDashboardViewModel
    {
        public int AppointmentId { get; set; }
        public string CustomerName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Status { get; set; }

        // Dữ liệu tổng hợp
        public List<string> ServiceNames { get; set; }
        public List<string> TechnicianNames { get; set; }

        public AppointmentDashboardViewModel()
        {
            ServiceNames = new List<string>();
            TechnicianNames = new List<string>();
        }
    }
}