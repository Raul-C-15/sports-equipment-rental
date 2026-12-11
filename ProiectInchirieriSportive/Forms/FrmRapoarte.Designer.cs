namespace ProiectInchirieriSportive.Forms
{
    partial class FrmRapoarte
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
            this.dgvRapoarte = new System.Windows.Forms.DataGridView();
            this.pnlForm = new System.Windows.Forms.Panel();
            this.btnCurata = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            this.btnModifica = new System.Windows.Forms.Button();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.txtTitlu = new System.Windows.Forms.TextBox();
            this.dtpDataGenerare = new System.Windows.Forms.DateTimePicker();
            this.lblDataGenerare = new System.Windows.Forms.Label();
            this.lblDescriere = new System.Windows.Forms.Label();
            this.lblTitluRaport = new System.Windows.Forms.Label();
            this.txtDescriere = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapoarte)).BeginInit();
            this.pnlForm.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitlu
            // 
            this.lblTitlu.AutoSize = true;
            this.lblTitlu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitlu.Location = new System.Drawing.Point(23, 18);
            this.lblTitlu.Name = "lblTitlu";
            this.lblTitlu.Size = new System.Drawing.Size(354, 45);
            this.lblTitlu.TabIndex = 2;
            this.lblTitlu.Text = "Administrare rapoarte";
            // 
            // lblCautare
            // 
            this.lblCautare.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCautare.Location = new System.Drawing.Point(26, 74);
            this.lblCautare.Name = "lblCautare";
            this.lblCautare.Size = new System.Drawing.Size(80, 34);
            this.lblCautare.TabIndex = 4;
            this.lblCautare.Text = "Cauta";
            // 
            // txtCautare
            // 
            this.txtCautare.Location = new System.Drawing.Point(112, 74);
            this.txtCautare.Name = "txtCautare";
            this.txtCautare.Size = new System.Drawing.Size(260, 31);
            this.txtCautare.TabIndex = 5;
            // 
            // btnCauta
            // 
            this.btnCauta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnCauta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCauta.ForeColor = System.Drawing.Color.White;
            this.btnCauta.Location = new System.Drawing.Point(402, 65);
            this.btnCauta.Name = "btnCauta";
            this.btnCauta.Size = new System.Drawing.Size(101, 48);
            this.btnCauta.TabIndex = 6;
            this.btnCauta.Text = "Cauta";
            this.btnCauta.UseVisualStyleBackColor = false;
            this.btnCauta.Click += new System.EventHandler(this.btnCauta_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.Red;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(509, 65);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(101, 48);
            this.btnReset.TabIndex = 7;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // dgvRapoarte
            // 
            this.dgvRapoarte.AllowUserToAddRows = false;
            this.dgvRapoarte.AllowUserToDeleteRows = false;
            this.dgvRapoarte.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRapoarte.BackgroundColor = System.Drawing.Color.White;
            this.dgvRapoarte.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRapoarte.Location = new System.Drawing.Point(31, 119);
            this.dgvRapoarte.Name = "dgvRapoarte";
            this.dgvRapoarte.ReadOnly = true;
            this.dgvRapoarte.RowHeadersWidth = 82;
            this.dgvRapoarte.RowTemplate.Height = 33;
            this.dgvRapoarte.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRapoarte.Size = new System.Drawing.Size(620, 411);
            this.dgvRapoarte.TabIndex = 8;
            this.dgvRapoarte.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRapoarte_CellClick);
            // 
            // pnlForm
            // 
            this.pnlForm.Controls.Add(this.txtDescriere);
            this.pnlForm.Controls.Add(this.btnCurata);
            this.pnlForm.Controls.Add(this.btnSterge);
            this.pnlForm.Controls.Add(this.btnModifica);
            this.pnlForm.Controls.Add(this.btnAdauga);
            this.pnlForm.Controls.Add(this.txtTitlu);
            this.pnlForm.Controls.Add(this.dtpDataGenerare);
            this.pnlForm.Controls.Add(this.lblDataGenerare);
            this.pnlForm.Controls.Add(this.lblDescriere);
            this.pnlForm.Controls.Add(this.lblTitluRaport);
            this.pnlForm.Location = new System.Drawing.Point(657, 119);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Size = new System.Drawing.Size(280, 411);
            this.pnlForm.TabIndex = 9;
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
            // txtTitlu
            // 
            this.txtTitlu.Location = new System.Drawing.Point(25, 51);
            this.txtTitlu.Name = "txtTitlu";
            this.txtTitlu.Size = new System.Drawing.Size(230, 31);
            this.txtTitlu.TabIndex = 9;
            // 
            // dtpDataGenerare
            // 
            this.dtpDataGenerare.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDataGenerare.Location = new System.Drawing.Point(25, 177);
            this.dtpDataGenerare.Name = "dtpDataGenerare";
            this.dtpDataGenerare.Size = new System.Drawing.Size(230, 31);
            this.dtpDataGenerare.TabIndex = 5;
            // 
            // lblDataGenerare
            // 
            this.lblDataGenerare.Location = new System.Drawing.Point(20, 149);
            this.lblDataGenerare.Name = "lblDataGenerare";
            this.lblDataGenerare.Size = new System.Drawing.Size(152, 25);
            this.lblDataGenerare.TabIndex = 4;
            this.lblDataGenerare.Text = "Data generare";
            // 
            // lblDescriere
            // 
            this.lblDescriere.Location = new System.Drawing.Point(20, 85);
            this.lblDescriere.Name = "lblDescriere";
            this.lblDescriere.Size = new System.Drawing.Size(120, 25);
            this.lblDescriere.TabIndex = 2;
            this.lblDescriere.Text = "Descriere";
            // 
            // lblTitluRaport
            // 
            this.lblTitluRaport.Location = new System.Drawing.Point(20, 21);
            this.lblTitluRaport.Name = "lblTitluRaport";
            this.lblTitluRaport.Size = new System.Drawing.Size(120, 25);
            this.lblTitluRaport.TabIndex = 0;
            this.lblTitluRaport.Text = "Titlu";
            // 
            // txtDescriere
            // 
            this.txtDescriere.Location = new System.Drawing.Point(24, 113);
            this.txtDescriere.Name = "txtDescriere";
            this.txtDescriere.Size = new System.Drawing.Size(230, 31);
            this.txtDescriere.TabIndex = 16;
            // 
            // FrmRapoarte
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(958, 549);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.dgvRapoarte);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnCauta);
            this.Controls.Add(this.txtCautare);
            this.Controls.Add(this.lblCautare);
            this.Controls.Add(this.lblTitlu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmRapoarte";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Administrare rapoarte";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmRapoarte_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapoarte)).EndInit();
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
        private System.Windows.Forms.DataGridView dgvRapoarte;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.TextBox txtDescriere;
        private System.Windows.Forms.Button btnCurata;
        private System.Windows.Forms.Button btnSterge;
        private System.Windows.Forms.Button btnModifica;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.TextBox txtTitlu;
        private System.Windows.Forms.DateTimePicker dtpDataGenerare;
        private System.Windows.Forms.Label lblDataGenerare;
        private System.Windows.Forms.Label lblDescriere;
        private System.Windows.Forms.Label lblTitluRaport;
    }
}