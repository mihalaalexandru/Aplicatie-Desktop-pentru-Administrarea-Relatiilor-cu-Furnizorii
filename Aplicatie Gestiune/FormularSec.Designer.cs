namespace Proiect
{
    partial class FormularSec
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
            this.tbContract = new System.Windows.Forms.TextBox();
            this.tbTelefon = new System.Windows.Forms.TextBox();
            this.tbFurnizor = new System.Windows.Forms.TextBox();
            this.tbAdresa = new System.Windows.Forms.TextBox();
            this.tbValTot = new System.Windows.Forms.TextBox();
            this.tbCantitate = new System.Windows.Forms.TextBox();
            this.dtDataIncheiere = new System.Windows.Forms.DateTimePicker();
            this.cbDenumire = new System.Windows.Forms.ComboBox();
            this.cbCategorie = new System.Windows.Forms.ComboBox();
            this.btnSalveaza = new System.Windows.Forms.Button();
            this.btnRenunta = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.contractControl1 = new Proiect.ContractControl();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // tbContract
            // 
            this.tbContract.Location = new System.Drawing.Point(32, 43);
            this.tbContract.Name = "tbContract";
            this.tbContract.Size = new System.Drawing.Size(100, 20);
            this.tbContract.TabIndex = 0;
            // 
            // tbTelefon
            // 
            this.tbTelefon.Location = new System.Drawing.Point(32, 407);
            this.tbTelefon.Name = "tbTelefon";
            this.tbTelefon.Size = new System.Drawing.Size(100, 20);
            this.tbTelefon.TabIndex = 1;
            // 
            // tbFurnizor
            // 
            this.tbFurnizor.Location = new System.Drawing.Point(32, 316);
            this.tbFurnizor.Name = "tbFurnizor";
            this.tbFurnizor.Size = new System.Drawing.Size(100, 20);
            this.tbFurnizor.TabIndex = 2;
            // 
            // tbAdresa
            // 
            this.tbAdresa.Location = new System.Drawing.Point(32, 361);
            this.tbAdresa.Name = "tbAdresa";
            this.tbAdresa.Size = new System.Drawing.Size(100, 20);
            this.tbAdresa.TabIndex = 3;
            // 
            // tbValTot
            // 
            this.tbValTot.Location = new System.Drawing.Point(32, 173);
            this.tbValTot.Name = "tbValTot";
            this.tbValTot.Size = new System.Drawing.Size(100, 20);
            this.tbValTot.TabIndex = 4;
            // 
            // tbCantitate
            // 
            this.tbCantitate.Location = new System.Drawing.Point(32, 127);
            this.tbCantitate.Name = "tbCantitate";
            this.tbCantitate.Size = new System.Drawing.Size(100, 20);
            this.tbCantitate.TabIndex = 5;
            // 
            // dtDataIncheiere
            // 
            this.dtDataIncheiere.Location = new System.Drawing.Point(32, 86);
            this.dtDataIncheiere.Name = "dtDataIncheiere";
            this.dtDataIncheiere.Size = new System.Drawing.Size(200, 20);
            this.dtDataIncheiere.TabIndex = 6;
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
            this.cbDenumire.Location = new System.Drawing.Point(32, 226);
            this.cbDenumire.Name = "cbDenumire";
            this.cbDenumire.Size = new System.Drawing.Size(121, 21);
            this.cbDenumire.TabIndex = 7;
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
            this.cbCategorie.Location = new System.Drawing.Point(32, 268);
            this.cbCategorie.Name = "cbCategorie";
            this.cbCategorie.Size = new System.Drawing.Size(121, 21);
            this.cbCategorie.TabIndex = 8;
            // 
            // btnSalveaza
            // 
            this.btnSalveaza.Location = new System.Drawing.Point(32, 468);
            this.btnSalveaza.Name = "btnSalveaza";
            this.btnSalveaza.Size = new System.Drawing.Size(75, 23);
            this.btnSalveaza.TabIndex = 9;
            this.btnSalveaza.Text = "Salveaza";
            this.btnSalveaza.UseVisualStyleBackColor = true;
            this.btnSalveaza.Click += new System.EventHandler(this.btnSalveaza_Click);
            // 
            // btnRenunta
            // 
            this.btnRenunta.Location = new System.Drawing.Point(157, 468);
            this.btnRenunta.Name = "btnRenunta";
            this.btnRenunta.Size = new System.Drawing.Size(75, 23);
            this.btnRenunta.TabIndex = 10;
            this.btnRenunta.Text = "Renunta";
            this.btnRenunta.UseVisualStyleBackColor = true;
            this.btnRenunta.Click += new System.EventHandler(this.btnRenunta_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // contractControl1
            // 
            this.contractControl1.Cantitate = 0;
            this.contractControl1.CodContract = 0;
            this.contractControl1.DataIncheiere = new System.DateTime(2025, 5, 28, 12, 32, 18, 548);
            this.contractControl1.Location = new System.Drawing.Point(382, 24);
            this.contractControl1.Name = "contractControl1";
            this.contractControl1.Size = new System.Drawing.Size(324, 247);
            this.contractControl1.TabIndex = 11;
            this.contractControl1.ValoareTotala = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // FormularSec
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(803, 550);
            this.Controls.Add(this.contractControl1);
            this.Controls.Add(this.btnRenunta);
            this.Controls.Add(this.btnSalveaza);
            this.Controls.Add(this.cbCategorie);
            this.Controls.Add(this.cbDenumire);
            this.Controls.Add(this.dtDataIncheiere);
            this.Controls.Add(this.tbCantitate);
            this.Controls.Add(this.tbValTot);
            this.Controls.Add(this.tbAdresa);
            this.Controls.Add(this.tbFurnizor);
            this.Controls.Add(this.tbTelefon);
            this.Controls.Add(this.tbContract);
            this.Name = "FormularSec";
            this.Text = "FormulaSec";
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnSalveaza;
        private System.Windows.Forms.Button btnRenunta;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        public System.Windows.Forms.TextBox tbContract;
        public System.Windows.Forms.TextBox tbTelefon;
        public System.Windows.Forms.TextBox tbFurnizor;
        public System.Windows.Forms.TextBox tbAdresa;
        public System.Windows.Forms.TextBox tbValTot;
        public System.Windows.Forms.TextBox tbCantitate;
        public System.Windows.Forms.DateTimePicker dtDataIncheiere;
        public System.Windows.Forms.ComboBox cbDenumire;
        public System.Windows.Forms.ComboBox cbCategorie;
        private ContractControl contractControl1;
    }
}