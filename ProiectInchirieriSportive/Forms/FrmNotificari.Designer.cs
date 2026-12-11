namespace ProiectInchirieriSportive.Forms
{
    partial class FrmNotificari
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
            this.dgvNotificari = new System.Windows.Forms.DataGridView();
            this.pnlForm = new System.Windows.Forms.Panel();
            this.txtMesaj = new System.Windows.Forms.TextBox();
            this.btnCurata = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            this.btnModifica = new System.Windows.Forms.Button();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.txtTitlu = new System.Windows.Forms.TextBox();
            this.dtpDataNotificare = new System.Windows.Forms.DateTimePicker();
            this.lblDataNotificare = new System.Windows.Forms.Label();
            this.lblMesaj = new System.Windows.Forms.Label();
            this.lblTitluNotificare = new System.Windows.Forms.Label();
            this.chkCitita = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotificari)).BeginInit();
            this.pnlForm.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitlu
            // 
            this.lblTitlu.AutoSize = true;
            this.lblTitlu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitlu.Location = new System.Drawing.Point(22, 19);
            this.lblTitlu.Name = "lblTitlu";
            this.lblTitlu.Size = new System.Drawing.Size(359, 45);
            this.lblTitlu.TabIndex = 3;
            this.lblTitlu.Text = "Administrare notificari";
            // 
            // lblCautare
            // 
            this.lblCautare.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCautare.Location = new System.Drawing.Point(25, 76);
            this.lblCautare.Name = "lblCautare";
            this.lblCautare.Size = new System.Drawing.Size(80, 34);
            this.lblCautare.TabIndex = 5;
            this.lblCautare.Text = "Cauta";
            // 
            // txtCautare
            // 
            this.txtCautare.Location = new System.Drawing.Point(111, 76);
            this.txtCautare.Name = "txtCautare";
            this.txtCautare.Size = new System.Drawing.Size(260, 31);
            this.txtCautare.TabIndex = 6;
            // 
            // btnCauta
            // 
            this.btnCauta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnCauta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCauta.ForeColor = System.Drawing.Color.White;
            this.btnCauta.Location = new System.Drawing.Point(399, 67);
            this.btnCauta.Name = "btnCauta";
            this.btnCauta.Size = new System.Drawing.Size(101, 48);
            this.btnCauta.TabIndex = 7;
            this.btnCauta.Text = "Cauta";
            this.btnCauta.UseVisualStyleBackColor = false;
            this.btnCauta.Click += new System.EventHandler(this.btnCauta_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.Red;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(516, 67);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(101, 48);
            this.btnReset.TabIndex = 8;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // dgvNotificari
            // 
            this.dgvNotificari.AllowUserToAddRows = false;
            this.dgvNotificari.AllowUserToDeleteRows = false;
            this.dgvNotificari.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNotificari.BackgroundColor = System.Drawing.Color.White;
            this.dgvNotificari.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNotificari.Location = new System.Drawing.Point(30, 121);
            this.dgvNotificari.Name = "dgvNotificari";
            this.dgvNotificari.ReadOnly = true;
            this.dgvNotificari.RowHeadersWidth = 82;
            this.dgvNotificari.RowTemplate.Height = 33;
            this.dgvNotificari.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNotificari.Size = new System.Drawing.Size(620, 411);
            this.dgvNotificari.TabIndex = 9;
            this.dgvNotificari.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNotificari_CellClick);
            // 
            // pnlForm
            // 
            this.pnlForm.Controls.Add(this.chkCitita);
            this.pnlForm.Controls.Add(this.txtMesaj);
            this.pnlForm.Controls.Add(this.btnCurata);
            this.pnlForm.Controls.Add(this.btnSterge);
            this.pnlForm.Controls.Add(this.btnModifica);
            this.pnlForm.Controls.Add(this.btnAdauga);
            this.pnlForm.Controls.Add(this.txtTitlu);
            this.pnlForm.Controls.Add(this.dtpDataNotificare);
            this.pnlForm.Controls.Add(this.lblDataNotificare);
            this.pnlForm.Controls.Add(this.lblMesaj);
            this.pnlForm.Controls.Add(this.lblTitluNotificare);
            this.pnlForm.Location = new System.Drawing.Point(656, 121);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Size = new System.Drawing.Size(280, 411);
            this.pnlForm.TabIndex = 10;
            // 
            // txtMesaj
            // 
            this.txtMesaj.Location = new System.Drawing.Point(24, 113);
            this.txtMesaj.Name = "txtMesaj";
            this.txtMesaj.Size = new System.Drawing.Size(230, 31);
            this.txtMesaj.TabIndex = 16;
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
            // dtpDataNotificare
            // 
            this.dtpDataNotificare.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDataNotificare.Location = new System.Drawing.Point(25, 177);
            this.dtpDataNotificare.Name = "dtpDataNotificare";
            this.dtpDataNotificare.Size = new System.Drawing.Size(230, 31);
            this.dtpDataNotificare.TabIndex = 5;
            // 
            // lblDataNotificare
            // 
            this.lblDataNotificare.Location = new System.Drawing.Point(20, 149);
            this.lblDataNotificare.Name = "lblDataNotificare";
            this.lblDataNotificare.Size = new System.Drawing.Size(152, 25);
            this.lblDataNotificare.TabIndex = 4;
            this.lblDataNotificare.Text = "Data notificare";
            // 
            // lblMesaj
            // 
            this.lblMesaj.Location = new System.Drawing.Point(20, 85);
            this.lblMesaj.Name = "lblMesaj";
            this.lblMesaj.Size = new System.Drawing.Size(120, 25);
            this.lblMesaj.TabIndex = 2;
            this.lblMesaj.Text = "Mesaj";
            // 
            // lblTitluNotificare
            // 
            this.lblTitluNotificare.Location = new System.Drawing.Point(20, 21);
            this.lblTitluNotificare.Name = "lblTitluNotificare";
            this.lblTitluNotificare.Size = new System.Drawing.Size(120, 25);
            this.lblTitluNotificare.TabIndex = 0;
            this.lblTitluNotificare.Text = "Titlu";
            // 
            // chkCitita
            // 
            this.chkCitita.AutoSize = true;
            this.chkCitita.Location = new System.Drawing.Point(161, 227);
            this.chkCitita.Name = "chkCitita";
            this.chkCitita.Size = new System.Drawing.Size(93, 29);
            this.chkCitita.TabIndex = 17;
            this.chkCitita.Text = "Citita";
            this.chkCitita.UseVisualStyleBackColor = true;
            // 
            // FrmNotificari
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(953, 549);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.dgvNotificari);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnCauta);
            this.Controls.Add(this.txtCautare);
            this.Controls.Add(this.lblCautare);
            this.Controls.Add(this.lblTitlu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmNotificari";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Administrare notificări";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmNotificari_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotificari)).EndInit();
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
        private System.Windows.Forms.DataGridView dgvNotificari;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.CheckBox chkCitita;
        private System.Windows.Forms.TextBox txtMesaj;
        private System.Windows.Forms.Button btnCurata;
        private System.Windows.Forms.Button btnSterge;
        private System.Windows.Forms.Button btnModifica;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.TextBox txtTitlu;
        private System.Windows.Forms.DateTimePicker dtpDataNotificare;
        private System.Windows.Forms.Label lblDataNotificare;
        private System.Windows.Forms.Label lblMesaj;
        private System.Windows.Forms.Label lblTitluNotificare;
    }
}