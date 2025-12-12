namespace Proiect
{
    partial class ContractControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tbCantitate = new System.Windows.Forms.TextBox();
            this.tbCodContract = new System.Windows.Forms.TextBox();
            this.tbValoareTotala = new System.Windows.Forms.TextBox();
            this.dtDataIncheiere = new System.Windows.Forms.DateTimePicker();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Cod Contract:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 72);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Data Incheiere:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 120);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Cantitate:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(3, 159);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(79, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Valoare Totala:";
            // 
            // tbCantitate
            // 
            this.tbCantitate.Location = new System.Drawing.Point(89, 113);
            this.tbCantitate.Name = "tbCantitate";
            this.tbCantitate.Size = new System.Drawing.Size(100, 20);
            this.tbCantitate.TabIndex = 4;
            // 
            // tbCodContract
            // 
            this.tbCodContract.Location = new System.Drawing.Point(89, 19);
            this.tbCodContract.Name = "tbCodContract";
            this.tbCodContract.Size = new System.Drawing.Size(100, 20);
            this.tbCodContract.TabIndex = 5;
            // 
            // tbValoareTotala
            // 
            this.tbValoareTotala.Location = new System.Drawing.Point(89, 156);
            this.tbValoareTotala.Name = "tbValoareTotala";
            this.tbValoareTotala.Size = new System.Drawing.Size(100, 20);
            this.tbValoareTotala.TabIndex = 6;
            // 
            // dtDataIncheiere
            // 
            this.dtDataIncheiere.Location = new System.Drawing.Point(89, 72);
            this.dtDataIncheiere.Name = "dtDataIncheiere";
            this.dtDataIncheiere.Size = new System.Drawing.Size(200, 20);
            this.dtDataIncheiere.TabIndex = 7;
            // 
            // ContractControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dtDataIncheiere);
            this.Controls.Add(this.tbValoareTotala);
            this.Controls.Add(this.tbCodContract);
            this.Controls.Add(this.tbCantitate);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "ContractControl";
            this.Size = new System.Drawing.Size(324, 247);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbCantitate;
        private System.Windows.Forms.TextBox tbCodContract;
        private System.Windows.Forms.TextBox tbValoareTotala;
        private System.Windows.Forms.DateTimePicker dtDataIncheiere;
    }
}
