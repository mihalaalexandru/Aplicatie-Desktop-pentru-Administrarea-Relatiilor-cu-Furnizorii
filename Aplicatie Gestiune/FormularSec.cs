using System;
using System.Windows.Forms;

namespace Proiect
{
    public partial class FormularSec : Form
    {
        public DateComplet DateIntroduse { get; private set; }

        public FormularSec()
        {
            InitializeComponent();
        }

        private void btnSalveaza_Click(object sender, EventArgs e)
        {
            bool valid = true;
            errorProvider1.Clear();

            if (!int.TryParse(tbContract.Text, out int cod))
            {
                errorProvider1.SetError(tbContract, "Introduceți un cod numeric valid!");
                valid = false;
            }

            DateTime data = dtDataIncheiere.Value;

            if (!int.TryParse(tbCantitate.Text, out int cantitate))
            {
                errorProvider1.SetError(tbCantitate, "Introduceți o cantitate numerică validă!");
                valid = false;
            }

            if (!decimal.TryParse(tbValTot.Text, out decimal valoare))
            {
                errorProvider1.SetError(tbValTot, "Introduceți o valoare numerică validă!");
                valid = false;
            }

            if (string.IsNullOrWhiteSpace(cbDenumire.Text))
            {
                errorProvider1.SetError(cbDenumire, "Introduceți denumirea materialului!");
                valid = false;
            }

            if (string.IsNullOrWhiteSpace(cbCategorie.Text))
            {
                errorProvider1.SetError(cbCategorie, "Introduceți categoria materialului!");
                valid = false;
            }

            if (string.IsNullOrWhiteSpace(tbFurnizor.Text))
            {
                errorProvider1.SetError(tbFurnizor, "Introduceți numele furnizorului!");
                valid = false;
            }

            if (string.IsNullOrWhiteSpace(tbAdresa.Text))
            {
                errorProvider1.SetError(tbAdresa, "Introduceți adresa furnizorului!");
                valid = false;
            }

            if (string.IsNullOrWhiteSpace(tbTelefon.Text))
            {
                errorProvider1.SetError(tbTelefon, "Introduceți telefonul furnizorului!");
                valid = false;
            }

            if (!valid)
                return;

            DateIntroduse = new DateComplet
            {
                Contract = new Contract(cod, data, cantitate, valoare),
                Material = new Material(cbDenumire.Text, cbCategorie.Text),
                Furnizor = new Furnizor(tbFurnizor.Text, tbAdresa.Text, tbTelefon.Text)
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnRenunta_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
