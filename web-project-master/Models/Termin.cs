using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Serialization;

namespace WEB_Project.Models
{
    public class Termin
    {
        public int Id { get; set; }

        [XmlIgnore]
        public Lekar Lekar { get; set; }
        public bool Status { get; set; } // true = zakazan, false = slobodan
        public DateTime DatumVreme { get; set; }
        public string OpisTerapije { get; set; }
    }
}
