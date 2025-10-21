using System.Web.Mvc;

namespace Test.Areas.Staff
{
    public class StaffAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "Staff";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "Staff_Receptionist",
                "Staff/Receptionist/{action}/{id}",
                new { controller = "Appointment", action = "Index", id = UrlParameter.Optional }
            );

            context.MapRoute(
                "Staff_default",
                "Staff/{controller}/{action}/{id}",
                new { controller = "Test", action = "Index", id = UrlParameter.Optional }
            );
            
        }
    }
}