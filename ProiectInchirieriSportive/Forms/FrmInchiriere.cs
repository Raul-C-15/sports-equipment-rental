using Microsoft.EntityFrameworkCore;
using ProiectInchirieriSportive.Data;
using ProiectInchirieriSportive.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ProiectInchirieriSportive.Forms
{
    public partial class FrmInchirieri : Form
    {
        private readonly AppDbContext db = new AppDbContext();

        // Reține ID-ul închirierii selectate din tabel.
        // Dacă este 0, înseamnă că nu este selectată nicio închiriere.
        private int inchiriereSelectataId = 0;

        public FrmInchirieri()
        {
            InitializeComponent();

            ConfigureazaFormular();
            IncarcaComboBoxuri();
            IncarcaInchirieri();
            CalculeazaCostTotal();
        }

        private void ConfigureazaFormular()
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Statusurile disponibile pentru o închiriere administrată manual.
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Activa");
            cmbStatus.Items.Add("Returnata");
            cmbStatus.Items.Add("Anulata");

            cmbStatus.SelectedIndex = 0;

            // Costul total este calculat automat, nu introdus manual.
            txtCostTotal.ReadOnly = true;

            // Setări pentru tabelul de închirieri.
            dgvInchirieri.ReadOnly = true;
            dgvInchirieri.AllowUserToAddRows = false;
            dgvInchirieri.AllowUserToDeleteRows = false;
            dgvInchirieri.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInchirieri.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void IncarcaComboBoxuri()
        {
            // Încarcă lista de clienți în ComboBox.
            cmbClient.DataSource = db.Clienti
                .OrderBy(c => c.Nume)
                .ThenBy(c => c.Prenume)
                .ToList();

            cmbClient.DisplayMember = "Nume";
            cmbClient.ValueMember = "Id";
            cmbClient.SelectedIndex = -1;

            // Încarcă lista de echipamente în ComboBox.
            cmbEchipament.DataSource = db.Echipamente
                .OrderBy(ech => ech.Denumire)
                .ToList();

            cmbEchipament.DisplayMember = "Denumire";
            cmbEchipament.ValueMember = "Id";
            cmbEchipament.SelectedIndex = -1;
        }

        private void IncarcaInchirieri()
        {
            // Încarcă închirierile împreună cu datele clientului și echipamentului.
            dgvInchirieri.DataSource = db.Inchirieri
                .Include(i => i.Client)
                .Include(i => i.Echipament)
                .OrderByDescending(i => i.Id)
                .Select(i => new
                {
                    i.Id,
                    Client = i.Client.Nume + " " + i.Client.Prenume,
                    Echipament = i.Echipament.Denumire,
                    i.DataInchiriere,
                    i.DataReturnareEstimata,
                    i.DataReturnareReala,
                    i.CostTotal,
                    i.Cantitate,
                    i.Status
                })
                .ToList();

            dgvInchirieri.ClearSelection();
            inchiriereSelectataId = 0;
        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            if (!DateValide())
            {
                return;
            }

            int echipamentId = Convert.ToInt32(cmbEchipament.SelectedValue);

            Echipament echipament = db.Echipamente
                .FirstOrDefault(ech => ech.Id == echipamentId);

            if (echipament == null)
            {
                MessageBox.Show("Echipamentul nu a fost găsit.");
                return;
            }

            if (echipament.StocDisponibil <= 0)
            {
                MessageBox.Show("Acest echipament nu mai este disponibil în stoc.");
                return;
            }

            // În formularul acesta se creează manual o închiriere cu o singură bucată.
            int cantitate = 1;

            Inchiriere inchiriere = new Inchiriere
            {
                ClientId = Convert.ToInt32(cmbClient.SelectedValue),
                EchipamentId = echipamentId,
                DataInchiriere = dtpDataInchiriere.Value.Date,
                DataReturnareEstimata = dtpDataReturnareEstimata.Value.Date,
                DataReturnareReala = null,
                CostTotal = CalculeazaCost(),
                Cantitate = cantitate,
                Status = cmbStatus.Text
            };

            db.Inchirieri.Add(inchiriere);

            // Dacă închirierea este activă, scădem echipamentul din stoc.
            if (inchiriere.Status == "Activa")
            {
                echipament.StocDisponibil -= cantitate;
            }

            db.SaveChanges();

            MessageBox.Show("Închirierea a fost adăugată cu succes.");

            CurataCampuri();
            IncarcaComboBoxuri();
            IncarcaInchirieri();
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (inchiriereSelectataId == 0)
            {
                MessageBox.Show("Selectează o închiriere din tabel.");
                return;
            }

            if (!DateValide())
            {
                return;
            }

            Inchiriere inchiriere = db.Inchirieri
                .FirstOrDefault(i => i.Id == inchiriereSelectataId);

            if (inchiriere == null)
            {
                MessageBox.Show("Închirierea nu a fost găsită.");
                return;
            }

            int echipamentVechiId = inchiriere.EchipamentId;
            string statusVechi = inchiriere.Status;
            int cantitate = inchiriere.Cantitate <= 0 ? 1 : inchiriere.Cantitate;

            int echipamentNouId = Convert.ToInt32(cmbEchipament.SelectedValue);
            string statusNou = cmbStatus.Text;

            Echipament echipamentVechi = db.Echipamente
                .FirstOrDefault(ech => ech.Id == echipamentVechiId);

            Echipament echipamentNou = db.Echipamente
                .FirstOrDefault(ech => ech.Id == echipamentNouId);

            if (echipamentNou == null)
            {
                MessageBox.Show("Echipamentul selectat nu a fost găsit.");
                return;
            }

            // Dacă alegem un echipament nou și statusul este activ,
            // verificăm dacă există stoc disponibil.
            if (echipamentVechiId != echipamentNouId &&
                statusNou == "Activa" &&
                echipamentNou.StocDisponibil < cantitate)
            {
                MessageBox.Show("Echipamentul nou selectat nu este disponibil în stoc.");
                return;
            }

            // Dacă închirierea era activă, refacem stocul echipamentului vechi.
            if (statusVechi == "Activa" && echipamentVechi != null)
            {
                echipamentVechi.StocDisponibil += cantitate;
            }

            // Dacă noul status este activ, scădem stocul echipamentului selectat.
            if (statusNou == "Activa")
            {
                if (echipamentNou.StocDisponibil < cantitate)
                {
                    MessageBox.Show("Nu există suficient stoc disponibil.");
                    return;
                }

                echipamentNou.StocDisponibil -= cantitate;
            }

            inchiriere.ClientId = Convert.ToInt32(cmbClient.SelectedValue);
            inchiriere.EchipamentId = echipamentNouId;
            inchiriere.DataInchiriere = dtpDataInchiriere.Value.Date;
            inchiriere.DataReturnareEstimata = dtpDataReturnareEstimata.Value.Date;
            inchiriere.CostTotal = CalculeazaCost();
            inchiriere.Cantitate = cantitate;
            inchiriere.Status = statusNou;

            // Dacă statusul devine Returnata, salvăm data reală de returnare.
            if (statusNou == "Returnata")
            {
                inchiriere.DataReturnareReala = DateTime.Now.Date;
            }
            else
            {
                inchiriere.DataReturnareReala = null;
            }

            db.SaveChanges();

            MessageBox.Show("Închirierea a fost modificată cu succes.");

            CurataCampuri();
            IncarcaComboBoxuri();
            IncarcaInchirieri();
        }

        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (inchiriereSelectataId == 0)
            {
                MessageBox.Show("Selectează o închiriere din tabel.");
                return;
            }

            DialogResult rezultat = MessageBox.Show(
                "Sigur vrei să ștergi această închiriere?",
                "Confirmare ștergere",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (rezultat == DialogResult.No)
            {
                return;
            }

            Inchiriere inchiriere = db.Inchirieri
                .FirstOrDefault(i => i.Id == inchiriereSelectataId);

            if (inchiriere == null)
            {
                MessageBox.Show("Închirierea nu a fost găsită.");
                return;
            }

            Echipament echipament = db.Echipamente
                .FirstOrDefault(ech => ech.Id == inchiriere.EchipamentId);

            int cantitate = inchiriere.Cantitate <= 0 ? 1 : inchiriere.Cantitate;

            // Dacă ștergem o închiriere activă, punem echipamentul înapoi în stoc.
            if (inchiriere.Status == "Activa" && echipament != null)
            {
                echipament.StocDisponibil += cantitate;
            }

            db.Inchirieri.Remove(inchiriere);
            db.SaveChanges();

            MessageBox.Show("Închirierea a fost ștearsă cu succes.");

            CurataCampuri();
            IncarcaComboBoxuri();
            IncarcaInchirieri();
        }

        private void btnCauta_Click(object sender, EventArgs e)
        {
            string cautare = txtCautare.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(cautare))
            {
                IncarcaInchirieri();
                return;
            }

            // Caută închirieri după client, echipament sau status.
            dgvInchirieri.DataSource = db.Inchirieri
                .Include(i => i.Client)
                .Include(i => i.Echipament)
                .Where(i =>
                    i.Client.Nume.ToLower().Contains(cautare) ||
                    i.Client.Prenume.ToLower().Contains(cautare) ||
                    i.Echipament.Denumire.ToLower().Contains(cautare) ||
                    i.Status.ToLower().Contains(cautare))
                .OrderByDescending(i => i.Id)
                .Select(i => new
                {
                    i.Id,
                    Client = i.Client.Nume + " " + i.Client.Prenume,
                    Echipament = i.Echipament.Denumire,
                    i.DataInchiriere,
                    i.DataReturnareEstimata,
                    i.DataReturnareReala,
                    i.CostTotal,
                    i.Cantitate,
                    i.Status
                })
                .ToList();

            dgvInchirieri.ClearSelection();
            inchiriereSelectataId = 0;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtCautare.Clear();
            IncarcaInchirieri();
        }

        private void btnCurata_Click(object sender, EventArgs e)
        {
            CurataCampuri();
        }

        private void dgvInchirieri_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            int id = Convert.ToInt32(dgvInchirieri.Rows[e.RowIndex].Cells["Id"].Value);

            Inchiriere inchiriere = db.Inchirieri
                .FirstOrDefault(i => i.Id == id);

            if (inchiriere == null)
            {
                return;
            }

            // Datele închirierii selectate sunt puse în câmpurile formularului.
            inchiriereSelectataId = inchiriere.Id;

            cmbClient.SelectedValue = inchiriere.ClientId;
            cmbEchipament.SelectedValue = inchiriere.EchipamentId;

            dtpDataInchiriere.Value = inchiriere.DataInchiriere;
            dtpDataReturnareEstimata.Value = inchiriere.DataReturnareEstimata;

            txtCostTotal.Text = inchiriere.CostTotal.ToString("0.00");
            cmbStatus.Text = inchiriere.Status;
        }

        private void cmbEchipament_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculeazaCostTotal();
        }

        private void dtpDataInchiriere_ValueChanged(object sender, EventArgs e)
        {
            CalculeazaCostTotal();
        }

        private void dtpDataReturnareEstimata_ValueChanged(object sender, EventArgs e)
        {
            CalculeazaCostTotal();
        }

        private void CalculeazaCostTotal()
        {
            txtCostTotal.Text = CalculeazaCost().ToString("0.00");
        }

        private decimal CalculeazaCost()
        {
            if (cmbEchipament.SelectedValue == null)
            {
                return 0;
            }

            if (!(cmbEchipament.SelectedValue is int))
            {
                return 0;
            }

            int echipamentId = Convert.ToInt32(cmbEchipament.SelectedValue);

            Echipament echipament = db.Echipamente
                .FirstOrDefault(ech => ech.Id == echipamentId);

            if (echipament == null)
            {
                return 0;
            }

            int zile = (dtpDataReturnareEstimata.Value.Date - dtpDataInchiriere.Value.Date).Days;

            // Dacă datele sunt în aceeași zi, considerăm minim o zi de închiriere.
            if (zile <= 0)
            {
                zile = 1;
            }

            return zile * echipament.PretPeZi;
        }

        private bool DateValide()
        {
            if (cmbClient.SelectedValue == null)
            {
                MessageBox.Show("Selectează clientul.");
                return false;
            }

            if (cmbEchipament.SelectedValue == null)
            {
                MessageBox.Show("Selectează echipamentul.");
                return false;
            }

            if (dtpDataReturnareEstimata.Value.Date < dtpDataInchiriere.Value.Date)
            {
                MessageBox.Show("Data de returnare estimată nu poate fi înainte de data închirierii.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbStatus.Text))
            {
                MessageBox.Show("Selectează statusul închirierii.");
                return false;
            }

            return true;
        }

        private void CurataCampuri()
        {
            inchiriereSelectataId = 0;

            cmbClient.SelectedIndex = -1;
            cmbEchipament.SelectedIndex = -1;

            dtpDataInchiriere.Value = DateTime.Now;
            dtpDataReturnareEstimata.Value = DateTime.Now.AddDays(1);

            txtCostTotal.Text = "0.00";

            cmbStatus.SelectedIndex = 0;

            dgvInchirieri.ClearSelection();
        }

        private void FrmInchirieri_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Eliberează contextul bazei de date la închiderea formularului.
            db.Dispose();
        }
    }
}