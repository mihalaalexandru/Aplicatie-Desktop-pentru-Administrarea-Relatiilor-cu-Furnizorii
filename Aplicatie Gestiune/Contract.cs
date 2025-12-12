using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proiect
{
    [Serializable]
    public class Contract
    {
        public int codContract;
        public DateTime dataIncheiere;
        public int cantitate;
        public decimal valoareTotala;

        public Contract() { }
        public Contract(int _codContract, DateTime _dataIncheiere, int _cantitate, decimal _valoareTotala)
        {
            this.codContract = _codContract;
            this.dataIncheiere = _dataIncheiere;
            this.cantitate = _cantitate;
            this.valoareTotala = _valoareTotala;
        }

        public override string ToString()
        {
            return this.codContract + " " + this.dataIncheiere.ToString("yyyy-MM-dd") + " " +
                   this.cantitate + " " + this.valoareTotala;
        }
    }
}
