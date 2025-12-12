using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proiect
{
    [Serializable]
    public class Material
    {
        public string denumire;
        public string categorie;

        public Material() { }
        public Material(string _denumire, string _categorie)
        {
            this.denumire = _denumire;
            this.categorie = _categorie;
        }

        public override string ToString()
        {
            return this.denumire+" "+this.categorie;
        }
    }
}
