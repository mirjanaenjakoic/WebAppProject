using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WEB_Project.Models
{
    public class Lekar
    {
        [Key]
        public int Id { get; set; }
        public string KorisnickoIme { get; set; }
        public string Sifra { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public DateTime DatumRodjenja { get; set; }
        public string Email { get; set; }
        public List<Termin> Termini { get; set; }

        public Lekar()
        {
            Termini = new List<Termin>();
        }
    }
}