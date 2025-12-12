using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proiect
{
    [Serializable]
    public class Furnizor
    {
        public string numeFurnizor;
        public string adresa;
        public string telefon;
       
    
    public Furnizor() { }
    public Furnizor(string _numeFurnizor,string _adresa, string _telefon)
        {
            this.numeFurnizor = _numeFurnizor;
            this.adresa = _adresa;
            this.telefon = _telefon;
        }


        public override string ToString()
        {
            return this.numeFurnizor+" "+this.adresa+" "+this.telefon;
        }
    }
}
