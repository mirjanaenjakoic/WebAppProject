using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using WEB_Project.Helpers;
using WEB_Project.Models;
using System.Collections.Generic;
using System;

namespace WEB_Project
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            // Inicijalizacija korisnika
            var pacijenti = XmlDataHelper.LoadData<Pacijent>("Pacijenti.xml");
            var lekari = XmlDataHelper.LoadData<Lekar>("Lekari.xml");
            var administratori = XmlDataHelper.LoadData<Administrator>("Administratori.xml");

            if (pacijenti.Count == 0)
            {
                pacijenti = new List<Pacijent>
                {
                    new Pacijent
                    {
                        KorisnickoIme = "pacijent1",
                        Sifra = "pacijent1",
                        Ime = "Petar",
                        Prezime = "Petrovic",
                        JMBG = "1234567890123",
                        DatumRodjenja = DateTime.ParseExact("01/01/1980", "dd/MM/yyyy", null),
                        Email = "petar@example.com",
                        ZakazaniTermini = new List<Termin>()
                    }
                };
                XmlDataHelper.SaveData(pacijenti, "Pacijenti.xml");
            }

            if (lekari.Count == 0)
            {
                lekari = new List<Lekar>
                {
                    new Lekar
                    {
                        KorisnickoIme = "lekar1",
                        Sifra = "lekar1",
                        Ime = "Maja",
                        Prezime = "Majic",
                        DatumRodjenja = DateTime.ParseExact("01/01/1975", "dd/MM/yyyy", null),
                        Email = "milan@example.com",
                        Termini = new List<Termin>
                        {
                            new Termin { Id = 1, Lekar = null, Status = false, DatumVreme = DateTime.ParseExact("01/10/2024 10:00", "dd/MM/yyyy HH:mm", null), OpisTerapije = "" },
                            new Termin { Id = 2, Lekar = null, Status = false, DatumVreme = DateTime.ParseExact("02/10/2024 11:00", "dd/MM/yyyy HH:mm", null), OpisTerapije = "" }
                        }
                    }
                };
                XmlDataHelper.SaveData(lekari, "Lekari.xml");
            }

            if (administratori.Count == 0)
            {
                administratori = new List<Administrator>
                {
                    new Administrator
                    {
                        KorisnickoIme = "admin1",
                        Sifra = "admin1",
                        Ime = "Mirjana",
                        Prezime = "Enjakovic",
                        DatumRodjenja = DateTime.ParseExact("10/05/2002", "dd/MM/yyyy", null),
                    }
                };
                XmlDataHelper.SaveData(administratori, "Administratori.xml");
            }

            foreach (var lekar in lekari)
            {
                foreach (var termin in lekar.Termini)
                {
                    termin.Lekar = lekar;
                }
            }

            Application["Pacijenti"] = pacijenti;
            Application["Lekari"] = lekari;
            Application["Administratori"] = administratori;
        }
    }
}
