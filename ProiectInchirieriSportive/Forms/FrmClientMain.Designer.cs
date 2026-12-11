namespace ProiectInchirieriSportive.Forms
{
    partial class FrmClientMain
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
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnNotificari = new System.Windows.Forms.Button();
            this.btnEchipamente = new System.Windows.Forms.Button();
            this.btnInchirierileMele = new System.Windows.Forms.Button();
            this.btnPlati = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.lblDataSfarsit = new System.Windows.Forms.Label();
            this.lblDataStart = new System.Windows.Forms.Label();
            this.btnInchiriaza = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.dtpDataSfarsit = new System.Windows.Forms.DateTimePicker();
            this.dtpDataStart = new System.Windows.Forms.DateTimePicker();
            this.dgvEchipamente = new System.Windows.Forms.DataGridView();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnCauta = new System.Windows.Forms.Button();
            this.cmbCategorie = new System.Windows.Forms.ComboBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.nudCantitate = new System.Windows.Forms.NumericUpDown();
            this.lblCantitate = new System.Windows.Forms.Label();
            this.btnMarcheazaCitita = new System.Windows.Forms.Button();
            this.pnlSidebar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEchipamente)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantitate)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnNotificari);
            this.pnlSidebar.Controls.Add(this.btnEchipamente);
            this.pnlSidebar.Controls.Add(this.btnInchirierileMele);
            this.pnlSidebar.Controls.Add(this.btnPlati);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(210, 649);
            this.pnlSidebar.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(18, 562);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(175, 50);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnNotificari
            // 
            this.btnNotificari.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnNotificari.FlatAppearance.BorderSize = 0;
            this.btnNotificari.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNotificari.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNotificari.ForeColor = System.Drawing.Color.White;
            this.btnNotificari.Location = new System.Drawing.Point(18, 264);
            this.btnNotificari.Name = "btnNotificari";
            this.btnNotificari.Size = new System.Drawing.Size(175, 50);
            this.btnNotificari.TabIndex = 3;
            this.btnNotificari.Text = "Notificari";
            this.btnNotificari.UseVisualStyleBackColor = false;
            this.btnNotificari.Click += new System.EventHandler(this.btnNotificari_Click);
            // 
            // btnEchipamente
            // 
            this.btnEchipamente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnEchipamente.FlatAppearance.BorderSize = 0;
            this.btnEchipamente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEchipamente.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEchipamente.ForeColor = System.Drawing.Color.White;
            this.btnEchipamente.Location = new System.Drawing.Point(18, 72);
            this.btnEchipamente.Name = "btnEchipamente";
            this.btnEchipamente.Size = new System.Drawing.Size(175, 50);
            this.btnEchipamente.TabIndex = 2;
            this.btnEchipamente.Text = "Echipamente";
            this.btnEchipamente.UseVisualStyleBackColor = false;
            this.btnEchipamente.Click += new System.EventHandler(this.btnEchipamente_Click);
            // 
            // btnInchirierileMele
            // 
            this.btnInchirierileMele.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnInchirierileMele.FlatAppearance.BorderSize = 0;
            this.btnInchirierileMele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInchirierileMele.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInchirierileMele.ForeColor = System.Drawing.Color.White;
            this.btnInchirierileMele.Location = new System.Drawing.Point(18, 133);
            this.btnInchirierileMele.Name = "btnInchirierileMele";
            this.btnInchirierileMele.Size = new System.Drawing.Size(175, 50);
            this.btnInchirierileMele.TabIndex = 1;
            this.btnInchirierileMele.Text = "Inchirieri";
            this.btnInchirierileMele.UseVisualStyleBackColor = false;
            this.btnInchirierileMele.Click += new System.EventHandler(this.btnInchirierileMele_Click);
            // 
            // btnPlati
            // 
            this.btnPlati.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnPlati.FlatAppearance.BorderSize = 0;
            this.btnPlati.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlati.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPlati.ForeColor = System.Drawing.Color.White;
            this.btnPlati.Location = new System.Drawing.Point(18, 198);
            this.btnPlati.Name = "btnPlati";
            this.btnPlati.Size = new System.Drawing.Size(175, 50);
            this.btnPlati.TabIndex = 0;
            this.btnPlati.Text = "Plati";
            this.btnPlati.UseVisualStyleBackColor = false;
            this.btnPlati.Click += new System.EventHandler(this.btnPlati_Click);
            // 
            // pnlContent
            // 
            this.pnlContent.Controls.Add(this.btnMarcheazaCitita);
            this.pnlContent.Controls.Add(this.lblCantitate);
            this.pnlContent.Controls.Add(this.nudCantitate);
            this.pnlContent.Controls.Add(this.lblDataSfarsit);
            this.pnlContent.Controls.Add(this.lblDataStart);
            this.pnlContent.Controls.Add(this.btnInchiriaza);
            this.pnlContent.Controls.Add(this.lblTotal);
            this.pnlContent.Controls.Add(this.dtpDataSfarsit);
            this.pnlContent.Controls.Add(this.dtpDataStart);
            this.pnlContent.Controls.Add(this.dgvEchipamente);
            this.pnlContent.Controls.Add(this.btnRefresh);
            this.pnlContent.Controls.Add(this.btnCauta);
            this.pnlContent.Controls.Add(this.cmbCategorie);
            this.pnlContent.Controls.Add(this.txtSearch);
            this.pnlContent.Controls.Add(this.lblPageTitle);
            this.pnlContent.Location = new System.Drawing.Point(283, 52);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(860, 560);
            this.pnlContent.TabIndex = 1;
            // 
            // lblDataSfarsit
            // 
            this.lblDataSfarsit.AutoSize = true;
            this.lblDataSfarsit.BackColor = System.Drawing.Color.Transparent;
            this.lblDataSfarsit.Location = new System.Drawing.Point(254, 461);
            this.lblDataSfarsit.Name = "lblDataSfarsit";
            this.lblDataSfarsit.Size = new System.Drawing.Size(121, 25);
            this.lblDataSfarsit.TabIndex = 11;
            this.lblDataSfarsit.Text = "Data sfarsit";
            // 
            // lblDataStart
            // 
            this.lblDataStart.AutoSize = true;
            this.lblDataStart.BackColor = System.Drawing.Color.Transparent;
            this.lblDataStart.Location = new System.Drawing.Point(50, 461);
            this.lblDataStart.Name = "lblDataStart";
            this.lblDataStart.Size = new System.Drawing.Size(133, 25);
            this.lblDataStart.TabIndex = 10;
            this.lblDataStart.Text = "Data inceput";
            // 
            // btnInchiriaza
            // 
            this.btnInchiriaza.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnInchiriaza.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInchiriaza.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInchiriaza.ForeColor = System.Drawing.Color.White;
            this.btnInchiriaza.Location = new System.Drawing.Point(643, 473);
            this.btnInchiriaza.Name = "btnInchiriaza";
            this.btnInchiriaza.Size = new System.Drawing.Size(187, 55);
            this.btnInchiriaza.TabIndex = 9;
            this.btnInchiriaza.Text = "Inchireaza";
            this.btnInchiriaza.UseVisualStyleBackColor = false;
            this.btnInchiriaza.Click += new System.EventHandler(this.btnInchiriaza_Click);
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(429, 482);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(169, 37);
            this.lblTotal.TabIndex = 8;
            this.lblTotal.Text = "Total = 0 lei";
            // 
            // dtpDataSfarsit
            // 
            this.dtpDataSfarsit.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDataSfarsit.Location = new System.Drawing.Point(227, 489);
            this.dtpDataSfarsit.Name = "dtpDataSfarsit";
            this.dtpDataSfarsit.Size = new System.Drawing.Size(180, 31);
            this.dtpDataSfarsit.TabIndex = 7;
            // 
            // dtpDataStart
            // 
            this.dtpDataStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDataStart.Location = new System.Drawing.Point(30, 489);
            this.dtpDataStart.Name = "dtpDataStart";
            this.dtpDataStart.Size = new System.Drawing.Size(180, 31);
            this.dtpDataStart.TabIndex = 6;
            // 
            // dgvEchipamente
            // 
            this.dgvEchipamente.AllowUserToAddRows = false;
            this.dgvEchipamente.AllowUserToDeleteRows = false;
            this.dgvEchipamente.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEchipamente.BackgroundColor = System.Drawing.Color.White;
            this.dgvEchipamente.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvEchipamente.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEchipamente.Location = new System.Drawing.Point(30, 135);
            this.dgvEchipamente.MultiSelect = false;
            this.dgvEchipamente.Name = "dgvEchipamente";
            this.dgvEchipamente.ReadOnly = true;
            this.dgvEchipamente.RowHeadersVisible = false;
            this.dgvEchipamente.RowHeadersWidth = 82;
            this.dgvEchipamente.RowTemplate.Height = 33;
            this.dgvEchipamente.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEchipamente.Size = new System.Drawing.Size(800, 323);
            this.dgvEchipamente.TabIndex = 5;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(624, 79);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 44);
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnCauta
            // 
            this.btnCauta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnCauta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCauta.ForeColor = System.Drawing.Color.White;
            this.btnCauta.Location = new System.Drawing.Point(508, 79);
            this.btnCauta.Name = "btnCauta";
            this.btnCauta.Size = new System.Drawing.Size(100, 44);
            this.btnCauta.TabIndex = 3;
            this.btnCauta.Text = "Cauta";
            this.btnCauta.UseVisualStyleBackColor = false;
            this.btnCauta.Click += new System.EventHandler(this.btnCauta_Click);
            // 
            // cmbCategorie
            // 
            this.cmbCategorie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategorie.FormattingEnabled = true;
            this.cmbCategorie.Location = new System.Drawing.Point(304, 90);
            this.cmbCategorie.Name = "cmbCategorie";
            this.cmbCategorie.Size = new System.Drawing.Size(180, 33);
            this.cmbCategorie.TabIndex = 2;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(30, 92);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(250, 31);
            this.txtSearch.TabIndex = 1;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblPageTitle.Location = new System.Drawing.Point(20, 8);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(520, 59);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Echipamente disponibile";
            // 
            // nudCantitate
            // 
            this.nudCantitate.Location = new System.Drawing.Point(326, 525);
            this.nudCantitate.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCantitate.Name = "nudCantitate";
            this.nudCantitate.Size = new System.Drawing.Size(81, 31);
            this.nudCantitate.TabIndex = 12;
            this.nudCantitate.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblCantitate
            // 
            this.lblCantitate.AutoSize = true;
            this.lblCantitate.Location = new System.Drawing.Point(222, 527);
            this.lblCantitate.Name = "lblCantitate";
            this.lblCantitate.Size = new System.Drawing.Size(98, 25);
            this.lblCantitate.TabIndex = 13;
            this.lblCantitate.Text = "Cantitate";
            // 
            // btnMarcheazaCitita
            // 
            this.btnMarcheazaCitita.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnMarcheazaCitita.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarcheazaCitita.Font = new System.Drawing.Font("Segoe UI", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMarcheazaCitita.ForeColor = System.Drawing.Color.White;
            this.btnMarcheazaCitita.Location = new System.Drawing.Point(30, 482);
            this.btnMarcheazaCitita.Name = "btnMarcheazaCitita";
            this.btnMarcheazaCitita.Size = new System.Drawing.Size(218, 55);
            this.btnMarcheazaCitita.TabIndex = 10;
            this.btnMarcheazaCitita.Text = "Marcheza ca citita";
            this.btnMarcheazaCitita.UseVisualStyleBackColor = false;
            this.btnMarcheazaCitita.Visible = false;
            this.btnMarcheazaCitita.Click += new System.EventHandler(this.btnMarcheazaCitita_Click);
            // 
            // FrmClientMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1174, 649);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FrmClientMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FrmClientMain_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEchipamente)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantitate)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Button btnCauta;
        private System.Windows.Forms.ComboBox cmbCategorie;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DateTimePicker dtpDataSfarsit;
        private System.Windows.Forms.DateTimePicker dtpDataStart;
        private System.Windows.Forms.DataGridView dgvEchipamente;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnInchiriaza;
        private System.Windows.Forms.Label lblDataStart;
        private System.Windows.Forms.Button btnPlati;
        private System.Windows.Forms.Label lblDataSfarsit;
        private System.Windows.Forms.Button btnInchirierileMele;
        private System.Windows.Forms.Button btnEchipamente;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnNotificari;
        private System.Windows.Forms.Label lblCantitate;
        private System.Windows.Forms.NumericUpDown nudCantitate;
        private System.Windows.Forms.Button btnMarcheazaCitita;
    }
}