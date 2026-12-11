namespace ProiectInchirieriSportive.Forms
{
    partial class FrmStaffMain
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
            this.btnPlati = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnNotificari = new System.Windows.Forms.Button();
            this.btnClienti = new System.Windows.Forms.Button();
            this.btnInchirieri = new System.Windows.Forms.Button();
            this.btnEchipamente = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.btnInregistreazaPlata = new System.Windows.Forms.Button();
            this.cmbMetodaPlata = new System.Windows.Forms.ComboBox();
            this.lblMetodaPlata = new System.Windows.Forms.Label();
            this.txtSumaPlata = new System.Windows.Forms.TextBox();
            this.lblSumaPlata = new System.Windows.Forms.Label();
            this.btnSchimbaStatus = new System.Windows.Forms.Button();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnEditeaza = new System.Windows.Forms.Button();
            this.btnSalveaza = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.txtStare = new System.Windows.Forms.TextBox();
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
            this.btnCauta = new System.Windows.Forms.Button();
            this.dgvDate = new System.Windows.Forms.DataGridView();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.cmbCategorie = new System.Windows.Forms.ComboBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDate)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlSidebar.Controls.Add(this.btnPlati);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnNotificari);
            this.pnlSidebar.Controls.Add(this.btnClienti);
            this.pnlSidebar.Controls.Add(this.btnInchirieri);
            this.pnlSidebar.Controls.Add(this.btnEchipamente);
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(210, 652);
            this.pnlSidebar.TabIndex = 0;
            // 
            // btnPlati
            // 
            this.btnPlati.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnPlati.FlatAppearance.BorderSize = 0;
            this.btnPlati.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlati.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPlati.ForeColor = System.Drawing.Color.White;
            this.btnPlati.Location = new System.Drawing.Point(24, 241);
            this.btnPlati.Margin = new System.Windows.Forms.Padding(15, 3, 3, 3);
            this.btnPlati.Name = "btnPlati";
            this.btnPlati.Size = new System.Drawing.Size(169, 50);
            this.btnPlati.TabIndex = 7;
            this.btnPlati.Text = "Plati";
            this.btnPlati.UseVisualStyleBackColor = false;
            this.btnPlati.Click += new System.EventHandler(this.btnPlati_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(24, 537);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(15, 3, 3, 3);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(169, 50);
            this.btnLogout.TabIndex = 6;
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
            this.btnNotificari.Location = new System.Drawing.Point(24, 309);
            this.btnNotificari.Margin = new System.Windows.Forms.Padding(15, 3, 3, 3);
            this.btnNotificari.Name = "btnNotificari";
            this.btnNotificari.Size = new System.Drawing.Size(169, 50);
            this.btnNotificari.TabIndex = 5;
            this.btnNotificari.Text = "Notificari";
            this.btnNotificari.UseVisualStyleBackColor = false;
            this.btnNotificari.Click += new System.EventHandler(this.btnNotificari_Click);
            // 
            // btnClienti
            // 
            this.btnClienti.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnClienti.FlatAppearance.BorderSize = 0;
            this.btnClienti.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClienti.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClienti.ForeColor = System.Drawing.Color.White;
            this.btnClienti.Location = new System.Drawing.Point(24, 172);
            this.btnClienti.Margin = new System.Windows.Forms.Padding(15, 3, 3, 3);
            this.btnClienti.Name = "btnClienti";
            this.btnClienti.Size = new System.Drawing.Size(169, 50);
            this.btnClienti.TabIndex = 4;
            this.btnClienti.Text = "Clienti";
            this.btnClienti.UseVisualStyleBackColor = false;
            this.btnClienti.Click += new System.EventHandler(this.btnClienti_Click);
            // 
            // btnInchirieri
            // 
            this.btnInchirieri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnInchirieri.FlatAppearance.BorderSize = 0;
            this.btnInchirieri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInchirieri.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInchirieri.ForeColor = System.Drawing.Color.White;
            this.btnInchirieri.Location = new System.Drawing.Point(24, 104);
            this.btnInchirieri.Margin = new System.Windows.Forms.Padding(15, 3, 3, 3);
            this.btnInchirieri.Name = "btnInchirieri";
            this.btnInchirieri.Size = new System.Drawing.Size(169, 50);
            this.btnInchirieri.TabIndex = 3;
            this.btnInchirieri.Text = "Inchirieri";
            this.btnInchirieri.UseVisualStyleBackColor = false;
            this.btnInchirieri.Click += new System.EventHandler(this.btnInchirieri_Click);
            // 
            // btnEchipamente
            // 
            this.btnEchipamente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnEchipamente.FlatAppearance.BorderSize = 0;
            this.btnEchipamente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEchipamente.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEchipamente.ForeColor = System.Drawing.Color.White;
            this.btnEchipamente.Location = new System.Drawing.Point(24, 37);
            this.btnEchipamente.Margin = new System.Windows.Forms.Padding(15, 3, 3, 3);
            this.btnEchipamente.Name = "btnEchipamente";
            this.btnEchipamente.Size = new System.Drawing.Size(169, 50);
            this.btnEchipamente.TabIndex = 2;
            this.btnEchipamente.Text = "Echipamente";
            this.btnEchipamente.UseVisualStyleBackColor = false;
            this.btnEchipamente.Click += new System.EventHandler(this.btnEchipamente_Click);
            // 
            // pnlContent
            // 
            this.pnlContent.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlContent.BackColor = System.Drawing.Color.Transparent;
            this.pnlContent.Controls.Add(this.btnInregistreazaPlata);
            this.pnlContent.Controls.Add(this.cmbMetodaPlata);
            this.pnlContent.Controls.Add(this.lblMetodaPlata);
            this.pnlContent.Controls.Add(this.txtSumaPlata);
            this.pnlContent.Controls.Add(this.lblSumaPlata);
            this.pnlContent.Controls.Add(this.btnSchimbaStatus);
            this.pnlContent.Controls.Add(this.cmbStatus);
            this.pnlContent.Controls.Add(this.lblStatus);
            this.pnlContent.Controls.Add(this.btnEditeaza);
            this.pnlContent.Controls.Add(this.btnSalveaza);
            this.pnlContent.Controls.Add(this.btnSterge);
            this.pnlContent.Controls.Add(this.btnAdauga);
            this.pnlContent.Controls.Add(this.txtStare);
            this.pnlContent.Controls.Add(this.lblStare);
            this.pnlContent.Controls.Add(this.txtStocDisponibil);
            this.pnlContent.Controls.Add(this.lblStocDisponibil);
            this.pnlContent.Controls.Add(this.txtStocTotal);
            this.pnlContent.Controls.Add(this.lblStocTotal);
            this.pnlContent.Controls.Add(this.txtPretPeZi);
            this.pnlContent.Controls.Add(this.lblPretPeZi);
            this.pnlContent.Controls.Add(this.txtCategorie);
            this.pnlContent.Controls.Add(this.lblCategorie);
            this.pnlContent.Controls.Add(this.txtDenumire);
            this.pnlContent.Controls.Add(this.lblDenumire);
            this.pnlContent.Controls.Add(this.btnCauta);
            this.pnlContent.Controls.Add(this.dgvDate);
            this.pnlContent.Controls.Add(this.btnRefresh);
            this.pnlContent.Controls.Add(this.cmbCategorie);
            this.pnlContent.Controls.Add(this.txtSearch);
            this.pnlContent.Controls.Add(this.lblPageTitle);
            this.pnlContent.Location = new System.Drawing.Point(250, 70);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(900, 580);
            this.pnlContent.TabIndex = 1;
            // 
            // btnInregistreazaPlata
            // 
            this.btnInregistreazaPlata.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.btnInregistreazaPlata.FlatAppearance.BorderSize = 0;
            this.btnInregistreazaPlata.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInregistreazaPlata.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInregistreazaPlata.ForeColor = System.Drawing.Color.White;
            this.btnInregistreazaPlata.Location = new System.Drawing.Point(613, 295);
            this.btnInregistreazaPlata.Margin = new System.Windows.Forms.Padding(15, 3, 3, 3);
            this.btnInregistreazaPlata.Name = "btnInregistreazaPlata";
            this.btnInregistreazaPlata.Size = new System.Drawing.Size(269, 49);
            this.btnInregistreazaPlata.TabIndex = 29;
            this.btnInregistreazaPlata.Text = "Inregistreaza plata";
            this.btnInregistreazaPlata.UseVisualStyleBackColor = false;
            this.btnInregistreazaPlata.Visible = false;
            this.btnInregistreazaPlata.Click += new System.EventHandler(this.btnInregistreazaPlata_Click);
            // 
            // cmbMetodaPlata
            // 
            this.cmbMetodaPlata.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMetodaPlata.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMetodaPlata.FormattingEnabled = true;
            this.cmbMetodaPlata.Location = new System.Drawing.Point(613, 249);
            this.cmbMetodaPlata.Name = "cmbMetodaPlata";
            this.cmbMetodaPlata.Size = new System.Drawing.Size(180, 40);
            this.cmbMetodaPlata.TabIndex = 28;
            this.cmbMetodaPlata.Visible = false;
            // 
            // lblMetodaPlata
            // 
            this.lblMetodaPlata.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMetodaPlata.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblMetodaPlata.Location = new System.Drawing.Point(610, 217);
            this.lblMetodaPlata.Name = "lblMetodaPlata";
            this.lblMetodaPlata.Size = new System.Drawing.Size(178, 31);
            this.lblMetodaPlata.TabIndex = 27;
            this.lblMetodaPlata.Text = "Metoda plata";
            this.lblMetodaPlata.Visible = false;
            // 
            // txtSumaPlata
            // 
            this.txtSumaPlata.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSumaPlata.Location = new System.Drawing.Point(613, 173);
            this.txtSumaPlata.Name = "txtSumaPlata";
            this.txtSumaPlata.Size = new System.Drawing.Size(230, 39);
            this.txtSumaPlata.TabIndex = 26;
            this.txtSumaPlata.Visible = false;
            // 
            // lblSumaPlata
            // 
            this.lblSumaPlata.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSumaPlata.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblSumaPlata.Location = new System.Drawing.Point(610, 140);
            this.lblSumaPlata.Name = "lblSumaPlata";
            this.lblSumaPlata.Size = new System.Drawing.Size(146, 31);
            this.lblSumaPlata.TabIndex = 25;
            this.lblSumaPlata.Text = "Suma plata";
            this.lblSumaPlata.Visible = false;
            // 
            // btnSchimbaStatus
            // 
            this.btnSchimbaStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSchimbaStatus.FlatAppearance.BorderSize = 0;
            this.btnSchimbaStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSchimbaStatus.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSchimbaStatus.ForeColor = System.Drawing.Color.White;
            this.btnSchimbaStatus.Location = new System.Drawing.Point(613, 217);
            this.btnSchimbaStatus.Margin = new System.Windows.Forms.Padding(15, 3, 3, 3);
            this.btnSchimbaStatus.Name = "btnSchimbaStatus";
            this.btnSchimbaStatus.Size = new System.Drawing.Size(230, 40);
            this.btnSchimbaStatus.TabIndex = 24;
            this.btnSchimbaStatus.Text = "Schimba status";
            this.btnSchimbaStatus.UseVisualStyleBackColor = false;
            this.btnSchimbaStatus.Visible = false;
            this.btnSchimbaStatus.Click += new System.EventHandler(this.btnSchimbaStatus_Click);
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(613, 171);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(230, 40);
            this.cmbStatus.TabIndex = 23;
            this.cmbStatus.Visible = false;
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblStatus.Location = new System.Drawing.Point(610, 140);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(201, 34);
            this.lblStatus.TabIndex = 22;
            this.lblStatus.Text = "Status inchiriere";
            this.lblStatus.Visible = false;
            // 
            // btnEditeaza
            // 
            this.btnEditeaza.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnEditeaza.FlatAppearance.BorderSize = 0;
            this.btnEditeaza.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditeaza.Font = new System.Drawing.Font("Segoe UI", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditeaza.ForeColor = System.Drawing.Color.White;
            this.btnEditeaza.Location = new System.Drawing.Point(166, 470);
            this.btnEditeaza.Margin = new System.Windows.Forms.Padding(15, 3, 3, 3);
            this.btnEditeaza.Name = "btnEditeaza";
            this.btnEditeaza.Size = new System.Drawing.Size(135, 50);
            this.btnEditeaza.TabIndex = 21;
            this.btnEditeaza.Text = "Editeaza";
            this.btnEditeaza.UseVisualStyleBackColor = false;
            this.btnEditeaza.Click += new System.EventHandler(this.btnEditeaza_Click);
            // 
            // btnSalveaza
            // 
            this.btnSalveaza.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnSalveaza.FlatAppearance.BorderSize = 0;
            this.btnSalveaza.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalveaza.Font = new System.Drawing.Font("Segoe UI", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalveaza.ForeColor = System.Drawing.Color.White;
            this.btnSalveaza.Location = new System.Drawing.Point(457, 470);
            this.btnSalveaza.Margin = new System.Windows.Forms.Padding(15, 3, 3, 3);
            this.btnSalveaza.Name = "btnSalveaza";
            this.btnSalveaza.Size = new System.Drawing.Size(128, 50);
            this.btnSalveaza.TabIndex = 20;
            this.btnSalveaza.Text = "Salveaza";
            this.btnSalveaza.UseVisualStyleBackColor = false;
            this.btnSalveaza.Click += new System.EventHandler(this.btnSalveaza_Click);
            // 
            // btnSterge
            // 
            this.btnSterge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnSterge.FlatAppearance.BorderSize = 0;
            this.btnSterge.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSterge.Font = new System.Drawing.Font("Segoe UI", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSterge.ForeColor = System.Drawing.Color.White;
            this.btnSterge.Location = new System.Drawing.Point(319, 470);
            this.btnSterge.Margin = new System.Windows.Forms.Padding(15, 3, 3, 3);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Size = new System.Drawing.Size(120, 50);
            this.btnSterge.TabIndex = 19;
            this.btnSterge.Text = "Sterge";
            this.btnSterge.UseVisualStyleBackColor = false;
            this.btnSterge.Click += new System.EventHandler(this.btnSterge_Click);
            // 
            // btnAdauga
            // 
            this.btnAdauga.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnAdauga.FlatAppearance.BorderSize = 0;
            this.btnAdauga.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdauga.Font = new System.Drawing.Font("Segoe UI", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdauga.ForeColor = System.Drawing.Color.White;
            this.btnAdauga.Location = new System.Drawing.Point(17, 470);
            this.btnAdauga.Margin = new System.Windows.Forms.Padding(15, 3, 3, 3);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(131, 50);
            this.btnAdauga.TabIndex = 18;
            this.btnAdauga.Text = "Adauga";
            this.btnAdauga.UseVisualStyleBackColor = false;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);
            // 
            // txtStare
            // 
            this.txtStare.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStare.Location = new System.Drawing.Point(613, 514);
            this.txtStare.Name = "txtStare";
            this.txtStare.Size = new System.Drawing.Size(230, 39);
            this.txtStare.TabIndex = 17;
            // 
            // lblStare
            // 
            this.lblStare.Location = new System.Drawing.Point(608, 482);
            this.lblStare.Name = "lblStare";
            this.lblStare.Size = new System.Drawing.Size(180, 29);
            this.lblStare.TabIndex = 16;
            this.lblStare.Text = "Stare";
            // 
            // txtStocDisponibil
            // 
            this.txtStocDisponibil.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStocDisponibil.Location = new System.Drawing.Point(613, 440);
            this.txtStocDisponibil.Name = "txtStocDisponibil";
            this.txtStocDisponibil.Size = new System.Drawing.Size(230, 39);
            this.txtStocDisponibil.TabIndex = 15;
            // 
            // lblStocDisponibil
            // 
            this.lblStocDisponibil.Location = new System.Drawing.Point(608, 408);
            this.lblStocDisponibil.Name = "lblStocDisponibil";
            this.lblStocDisponibil.Size = new System.Drawing.Size(180, 29);
            this.lblStocDisponibil.TabIndex = 14;
            this.lblStocDisponibil.Text = "Stoc disponibil";
            // 
            // txtStocTotal
            // 
            this.txtStocTotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStocTotal.Location = new System.Drawing.Point(613, 366);
            this.txtStocTotal.Name = "txtStocTotal";
            this.txtStocTotal.Size = new System.Drawing.Size(230, 39);
            this.txtStocTotal.TabIndex = 13;
            // 
            // lblStocTotal
            // 
            this.lblStocTotal.Location = new System.Drawing.Point(608, 334);
            this.lblStocTotal.Name = "lblStocTotal";
            this.lblStocTotal.Size = new System.Drawing.Size(180, 20);
            this.lblStocTotal.TabIndex = 12;
            this.lblStocTotal.Text = "Stoc total";
            // 
            // txtPretPeZi
            // 
            this.txtPretPeZi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPretPeZi.Location = new System.Drawing.Point(613, 292);
            this.txtPretPeZi.Name = "txtPretPeZi";
            this.txtPretPeZi.Size = new System.Drawing.Size(230, 39);
            this.txtPretPeZi.TabIndex = 11;
            // 
            // lblPretPeZi
            // 
            this.lblPretPeZi.Location = new System.Drawing.Point(608, 260);
            this.lblPretPeZi.Name = "lblPretPeZi";
            this.lblPretPeZi.Size = new System.Drawing.Size(180, 29);
            this.lblPretPeZi.TabIndex = 10;
            this.lblPretPeZi.Text = "Pret pe zi";
            // 
            // txtCategorie
            // 
            this.txtCategorie.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCategorie.Location = new System.Drawing.Point(613, 218);
            this.txtCategorie.Name = "txtCategorie";
            this.txtCategorie.Size = new System.Drawing.Size(230, 39);
            this.txtCategorie.TabIndex = 9;
            // 
            // lblCategorie
            // 
            this.lblCategorie.Location = new System.Drawing.Point(608, 186);
            this.lblCategorie.Name = "lblCategorie";
            this.lblCategorie.Size = new System.Drawing.Size(180, 29);
            this.lblCategorie.TabIndex = 8;
            this.lblCategorie.Text = "Categorie";
            // 
            // txtDenumire
            // 
            this.txtDenumire.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDenumire.Location = new System.Drawing.Point(613, 140);
            this.txtDenumire.Name = "txtDenumire";
            this.txtDenumire.Size = new System.Drawing.Size(230, 39);
            this.txtDenumire.TabIndex = 7;
            // 
            // lblDenumire
            // 
            this.lblDenumire.Location = new System.Drawing.Point(608, 115);
            this.lblDenumire.Name = "lblDenumire";
            this.lblDenumire.Size = new System.Drawing.Size(180, 20);
            this.lblDenumire.TabIndex = 6;
            this.lblDenumire.Text = "Denumire";
            // 
            // btnCauta
            // 
            this.btnCauta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnCauta.FlatAppearance.BorderSize = 0;
            this.btnCauta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCauta.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCauta.ForeColor = System.Drawing.Color.White;
            this.btnCauta.Location = new System.Drawing.Point(500, 65);
            this.btnCauta.Margin = new System.Windows.Forms.Padding(15, 3, 3, 3);
            this.btnCauta.Name = "btnCauta";
            this.btnCauta.Size = new System.Drawing.Size(135, 47);
            this.btnCauta.TabIndex = 5;
            this.btnCauta.Text = "Cauta";
            this.btnCauta.UseVisualStyleBackColor = false;
            this.btnCauta.Click += new System.EventHandler(this.btnCauta_Click);
            // 
            // dgvDate
            // 
            this.dgvDate.AllowUserToAddRows = false;
            this.dgvDate.AllowUserToDeleteRows = false;
            this.dgvDate.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDate.BackgroundColor = System.Drawing.Color.White;
            this.dgvDate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDate.Location = new System.Drawing.Point(14, 132);
            this.dgvDate.MultiSelect = false;
            this.dgvDate.Name = "dgvDate";
            this.dgvDate.ReadOnly = true;
            this.dgvDate.RowHeadersVisible = false;
            this.dgvDate.RowHeadersWidth = 82;
            this.dgvDate.RowTemplate.Height = 33;
            this.dgvDate.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDate.Size = new System.Drawing.Size(540, 300);
            this.dgvDate.TabIndex = 4;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(653, 65);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(15, 3, 3, 3);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(135, 47);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // cmbCategorie
            // 
            this.cmbCategorie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategorie.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCategorie.FormattingEnabled = true;
            this.cmbCategorie.Location = new System.Drawing.Point(270, 72);
            this.cmbCategorie.Name = "cmbCategorie";
            this.cmbCategorie.Size = new System.Drawing.Size(180, 40);
            this.cmbCategorie.TabIndex = 2;
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(14, 72);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(250, 39);
            this.txtSearch.TabIndex = 1;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPageTitle.Location = new System.Drawing.Point(3, 0);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(582, 69);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Gestionare Echipamente";
            // 
            // FrmStaffMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1174, 649);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "FrmStaffMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Panou angajat";
            this.Load += new System.EventHandler(this.FrmStaffMain_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDate)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Button btnEchipamente;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnNotificari;
        private System.Windows.Forms.Button btnClienti;
        private System.Windows.Forms.Button btnInchirieri;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.ComboBox cmbCategorie;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView dgvDate;
        private System.Windows.Forms.Button btnCauta;
        private System.Windows.Forms.TextBox txtPretPeZi;
        private System.Windows.Forms.Label lblPretPeZi;
        private System.Windows.Forms.TextBox txtCategorie;
        private System.Windows.Forms.Label lblCategorie;
        private System.Windows.Forms.TextBox txtDenumire;
        private System.Windows.Forms.Label lblDenumire;
        private System.Windows.Forms.TextBox txtStare;
        private System.Windows.Forms.Label lblStare;
        private System.Windows.Forms.TextBox txtStocDisponibil;
        private System.Windows.Forms.Label lblStocDisponibil;
        private System.Windows.Forms.TextBox txtStocTotal;
        private System.Windows.Forms.Label lblStocTotal;
        private System.Windows.Forms.Button btnSalveaza;
        private System.Windows.Forms.Button btnSterge;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.Button btnPlati;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnEditeaza;
        private System.Windows.Forms.Label lblSumaPlata;
        private System.Windows.Forms.Button btnSchimbaStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnInregistreazaPlata;
        private System.Windows.Forms.ComboBox cmbMetodaPlata;
        private System.Windows.Forms.Label lblMetodaPlata;
        private System.Windows.Forms.TextBox txtSumaPlata;
    }
}