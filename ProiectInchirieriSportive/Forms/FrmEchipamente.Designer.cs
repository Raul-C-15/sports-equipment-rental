namespace ProiectInchirieriSportive.Forms
{
    partial class FrmEchipamente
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
            this.dgvEchipamente = new System.Windows.Forms.DataGridView();
            this.lblTitlu = new System.Windows.Forms.Label();
            this.lblCautare = new System.Windows.Forms.Label();
            this.txtCautare = new System.Windows.Forms.TextBox();
            this.btnCauta = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnCurata = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            this.btnModifica = new System.Windows.Forms.Button();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.cmbStare = new System.Windows.Forms.ComboBox();
            this.lblStare = new System.Windows.Forms.Label();
            this.txtStocDisponibil = new System.Windows.Forms.TextBox();
            this.lblStocDisponibil = new System.Windows.Forms.Label();
            this.txtStocTotal = new System.Windows.Forms.TextBox();
            this.lblStocTotal = new System.Windows.Forms.Label();
            this.txtPretPeZi = new System.Windows.Forms.TextBox();
            this.lblPretPeZi = new System.Windows.Forms.Label();
            this.txtCategorie = new System.Windows.Forms.TextBox();
            this.lblCategorie = new System.Windows.Forms.Label();
            this.txtDenumire = new System.Windows.Forms.TextBox();
            this.lblDenumire = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEchipamente)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvEchipamente
            // 
            this.dgvEchipamente.AllowUserToAddRows = false;
            this.dgvEchipamente.AllowUserToDeleteRows = false;
            this.dgvEchipamente.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEchipamente.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEchipamente.Location = new System.Drawing.Point(30, 120);
            this.dgvEchipamente.Name = "dgvEchipamente";
            this.dgvEchipamente.ReadOnly = true;
            this.dgvEchipamente.RowHeadersWidth = 82;
            this.dgvEchipamente.RowTemplate.Height = 33;
            this.dgvEchipamente.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEchipamente.Size = new System.Drawing.Size(580, 417);
            this.dgvEchipamente.TabIndex = 0;
            this.dgvEchipamente.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEchipamente_CellClick);
            // 
            // lblTitlu
            // 
            this.lblTitlu.AutoSize = true;
            this.lblTitlu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitlu.Location = new System.Drawing.Point(30, 20);
            this.lblTitlu.Name = "lblTitlu";
            this.lblTitlu.Size = new System.Drawing.Size(415, 45);
            this.lblTitlu.TabIndex = 1;
            this.lblTitlu.Text = "Administrare echipamente";
            // 
            // lblCautare
            // 
            this.lblCautare.Location = new System.Drawing.Point(30, 75);
            this.lblCautare.Name = "lblCautare";
            this.lblCautare.Size = new System.Drawing.Size(80, 25);
            this.lblCautare.TabIndex = 2;
            this.lblCautare.Text = "Cauta";
            // 
            // txtCautare
            // 
            this.txtCautare.Location = new System.Drawing.Point(99, 72);
            this.txtCautare.Name = "txtCautare";
            this.txtCautare.Size = new System.Drawing.Size(265, 31);
            this.txtCautare.TabIndex = 3;
            // 
            // btnCauta
            // 
            this.btnCauta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnCauta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCauta.ForeColor = System.Drawing.Color.White;
            this.btnCauta.Location = new System.Drawing.Point(400, 59);
            this.btnCauta.Name = "btnCauta";
            this.btnCauta.Size = new System.Drawing.Size(90, 45);
            this.btnCauta.TabIndex = 4;
            this.btnCauta.Text = "Cauta";
            this.btnCauta.UseVisualStyleBackColor = false;
            this.btnCauta.Click += new System.EventHandler(this.btnCauta_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.Red;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(520, 59);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(90, 45);
            this.btnReset.TabIndex = 5;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnCurata);
            this.panel1.Controls.Add(this.btnSterge);
            this.panel1.Controls.Add(this.btnModifica);
            this.panel1.Controls.Add(this.btnAdauga);
            this.panel1.Controls.Add(this.cmbStare);
            this.panel1.Controls.Add(this.lblStare);
            this.panel1.Controls.Add(this.txtStocDisponibil);
            this.panel1.Controls.Add(this.lblStocDisponibil);
            this.panel1.Controls.Add(this.txtStocTotal);
            this.panel1.Controls.Add(this.lblStocTotal);
            this.panel1.Controls.Add(this.txtPretPeZi);
            this.panel1.Controls.Add(this.lblPretPeZi);
            this.panel1.Controls.Add(this.txtCategorie);
            this.panel1.Controls.Add(this.lblCategorie);
            this.panel1.Controls.Add(this.txtDenumire);
            this.panel1.Controls.Add(this.lblDenumire);
            this.panel1.Location = new System.Drawing.Point(642, 20);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(270, 517);
            this.panel1.TabIndex = 6;
            // 
            // btnCurata
            // 
            this.btnCurata.BackColor = System.Drawing.Color.Black;
            this.btnCurata.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCurata.ForeColor = System.Drawing.Color.White;
            this.btnCurata.Location = new System.Drawing.Point(143, 463);
            this.btnCurata.Name = "btnCurata";
            this.btnCurata.Size = new System.Drawing.Size(109, 36);
            this.btnCurata.TabIndex = 18;
            this.btnCurata.Text = "Refresh";
            this.btnCurata.UseVisualStyleBackColor = false;
            this.btnCurata.Click += new System.EventHandler(this.btnCurata_Click);
            // 
            // btnSterge
            // 
            this.btnSterge.BackColor = System.Drawing.Color.Red;
            this.btnSterge.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSterge.ForeColor = System.Drawing.Color.White;
            this.btnSterge.Location = new System.Drawing.Point(19, 463);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Size = new System.Drawing.Size(96, 36);
            this.btnSterge.TabIndex = 17;
            this.btnSterge.Text = "Sterge";
            this.btnSterge.UseVisualStyleBackColor = false;
            this.btnSterge.Click += new System.EventHandler(this.btnSterge_Click);
            // 
            // btnModifica
            // 
            this.btnModifica.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnModifica.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModifica.ForeColor = System.Drawing.Color.White;
            this.btnModifica.Location = new System.Drawing.Point(143, 405);
            this.btnModifica.Name = "btnModifica";
            this.btnModifica.Size = new System.Drawing.Size(109, 40);
            this.btnModifica.TabIndex = 16;
            this.btnModifica.Text = "Editeaza";
            this.btnModifica.UseVisualStyleBackColor = false;
            this.btnModifica.Click += new System.EventHandler(this.btnModifica_Click);
            // 
            // btnAdauga
            // 
            this.btnAdauga.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnAdauga.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdauga.ForeColor = System.Drawing.Color.White;
            this.btnAdauga.Location = new System.Drawing.Point(19, 405);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(96, 40);
            this.btnAdauga.TabIndex = 15;
            this.btnAdauga.Text = "Adauga";
            this.btnAdauga.UseVisualStyleBackColor = false;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);
            // 
            // cmbStare
            // 
            this.cmbStare.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStare.FormattingEnabled = true;
            this.cmbStare.Items.AddRange(new object[] {
            "Foarte buna",
            "",
            "Buna",
            "",
            "Uzata",
            "",
            "Necesita reparatii"});
            this.cmbStare.Location = new System.Drawing.Point(25, 350);
            this.cmbStare.Name = "cmbStare";
            this.cmbStare.Size = new System.Drawing.Size(220, 33);
            this.cmbStare.TabIndex = 14;
            // 
            // lblStare
            // 
            this.lblStare.Location = new System.Drawing.Point(20, 321);
            this.lblStare.Name = "lblStare";
            this.lblStare.Size = new System.Drawing.Size(156, 25);
            this.lblStare.TabIndex = 13;
            this.lblStare.Text = "Stare";
            // 
            // txtStocDisponibil
            // 
            this.txtStocDisponibil.Location = new System.Drawing.Point(25, 287);
            this.txtStocDisponibil.Name = "txtStocDisponibil";
            this.txtStocDisponibil.Size = new System.Drawing.Size(220, 31);
            this.txtStocDisponibil.TabIndex = 12;
            // 
            // lblStocDisponibil
            // 
            this.lblStocDisponibil.Location = new System.Drawing.Point(20, 259);
            this.lblStocDisponibil.Name = "lblStocDisponibil";
            this.lblStocDisponibil.Size = new System.Drawing.Size(156, 25);
            this.lblStocDisponibil.TabIndex = 11;
            this.lblStocDisponibil.Text = "Stoc disponibil";
            // 
            // txtStocTotal
            // 
            this.txtStocTotal.Location = new System.Drawing.Point(25, 225);
            this.txtStocTotal.Name = "txtStocTotal";
            this.txtStocTotal.Size = new System.Drawing.Size(220, 31);
            this.txtStocTotal.TabIndex = 10;
            // 
            // lblStocTotal
            // 
            this.lblStocTotal.Location = new System.Drawing.Point(20, 197);
            this.lblStocTotal.Name = "lblStocTotal";
            this.lblStocTotal.Size = new System.Drawing.Size(120, 25);
            this.lblStocTotal.TabIndex = 9;
            this.lblStocTotal.Text = "Stoc total";
            // 
            // txtPretPeZi
            // 
            this.txtPretPeZi.Location = new System.Drawing.Point(25, 163);
            this.txtPretPeZi.Name = "txtPretPeZi";
            this.txtPretPeZi.Size = new System.Drawing.Size(220, 31);
            this.txtPretPeZi.TabIndex = 8;
            // 
            // lblPretPeZi
            // 
            this.lblPretPeZi.Location = new System.Drawing.Point(20, 135);
            this.lblPretPeZi.Name = "lblPretPeZi";
            this.lblPretPeZi.Size = new System.Drawing.Size(120, 25);
            this.lblPretPeZi.TabIndex = 7;
            this.lblPretPeZi.Text = "Pret pe zi";
            // 
            // txtCategorie
            // 
            this.txtCategorie.Location = new System.Drawing.Point(25, 101);
            this.txtCategorie.Name = "txtCategorie";
            this.txtCategorie.Size = new System.Drawing.Size(220, 31);
            this.txtCategorie.TabIndex = 6;
            // 
            // lblCategorie
            // 
            this.lblCategorie.Location = new System.Drawing.Point(20, 73);
            this.lblCategorie.Name = "lblCategorie";
            this.lblCategorie.Size = new System.Drawing.Size(120, 25);
            this.lblCategorie.TabIndex = 5;
            this.lblCategorie.Text = "Categorie";
            // 
            // txtDenumire
            // 
            this.txtDenumire.Location = new System.Drawing.Point(25, 39);
            this.txtDenumire.Name = "txtDenumire";
            this.txtDenumire.Size = new System.Drawing.Size(220, 31);
            this.txtDenumire.TabIndex = 4;
            // 
            // lblDenumire
            // 
            this.lblDenumire.Location = new System.Drawing.Point(20, 11);
            this.lblDenumire.Name = "lblDenumire";
            this.lblDenumire.Size = new System.Drawing.Size(120, 25);
            this.lblDenumire.TabIndex = 3;
            this.lblDenumire.Text = "Denumire";
            // 
            // FrmEchipamente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(924, 549);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnCauta);
            this.Controls.Add(this.txtCautare);
            this.Controls.Add(this.lblCautare);
            this.Controls.Add(this.lblTitlu);
            this.Controls.Add(this.dgvEchipamente);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmEchipamente";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Administrare echipamente";
            ((System.ComponentModel.ISupportInitialize)(this.dgvEchipamente)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvEchipamente;
        private System.Windows.Forms.Label lblTitlu;
        private System.Windows.Forms.Label lblCautare;
        private System.Windows.Forms.TextBox txtCautare;
        private System.Windows.Forms.Button btnCauta;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblCategorie;
        private System.Windows.Forms.TextBox txtDenumire;
        private System.Windows.Forms.Label lblDenumire;
        private System.Windows.Forms.TextBox txtCategorie;
        private System.Windows.Forms.ComboBox cmbStare;
        private System.Windows.Forms.Label lblStare;
        private System.Windows.Forms.TextBox txtStocDisponibil;
        private System.Windows.Forms.Label lblStocDisponibil;
        private System.Windows.Forms.TextBox txtStocTotal;
        private System.Windows.Forms.Label lblStocTotal;
        private System.Windows.Forms.TextBox txtPretPeZi;
        private System.Windows.Forms.Label lblPretPeZi;
        private System.Windows.Forms.Button btnSterge;
        private System.Windows.Forms.Button btnModifica;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.Button btnCurata;
    }
}