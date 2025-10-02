using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSVTepsic
{
    internal class person
    {
        public string Ime;
        public string Prezime;
        public DateTime GodinaRodjena;
        public string Email;


        public person(string Ime, string Prezime, DateTime GodinaRodjena, string Email)
        {
            this.Ime = Ime;
            this.Prezime = Prezime; 
            this.GodinaRodjena = GodinaRodjena;
            this.Email = Email;
         }
    }
}



