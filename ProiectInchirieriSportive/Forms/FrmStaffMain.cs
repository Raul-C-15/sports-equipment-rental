using ProiectInchirieriSportive.Data;
using ProiectInchirieriSportive.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ProiectInchirieriSportive.Forms
{
    public partial class FrmStaffMain : Form
    {
        private int echipamentSelectatId = 0;

        public FrmStaffMain()
        {
            InitializeComponent();

            this.Text = "Panou angajat";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1200, 720);
            this.MinimumSize = new Size(1200, 720);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            this.BackgroundImage = ProiectInchirieriSportive.Properties.Resources.bg_main;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            SeteazaLabeluriAlbe(this);
            AduLabeluriInFata(this);
        }

        private void SeteazaLabeluriAlbe(Control parent)
        {
            // Parcurge toate controalele din formular și face label-urile albe.
            foreach (Control control in parent.Controls)
            {
                if (control is Label lbl)
                {
                    lbl.ForeColor = Color.White;
                    lbl.BackColor = Color.Transparent;
                }

                if (control.HasChildren)
                {
                    SeteazaLabeluriAlbe(control);
                }
            }
        }

        private void AduLabeluriInFata(Control parent)
        {
            // Aduce label-urile în față ca să fie vizibile peste imaginea de fundal.
            foreach (Control control in parent.Controls)
            {
                if (control is Label)
                {
                    control.BringToFront();
                }

                if (control.HasChildren)
                {
                    AduLabeluriInFata(control);
                }
            }
        }

        private void FrmStaffMain_Load(object sender, EventArgs e)
        {
            IncarcaComboBoxuri();
            AfiseazaEchipamente();
        }

        private void IncarcaComboBoxuri()
        {
            // Încarcă valorile posibile pentru statusul unei închirieri.
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("In asteptare");
            cmbStatus.Items.Add("Aprobata");
            cmbStatus.Items.Add("Activa");
            cmbStatus.Items.Add("Returnata");
            cmbStatus.Items.Add("Anulata");

            if (cmbStatus.Items.Count > 0)
            {
                cmbStatus.SelectedIndex = 0;
            }

            // Încarcă metodele de plată disponibile.
            cmbMetodaPlata.Items.Clear();
            cmbMetodaPlata.Items.Add("Cash");
            cmbMetodaPlata.Items.Add("Card");
            cmbMetodaPlata.Items.Add("Transfer");

            if (cmbMetodaPlata.Items.Count > 0)
            {
                cmbMetodaPlata.SelectedIndex = 0;
            }

            IncarcaCategorii();
        }

        private void IncarcaCategorii()
        {
            using (AppDbContext db = new AppDbContext())
            {
                // Preia categoriile distincte din tabela Echipamente.
                var categorii = db.Echipamente
                    .Select(x => x.Categorie)
                    .Distinct()
                    .ToList();

                categorii.Insert(0, "Toate");

                cmbCategorie.DataSource = categorii;
            }
        }

        private void AscundeControaleSpecifice()
        {
            // Ascunde controalele specifice fiecărei secțiuni.
            // Ele vor fi afișate doar când este accesată secțiunea potrivită.

            lblDenumire.Visible = false;
            txtDenumire.Visible = false;

            lblCategorie.Visible = false;
            txtCategorie.Visible = false;

            lblPretPeZi.Visible = false;
            txtPretPeZi.Visible = false;

            lblStocTotal.Visible = false;
            txtStocTotal.Visible = false;

            lblStocDisponibil.Visible = false;
            txtStocDisponibil.Visible = false;

            lblStare.Visible = false;
            txtStare.Visible = false;

            btnAdauga.Visible = false;
            btnEditeaza.Visible = false;
            btnSterge.Visible = false;
            btnSalveaza.Visible = false;

            lblStatus.Visible = false;
            cmbStatus.Visible = false;
            btnSchimbaStatus.Visible = false;

            lblSumaPlata.Visible = false;
            txtSumaPlata.Visible = false;

            lblMetodaPlata.Visible = false;
            cmbMetodaPlata.Visible = false;

            btnInregistreazaPlata.Visible = false;
        }

        private void AfiseazaZonaEchipamente()
        {
            AscundeControaleSpecifice();

            txtSearch.Visible = true;
            cmbCategorie.Visible = true;
            btnCauta.Visible = true;
            btnRefresh.Visible = true;

            lblDenumire.Visible = true;
            txtDenumire.Visible = true;

            lblCategorie.Visible = true;
            txtCategorie.Visible = true;

            lblPretPeZi.Visible = true;
            txtPretPeZi.Visible = true;

            lblStocTotal.Visible = true;
            txtStocTotal.Visible = true;

            lblStocDisponibil.Visible = true;
            txtStocDisponibil.Visible = true;

            lblStare.Visible = true;
            txtStare.Visible = true;

            btnAdauga.Visible = true;
            btnEditeaza.Visible = true;
            btnSterge.Visible = true;
            btnSalveaza.Visible = true;
        }

        private void AfiseazaEchipamente()
        {
            lblPageTitle.Text = "Gestionare Echipamente";
            AfiseazaZonaEchipamente();

            using (AppDbContext db = new AppDbContext())
            {
                string cautare = txtSearch.Text.Trim().ToLower();
                string categorie = cmbCategorie.Text;

                var query = db.Echipamente.AsQueryable();

                // Aplică filtrarea după denumire.
                if (cautare != "")
                {
                    query = query.Where(x => x.Denumire.ToLower().Contains(cautare));
                }

                // Aplică filtrarea după categorie, dacă nu este selectat "Toate".
                if (categorie != "" && categorie != "Toate")
                {
                    query = query.Where(x => x.Categorie == categorie);
                }

                dgvDate.DataSource = query
                    .Select(x => new
                    {
                        x.Id,
                        x.Denumire,
                        x.Categorie,
                        x.PretPeZi,
                        x.StocTotal,
                        x.StocDisponibil,
                        x.Stare
                    })
                    .ToList();
            }
        }

        private void GolesteCampuriEchipament()
        {
            echipamentSelectatId = 0;

            txtDenumire.Clear();
            txtCategorie.Clear();
            txtPretPeZi.Clear();
            txtStocTotal.Clear();
            txtStocDisponibil.Clear();
            txtStare.Clear();
        }

        private bool ValideazaCampuriEchipament()
        {
            // Verifică dacă toate câmpurile obligatorii sunt completate.
            if (txtDenumire.Text.Trim() == "" ||
                txtCategorie.Text.Trim() == "" ||
                txtPretPeZi.Text.Trim() == "" ||
                txtStocTotal.Text.Trim() == "" ||
                txtStocDisponibil.Text.Trim() == "" ||
                txtStare.Text.Trim() == "")
            {
                MessageBox.Show("Completează toate câmpurile pentru echipament!");
                return false;
            }

            decimal pret;
            int stocTotal;
            int stocDisponibil;

            // Verifică dacă prețul și stocurile au format numeric corect.
            if (!decimal.TryParse(txtPretPeZi.Text.Trim(), out pret))
            {
                MessageBox.Show("Prețul pe zi trebuie să fie număr!");
                return false;
            }

            if (!int.TryParse(txtStocTotal.Text.Trim(), out stocTotal))
            {
                MessageBox.Show("Stocul total trebuie să fie număr întreg!");
                return false;
            }

            if (!int.TryParse(txtStocDisponibil.Text.Trim(), out stocDisponibil))
            {
                MessageBox.Show("Stocul disponibil trebuie să fie număr întreg!");
                return false;
            }

            if (pret < 0 || stocTotal < 0 || stocDisponibil < 0)
            {
                MessageBox.Show("Valorile nu pot fi negative!");
                return false;
            }

            if (stocDisponibil > stocTotal)
            {
                MessageBox.Show("Stocul disponibil nu poate fi mai mare decât stocul total!");
                return false;
            }

            return true;
        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            GolesteCampuriEchipament();
            MessageBox.Show("Completează câmpurile și apasă Salvează.");
        }

        private void btnEditeaza_Click(object sender, EventArgs e)
        {
            if (dgvDate.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectează un echipament din tabel!");
                return;
            }

            // Preia datele echipamentului selectat din tabel și le pune în câmpurile de editare.
            echipamentSelectatId = Convert.ToInt32(dgvDate.SelectedRows[0].Cells["Id"].Value);

            txtDenumire.Text = dgvDate.SelectedRows[0].Cells["Denumire"].Value.ToString();
            txtCategorie.Text = dgvDate.SelectedRows[0].Cells["Categorie"].Value.ToString();
            txtPretPeZi.Text = dgvDate.SelectedRows[0].Cells["PretPeZi"].Value.ToString();
            txtStocTotal.Text = dgvDate.SelectedRows[0].Cells["StocTotal"].Value.ToString();
            txtStocDisponibil.Text = dgvDate.SelectedRows[0].Cells["StocDisponibil"].Value.ToString();
            txtStare.Text = dgvDate.SelectedRows[0].Cells["Stare"].Value.ToString();
        }

        private void btnSalveaza_Click(object sender, EventArgs e)
        {
            if (!ValideazaCampuriEchipament())
            {
                return;
            }

            decimal pret = decimal.Parse(txtPretPeZi.Text.Trim());
            int stocTotal = int.Parse(txtStocTotal.Text.Trim());
            int stocDisponibil = int.Parse(txtStocDisponibil.Text.Trim());

            using (AppDbContext db = new AppDbContext())
            {
                if (echipamentSelectatId == 0)
                {
                    // Dacă nu este selectat niciun echipament, se adaugă unul nou.
                    Echipament echipamentNou = new Echipament
                    {
                        Denumire = txtDenumire.Text.Trim(),
                        Categorie = txtCategorie.Text.Trim(),
                        PretPeZi = pret,
                        StocTotal = stocTotal,
                        StocDisponibil = stocDisponibil,
                        Stare = txtStare.Text.Trim()
                    };

                    db.Echipamente.Add(echipamentNou);
                    MessageBox.Show("Echipamentul a fost adăugat!");
                }
                else
                {
                    // Dacă există un ID selectat, se modifică echipamentul respectiv.
                    Echipament echipament = db.Echipamente.FirstOrDefault(x => x.Id == echipamentSelectatId);

                    if (echipament == null)
                    {
                        MessageBox.Show("Echipamentul nu a fost găsit!");
                        return;
                    }

                    echipament.Denumire = txtDenumire.Text.Trim();
                    echipament.Categorie = txtCategorie.Text.Trim();
                    echipament.PretPeZi = pret;
                    echipament.StocTotal = stocTotal;
                    echipament.StocDisponibil = stocDisponibil;
                    echipament.Stare = txtStare.Text.Trim();

                    MessageBox.Show("Echipamentul a fost modificat!");
                }

                db.SaveChanges();
            }

            GolesteCampuriEchipament();
            IncarcaCategorii();
            AfiseazaEchipamente();
        }

        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (dgvDate.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectează un echipament din tabel!");
                return;
            }

            int id = Convert.ToInt32(dgvDate.SelectedRows[0].Cells["Id"].Value);

            DialogResult raspuns = MessageBox.Show(
                "Sigur vrei să ștergi echipamentul?",
                "Confirmare",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (raspuns != DialogResult.Yes)
            {
                return;
            }

            using (AppDbContext db = new AppDbContext())
            {
                // Nu permite ștergerea unui echipament care are închirieri asociate.
                bool areInchirieri = db.Inchirieri.Any(x => x.EchipamentId == id);

                if (areInchirieri)
                {
                    MessageBox.Show("Nu poți șterge echipamentul deoarece are închirieri asociate!");
                    return;
                }

                Echipament echipament = db.Echipamente.FirstOrDefault(x => x.Id == id);

                if (echipament == null)
                {
                    MessageBox.Show("Echipamentul nu a fost găsit!");
                    return;
                }

                db.Echipamente.Remove(echipament);
                db.SaveChanges();
            }

            MessageBox.Show("Echipamentul a fost șters!");
            GolesteCampuriEchipament();
            IncarcaCategorii();
            AfiseazaEchipamente();
        }

        private void AfiseazaInchirieri()
        {
            lblPageTitle.Text = "Gestionare Inchirieri";
            AscundeControaleSpecifice();

            txtSearch.Visible = false;
            cmbCategorie.Visible = false;
            btnCauta.Visible = false;
            btnRefresh.Visible = false;

            lblStatus.Visible = true;
            cmbStatus.Visible = true;
            btnSchimbaStatus.Visible = true;

            using (AppDbContext db = new AppDbContext())
            {
                dgvDate.DataSource = db.Inchirieri
                    .Select(x => new
                    {
                        x.Id,
                        Client = x.Client.Nume + " " + x.Client.Prenume,
                        Echipament = x.Echipament.Denumire,
                        x.DataInchiriere,
                        x.DataReturnareEstimata,
                        x.DataReturnareReala,
                        x.CostTotal,
                        x.Cantitate,
                        x.Status
                    })
                    .ToList();
            }
        }

        private void btnSchimbaStatus_Click(object sender, EventArgs e)
        {
            if (dgvDate.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectează o închiriere!");
                return;
            }

            int id = Convert.ToInt32(dgvDate.SelectedRows[0].Cells["Id"].Value);
            string statusNou = cmbStatus.Text;

            using (AppDbContext db = new AppDbContext())
            {
                Inchiriere inchiriere = db.Inchirieri.FirstOrDefault(x => x.Id == id);

                if (inchiriere == null)
                {
                    MessageBox.Show("Închirierea nu a fost găsită!");
                    return;
                }

                string statusVechi = inchiriere.Status;

                Echipament echipament = db.Echipamente.FirstOrDefault(x => x.Id == inchiriere.EchipamentId);

                if (echipament == null)
                {
                    MessageBox.Show("Echipamentul nu a fost găsit!");
                    return;
                }

                if (statusVechi == statusNou)
                {
                    MessageBox.Show("Statusul este deja setat la această valoare.");
                    return;
                }

                bool statusVechiFinal = statusVechi == "Returnata" || statusVechi == "Anulata";
                bool statusNouFinal = statusNou == "Returnata" || statusNou == "Anulata";

                // Dacă închirierea ajunge la Returnata sau Anulata,
                // cantitatea închiriată revine în stoc.
                if (statusNouFinal && !statusVechiFinal)
                {
                    echipament.StocDisponibil += inchiriere.Cantitate;

                    if (statusNou == "Returnata")
                    {
                        inchiriere.DataReturnareReala = DateTime.Today;
                    }
                }

                // Dacă o închiriere finalizată este reactivată,
                // se scade din nou cantitatea corectă din stoc.
                if (statusVechiFinal && !statusNouFinal)
                {
                    if (echipament.StocDisponibil < inchiriere.Cantitate)
                    {
                        MessageBox.Show("Nu există stoc disponibil pentru a reactiva închirierea!");
                        return;
                    }

                    echipament.StocDisponibil -= inchiriere.Cantitate;
                    inchiriere.DataReturnareReala = null;
                }

                inchiriere.Status = statusNou;

                db.SaveChanges();
            }

            MessageBox.Show("Statusul a fost modificat!");
            AfiseazaInchirieri();
        }

        private void AfiseazaClienti()
        {
            lblPageTitle.Text = "Clienti";
            AscundeControaleSpecifice();

            txtSearch.Visible = true;
            cmbCategorie.Visible = false;
            btnCauta.Visible = true;
            btnRefresh.Visible = true;

            using (AppDbContext db = new AppDbContext())
            {
                string cautare = txtSearch.Text.Trim().ToLower();

                var query = db.Clienti.AsQueryable();

                if (cautare != "")
                {
                    query = query.Where(x =>
                        x.Nume.ToLower().Contains(cautare) ||
                        x.Prenume.ToLower().Contains(cautare) ||
                        x.Email.ToLower().Contains(cautare) ||
                        x.Telefon.ToLower().Contains(cautare));
                }

                dgvDate.DataSource = query
                    .Select(x => new
                    {
                        x.Id,
                        x.Nume,
                        x.Prenume,
                        x.Telefon,
                        x.Email
                    })
                    .ToList();
            }
        }

        private void AfiseazaPlati()
        {
            lblPageTitle.Text = "Plati";
            AscundeControaleSpecifice();

            txtSearch.Visible = false;
            cmbCategorie.Visible = false;
            btnCauta.Visible = false;
            btnRefresh.Visible = false;

            lblSumaPlata.Visible = true;
            txtSumaPlata.Visible = true;

            lblMetodaPlata.Visible = true;
            cmbMetodaPlata.Visible = true;

            btnInregistreazaPlata.Visible = true;

            using (AppDbContext db = new AppDbContext())
            {
                // Pentru plăți se afișează închirierile, ca angajatul să aleagă pentru ce închiriere înregistrează plata.
                dgvDate.DataSource = db.Inchirieri
                    .Select(x => new
                    {
                        x.Id,
                        Client = x.Client.Nume + " " + x.Client.Prenume,
                        Echipament = x.Echipament.Denumire,
                        x.CostTotal,
                        x.Status
                    })
                    .ToList();
            }
        }

        private void btnInregistreazaPlata_Click(object sender, EventArgs e)
        {
            if (dgvDate.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectează o închiriere pentru plată!");
                return;
            }

            decimal suma;

            if (!decimal.TryParse(txtSumaPlata.Text.Trim(), out suma))
            {
                MessageBox.Show("Suma trebuie să fie număr!");
                return;
            }

            if (suma <= 0)
            {
                MessageBox.Show("Suma trebuie să fie mai mare decât 0!");
                return;
            }

            int inchiriereId = Convert.ToInt32(dgvDate.SelectedRows[0].Cells["Id"].Value);

            using (AppDbContext db = new AppDbContext())
            {
                Inchiriere inchiriere = db.Inchirieri.FirstOrDefault(x => x.Id == inchiriereId);

                if (inchiriere == null)
                {
                    MessageBox.Show("Închirierea nu a fost găsită!");
                    return;
                }

                // Creează o plată nouă asociată închirierii selectate.
                Plata plata = new Plata
                {
                    InchiriereId = inchiriereId,
                    Suma = suma,
                    DataPlata = DateTime.Now,
                    MetodaPlata = cmbMetodaPlata.Text
                };

                db.Plati.Add(plata);
                db.SaveChanges();
            }

            MessageBox.Show("Plata a fost înregistrată!");
            txtSumaPlata.Clear();
            AfiseazaPlati();
        }

        private void AfiseazaNotificari()
        {
            lblPageTitle.Text = "Notificari";
            AscundeControaleSpecifice();

            txtSearch.Visible = false;
            cmbCategorie.Visible = false;
            btnCauta.Visible = false;
            btnRefresh.Visible = false;

            using (AppDbContext db = new AppDbContext())
            {
                dgvDate.DataSource = db.Notificari
                    .Where(x => x.DestinatarRol == "Angajat")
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

        private void btnEchipamente_Click(object sender, EventArgs e)
        {
            AfiseazaEchipamente();
        }

        private void btnInchirieri_Click(object sender, EventArgs e)
        {
            AfiseazaInchirieri();
        }

        private void btnClienti_Click(object sender, EventArgs e)
        {
            AfiseazaClienti();
        }

        private void btnPlati_Click(object sender, EventArgs e)
        {
            AfiseazaPlati();
        }

        private void btnNotificari_Click(object sender, EventArgs e)
        {
            AfiseazaNotificari();
        }

        private void btnCauta_Click(object sender, EventArgs e)
        {
            if (lblPageTitle.Text == "Gestionare Echipamente")
            {
                AfiseazaEchipamente();
            }
            else if (lblPageTitle.Text == "Clienti")
            {
                AfiseazaClienti();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();

            if (cmbCategorie.Visible && cmbCategorie.Items.Count > 0)
            {
                cmbCategorie.SelectedIndex = 0;
            }

            if (lblPageTitle.Text == "Gestionare Echipamente")
            {
                AfiseazaEchipamente();
            }
            else if (lblPageTitle.Text == "Clienti")
            {
                AfiseazaClienti();
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            FrmLogin frm = new FrmLogin();
            frm.Show();
            this.Close();
        }
    }
}