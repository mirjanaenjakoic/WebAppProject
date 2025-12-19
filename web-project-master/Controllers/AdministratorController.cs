using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using WEB_Project.Helpers;
using WEB_Project.Models;

namespace WEB_Project.Controllers
{
    public class AdministratorController : Controller
    {
        private List<Pacijent> Pacijenti
        {
            get => (List<Pacijent>)HttpContext.Application["Pacijenti"];
            set
            {
                HttpContext.Application["Pacijenti"] = value;
                XmlDataHelper.SaveData(value, "Pacijenti.xml");
            }
        }

        public ActionResult Index()
        {
            return View(Pacijenti);
        }

        [HttpPost]
        public ActionResult KreirajPacijenta(Pacijent noviPacijent)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Message = "Uneti podaci nisu ispravni.";
                return View("Index", Pacijenti);
            }

            if (Pacijenti.Any(p => p.KorisnickoIme == noviPacijent.KorisnickoIme || p.JMBG == noviPacijent.JMBG || p.Email == noviPacijent.Email))
            {
                ViewBag.Message = "Pacijent sa zadatim podacima već postoji.";
                return View("Index", Pacijenti);
            }

            try
            {
                Pacijenti.Add(noviPacijent);
                Pacijenti = Pacijenti;
            }
            catch (Exception ex)
            {
                ViewBag.Message = $"Došlo je do greške: {ex.Message}";
                return View("Index", Pacijenti);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult AzurirajPacijenta(Pacijent azuriraniPacijent)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Message = "Uneti podaci nisu ispravni.";
                return View("Index", Pacijenti);
            }

            var pacijent = Pacijenti.FirstOrDefault(p => p.KorisnickoIme == azuriraniPacijent.KorisnickoIme);
            if (pacijent != null)
            {
                pacijent.Ime = azuriraniPacijent.Ime;
                pacijent.Prezime = azuriraniPacijent.Prezime;
                pacijent.DatumRodjenja = azuriraniPacijent.DatumRodjenja;
                pacijent.Email = azuriraniPacijent.Email;
                pacijent.Sifra = azuriraniPacijent.Sifra;
                Pacijenti = Pacijenti;
                XmlDataHelper.SaveData(Pacijenti, "Pacijenti.xml"); // Ažuriranje XML fajla
            }
            else
            {
                ViewBag.Message = $"Pacijent nije pronađen: {azuriraniPacijent.KorisnickoIme}";
                return View("Index", Pacijenti);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult ObrisiPacijenta(string korisnickoIme)
        {
            if (string.IsNullOrWhiteSpace(korisnickoIme))
            {
                ViewBag.Message = "Korisničko ime nije ispravno.";
                return View("Index", Pacijenti);
            }

            var pacijent = Pacijenti.FirstOrDefault(p => p.KorisnickoIme == korisnickoIme);
            if (pacijent != null)
            {
                Pacijenti.Remove(pacijent);
                Pacijenti = Pacijenti;
                XmlDataHelper.SaveData(Pacijenti, "Pacijenti.xml"); // Ažuriranje XML fajla
            }
            else
            {
                ViewBag.Message = $"Pacijent nije pronađen: {korisnickoIme}";
                return View("Index", Pacijenti);
            }

            return RedirectToAction("Index");
        }
    }
}
