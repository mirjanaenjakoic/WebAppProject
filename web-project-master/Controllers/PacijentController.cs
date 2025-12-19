using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using System.Xml.Serialization;
using WEB_Project.Helpers;
using WEB_Project.Models;

namespace WEB_Project.Controllers
{
    public class PacijentController : Controller
    {
        private List<Lekar> Lekari
        {
            get => (List<Lekar>)HttpContext.Application["Lekari"];
            set
            {
                HttpContext.Application["Lekari"] = value;
                XmlDataHelper.SaveData(value, Server.MapPath("~/App_Data/Lekari.xml"));
            }
        }

        private List<Pacijent> Pacijenti
        {
            get => (List<Pacijent>)HttpContext.Application["Pacijenti"];
            set
            {
                HttpContext.Application["Pacijenti"] = value;
                XmlDataHelper.SaveData(value, Server.MapPath("~/App_Data/Pacijenti.xml"));
            }
        }

        public ActionResult Index()
        {
            var sviTermini = Lekari.SelectMany(l => l.Termini).ToList();
            var slobodniTermini = sviTermini.Where(t => !t.Status).ToList();

            var pacijent = Session["user"] as Pacijent;
            if (pacijent == null)
            {
                ViewBag.Message = "Korisnik nije prijavljen.";
                return RedirectToAction("Login", "Account");
            }

            var zakazaniTermini = pacijent.ZakazaniTermini;

            ViewBag.ZakazaniTermini = zakazaniTermini;

            return View(slobodniTermini);
        }

        [HttpPost]
        public ActionResult ZakaziTermin(int terminId)
        {
            var pacijent = Session["user"] as Pacijent;
            if (pacijent == null)
            {
                ViewBag.Message = "Korisnik nije prijavljen.";
                return RedirectToAction("Index");
            }

            var lekar = Lekari.FirstOrDefault(l => l.Termini.Any(t => t.Id == terminId));
            if (lekar != null)
            {
                var termin = lekar.Termini.FirstOrDefault(t => t.Id == terminId);
                if (termin != null && !termin.Status)
                {
                    termin.Status = true;

                    var zakazaniTermin = new Termin
                    {
                        Id = termin.Id,
                        Lekar = lekar,
                        Status = true,
                        DatumVreme = termin.DatumVreme,
                        OpisTerapije = ""
                    };

                    pacijent.ZakazaniTermini.Add(zakazaniTermin);

                    UpdatePacijentInXml(pacijent);
                    UpdateLekarInXml(lekar);

                    Session["user"] = pacijent;

                    return RedirectToAction("Index");
                }
            }

            ViewBag.Message = "Termin nije pronađen.";
            return RedirectToAction("Index");
        }

        private void UpdatePacijentInXml(Pacijent pacijent)
        {
            var pacijentiList = Pacijenti;
            var existingPacijent = pacijentiList.FirstOrDefault(p => p.KorisnickoIme == pacijent.KorisnickoIme);

            if (existingPacijent != null)
            {
                existingPacijent.ZakazaniTermini = pacijent.ZakazaniTermini;

                XmlDataHelper.SaveData(pacijentiList, Server.MapPath("~/App_Data/Pacijenti.xml"));

                Pacijenti = pacijentiList;
            }
        }

        private void UpdateLekarInXml(Lekar lekar)
        {
            var lekariList = Lekari;
            var existingLekar = lekariList.FirstOrDefault(l => l.KorisnickoIme == lekar.KorisnickoIme);

            if (existingLekar != null)
            {
                existingLekar.Termini = lekar.Termini;

                XmlDataHelper.SaveData(lekariList, Server.MapPath("~/App_Data/Lekari.xml"));

                Lekari = lekariList;
            }
        }

        [HttpPost]
        public ActionResult IzmeniOpisTerapije(int terminId, string noviOpis)
        {
            var pacijent = Session["user"] as Pacijent;
            if (pacijent == null)
            {
                ViewBag.Message = "Korisnik nije prijavljen.";
                return RedirectToAction("Index");
            }

            var zakazaniTermin = pacijent.ZakazaniTermini.FirstOrDefault(t => t.Id == terminId);
            if (zakazaniTermin != null)
            {
                zakazaniTermin.OpisTerapije = noviOpis;

                UpdatePacijentInXml(pacijent);

                Session["user"] = pacijent;

                return RedirectToAction("Index");
            }

            ViewBag.Message = "Termin nije pronađen.";
            return RedirectToAction("Index");
        }
    }
}
