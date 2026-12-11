using ProiectInchirieriSportive.Data;
using ProiectInchirieriSportive.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ProiectInchirieriSportive.Forms
{
    public partial class FrmMain : Form
    {
        private readonly AppDbContext db = new AppDbContext();
        private Utilizator utilizatorCurent;

        public FrmMain()
        {
            InitializeComponent();

            ConfigureazaFormular();
            AranjeazaDashboard();
            ConfigureazaPermisiuni();
            IncarcaDashboard();
        }

        public FrmMain(Utilizator utilizator)
        {
            InitializeComponent();

            // Salvează utilizatorul autentificat pentru afișarea numelui și verificarea rolului.
            utilizatorCurent = utilizator;

            ConfigureazaFormular();
            AranjeazaDashboard();
            ConfigureazaPermisiuni();
            IncarcaDashboard();
        }

        private void ConfigureazaFormular()
        {
            this.Text = "Panou Administrator";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Normal;

            // Setează dimensiunea formularului principal.
            this.Size = new Size(1200, 720);
            this.MinimumSize = new Size(1200, 720);

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblTitlu.Text = "Dashboard Admin";

            // Afișează utilizatorul autentificat în partea de sus a dashboard-ului.
            if (utilizatorCurent != null)
            {
                lblUser.Text = utilizatorCurent.Username + " - " + utilizatorCurent.Rol;
            }
            else
            {
                lblUser.Text = "Admin";
            }
        }

        private void AranjeazaDashboard()
        {
            // Meniu stânga
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Size = new Size(160, 720);

            // Bara de sus
            pnlTop.Location = new Point(160, 0);
            pnlTop.Size = new Size(1040, 70);

            lblTitlu.Location = new Point(20, 18);
            lblTitlu.Size = new Size(300, 35);

            lblUser.Location = new Point(760, 20);
            lblUser.Size = new Size(250, 30);

            // Carduri statistice
            pnlCardClienti.Location = new Point(200, 100);
            pnlCardClienti.Size = new Size(180, 90);

            pnlCardEchipamente.Location = new Point(410, 100);
            pnlCardEchipamente.Size = new Size(180, 90);

            pnlCardInchirieri.Location = new Point(620, 100);
            pnlCardInchirieri.Size = new Size(180, 90);

            pnlCardPlati.Location = new Point(830, 100);
            pnlCardPlati.Size = new Size(180, 90);

            // Zona pentru ultimele închirieri
            pnlUltimeleInchirieri.Location = new Point(200, 230);
            pnlUltimeleInchirieri.Size = new Size(570, 360);

            dgvUltimeleInchirieri.Location = new Point(20, 55);
            dgvUltimeleInchirieri.Size = new Size(530, 280);

            // Zona pentru notificări
            pnlNotificari.Location = new Point(810, 230);
            pnlNotificari.Size = new Size(320, 360);

            lstNotificari.Location = new Point(15, 55);
            lstNotificari.Size = new Size(290, 280);

            // Fixează elementele pe poziții pentru a nu se muta la redimensionare.
            pnlMenu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;
            pnlTop.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            pnlCardClienti.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pnlCardEchipamente.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pnlCardInchirieri.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pnlCardPlati.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            pnlUltimeleInchirieri.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pnlNotificari.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            dgvUltimeleInchirieri.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lstNotificari.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        }

        private void ConfigureazaPermisiuni()
        {
            if (utilizatorCurent == null)
            {
                return;
            }

            string rol = utilizatorCurent.Rol;

            // Pentru administrator sunt disponibile toate secțiunile aplicației.
            if (rol == "Administrator")
            {
                btnUtilizatori.Visible = true;
                btnClienti.Visible = true;
                btnEchipamente.Visible = true;
                btnInchirieri.Visible = true;
                btnPlati.Visible = true;
                btnRapoarte.Visible = true;

                lstNotificari.Enabled = true;

                this.Text = "Panou Administrator";
                lblTitlu.Text = "Dashboard Admin";
            }
            // Pentru angajat se ascund secțiunile care țin de administrarea completă.
            else if (rol == "Angajat")
            {
                btnUtilizatori.Visible = false;
                btnRapoarte.Visible = false;

                btnClienti.Visible = true;
                btnEchipamente.Visible = true;
                btnInchirieri.Visible = true;
                btnPlati.Visible = true;

                lstNotificari.Enabled = false;

                this.Text = "Panou Angajat";
                lblTitlu.Text = "Dashboard Angajat";
            }
            // Pentru client nu se folosesc secțiunile administrative.
            else if (rol == "Client")
            {
                btnUtilizatori.Visible = false;
                btnClienti.Visible = false;
                btnEchipamente.Visible = false;
                btnInchirieri.Visible = false;
                btnPlati.Visible = false;
                btnRapoarte.Visible = false;

                lstNotificari.Enabled = false;

                this.Text = "Panou Client";
                lblTitlu.Text = "Dashboard Client";
            }
        }

        private void IncarcaDashboard()
        {
            try
            {
                db.Database.EnsureCreated();

                // Calculează valorile afișate în cardurile de pe dashboard.
                int totalClienti = db.Clienti.Count();
                int totalEchipamente = db.Echipamente.Count();
                int totalInchirieri = db.Inchirieri.Count();
                decimal totalPlati = CalculeazaTotalPlati();

                lblTotalClienti.Text = totalClienti.ToString();
                lblTotalEchipamente.Text = totalEchipamente.ToString();
                lblTotalInchirieri.Text = totalInchirieri.ToString();
                lblTotalPlati.Text = totalPlati.ToString("0.00") + " RON";

                IncarcaUltimeleInchirieri();
                IncarcaNotificari(totalClienti, totalEchipamente, totalInchirieri, totalPlati);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "A apărut o eroare la încărcarea dashboard-ului:\n\n" + ex.Message,
                    "Eroare",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private decimal CalculeazaTotalPlati()
        {
            // Pentru SQLite + EF Core 3.1, Sum pe decimal poate da eroare.
            // De aceea aducem sumele în memorie cu ToList(), apoi facem suma în C#.
            var sume = db.Plati
                .Select(p => p.Suma)
                .ToList();

            if (sume.Count == 0)
            {
                return 0;
            }

            return sume.Sum();
        }

        private void IncarcaUltimeleInchirieri()
        {
            // Preia ultimele 10 închirieri, ordonate descrescător după ID.
            var inchirieri = db.Inchirieri
                .OrderByDescending(i => i.Id)
                .Take(10)
                .Select(i => new
                {
                    ID = i.Id,
                    ClientID = i.ClientId,
                    EchipamentID = i.EchipamentId,
                    DataInchiriere = i.DataInchiriere
                })
                .ToList();

            dgvUltimeleInchirieri.DataSource = inchirieri;
        }

        private void IncarcaNotificari(int totalClienti, int totalEchipamente, int totalInchirieri, decimal totalPlati)
        {
            lstNotificari.Items.Clear();

            // Adaugă informații generale despre starea aplicației.
            lstNotificari.Items.Add("Dashboard încărcat cu succes.");
            lstNotificari.Items.Add("Clienți înregistrați: " + totalClienti);
            lstNotificari.Items.Add("Echipamente în sistem: " + totalEchipamente);
            lstNotificari.Items.Add("Închirieri totale: " + totalInchirieri);
            lstNotificari.Items.Add("Încasări totale: " + totalPlati.ToString("0.00") + " RON");

            if (totalClienti == 0)
            {
                lstNotificari.Items.Add("Nu există clienți înregistrați.");
            }

            if (totalEchipamente == 0)
            {
                lstNotificari.Items.Add("Nu există echipamente adăugate.");
            }

            if (totalInchirieri == 0)
            {
                lstNotificari.Items.Add("Nu există închirieri efectuate.");
            }

            int echipamenteCuStocMic = CalculeazaEchipamenteCuStocMic();

            if (echipamenteCuStocMic > 0)
            {
                lstNotificari.Items.Add("Atenție: " + echipamenteCuStocMic + " echipamente au stoc mic.");
            }
            else
            {
                lstNotificari.Items.Add("Nu există alerte de stoc.");
            }

            lstNotificari.Items.Add("Dublu click pentru administrarea notificărilor.");
        }

        private int CalculeazaEchipamenteCuStocMic()
        {
            // Considerăm stoc mic atunci când sunt disponibile maximum 2 bucăți.
            return db.Echipamente.Count(echipament => echipament.StocDisponibil <= 2);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            lblTitlu.Text = "Dashboard Admin";
            IncarcaDashboard();
        }

        private void lstNotificari_DoubleClick(object sender, EventArgs e)
        {
            DeschideFormular("FrmNotificari");
        }

        private void btnUtilizatori_Click(object sender, EventArgs e)
        {
            DeschideFormular("FrmUtilizatori");
        }

        private void btnClienti_Click(object sender, EventArgs e)
        {
            DeschideFormular("FrmClienti");
        }

        private void btnEchipamente_Click(object sender, EventArgs e)
        {
            DeschideFormular("FrmEchipamente");
        }

        private void btnInchirieri_Click(object sender, EventArgs e)
        {
            DeschideFormular("FrmInchirieri");
        }

        private void btnPlati_Click(object sender, EventArgs e)
        {
            DeschideFormular("FrmPlati");
        }

        private void btnRapoarte_Click(object sender, EventArgs e)
        {
            DeschideFormular("FrmRapoarte");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult raspuns = MessageBox.Show(
                "Sigur vrei să te deconectezi?",
                "Confirmare deconectare",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (raspuns == DialogResult.Yes)
            {
                FrmLogin frmLogin = new FrmLogin();
                frmLogin.Show();

                this.Close();
            }
        }

        private void DeschideFormular(string numeFormular)
        {
            try
            {
                Form formular = null;

                // Deschide formularul corespunzător butonului apăsat.
                switch (numeFormular)
                {
                    case "FrmUtilizatori":
                        formular = new FrmUtilizatori();
                        break;

                    case "FrmClienti":
                        formular = new FrmClienti();
                        break;

                    case "FrmEchipamente":
                        formular = new FrmEchipamente();
                        break;

                    case "FrmInchirieri":
                        formular = new FrmInchirieri();
                        break;

                    case "FrmPlati":
                        formular = new FrmPlati();
                        break;

                    case "FrmRapoarte":
                        formular = new FrmRapoarte();
                        break;

                    case "FrmNotificari":
                        formular = new FrmNotificari();
                        break;
                }

                if (formular == null)
                {
                    MessageBox.Show(
                        "Formularul " + numeFormular + " nu există.",
                        "Formular lipsă",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                formular.StartPosition = FormStartPosition.CenterScreen;
                formular.ShowDialog();

                // După închiderea formularului deschis, dashboard-ul este reîncărcat.
                IncarcaDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Nu s-a putut deschide formularul:\n\n" + ex.Message,
                    "Eroare",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Eliberează conexiunea cu baza de date când se închide formularul.
            db.Dispose();
        }
    }
}