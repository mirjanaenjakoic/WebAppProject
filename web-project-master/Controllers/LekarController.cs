using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web.Mvc;
using WEB_Project.Helpers;
using WEB_Project.Models;

namespace WEB_Project.Controllers
{
    public class LekarController : Controller
    {
        private string LekariFilePath => Server.MapPath("~/App_Data/Lekari.xml");
        private string PacijentiFilePath => Server.MapPath("~/App_Data/Pacijenti.xml");

        private List<Lekar> Lekari
        {
            get
            {
                var lekari = HttpContext.Application["Lekari"] as List<Lekar>;
                if (lekari == null)
                {
                    lekari = XmlDataHelper.LoadData<Lekar>(LekariFilePath);
                    HttpContext.Application["Lekari"] = lekari;
                }
                return lekari;
            }
            set
            {
                HttpContext.Application["Lekari"] = value;
                XmlDataHelper.SaveData(value, LekariFilePath);
            }
        }

        private List<Pacijent> Pacijenti
        {
            get
            {
                var pacijenti = HttpContext.Application["Pacijenti"] as List<Pacijent>;
                if (pacijenti == null)
                {
                    pacijenti = XmlDataHelper.LoadData<Pacijent>(PacijentiFilePath);
                    HttpContext.Application["Pacijenti"] = pacijenti;
                }
                return pacijenti;
            }
            set
            {
                HttpContext.Application["Pacijenti"] = value;
                XmlDataHelper.SaveData(value, PacijentiFilePath);
            }
        }

        public ActionResult Index()
        {
            var lekar = Session["user"] as Lekar;
            if (lekar != null)
            {
                return View(lekar.Termini);
            }

            return View(new List<Termin>());
        }

        [HttpPost]
        public ActionResult KreirajTermin(DateTime datumVreme)
        {
            try
            {
                var lekar = Session["user"] as Lekar;
                if (lekar == null)
                {
                    ViewBag.Message = "Korisnik nije prijavljen.";
                    return RedirectToAction("Index");
                }

                // Validacija: Da li je datum u prošlosti?
                if (datumVreme < DateTime.Now)
                {
                    ViewBag.Message = "Ne možete zakazati termin u prošlosti. Molimo vas da izaberete budući datum.";
                    return RedirectToAction("Index");
                }


                var termin = new Termin
                {
                    Id = lekar.Termini.Any() ? lekar.Termini.Max(t => t.Id) + 1 : 1,
                    Lekar = lekar,
                    Status = false,
                    DatumVreme = datumVreme,
                    OpisTerapije = ""
                };

                lekar.Termini.Add(termin);

                var lekari = Lekari;
                var index = lekari.FindIndex(l => l.Id == lekar.Id);
                if (index >= 0)
                {
                    lekari[index] = lekar;
                    Lekari = lekari;
                }

                XmlDataHelper.SaveData(lekari, "Lekari.xml");
                Debug.WriteLine("Data saved to XML file");

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Message = $"Došlo je do greške: {ex.Message}";
                Debug.WriteLine($"Error: {ex.Message}");
                return View("Error");
            }
        }

        [HttpPost]
        public ActionResult KreirajTerapiju(int terminId, string terapija)
        {
            try
            {
                var lekar = Session["user"] as Lekar;
                if (lekar == null)
                {
                    ViewBag.Message = "Korisnik nije prijavljen.";
                    return RedirectToAction("Index");
                }

                var termin = lekar.Termini.FirstOrDefault(t => t.Id == terminId);

                if (termin == null)
                {
                    ViewBag.Message = "Termin nije pronađen.";
                    return RedirectToAction("Index");
                }

                // Proveri da li je termin zauzet
                if (!termin.Status)
                {
                    ViewBag.Message = "Ne možete uneti terapiju za slobodan termin. Molimo vas da prvo zakazete termin.";
                    return RedirectToAction("Index");
                }

                if (termin != null)
                {
                    termin.OpisTerapije = terapija;

                    var lekari = Lekari;
                    var index = lekari.FindIndex(l => l.Id == lekar.Id);
                    if (index >= 0)
                    {
                        lekari[index] = lekar;
                        Lekari = lekari;
                    }

                    var pacijent = Pacijenti.FirstOrDefault(p => p.ZakazaniTermini.Any(t => t.Id == terminId));
                    if (pacijent != null)
                    {
                        var pacijentTermin = pacijent.ZakazaniTermini.FirstOrDefault(t => t.Id == terminId);
                        if (pacijentTermin != null)
                        {
                            pacijentTermin.OpisTerapije = terapija;
                            UpdatePacijentInXml(pacijent);
                        }
                    }

                    XmlDataHelper.SaveData(lekari, "Lekari.xml");
                    Debug.WriteLine("Data saved to XML file");

                    return RedirectToAction("Index");
                }

                ViewBag.Message = "Termin nije pronađen.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Došlo je do greške prilikom kreiranja terapije: " + ex.Message;
                Debug.WriteLine($"Error: {ex.Message}");
                return RedirectToAction("Index");
            }
        }

        private void UpdatePacijentInXml(Pacijent pacijent)
        {
            var pacijentiList = Pacijenti;
            var existingPacijent = pacijentiList.FirstOrDefault(p => p.KorisnickoIme == pacijent.KorisnickoIme);

            if (existingPacijent != null)
            {
                existingPacijent.ZakazaniTermini = pacijent.ZakazaniTermini;

                XmlDataHelper.SaveData(pacijentiList, PacijentiFilePath);

                Pacijenti = pacijentiList;
            }
        }
    }
}
