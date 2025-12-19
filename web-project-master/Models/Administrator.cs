using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WEB_Project.Models
{
    public class Administrator
    {
        public string KorisnickoIme { get; set; }
        public string Sifra { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public DateTime DatumRodjenja { get; set; }
    }
}