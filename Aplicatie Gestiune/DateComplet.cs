using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proiect
{
    [Serializable]
    public class DateComplet
    {
        public Contract Contract { get; set; }
        public Material Material { get; set; }
        public Furnizor Furnizor { get; set; }

        public override string ToString()
        {
            return Contract.codContract+" "+Contract.dataIncheiere.ToString()+" "+Contract.cantitate+" "+Contract.valoareTotala
                +" "+Material.denumire+" "+Material.categorie+" "+Furnizor.numeFurnizor+" "+Furnizor.adresa+" "+Furnizor.telefon;
        }
    }
}
