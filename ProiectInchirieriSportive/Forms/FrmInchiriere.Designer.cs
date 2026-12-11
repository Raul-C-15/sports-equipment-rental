namespace ProiectInchirieriSportive.Forms
{
    partial class FrmInchirieri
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
            this.dgvInchirieri = new System.Windows.Forms.DataGridView();
            this.pnlForm = new System.Windows.Forms.Panel();
            this.btnCurata = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            this.btnModifica = new System.Windows.Forms.Button();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.txtCostTotal = new System.Windows.Forms.TextBox();
            this.lblCostTotal = new System.Windows.Forms.Label();
            this.dtpDataReturnareEstimata = new System.Windows.Forms.DateTimePicker();
            this.lblDataReturnareEstimata = new System.Windows.Forms.Label();
            this.dtpDataInchiriere = new System.Windows.Forms.DateTimePicker();
            this.lblDataInchiriere = new System.Windows.Forms.Label();
            this.cmbEchipament = new System.Windows.Forms.ComboBox();
            this.lblEchipament = new System.Windows.Forms.Label();
            this.cmbClient = new System.Windows.Forms.ComboBox();
            this.lblClient = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInchirieri)).BeginInit();
            this.pnlForm.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitlu
            // 
            this.lblTitlu.AutoSize = true;
            this.lblTitlu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitlu.Location = new System.Drawing.Point(30, 20);
            this.lblTitlu.Name = "lblTitlu";
            this.lblTitlu.Size = new System.Drawing.Size(356, 45);
            this.lblTitlu.TabIndex = 0;
            this.lblTitlu.Text = "Administrare inchirieri";
            // 
            // lblCautare
            // 
            this.lblCautare.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCautare.Location = new System.Drawing.Point(33, 74);
            this.lblCautare.Name = "lblCautare";
            this.lblCautare.Size = new System.Drawing.Size(80, 31);
            this.lblCautare.TabIndex = 1;
            this.lblCautare.Text = "Cauta";
            // 
            // txtCautare
            // 
            this.txtCautare.Location = new System.Drawing.Point(120, 74);
            this.txtCautare.Name = "txtCautare";
            this.txtCautare.Size = new System.Drawing.Size(260, 31);
            this.txtCautare.TabIndex = 2;
            // 
            // btnCauta
            // 
            this.btnCauta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnCauta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCauta.ForeColor = System.Drawing.Color.White;
            this.btnCauta.Location = new System.Drawing.Point(417, 57);
            this.btnCauta.Name = "btnCauta";
            this.btnCauta.Size = new System.Drawing.Size(101, 48);
            this.btnCauta.TabIndex = 3;
            this.btnCauta.Text = "Cauta";
            this.btnCauta.UseVisualStyleBackColor = false;
            this.btnCauta.Click += new System.EventHandler(this.btnCauta_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.Red;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(539, 57);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(101, 48);
            this.btnReset.TabIndex = 4;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // dgvInchirieri
            // 
            this.dgvInchirieri.AllowUserToAddRows = false;
            this.dgvInchirieri.AllowUserToDeleteRows = false;
            this.dgvInchirieri.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInchirieri.BackgroundColor = System.Drawing.Color.White;
            this.dgvInchirieri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInchirieri.Location = new System.Drawing.Point(30, 120);
            this.dgvInchirieri.Name = "dgvInchirieri";
            this.dgvInchirieri.ReadOnly = true;
            this.dgvInchirieri.RowHeadersWidth = 82;
            this.dgvInchirieri.RowTemplate.Height = 33;
            this.dgvInchirieri.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInchirieri.Size = new System.Drawing.Size(620, 447);
            this.dgvInchirieri.TabIndex = 5;
            this.dgvInchirieri.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvInchirieri_CellClick);
            // 
            // pnlForm
            // 
            this.pnlForm.Controls.Add(this.btnCurata);
            this.pnlForm.Controls.Add(this.btnSterge);
            this.pnlForm.Controls.Add(this.btnModifica);
            this.pnlForm.Controls.Add(this.btnAdauga);
            this.pnlForm.Controls.Add(this.cmbStatus);
            this.pnlForm.Controls.Add(this.lblStatus);
            this.pnlForm.Controls.Add(this.txtCostTotal);
            this.pnlForm.Controls.Add(this.lblCostTotal);
            this.pnlForm.Controls.Add(this.dtpDataReturnareEstimata);
            this.pnlForm.Controls.Add(this.lblDataReturnareEstimata);
            this.pnlForm.Controls.Add(this.dtpDataInchiriere);
            this.pnlForm.Controls.Add(this.lblDataInchiriere);
            this.pnlForm.Controls.Add(this.cmbEchipament);
            this.pnlForm.Controls.Add(this.lblEchipament);
            this.pnlForm.Controls.Add(this.cmbClient);
            this.pnlForm.Controls.Add(this.lblClient);
            this.pnlForm.Location = new System.Drawing.Point(682, 20);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Size = new System.Drawing.Size(280, 560);
            this.pnlForm.TabIndex = 6;
            // 
            // btnCurata
            // 
            this.btnCurata.BackColor = System.Drawing.Color.Black;
            this.btnCurata.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCurata.ForeColor = System.Drawing.Color.White;
            this.btnCurata.Location = new System.Drawing.Point(150, 491);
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
            this.btnSterge.Location = new System.Drawing.Point(18, 491);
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
            this.btnModifica.Location = new System.Drawing.Point(150, 429);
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
            this.btnAdauga.Location = new System.Drawing.Point(18, 429);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(108, 47);
            this.btnAdauga.TabIndex = 12;
            this.btnAdauga.Text = "Adauga";
            this.btnAdauga.UseVisualStyleBackColor = false;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "Activa",
            "Returnata",
            "Anulata"});
            this.cmbStatus.Location = new System.Drawing.Point(25, 364);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(230, 33);
            this.cmbStatus.TabIndex = 11;
            // 
            // lblStatus
            // 
            this.lblStatus.Location = new System.Drawing.Point(20, 336);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(120, 25);
            this.lblStatus.TabIndex = 10;
            this.lblStatus.Text = "Status";
            // 
            // txtCostTotal
            // 
            this.txtCostTotal.Location = new System.Drawing.Point(25, 302);
            this.txtCostTotal.Name = "txtCostTotal";
            this.txtCostTotal.ReadOnly = true;
            this.txtCostTotal.Size = new System.Drawing.Size(230, 31);
            this.txtCostTotal.TabIndex = 9;
            // 
            // lblCostTotal
            // 
            this.lblCostTotal.Location = new System.Drawing.Point(20, 273);
            this.lblCostTotal.Name = "lblCostTotal";
            this.lblCostTotal.Size = new System.Drawing.Size(120, 25);
            this.lblCostTotal.TabIndex = 8;
            this.lblCostTotal.Text = "Cost total";
            // 
            // dtpDataReturnareEstimata
            // 
            this.dtpDataReturnareEstimata.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDataReturnareEstimata.Location = new System.Drawing.Point(25, 239);
            this.dtpDataReturnareEstimata.Name = "dtpDataReturnareEstimata";
            this.dtpDataReturnareEstimata.Size = new System.Drawing.Size(230, 31);
            this.dtpDataReturnareEstimata.TabIndex = 7;
            this.dtpDataReturnareEstimata.ValueChanged += new System.EventHandler(this.dtpDataReturnareEstimata_ValueChanged);
            // 
            // lblDataReturnareEstimata
            // 
            this.lblDataReturnareEstimata.Location = new System.Drawing.Point(20, 211);
            this.lblDataReturnareEstimata.Name = "lblDataReturnareEstimata";
            this.lblDataReturnareEstimata.Size = new System.Drawing.Size(245, 25);
            this.lblDataReturnareEstimata.TabIndex = 6;
            this.lblDataReturnareEstimata.Text = "Data returnare estimata";
            // 
            // dtpDataInchiriere
            // 
            this.dtpDataInchiriere.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDataInchiriere.Location = new System.Drawing.Point(25, 177);
            this.dtpDataInchiriere.Name = "dtpDataInchiriere";
            this.dtpDataInchiriere.Size = new System.Drawing.Size(230, 31);
            this.dtpDataInchiriere.TabIndex = 5;
            this.dtpDataInchiriere.ValueChanged += new System.EventHandler(this.dtpDataInchiriere_ValueChanged);
            // 
            // lblDataInchiriere
            // 
            this.lblDataInchiriere.Location = new System.Drawing.Point(20, 149);
            this.lblDataInchiriere.Name = "lblDataInchiriere";
            this.lblDataInchiriere.Size = new System.Drawing.Size(152, 25);
            this.lblDataInchiriere.TabIndex = 4;
            this.lblDataInchiriere.Text = "Data inchiriere";
            // 
            // cmbEchipament
            // 
            this.cmbEchipament.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEchipament.FormattingEnabled = true;
            this.cmbEchipament.Location = new System.Drawing.Point(25, 113);
            this.cmbEchipament.Name = "cmbEchipament";
            this.cmbEchipament.Size = new System.Drawing.Size(230, 33);
            this.cmbEchipament.TabIndex = 3;
            this.cmbEchipament.SelectedIndexChanged += new System.EventHandler(this.cmbEchipament_SelectedIndexChanged);
            // 
            // lblEchipament
            // 
            this.lblEchipament.Location = new System.Drawing.Point(20, 85);
            this.lblEchipament.Name = "lblEchipament";
            this.lblEchipament.Size = new System.Drawing.Size(152, 25);
            this.lblEchipament.TabIndex = 2;
            this.lblEchipament.Text = "Echipament";
            // 
            // cmbClient
            // 
            this.cmbClient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClient.FormattingEnabled = true;
            this.cmbClient.Location = new System.Drawing.Point(25, 49);
            this.cmbClient.Name = "cmbClient";
            this.cmbClient.Size = new System.Drawing.Size(230, 33);
            this.cmbClient.TabIndex = 1;
            // 
            // lblClient
            // 
            this.lblClient.Location = new System.Drawing.Point(20, 20);
            this.lblClient.Name = "lblClient";
            this.lblClient.Size = new System.Drawing.Size(120, 25);
            this.lblClient.TabIndex = 0;
            this.lblClient.Text = "Client";
            // 
            // FrmInchirieri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(974, 579);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.dgvInchirieri);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnCauta);
            this.Controls.Add(this.txtCautare);
            this.Controls.Add(this.lblCautare);
            this.Controls.Add(this.lblTitlu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MinimizeBox = false;
            this.Name = "FrmInchirieri";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Administrare inchirieri";
            ((System.ComponentModel.ISupportInitialize)(this.dgvInchirieri)).EndInit();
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
        private System.Windows.Forms.DataGridView dgvInchirieri;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.DateTimePicker dtpDataReturnareEstimata;
        private System.Windows.Forms.Label lblDataReturnareEstimata;
        private System.Windows.Forms.DateTimePicker dtpDataInchiriere;
        private System.Windows.Forms.Label lblDataInchiriere;
        private System.Windows.Forms.ComboBox cmbEchipament;
        private System.Windows.Forms.Label lblEchipament;
        private System.Windows.Forms.ComboBox cmbClient;
        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.Button btnCurata;
        private System.Windows.Forms.Button btnSterge;
        private System.Windows.Forms.Button btnModifica;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txtCostTotal;
        private System.Windows.Forms.Label lblCostTotal;
    }
}