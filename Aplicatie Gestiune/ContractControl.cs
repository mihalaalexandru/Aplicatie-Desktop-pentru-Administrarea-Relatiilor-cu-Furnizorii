using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proiect
{
    public partial class ContractControl: UserControl
    {
        public ContractControl()
        {
            InitializeComponent();
        }

       
        public int CodContract
        {
            get { return int.TryParse(tbCodContract.Text, out int val) ? val : 0; }
            set { tbCodContract.Text = value.ToString(); }
        }

        public DateTime DataIncheiere
        {
            get { return dtDataIncheiere.Value; }
            set { dtDataIncheiere.Value = value; }
        }

        public int Cantitate
        {
            get { return int.TryParse(tbCantitate.Text, out int val) ? val : 0; }
            set { tbCantitate.Text = value.ToString(); }
        }

        public decimal ValoareTotala
        {
            get { return decimal.TryParse(tbValoareTotala.Text, out decimal val) ? val : 0; }
            set { tbValoareTotala.Text = value.ToString(); }
        }
    }
}
