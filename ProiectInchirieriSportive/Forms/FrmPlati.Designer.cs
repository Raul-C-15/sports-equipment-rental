namespace ProiectInchirieriSportive.Forms
{
    partial class FrmPlati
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
            this.lblTitlu = new System.Windows.Forms.Label();
            this.lblCautare = new System.Windows.Forms.Label();
            this.txtCautare = new System.Windows.Forms.TextBox();
            this.btnCauta = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.dgvPlati = new System.Windows.Forms.DataGridView();
            this.pnlForm = new System.Windows.Forms.Panel();
            this.btnCurata = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            this.btnModifica = new System.Windows.Forms.Button();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.cmbMetodaPlata = new System.Windows.Forms.ComboBox();
            this.txtSuma = new System.Windows.Forms.TextBox();
            this.lblMetodaPlata = new System.Windows.Forms.Label();
            this.dtpDataPlata = new System.Windows.Forms.DateTimePicker();
            this.lblDataPlata = new System.Windows.Forms.Label();
            this.lblSuma = new System.Windows.Forms.Label();
            this.cmbInchiriere = new System.Windows.Forms.ComboBox();
            this.lblInchiriere = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlati)).BeginInit();
            this.pnlForm.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitlu
            // 
            this.lblTitlu.AutoSize = true;
            this.lblTitlu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitlu.Location = new System.Drawing.Point(26, 24);
            this.lblTitlu.Name = "lblTitlu";
            this.lblTitlu.Size = new System.Drawing.Size(291, 45);
            this.lblTitlu.TabIndex = 0;
            this.lblTitlu.Text = "Administrare plati";
            // 
            // lblCautare
            // 
            this.lblCautare.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCautare.Location = new System.Drawing.Point(29, 81);
            this.lblCautare.Name = "lblCautare";
            this.lblCautare.Size = new System.Drawing.Size(80, 31);
            this.lblCautare.TabIndex = 2;
            this.lblCautare.Text = "Cauta";
            // 
            // txtCautare
            // 
            this.txtCautare.Location = new System.Drawing.Point(115, 81);
            this.txtCautare.Name = "txtCautare";
            this.txtCautare.Size = new System.Drawing.Size(260, 31);
            this.txtCautare.TabIndex = 3;
            // 
            // btnCauta
            // 
            this.btnCauta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnCauta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCauta.ForeColor = System.Drawing.Color.White;
            this.btnCauta.Location = new System.Drawing.Point(391, 72);
            this.btnCauta.Name = "btnCauta";
            this.btnCauta.Size = new System.Drawing.Size(101, 48);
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
            this.btnReset.Location = new System.Drawing.Point(498, 72);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(101, 48);
            this.btnReset.TabIndex = 5;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // dgvPlati
            // 
            this.dgvPlati.AllowUserToAddRows = false;
            this.dgvPlati.AllowUserToDeleteRows = false;
            this.dgvPlati.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPlati.BackgroundColor = System.Drawing.Color.White;
            this.dgvPlati.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPlati.Location = new System.Drawing.Point(34, 126);
            this.dgvPlati.Name = "dgvPlati";
            this.dgvPlati.ReadOnly = true;
            this.dgvPlati.RowHeadersWidth = 82;
            this.dgvPlati.RowTemplate.Height = 33;
            this.dgvPlati.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPlati.Size = new System.Drawing.Size(620, 411);
            this.dgvPlati.TabIndex = 6;
            this.dgvPlati.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPlati_CellClick);
            // 
            // pnlForm
            // 
            this.pnlForm.Controls.Add(this.btnCurata);
            this.pnlForm.Controls.Add(this.btnSterge);
            this.pnlForm.Controls.Add(this.btnModifica);
            this.pnlForm.Controls.Add(this.btnAdauga);
            this.pnlForm.Controls.Add(this.cmbMetodaPlata);
            this.pnlForm.Controls.Add(this.txtSuma);
            this.pnlForm.Controls.Add(this.lblMetodaPlata);
            this.pnlForm.Controls.Add(this.dtpDataPlata);
            this.pnlForm.Controls.Add(this.lblDataPlata);
            this.pnlForm.Controls.Add(this.lblSuma);
            this.pnlForm.Controls.Add(this.cmbInchiriere);
            this.pnlForm.Controls.Add(this.lblInchiriere);
            this.pnlForm.Location = new System.Drawing.Point(660, 126);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Size = new System.Drawing.Size(280, 411);
            this.pnlForm.TabIndex = 7;
            // 
            // btnCurata
            // 
            this.btnCurata.BackColor = System.Drawing.Color.Black;
            this.btnCurata.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCurata.ForeColor = System.Drawing.Color.White;
            this.btnCurata.Location = new System.Drawing.Point(139, 347);
            this.btnCurata.Name = "btnCurata";
            this.btnCurata.Size = new System.Drawing.Size(115, 47);
            this.btnCurata.TabIndex = 15;
            this.btnCurata.Text = "Refresh";
            this.btnCurata.UseVisualStyleBackColor = false;
            this.btnCurata.Click += new System.EventHandler(this.btnCurata_Click);
            // 
            // btnSterge
            // 
            this.btnSterge.BackColor = System.Drawing.Color.Red;
            this.btnSterge.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSterge.ForeColor = System.Drawing.Color.White;
            this.btnSterge.Location = new System.Drawing.Point(25, 347);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Size = new System.Drawing.Size(108, 47);
            this.btnSterge.TabIndex = 14;
            this.btnSterge.Text = "Sterge";
            this.btnSterge.UseVisualStyleBackColor = false;
            this.btnSterge.Click += new System.EventHandler(this.btnSterge_Click);
            // 
            // btnModifica
            // 
            this.btnModifica.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnModifica.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModifica.ForeColor = System.Drawing.Color.White;
            this.btnModifica.Location = new System.Drawing.Point(140, 294);
            this.btnModifica.Name = "btnModifica";
            this.btnModifica.Size = new System.Drawing.Size(115, 47);
            this.btnModifica.TabIndex = 13;
            this.btnModifica.Text = "Editeaza";
            this.btnModifica.UseVisualStyleBackColor = false;
            this.btnModifica.Click += new System.EventHandler(this.btnModifica_Click);
            // 
            // btnAdauga
            // 
            this.btnAdauga.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnAdauga.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdauga.ForeColor = System.Drawing.Color.White;
            this.btnAdauga.Location = new System.Drawing.Point(25, 294);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(108, 47);
            this.btnAdauga.TabIndex = 12;
            this.btnAdauga.Text = "Adauga";
            this.btnAdauga.UseVisualStyleBackColor = false;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);
            // 
            // cmbMetodaPlata
            // 
            this.cmbMetodaPlata.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMetodaPlata.FormattingEnabled = true;
            this.cmbMetodaPlata.Items.AddRange(new object[] {
            "Cash",
            "Card",
            "Transfer bancar"});
            this.cmbMetodaPlata.Location = new System.Drawing.Point(25, 237);
            this.cmbMetodaPlata.Name = "cmbMetodaPlata";
            this.cmbMetodaPlata.Size = new System.Drawing.Size(230, 33);
            this.cmbMetodaPlata.TabIndex = 11;
            // 
            // txtSuma
            // 
            this.txtSuma.Location = new System.Drawing.Point(25, 115);
            this.txtSuma.Name = "txtSuma";
            this.txtSuma.Size = new System.Drawing.Size(230, 31);
            this.txtSuma.TabIndex = 9;
            // 
            // lblMetodaPlata
            // 
            this.lblMetodaPlata.Location = new System.Drawing.Point(20, 211);
            this.lblMetodaPlata.Name = "lblMetodaPlata";
            this.lblMetodaPlata.Size = new System.Drawing.Size(245, 25);
            this.lblMetodaPlata.TabIndex = 6;
            this.lblMetodaPlata.Text = "Metoda plata";
            // 
            // dtpDataPlata
            // 
            this.dtpDataPlata.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDataPlata.Location = new System.Drawing.Point(25, 177);
            this.dtpDataPlata.Name = "dtpDataPlata";
            this.dtpDataPlata.Size = new System.Drawing.Size(230, 31);
            this.dtpDataPlata.TabIndex = 5;
            // 
            // lblDataPlata
            // 
            this.lblDataPlata.Location = new System.Drawing.Point(20, 149);
            this.lblDataPlata.Name = "lblDataPlata";
            this.lblDataPlata.Size = new System.Drawing.Size(152, 25);
            this.lblDataPlata.TabIndex = 4;
            this.lblDataPlata.Text = "Data plata";
            // 
            // lblSuma
            // 
            this.lblSuma.Location = new System.Drawing.Point(20, 85);
            this.lblSuma.Name = "lblSuma";
            this.lblSuma.Size = new System.Drawing.Size(120, 25);
            this.lblSuma.TabIndex = 2;
            this.lblSuma.Text = "Suma";
            // 
            // cmbInchiriere
            // 
            this.cmbInchiriere.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInchiriere.FormattingEnabled = true;
            this.cmbInchiriere.Location = new System.Drawing.Point(25, 49);
            this.cmbInchiriere.Name = "cmbInchiriere";
            this.cmbInchiriere.Size = new System.Drawing.Size(230, 33);
            this.cmbInchiriere.TabIndex = 1;
            // 
            // lblInchiriere
            // 
            this.lblInchiriere.Location = new System.Drawing.Point(20, 21);
            this.lblInchiriere.Name = "lblInchiriere";
            this.lblInchiriere.Size = new System.Drawing.Size(120, 25);
            this.lblInchiriere.TabIndex = 0;
            this.lblInchiriere.Text = "Inchirere";
            // 
            // FrmPlati
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(954, 549);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.dgvPlati);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnCauta);
            this.Controls.Add(this.txtCautare);
            this.Controls.Add(this.lblCautare);
            this.Controls.Add(this.lblTitlu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmPlati";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Administrare plati";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmPlati_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlati)).EndInit();
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitlu;
        private System.Windows.Forms.Label lblCautare;
        private System.Windows.Forms.TextBox txtCautare;
        private System.Windows.Forms.Button btnCauta;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.DataGridView dgvPlati;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Button btnCurata;
        private System.Windows.Forms.Button btnSterge;
        private System.Windows.Forms.Button btnModifica;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.ComboBox cmbMetodaPlata;
        private System.Windows.Forms.TextBox txtSuma;
        private System.Windows.Forms.Label lblMetodaPlata;
        private System.Windows.Forms.DateTimePicker dtpDataPlata;
        private System.Windows.Forms.Label lblDataPlata;
        private System.Windows.Forms.Label lblSuma;
        private System.Windows.Forms.ComboBox cmbInchiriere;
        private System.Windows.Forms.Label lblInchiriere;
    }
}