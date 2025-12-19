using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using WEB_Project.Helpers;
using WEB_Project.Models;

namespace WEB_Project.Controllers
{
    public class AuthenticationController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            var pacijenti = XmlDataHelper.LoadData<Pacijent>("Pacijenti.xml");
            var lekari = XmlDataHelper.LoadData<Lekar>("Lekari.xml");
            var administratori = XmlDataHelper.LoadData<Administrator>("Administratori.xml");

            object user = pacijenti.FirstOrDefault(p => p.KorisnickoIme == username && p.Sifra == password);
            if (user != null)
            {
                Session["user"] = user;
                return RedirectToAction("Index", "Pacijent");
            }

            user = lekari.FirstOrDefault(l => l.KorisnickoIme == username && l.Sifra == password);
            if (user != null)
            {
                Session["user"] = user;
                return RedirectToAction("Index", "Lekar");
            }

            user = administratori.FirstOrDefault(a => a.KorisnickoIme == username && a.Sifra == password);
            if (user != null)
            {
                Session["user"] = user;
                return RedirectToAction("Index", "Administrator");
            }

            ViewBag.Message = $"User with credentials does not exist!";
            return View("Index");
        }

        public ActionResult Logout()
        {
            Session["user"] = null;
            return View("Index");
        }
    }
}
