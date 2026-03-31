using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class HomeController : Controller
    {
        ReservationRepository repository = ReservationRepository.Current;
        public IActionResult Index()
        {
            return View(repository.GetAll());
        }

        public IActionResult Add(Reservation item)
        {
            if (ModelState.IsValid)
            {
                repository.Add(item);
                return RedirectToAction("Index");
            }
            else return View("Index");
        }

        public ActionResult Update(Reservation item)
        {
            if (ModelState.IsValid && repository.Update(item))
                return RedirectToAction("Index");
            else return View("Index");
        }

        public ActionResult Remove(int id)
        {
            repository.Remove(id);
            return RedirectToAction("Index");
        }

        public ActionResult SecondPage()
        {
            ViewBag.Info = TempData["Info"];
            ViewBag.Timezone = TempData["Timezone"];
            return View(new TimezoneModel());
        }

        public ActionResult ThirdLR()
        {
            ViewBag.StreamUrl = TempData["StreamUrl"];
            return View();
        }

        public ActionResult GetStream(string streamURL)
        {
            if (!string.IsNullOrEmpty(streamURL))
            {
                TempData["StreamUrl"] = streamURL;
                return RedirectToAction("ThirdLR");
            }
            else return View("ThirdLR");
        }

        public ActionResult TimeZone(TimezoneModel timezoneModel)
        {
            if (ModelState.IsValid)
            {
                TempData["Info"] = timezoneModel.GetTimezoneInfo();
                TempData["Timezone"] = timezoneModel.SelectedTimezone;
                return RedirectToAction("SecondPage");
                
            }
            else return View("SecondPage");
        }
    }
}
