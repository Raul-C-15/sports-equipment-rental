using ProiectInchirieriSportive.Data;
using ProiectInchirieriSportive.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ProiectInchirieriSportive.Forms
{
    public partial class FrmClientMain : Form
    {
        private int utilizatorIdCurent;
        private int clientIdCurent;

        public FrmClientMain(int utilizatorId)
        {
            InitializeComponent();

            // Se reține ID-ul utilizatorului autentificat, primit din formularul de login.
            utilizatorIdCurent = utilizatorId;

            ConfigureazaFormular();
        }

        public FrmClientMain()
        {
            InitializeComponent();

            ConfigureazaFormular();
        }

        private void ConfigureazaFormular()
        {
            this.Text = "Panou Client - Închirieri Echipamente Sportive";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1200, 720);
            this.MinimumSize = new Size(1200, 720);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            this.BackgroundImage = ProiectInchirieriSportive.Properties.Resources.bg_main;
            this.BackgroundImageLayout = ImageLayout.Stretch;
        }

        private void InitializeazaClientCurent()
        {
            using (AppDbContext db = new AppDbContext())
            {
                // Dacă formularul este deschis fără utilizator valid, nu se poate identifica clientul.
                if (utilizatorIdCurent <= 0)
                {
                    MessageBox.Show("Utilizatorul curent nu este valid!");
                    return;
                }

                // Caută utilizatorul autentificat în baza de date.
                var utilizator = db.Utilizatori.FirstOrDefault(u => u.Id == utilizatorIdCurent);

                if (utilizator == null)
                {
                    MessageBox.Show("Utilizatorul curent nu a fost găsit!");
                    return;
                }

                // Clientul este asociat utilizatorului prin email/username.
                var client = db.Clienti.FirstOrDefault(c => c.Email == utilizator.Username);

                // Dacă nu există încă un client pentru acest utilizator, îl creăm automat.
                if (client == null)
                {
                    client = new Client
                    {
                        Nume = "Client nou",
                        Prenume = "",
                        Email = utilizator.Username,
                        Telefon = "-"
                    };

                    db.Clienti.Add(client);
                    db.SaveChanges();
                }

                clientIdCurent = client.Id;
            }
        }

        private void FrmClientMain_Load(object sender, EventArgs e)
        {
            InitializeazaClientCurent();

            dtpDataStart.Value = DateTime.Today;
            dtpDataSfarsit.Value = DateTime.Today.AddDays(1);

            IncarcaCategorii();
            AfiseazaEchipamente();
        }

        private void IncarcaCategorii()
        {
            using (AppDbContext db = new AppDbContext())
            {
                // Preia categoriile distincte ale echipamentelor pentru filtrare.
                var categorii = db.Echipamente
                    .Select(x => x.Categorie)
                    .Distinct()
                    .ToList();

                categorii.Insert(0, "Toate");

                cmbCategorie.DataSource = categorii;
            }
        }

        private void AfiseazaEchipamente()
        {
            lblPageTitle.Text = "Echipamente disponibile";

            txtSearch.Visible = true;
            cmbCategorie.Visible = true;
            btnCauta.Visible = true;
            btnRefresh.Visible = true;
            dtpDataStart.Visible = true;
            dtpDataSfarsit.Visible = true;
            lblTotal.Visible = true;
            btnInchiriaza.Visible = true;
            lblDataStart.Visible = true;
            lblDataSfarsit.Visible = true;
            nudCantitate.Visible = true;
            lblCantitate.Visible = true;
            btnMarcheazaCitita.Visible = false;

            using (AppDbContext db = new AppDbContext())
            {
                string cautare = txtSearch.Text.Trim().ToLower();
                string categorie = cmbCategorie.Text;

                // Se afișează doar echipamentele care mai au stoc disponibil.
                var query = db.Echipamente
                    .Where(x => x.StocDisponibil > 0);

                if (cautare != "")
                {
                    query = query.Where(x => x.Denumire.ToLower().Contains(cautare));
                }

                if (categorie != "" && categorie != "Toate")
                {
                    query = query.Where(x => x.Categorie == categorie);
                }

                dgvEchipamente.DataSource = query
                    .Select(x => new
                    {
                        x.Id,
                        x.Denumire,
                        x.Categorie,
                        PretPeZi = x.PretPeZi,
                        Stoc = x.StocDisponibil,
                        x.Stare
                    })
                    .ToList();
            }
        }

        private void AfiseazaInchirierileMele()
        {
            lblPageTitle.Text = "Închirierile mele";

            txtSearch.Visible = false;
            cmbCategorie.Visible = false;
            btnCauta.Visible = false;
            btnRefresh.Visible = false;
            dtpDataStart.Visible = false;
            dtpDataSfarsit.Visible = false;
            lblTotal.Visible = false;
            btnInchiriaza.Visible = false;
            lblDataStart.Visible = false;
            lblDataSfarsit.Visible = false;
            nudCantitate.Visible = false;
            lblCantitate.Visible = false;
            btnMarcheazaCitita.Visible = false;

            using (AppDbContext db = new AppDbContext())
            {
                // Afișează doar închirierile clientului autentificat.
                dgvEchipamente.DataSource = db.Inchirieri
                    .Where(x => x.ClientId == clientIdCurent)
                    .Select(x => new
                    {
                        x.Id,
                        Echipament = x.Echipament.Denumire,
                        x.Cantitate,
                        DataInchiriere = x.DataInchiriere,
                        DataReturnare = x.DataReturnareEstimata,
                        ReturnareReala = x.DataReturnareReala,
                        Cost = x.CostTotal,
                        x.Status
                    })
                    .ToList();
            }
        }

        private void AfiseazaPlati()
        {
            lblPageTitle.Text = "Plățile mele";

            txtSearch.Visible = false;
            cmbCategorie.Visible = false;
            btnCauta.Visible = false;
            btnRefresh.Visible = false;
            dtpDataStart.Visible = false;
            dtpDataSfarsit.Visible = false;
            lblTotal.Visible = false;
            btnInchiriaza.Visible = false;
            lblDataStart.Visible = false;
            lblDataSfarsit.Visible = false;
            nudCantitate.Visible = false;
            lblCantitate.Visible = false;
            btnMarcheazaCitita.Visible = false;

            using (AppDbContext db = new AppDbContext())
            {
                // Afișează plățile care aparțin închirierilor clientului curent.
                dgvEchipamente.DataSource = db.Plati
                    .Where(p => p.Inchiriere.ClientId == clientIdCurent)
                    .Select(p => new
                    {
                        p.Id,
                        p.InchiriereId,
                        p.Suma,
                        p.DataPlata,
                        p.MetodaPlata
                    })
                    .ToList();
            }
        }

        private void AfiseazaNotificari()
        {
            lblPageTitle.Text = "Notificări";

            txtSearch.Visible = false;
            cmbCategorie.Visible = false;
            btnCauta.Visible = false;
            btnRefresh.Visible = false;
            dtpDataStart.Visible = false;
            dtpDataSfarsit.Visible = false;
            lblTotal.Visible = false;
            btnInchiriaza.Visible = false;
            lblDataStart.Visible = false;
            lblDataSfarsit.Visible = false;
            nudCantitate.Visible = false;
            lblCantitate.Visible = false;
            btnMarcheazaCitita.Visible = true;

            using (AppDbContext db = new AppDbContext())
            {
                // Afișează doar notificările destinate clientului curent.
                dgvEchipamente.DataSource = db.Notificari
                    .Where(x => x.DestinatarRol == "Client" && x.ClientId == clientIdCurent)
                    .Select(x => new
                    {
                        x.Id,
                        x.Titlu,
                        x.Mesaj,
                        x.DataNotificare,
                        x.Citita
                    })
                    .ToList();
            }
        }

        private void btnCauta_Click(object sender, EventArgs e)
        {
            AfiseazaEchipamente();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();

            if (cmbCategorie.Items.Count > 0)
            {
                cmbCategorie.SelectedIndex = 0;
            }

            AfiseazaEchipamente();
        }

        private void btnInchiriaza_Click(object sender, EventArgs e)
        {
            if (dgvEchipamente.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectează un echipament!");
                return;
            }

            DateTime dataStart = dtpDataStart.Value.Date;
            DateTime dataSfarsit = dtpDataSfarsit.Value.Date;

            if (dataSfarsit <= dataStart)
            {
                MessageBox.Show("Data de sfârșit trebuie să fie după data de început!");
                return;
            }

            int cantitate = (int)nudCantitate.Value;
            int echipamentId = Convert.ToInt32(dgvEchipamente.SelectedRows[0].Cells["Id"].Value);

            using (AppDbContext db = new AppDbContext())
            {
                Echipament echipament = db.Echipamente.FirstOrDefault(x => x.Id == echipamentId);

                if (echipament == null)
                {
                    MessageBox.Show("Echipamentul nu există!");
                    return;
                }

                if (cantitate <= 0)
                {
                    MessageBox.Show("Cantitatea trebuie să fie mai mare decât 0!");
                    return;
                }

                if (cantitate > echipament.StocDisponibil)
                {
                    MessageBox.Show("Nu există suficient stoc disponibil!");
                    return;
                }

                int zile = (dataSfarsit - dataStart).Days;

                // Costul total se calculează după formula:
                // număr de zile * preț pe zi * cantitate.
                decimal total = zile * echipament.PretPeZi * cantitate;

                if (clientIdCurent <= 0)
                {
                    InitializeazaClientCurent();
                }

                if (clientIdCurent <= 0)
                {
                    MessageBox.Show("Nu s-a putut identifica clientul curent!");
                    return;
                }

                // Creează cererea de închiriere pentru clientul curent.
                Inchiriere inchiriere = new Inchiriere
                {
                    ClientId = clientIdCurent,
                    EchipamentId = echipament.Id,
                    DataInchiriere = dataStart,
                    DataReturnareEstimata = dataSfarsit,
                    DataReturnareReala = null,
                    CostTotal = total,
                    Cantitate = cantitate,
                    Status = "In asteptare"
                };

                // Scade stocul disponibil pentru a rezerva echipamentul.
                echipament.StocDisponibil -= cantitate;

                db.Inchirieri.Add(inchiriere);

                // Notificare pentru angajat, ca să știe că a apărut o cerere nouă.
                Notificare notificareAngajat = new Notificare
                {
                    Titlu = "Închiriere nouă",
                    Mesaj = "Clientul a creat o nouă cerere de închiriere.",
                    DataNotificare = DateTime.Now,
                    Citita = false,
                    ClientId = null,
                    DestinatarRol = "Angajat"
                };

                // Notificare pentru client, ca confirmare că cererea a fost trimisă.
                Notificare notificareClient = new Notificare
                {
                    Titlu = "Cerere trimisă",
                    Mesaj = "Cererea ta de închiriere a fost trimisă și așteaptă verificare.",
                    DataNotificare = DateTime.Now,
                    Citita = false,
                    ClientId = clientIdCurent,
                    DestinatarRol = "Client"
                };

                db.Notificari.Add(notificareAngajat);
                db.Notificari.Add(notificareClient);

                db.SaveChanges();

                lblTotal.Text = "Total = " + total.ToString("0.00") + " lei";

                MessageBox.Show("Cererea de închiriere a fost creată!");

                AfiseazaEchipamente();
            }
        }

        private void btnMarcheazaCitita_Click(object sender, EventArgs e)
        {
            if (dgvEchipamente.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectează o notificare!");
                return;
            }

            int notificareId = Convert.ToInt32(dgvEchipamente.SelectedRows[0].Cells["Id"].Value);

            using (AppDbContext db = new AppDbContext())
            {
                // Caută notificarea selectată doar dacă aparține clientului curent.
                var notificare = db.Notificari
                    .FirstOrDefault(n => n.Id == notificareId &&
                                         n.ClientId == clientIdCurent &&
                                         n.DestinatarRol == "Client");

                if (notificare == null)
                {
                    MessageBox.Show("Notificarea nu a fost găsită!");
                    return;
                }

                notificare.Citita = true;
                db.SaveChanges();
            }

            AfiseazaNotificari();
        }

        private void btnEchipamente_Click(object sender, EventArgs e)
        {
            AfiseazaEchipamente();
        }

        private void btnInchirierileMele_Click(object sender, EventArgs e)
        {
            AfiseazaInchirierileMele();
        }

        private void btnPlati_Click(object sender, EventArgs e)
        {
            AfiseazaPlati();
        }

        private void btnNotificari_Click(object sender, EventArgs e)
        {
            AfiseazaNotificari();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            FrmLogin frm = new FrmLogin();
            frm.Show();
            this.Close();
        }
    }
}