using Microsoft.AspNetCore.Mvc;

namespace DoctorAppointment.Controllers
{
    public class DoctorController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
