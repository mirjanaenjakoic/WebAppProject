using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WEB_Project.Models
{
    public class Pacijent
    {
        public string KorisnickoIme { get; set; }
        public string JMBG { get; set; }
        public string Sifra { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public DateTime DatumRodjenja { get; set; }
        public string Email { get; set; }
        public List<Termin> ZakazaniTermini { get; set; }

        public Pacijent()
        {
            ZakazaniTermini = new List<Termin>();
        }
    }
}