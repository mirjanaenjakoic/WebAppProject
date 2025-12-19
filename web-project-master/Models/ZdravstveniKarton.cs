using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WEB_Project.Models
{
    public class ZdravstveniKarton
    {
        public List<Termin> Termini { get; set; }
        public Pacijent Pacijent { get; set; }

        public ZdravstveniKarton()
        {
            Termini = new List<Termin>();
        }
    }
}