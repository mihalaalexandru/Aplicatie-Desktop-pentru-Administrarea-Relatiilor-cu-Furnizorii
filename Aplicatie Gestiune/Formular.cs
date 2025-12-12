using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Windows.Forms;
using System.Xml.Serialization;
using System.Drawing.Printing;
using System.Data;
using System.Data.SqlClient;

namespace Proiect
{

    public partial class Formular : Form
    {
   
    DataSet ds = new DataSet();
    SqlDataAdapter da;
    string connString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\date.mdf;Integrated Security=True";

    public Formular()
        {
            InitializeComponent();

            // Asociază handlerul pentru Enter la toate textbox-urile
            tbContract.KeyDown += TextBox_KeyDown;
            tbCantitate.KeyDown += TextBox_KeyDown;
            tbValTot.KeyDown += TextBox_KeyDown;
            cbDenumire.KeyDown += TextBox_KeyDown;
            cbCategorie.KeyDown += TextBox_KeyDown;
            tbFurnizor.KeyDown += TextBox_KeyDown;
            tbAdresa.KeyDown += TextBox_KeyDown;
            tbTelefon.KeyDown += TextBox_KeyDown;
            printDocument1.PrintPage += printDocument1_PrintPage;
            listView1.AllowDrop = true;
        }

      

        // Salvează în listBox1 din datele introduse direct în formularul principal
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

            Contract contract = new Contract(cod, data, cantitate, valoare);
            Material material = new Material(cbDenumire.Text, cbCategorie.Text);
            Furnizor furnizor = new Furnizor(tbFurnizor.Text, tbAdresa.Text, tbTelefon.Text);

            DateComplet date = new DateComplet
            {
                Contract = contract,
                Material = material,
                Furnizor = furnizor
            };

            listBox1.Items.Add(date.ToString());
        }

        // Deschide formularul secundar și adaugă în ListView
        private void btnAdauga_Click(object sender, EventArgs e)
        {
            using (FormularSec frm = new FormularSec())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    DateComplet date = frm.DateIntroduse;
                    ListViewItem item = new ListViewItem(date.Contract.codContract.ToString());
                    item.SubItems.Add(date.Contract.dataIncheiere.ToString("yyyy-MM-dd"));
                    item.SubItems.Add(date.Contract.cantitate.ToString());
                    item.SubItems.Add(date.Contract.valoareTotala.ToString());
                    item.SubItems.Add(date.Material.denumire);
                    item.SubItems.Add(date.Material.categorie);
                    item.SubItems.Add(date.Furnizor.numeFurnizor);
                    item.SubItems.Add(date.Furnizor.adresa);
                    item.SubItems.Add(date.Furnizor.telefon);
                    
                    item.Tag = date;
                    listView1.Items.Add(item);

                    panel1.Invalidate();
                }
            }
        }
        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.SelectNextControl((Control)sender, true, true, true, true);
                e.Handled = true;
            }
        }

        private void salvareBinarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.Filter = "Fisiere binare.bin|*.bin";
            saveFile.CheckPathExists = true;
            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                Stream fisier = File.Create(saveFile.FileName);
                BinaryFormatter serializator = new BinaryFormatter();
                List<DateComplet> lista = new List<DateComplet>();
                foreach (ListViewItem item in listView1.Items)
                {
                    lista.Add((DateComplet)item.Tag);
                }
#pragma warning disable SYSLIB0011
                serializator.Serialize(fisier, lista);
#pragma warning restore SYSLIB0011
                fisier.Close();
            }
        }

        private void deschidereBinarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Fisiere binare.bin|*.bin";
            openFile.CheckFileExists = true;
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                BinaryFormatter serializator = new BinaryFormatter();
                Stream fisier = File.OpenRead(openFile.FileName);
                List<DateComplet> lista;
#pragma warning disable SYSLIB0011
                lista = (List<DateComplet>)serializator.Deserialize(fisier);
#pragma warning restore SYSLIB0011
                fisier.Close();
                listView1.Items.Clear();
                foreach (DateComplet d in lista)
                {
                    ListViewItem item = new ListViewItem(d.Contract.codContract.ToString());
                    item.SubItems.Add(d.Contract.dataIncheiere.ToString("yyyy-MM-dd"));
                    item.SubItems.Add(d.Contract.cantitate.ToString());
                    item.SubItems.Add(d.Contract.valoareTotala.ToString());
                    item.SubItems.Add(d.Material.denumire);
                    item.SubItems.Add(d.Material.categorie);
                    item.SubItems.Add(d.Furnizor.numeFurnizor);
                    item.SubItems.Add(d.Furnizor.adresa);
                    item.SubItems.Add(d.Furnizor.telefon);
                    item.Tag = d;
                    listView1.Items.Add(item);
                }
            }
        }

        private void salvareXMLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.Filter = "Fisiere XML(.xml)|*.xml";
            saveFile.CheckPathExists = true;
            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                TextWriter fisier = new StreamWriter(saveFile.FileName);
                XmlSerializer xmlSerializator = new XmlSerializer(typeof(List<DateComplet>));
                List<DateComplet> lista = new List<DateComplet>();
                foreach (ListViewItem item in listView1.Items)
                {
                    lista.Add((DateComplet)item.Tag);
                }
                xmlSerializator.Serialize(fisier, lista);
                fisier.Close();
            }
        }

        private void deschidereXMLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Fisiere XML(.xml)|*.xml";
            openFile.CheckFileExists = true;
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                XmlSerializer xmlSerializator = new XmlSerializer(typeof(List<DateComplet>));
                FileStream fisier = File.OpenRead(openFile.FileName);
                List<DateComplet> lista = (List<DateComplet>)xmlSerializator.Deserialize(fisier);
                fisier.Close();
                listView1.Items.Clear();
                foreach (DateComplet d in lista)
                {
                    ListViewItem item = new ListViewItem(d.Contract.codContract.ToString());
                    item.SubItems.Add(d.Contract.dataIncheiere.ToString("yyyy-MM-dd"));
                    item.SubItems.Add(d.Contract.cantitate.ToString());
                    item.SubItems.Add(d.Contract.valoareTotala.ToString());
                    item.SubItems.Add(d.Material.denumire);
                    item.SubItems.Add(d.Material.categorie);
                    item.SubItems.Add(d.Furnizor.numeFurnizor);
                    item.SubItems.Add(d.Furnizor.adresa);
                    item.SubItems.Add(d.Furnizor.telefon);
                    item.Tag = d;
                    listView1.Items.Add(item);
                }
            }
        }

        private void salvareCsvToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.Filter = "Fisiere CSV(.csv)|*.csv";
            saveFile.CheckPathExists = true;
            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("CodContract,DataIncheiere,Cantitate,ValoareTotala,Denumire,Categorie,NumeFurnizor,Adresa,Telefon");
                foreach (ListViewItem item in listView1.Items)
                {
                    DateComplet d = (DateComplet)item.Tag;
                    sb.AppendLine($"{d.Contract.codContract},{d.Contract.dataIncheiere:yyyy-MM-dd},{d.Contract.cantitate},{d.Contract.valoareTotala},{d.Material.denumire},{d.Material.categorie},{d.Furnizor.numeFurnizor},{d.Furnizor.adresa},{d.Furnizor.telefon}");
                }
                File.WriteAllText(saveFile.FileName, sb.ToString());
            }
        }

        private void deschidereCsvToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Fisiere CSV(.csv)|*.csv";
            openFile.CheckFileExists = true;
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                listView1.Items.Clear();
                var linii = File.ReadAllLines(openFile.FileName);
                for (int i = 1; i < linii.Length; i++) // sarim peste header
                {
                    string[] valori = linii[i].Split(',');
                    if (valori.Length == 9)
                    {
                        Contract c = new Contract(
                            int.Parse(valori[0]),
                            DateTime.Parse(valori[1]),
                            int.Parse(valori[2]),
                            decimal.Parse(valori[3])
                        );
                        Material m = new Material(valori[4], valori[5]);
                        Furnizor f = new Furnizor(valori[6], valori[7], valori[8]);
                        DateComplet d = new DateComplet
                        {
                            Contract = c,
                            Material = m,
                            Furnizor = f
                        };
                        ListViewItem item = new ListViewItem(c.codContract.ToString());
                        item.SubItems.Add(c.dataIncheiere.ToString("yyyy-MM-dd"));
                        item.SubItems.Add(c.cantitate.ToString());
                        item.SubItems.Add(c.valoareTotala.ToString());
                        item.SubItems.Add(m.denumire);
                        item.SubItems.Add(m.categorie);
                        item.SubItems.Add(f.numeFurnizor);
                        item.SubItems.Add(f.adresa);
                        item.SubItems.Add(f.telefon);
                        item.Tag = d;
                        listView1.Items.Add(item);
                    }
                }
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void adaugareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAdauga_Click(sender, e); // Folosește deja logica de adăugare existentă
        }

        private void optiuneEditare_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem lv = listView1.SelectedItems[0];
                DateComplet date = (DateComplet)lv.Tag;

                // Deschide formularul de editare
                FormularSec formEdit = new FormularSec();

                // Setează valorile controalelor din formularul secundar
                formEdit.tbContract.Text = date.Contract.codContract.ToString();
                formEdit.dtDataIncheiere.Value = date.Contract.dataIncheiere;
                formEdit.tbCantitate.Text = date.Contract.cantitate.ToString();
                formEdit.tbValTot.Text = date.Contract.valoareTotala.ToString();
                formEdit.cbDenumire.Text = date.Material.denumire;
                formEdit.cbCategorie.Text = date.Material.categorie;
                formEdit.tbFurnizor.Text = date.Furnizor.numeFurnizor;
                formEdit.tbAdresa.Text = date.Furnizor.adresa;
                formEdit.tbTelefon.Text = date.Furnizor.telefon;

                if (formEdit.ShowDialog() == DialogResult.OK)
                {
                    // Actualizează obiectul și subitemii
                    DateComplet dateEditat = formEdit.DateIntroduse;

                    lv.SubItems[0].Text = dateEditat.Contract.codContract.ToString();
                    lv.SubItems[1].Text = dateEditat.Contract.dataIncheiere.ToString("yyyy-MM-dd");
                    lv.SubItems[2].Text = dateEditat.Contract.cantitate.ToString();
                    lv.SubItems[3].Text = dateEditat.Contract.valoareTotala.ToString();
                    lv.SubItems[4].Text = dateEditat.Material.denumire;
                    lv.SubItems[5].Text = dateEditat.Material.categorie;
                    lv.SubItems[6].Text = dateEditat.Furnizor.numeFurnizor;
                    lv.SubItems[7].Text = dateEditat.Furnizor.adresa;
                    lv.SubItems[8].Text = dateEditat.Furnizor.telefon;

                    lv.Tag = dateEditat;
                }
            }
        }

        private void stergereToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                listView1.SelectedItems[0].Remove();
            }
        }

        private void editareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem lv = listView1.SelectedItems[0];
                DateComplet date = (DateComplet)lv.Tag;

                // Deschide formularul de editare
                FormularSec formEdit = new FormularSec();

                // Setează valorile controalelor din formularul secundar
                formEdit.tbContract.Text = date.Contract.codContract.ToString();
                formEdit.dtDataIncheiere.Value = date.Contract.dataIncheiere;
                formEdit.tbCantitate.Text = date.Contract.cantitate.ToString();
                formEdit.tbValTot.Text = date.Contract.valoareTotala.ToString();
                formEdit.cbDenumire.Text = date.Material.denumire;
                formEdit.cbCategorie.Text = date.Material.categorie;
                formEdit.tbFurnizor.Text = date.Furnizor.numeFurnizor;
                formEdit.tbAdresa.Text = date.Furnizor.adresa;
                formEdit.tbTelefon.Text = date.Furnizor.telefon;

                if (formEdit.ShowDialog() == DialogResult.OK)
                {
                    // Actualizează obiectul și subitemii
                    DateComplet dateEditat = formEdit.DateIntroduse;

                    lv.SubItems[0].Text = dateEditat.Contract.codContract.ToString();
                    lv.SubItems[1].Text = dateEditat.Contract.dataIncheiere.ToString("yyyy-MM-dd");
                    lv.SubItems[2].Text = dateEditat.Contract.cantitate.ToString();
                    lv.SubItems[3].Text = dateEditat.Contract.valoareTotala.ToString();
                    lv.SubItems[4].Text = dateEditat.Material.denumire;
                    lv.SubItems[5].Text = dateEditat.Material.categorie;
                    lv.SubItems[6].Text = dateEditat.Furnizor.numeFurnizor;
                    lv.SubItems[7].Text = dateEditat.Furnizor.adresa;
                    lv.SubItems[8].Text = dateEditat.Furnizor.telefon;

                    lv.Tag = dateEditat;
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Pen creionRosu = new Pen(Color.Red, 2);
            Rectangle zonaDesen = e.ClipRectangle;
            Brush fundal = new SolidBrush(Color.White);

            g.FillRectangle(fundal, zonaDesen);

            zonaDesen.X += 2; zonaDesen.Y += 2;
            zonaDesen.Width -= 4; zonaDesen.Height -= 4;

            g.DrawRectangle(creionRosu, zonaDesen);

            // 1. Calculează sumele pe categorii
            Dictionary<string, float> sumePeCategorie = new Dictionary<string, float>();

            foreach (ListViewItem item in listView1.Items)
            {
                DateComplet d = item.Tag as DateComplet;
                if (d != null)
                {
                    string categorie = d.Material.categorie;
                    float valoare = (float)d.Contract.valoareTotala;
                    if (!sumePeCategorie.ContainsKey(categorie))
                        sumePeCategorie[categorie] = 0;
                    sumePeCategorie[categorie] += valoare;
                }
            }

            // 2. Ia primele 3 categorii (sau mai puține dacă nu ai 3)
            var categorii = sumePeCategorie.Keys.Take(3).ToList();
            float[] sume = new float[categorii.Count];
            for (int i = 0; i < categorii.Count; i++)
                sume[i] = sumePeCategorie[categorii[i]];

            // 3. Desenează barele
            float max = sume.Length > 0 ? sume.Max() : 1;
            for (int i = 0; i < sume.Length; i++)
            {
                float lungime = zonaDesen.Width * 0.9f * sume[i] / max;
                g.DrawRectangle(new Pen(Color.Blue), zonaDesen.X + 5, zonaDesen.Y + i * 55 + 5, lungime, 50);
                // Scrie și numele categoriei și suma
                g.DrawString($"{categorii[i]}: {sume[i]}", this.Font, Brushes.Black, zonaDesen.X + 10, zonaDesen.Y + i * 55 + 25);
            }
        }

        private void Formular_Resize(object sender, EventArgs e)
        {
            panel1.Invalidate();
        }
        private void btnImprimare_Click(object sender, EventArgs e)
        {
            PrintDialog dlg = new PrintDialog();
            dlg.Document = printDocument1;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }
        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            float y = 100;
            float x = 100;
            float dy = 25;
            Font font = new Font("Arial", 10);

            // Header
            e.Graphics.DrawString("Lista contracte/materiale/furnizori", new Font("Arial", 12, FontStyle.Bold), Brushes.Black, x, y);
            y += dy * 2;

            // Exemplu: tipărește fiecare rând din ListView
            foreach (ListViewItem item in listView1.Items)
            {
                string linie = "";
                foreach (ListViewItem.ListViewSubItem sub in item.SubItems)
                    linie += sub.Text + "  ";
                e.Graphics.DrawString(linie, font, Brushes.Black, x, y);
                y += dy;
            }
        }

        private void listBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                listBox1.DoDragDrop(listBox1.SelectedItem.ToString(), DragDropEffects.Copy);
            }
        }

        private void listView1_DragEnter(object sender, DragEventArgs e)
        {
            if(e.Data.GetDataPresent(DataFormats.Text))
        e.Effect = DragDropEffects.Copy;
    else
                e.Effect = DragDropEffects.None;
        }

        private void listView1_DragDrop(object sender, DragEventArgs e)
        {
            string linie = (string)e.Data.GetData(DataFormats.Text);

            // Poți separa valorile dacă ai un format standard (ex: spațiu, virgulă etc.)
            // Exemplu pentru formatul tău: cod data cantitate valoare denumire categorie nume adresa telefon
            string[] valori = linie.Split(' ');

            // Asigură-te că ai destule valori
            if (valori.Length >= 9)
            {
                ListViewItem item = new ListViewItem(valori[0]);
                for (int i = 1; i < 9; i++)
                    item.SubItems.Add(valori[i]);
                listView1.Items.Add(item);
            }
            else
            {
                // Dacă nu ai destule valori, adaugă tot textul pe o singură coloană
                listView1.Items.Add(linie);
            }
        }
        private void Formular_Load(object sender, EventArgs e)
        {
            da = new SqlDataAdapter("SELECT * FROM [Table]", connString);
            ds.Clear();
            da.Fill(ds, "Table");
            dataGridView1.DataSource = ds.Tables["Table"];
        }
        private void btnSalveazaBD_Click(object sender, EventArgs e)
        {
            // Salvează modificările din DataGridView în baza de date
            SqlCommandBuilder cb = new SqlCommandBuilder(da);
            da.Update(ds, "Table");
            MessageBox.Show("Datele au fost salvate în baza de date!");
        }

       
    }
}
