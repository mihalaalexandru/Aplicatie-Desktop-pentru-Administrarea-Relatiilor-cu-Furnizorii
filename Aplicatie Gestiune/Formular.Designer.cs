namespace Proiect
{
    partial class Formular
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.tbContract = new System.Windows.Forms.TextBox();
            this.tbFurnizor = new System.Windows.Forms.TextBox();
            this.tbAdresa = new System.Windows.Forms.TextBox();
            this.tbTelefon = new System.Windows.Forms.TextBox();
            this.tbCantitate = new System.Windows.Forms.TextBox();
            this.tbValTot = new System.Windows.Forms.TextBox();
            this.cbDenumire = new System.Windows.Forms.ComboBox();
            this.dtDataIncheiere = new System.Windows.Forms.DateTimePicker();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.btnSalveaza = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader9 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.adaugareToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editareToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.stergereToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cbCategorie = new System.Windows.Forms.ComboBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fILEToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salvareBinarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deschidereBinarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salvareXMLToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deschidereXMLToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salvareCsvToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deschidereCsvToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gestiuneToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1 = new System.Windows.Forms.Panel();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.btnImprimare = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnSalveazaBD = new System.Windows.Forms.Button();
            this.contractControl1 = new Proiect.ContractControl();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(35, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "&Cod Contract:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(35, 86);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Data Incheiere:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(35, 130);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Cantitate:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(35, 172);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(79, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Valoare Totala:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(35, 230);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(55, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "Denumire:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(35, 262);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(52, 13);
            this.label7.TabIndex = 6;
            this.label7.Text = "Categorie";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(35, 325);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(78, 13);
            this.label9.TabIndex = 8;
            this.label9.Text = "Nume Furnizor:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(35, 366);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(43, 13);
            this.label10.TabIndex = 9;
            this.label10.Text = "Adresa:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(35, 400);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(46, 13);
            this.label11.TabIndex = 10;
            this.label11.Text = "Telefon:";
            // 
            // tbContract
            // 
            this.tbContract.Location = new System.Drawing.Point(173, 43);
            this.tbContract.Name = "tbContract";
            this.tbContract.Size = new System.Drawing.Size(200, 20);
            this.tbContract.TabIndex = 1;
            // 
            // tbFurnizor
            // 
            this.tbFurnizor.Location = new System.Drawing.Point(173, 322);
            this.tbFurnizor.Name = "tbFurnizor";
            this.tbFurnizor.Size = new System.Drawing.Size(200, 20);
            this.tbFurnizor.TabIndex = 7;
            // 
            // tbAdresa
            // 
            this.tbAdresa.Location = new System.Drawing.Point(173, 366);
            this.tbAdresa.Name = "tbAdresa";
            this.tbAdresa.Size = new System.Drawing.Size(200, 20);
            this.tbAdresa.TabIndex = 8;
            // 
            // tbTelefon
            // 
            this.tbTelefon.Location = new System.Drawing.Point(173, 400);
            this.tbTelefon.Name = "tbTelefon";
            this.tbTelefon.Size = new System.Drawing.Size(200, 20);
            this.tbTelefon.TabIndex = 9;
            // 
            // tbCantitate
            // 
            this.tbCantitate.Location = new System.Drawing.Point(173, 127);
            this.tbCantitate.Name = "tbCantitate";
            this.tbCantitate.Size = new System.Drawing.Size(200, 20);
            this.tbCantitate.TabIndex = 3;
            // 
            // tbValTot
            // 
            this.tbValTot.Location = new System.Drawing.Point(173, 172);
            this.tbValTot.Name = "tbValTot";
            this.tbValTot.Size = new System.Drawing.Size(200, 20);
            this.tbValTot.TabIndex = 4;
            // 
            // cbDenumire
            // 
            this.cbDenumire.FormattingEnabled = true;
            this.cbDenumire.Items.AddRange(new object[] {
            "Lemn",
            "",
            "Fier",
            "",
            "Cupru",
            "",
            "Aluminiu",
            "",
            "Beton",
            "",
            "Sticla",
            "",
            "Plastic",
            "",
            "Ciment",
            "",
            "Granit",
            "",
            "Marmura",
            "",
            "Vata minerala"});
            this.cbDenumire.Location = new System.Drawing.Point(173, 227);
            this.cbDenumire.Name = "cbDenumire";
            this.cbDenumire.Size = new System.Drawing.Size(200, 21);
            this.cbDenumire.TabIndex = 5;
            // 
            // dtDataIncheiere
            // 
            this.dtDataIncheiere.Location = new System.Drawing.Point(173, 79);
            this.dtDataIncheiere.Name = "dtDataIncheiere";
            this.dtDataIncheiere.Size = new System.Drawing.Size(200, 20);
            this.dtDataIncheiere.TabIndex = 2;
            // 
            // btnAdauga
            // 
            this.btnAdauga.Location = new System.Drawing.Point(40, 488);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(75, 23);
            this.btnAdauga.TabIndex = 23;
            this.btnAdauga.Text = "Adauga";
            this.btnAdauga.UseVisualStyleBackColor = true;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);
            // 
            // btnSalveaza
            // 
            this.btnSalveaza.Location = new System.Drawing.Point(173, 488);
            this.btnSalveaza.Name = "btnSalveaza";
            this.btnSalveaza.Size = new System.Drawing.Size(75, 23);
            this.btnSalveaza.TabIndex = 24;
            this.btnSalveaza.Text = "Salveaza";
            this.btnSalveaza.UseVisualStyleBackColor = true;
            this.btnSalveaza.Click += new System.EventHandler(this.btnSalveaza_Click);
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(835, 400);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(338, 147);
            this.listBox1.TabIndex = 25;
            this.listBox1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.listBox1_MouseDown);
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5,
            this.columnHeader6,
            this.columnHeader7,
            this.columnHeader8,
            this.columnHeader9});
            this.listView1.ContextMenuStrip = this.contextMenuStrip1;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(470, 27);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(703, 165);
            this.listView1.TabIndex = 26;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            this.listView1.DragDrop += new System.Windows.Forms.DragEventHandler(this.listView1_DragDrop);
            this.listView1.DragEnter += new System.Windows.Forms.DragEventHandler(this.listView1_DragEnter);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Cod Contract";
            this.columnHeader1.Width = 80;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Data Incheiere";
            this.columnHeader2.Width = 90;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Cantitate";
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Valoare Totala";
            this.columnHeader4.Width = 90;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Denumire";
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "Categorie";
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "Nume Furnizor";
            this.columnHeader7.Width = 80;
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "Adresa";
            this.columnHeader8.Width = 50;
            // 
            // columnHeader9
            // 
            this.columnHeader9.Text = "Telefon";
            this.columnHeader9.Width = 50;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.adaugareToolStripMenuItem,
            this.editareToolStripMenuItem,
            this.stergereToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(126, 70);
            // 
            // adaugareToolStripMenuItem
            // 
            this.adaugareToolStripMenuItem.Name = "adaugareToolStripMenuItem";
            this.adaugareToolStripMenuItem.Size = new System.Drawing.Size(125, 22);
            this.adaugareToolStripMenuItem.Text = "Adaugare";
            this.adaugareToolStripMenuItem.Click += new System.EventHandler(this.adaugareToolStripMenuItem_Click);
            // 
            // editareToolStripMenuItem
            // 
            this.editareToolStripMenuItem.Name = "editareToolStripMenuItem";
            this.editareToolStripMenuItem.Size = new System.Drawing.Size(125, 22);
            this.editareToolStripMenuItem.Text = "Editare";
            this.editareToolStripMenuItem.Click += new System.EventHandler(this.editareToolStripMenuItem_Click);
            // 
            // stergereToolStripMenuItem
            // 
            this.stergereToolStripMenuItem.Name = "stergereToolStripMenuItem";
            this.stergereToolStripMenuItem.Size = new System.Drawing.Size(125, 22);
            this.stergereToolStripMenuItem.Text = "Stergere";
            this.stergereToolStripMenuItem.Click += new System.EventHandler(this.stergereToolStripMenuItem_Click);
            // 
            // cbCategorie
            // 
            this.cbCategorie.FormattingEnabled = true;
            this.cbCategorie.Items.AddRange(new object[] {
            "Constructii",
            "",
            "Izolatii",
            "",
            "Finisaje",
            "",
            "Metale"});
            this.cbCategorie.Location = new System.Drawing.Point(173, 262);
            this.cbCategorie.Name = "cbCategorie";
            this.cbCategorie.Size = new System.Drawing.Size(200, 21);
            this.cbCategorie.TabIndex = 6;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fILEToolStripMenuItem,
            this.gestiuneToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1491, 24);
            this.menuStrip1.TabIndex = 27;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fILEToolStripMenuItem
            // 
            this.fILEToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.salvareBinarToolStripMenuItem,
            this.deschidereBinarToolStripMenuItem,
            this.salvareXMLToolStripMenuItem,
            this.deschidereXMLToolStripMenuItem,
            this.salvareCsvToolStripMenuItem,
            this.deschidereCsvToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.fILEToolStripMenuItem.Name = "fILEToolStripMenuItem";
            this.fILEToolStripMenuItem.Size = new System.Drawing.Size(40, 20);
            this.fILEToolStripMenuItem.Text = "FILE";
            // 
            // salvareBinarToolStripMenuItem
            // 
            this.salvareBinarToolStripMenuItem.Name = "salvareBinarToolStripMenuItem";
            this.salvareBinarToolStripMenuItem.Size = new System.Drawing.Size(162, 22);
            this.salvareBinarToolStripMenuItem.Text = "Salvare Binar";
            this.salvareBinarToolStripMenuItem.Click += new System.EventHandler(this.salvareBinarToolStripMenuItem_Click);
            // 
            // deschidereBinarToolStripMenuItem
            // 
            this.deschidereBinarToolStripMenuItem.Name = "deschidereBinarToolStripMenuItem";
            this.deschidereBinarToolStripMenuItem.Size = new System.Drawing.Size(162, 22);
            this.deschidereBinarToolStripMenuItem.Text = "Deschidere Binar";
            this.deschidereBinarToolStripMenuItem.Click += new System.EventHandler(this.deschidereBinarToolStripMenuItem_Click);
            // 
            // salvareXMLToolStripMenuItem
            // 
            this.salvareXMLToolStripMenuItem.Name = "salvareXMLToolStripMenuItem";
            this.salvareXMLToolStripMenuItem.Size = new System.Drawing.Size(162, 22);
            this.salvareXMLToolStripMenuItem.Text = "Salvare XML";
            this.salvareXMLToolStripMenuItem.Click += new System.EventHandler(this.salvareXMLToolStripMenuItem_Click);
            // 
            // deschidereXMLToolStripMenuItem
            // 
            this.deschidereXMLToolStripMenuItem.Name = "deschidereXMLToolStripMenuItem";
            this.deschidereXMLToolStripMenuItem.Size = new System.Drawing.Size(162, 22);
            this.deschidereXMLToolStripMenuItem.Text = "Deschidere XML";
            this.deschidereXMLToolStripMenuItem.Click += new System.EventHandler(this.deschidereXMLToolStripMenuItem_Click);
            // 
            // salvareCsvToolStripMenuItem
            // 
            this.salvareCsvToolStripMenuItem.Name = "salvareCsvToolStripMenuItem";
            this.salvareCsvToolStripMenuItem.Size = new System.Drawing.Size(162, 22);
            this.salvareCsvToolStripMenuItem.Text = "Salvare csv";
            this.salvareCsvToolStripMenuItem.Click += new System.EventHandler(this.salvareCsvToolStripMenuItem_Click);
            // 
            // deschidereCsvToolStripMenuItem
            // 
            this.deschidereCsvToolStripMenuItem.Name = "deschidereCsvToolStripMenuItem";
            this.deschidereCsvToolStripMenuItem.Size = new System.Drawing.Size(162, 22);
            this.deschidereCsvToolStripMenuItem.Text = "Deschidere csv";
            this.deschidereCsvToolStripMenuItem.Click += new System.EventHandler(this.deschidereCsvToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(162, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // gestiuneToolStripMenuItem
            // 
            this.gestiuneToolStripMenuItem.Name = "gestiuneToolStripMenuItem";
            this.gestiuneToolStripMenuItem.Size = new System.Drawing.Size(65, 20);
            this.gestiuneToolStripMenuItem.Text = "Gestiune";
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(470, 400);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(343, 226);
            this.panel1.TabIndex = 28;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // btnImprimare
            // 
            this.btnImprimare.Location = new System.Drawing.Point(40, 533);
            this.btnImprimare.Name = "btnImprimare";
            this.btnImprimare.Size = new System.Drawing.Size(75, 23);
            this.btnImprimare.TabIndex = 29;
            this.btnImprimare.Text = "Imprima";
            this.btnImprimare.UseVisualStyleBackColor = true;
            this.btnImprimare.Click += new System.EventHandler(this.btnImprimare_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(470, 218);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(703, 150);
            this.dataGridView1.TabIndex = 30;
            // 
            // btnSalveazaBD
            // 
            this.btnSalveazaBD.Location = new System.Drawing.Point(173, 533);
            this.btnSalveazaBD.Name = "btnSalveazaBD";
            this.btnSalveazaBD.Size = new System.Drawing.Size(119, 23);
            this.btnSalveazaBD.TabIndex = 31;
            this.btnSalveazaBD.Text = "Salveaza in BD";
            this.btnSalveazaBD.UseVisualStyleBackColor = true;
            this.btnSalveazaBD.Click += new System.EventHandler(this.btnSalveazaBD_Click);
            // 
            // contractControl1
            // 
            this.contractControl1.Cantitate = 0;
            this.contractControl1.CodContract = 0;
            this.contractControl1.DataIncheiere = new System.DateTime(2025, 5, 28, 12, 31, 27, 10);
            this.contractControl1.Location = new System.Drawing.Point(1179, 27);
            this.contractControl1.Name = "contractControl1";
            this.contractControl1.Size = new System.Drawing.Size(324, 247);
            this.contractControl1.TabIndex = 32;
            this.contractControl1.ValoareTotala = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // Formular
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1491, 651);
            this.Controls.Add(this.contractControl1);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.btnSalveazaBD);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnImprimare);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.btnSalveaza);
            this.Controls.Add(this.btnAdauga);
            this.Controls.Add(this.dtDataIncheiere);
            this.Controls.Add(this.cbCategorie);
            this.Controls.Add(this.cbDenumire);
            this.Controls.Add(this.tbValTot);
            this.Controls.Add(this.tbCantitate);
            this.Controls.Add(this.tbTelefon);
            this.Controls.Add(this.tbAdresa);
            this.Controls.Add(this.tbFurnizor);
            this.Controls.Add(this.tbContract);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Formular";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Formular_Load);
            this.Resize += new System.EventHandler(this.Formular_Resize);
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox tbContract;
        private System.Windows.Forms.TextBox tbFurnizor;
        private System.Windows.Forms.TextBox tbAdresa;
        private System.Windows.Forms.TextBox tbTelefon;
        private System.Windows.Forms.TextBox tbCantitate;
        private System.Windows.Forms.TextBox tbValTot;
        private System.Windows.Forms.ComboBox cbDenumire;
        private System.Windows.Forms.DateTimePicker dtDataIncheiere;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.Button btnSalveaza;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ComboBox cbCategorie;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private System.Windows.Forms.ColumnHeader columnHeader8;
        private System.Windows.Forms.ColumnHeader columnHeader9;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fILEToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salvareBinarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deschidereBinarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salvareXMLToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deschidereXMLToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salvareCsvToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deschidereCsvToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem adaugareToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editareToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem stergereToolStripMenuItem;
        private System.Windows.Forms.Panel panel1;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.Button btnImprimare;
        private System.Windows.Forms.ToolStripMenuItem gestiuneToolStripMenuItem;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnSalveazaBD;
        private ContractControl contractControl1;
    }
}

