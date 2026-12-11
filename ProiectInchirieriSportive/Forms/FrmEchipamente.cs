using System;
using System.Linq;
using System.Windows.Forms;
using ProiectInchirieriSportive.Data;
using ProiectInchirieriSportive.Models;

namespace ProiectInchirieriSportive.Forms
{
    public partial class FrmEchipamente : Form
    {
        private readonly AppDbContext db = new AppDbContext();

        // Reține ID-ul echipamentului selectat din tabel.
        // Dacă este 0, înseamnă că nu este selectat niciun echipament.
        private int echipamentSelectatId = 0;

        public FrmEchipamente()
        {
            InitializeComponent();

            // La deschiderea formularului se încarcă toate echipamentele în tabel.
            IncarcaEchipamente();
        }

        private void IncarcaEchipamente()
        {
            // Citește echipamentele din baza de date și le afișează în DataGridView.
            dgvEchipamente.DataSource = db.Echipamente
                .Select(ech => new
                {
                    ech.Id,
                    ech.Denumire,
                    ech.Categorie,
                    ech.PretPeZi,
                    ech.StocTotal,
                    ech.StocDisponibil,
                    ech.Stare
                })
                .ToList();

            dgvEchipamente.ClearSelection();
            echipamentSelectatId = 0;
        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            if (!DateValide())
            {
                return;
            }

            // Creează un obiect Echipament cu datele introduse în formular.
            Echipament echipament = new Echipament
            {
                Denumire = txtDenumire.Text.Trim(),
                Categorie = txtCategorie.Text.Trim(),
                PretPeZi = decimal.Parse(txtPretPeZi.Text.Trim()),
                StocTotal = int.Parse(txtStocTotal.Text.Trim()),
                StocDisponibil = int.Parse(txtStocDisponibil.Text.Trim()),
                Stare = cmbStare.Text
            };

            db.Echipamente.Add(echipament);
            db.SaveChanges();

            MessageBox.Show("Echipamentul a fost adăugat cu succes.");

            CurataCampuri();
            IncarcaEchipamente();
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (echipamentSelectatId == 0)
            {
                MessageBox.Show("Selectează un echipament din tabel.");
                return;
            }

            if (!DateValide())
            {
                return;
            }

            // Caută în baza de date echipamentul selectat.
            Echipament echipament = db.Echipamente
                .FirstOrDefault(ech => ech.Id == echipamentSelectatId);

            if (echipament == null)
            {
                MessageBox.Show("Echipamentul nu a fost găsit.");
                return;
            }

            // Actualizează valorile echipamentului cu datele din formular.
            echipament.Denumire = txtDenumire.Text.Trim();
            echipament.Categorie = txtCategorie.Text.Trim();
            echipament.PretPeZi = decimal.Parse(txtPretPeZi.Text.Trim());
            echipament.StocTotal = int.Parse(txtStocTotal.Text.Trim());
            echipament.StocDisponibil = int.Parse(txtStocDisponibil.Text.Trim());
            echipament.Stare = cmbStare.Text;

            db.SaveChanges();

            MessageBox.Show("Echipamentul a fost modificat cu succes.");

            CurataCampuri();
            IncarcaEchipamente();
        }

        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (echipamentSelectatId == 0)
            {
                MessageBox.Show("Selectează un echipament din tabel.");
                return;
            }

            DialogResult rezultat = MessageBox.Show(
                "Sigur vrei să ștergi acest echipament?",
                "Confirmare ștergere",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (rezultat == DialogResult.No)
            {
                return;
            }

            // Verifică dacă echipamentul are închirieri asociate.
            // Dacă are, nu îl ștergem pentru a nu strica legăturile din baza de date.
            bool areInchirieri = db.Inchirieri
                .Any(i => i.EchipamentId == echipamentSelectatId);

            if (areInchirieri)
            {
                MessageBox.Show("Nu poți șterge echipamentul deoarece are închirieri asociate.");
                return;
            }

            Echipament echipament = db.Echipamente
                .FirstOrDefault(ech => ech.Id == echipamentSelectatId);

            if (echipament == null)
            {
                MessageBox.Show("Echipamentul nu a fost găsit.");
                return;
            }

            db.Echipamente.Remove(echipament);
            db.SaveChanges();

            MessageBox.Show("Echipamentul a fost șters cu succes.");

            CurataCampuri();
            IncarcaEchipamente();
        }

        private void btnCauta_Click(object sender, EventArgs e)
        {
            string cautare = txtCautare.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(cautare))
            {
                IncarcaEchipamente();
                return;
            }

            // Caută echipamente după denumire, categorie sau stare.
            dgvEchipamente.DataSource = db.Echipamente
                .Where(ech =>
                    ech.Denumire.ToLower().Contains(cautare) ||
                    ech.Categorie.ToLower().Contains(cautare) ||
                    ech.Stare.ToLower().Contains(cautare))
                .Select(ech => new
                {
                    ech.Id,
                    ech.Denumire,
                    ech.Categorie,
                    ech.PretPeZi,
                    ech.StocTotal,
                    ech.StocDisponibil,
                    ech.Stare
                })
                .ToList();

            dgvEchipamente.ClearSelection();
            echipamentSelectatId = 0;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtCautare.Clear();
            IncarcaEchipamente();
        }

        private void btnCurata_Click(object sender, EventArgs e)
        {
            CurataCampuri();
        }

        private void dgvEchipamente_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow rand = dgvEchipamente.Rows[e.RowIndex];

            // Când utilizatorul selectează un rând, datele sunt copiate în câmpurile formularului.
            echipamentSelectatId = Convert.ToInt32(rand.Cells["Id"].Value);

            txtDenumire.Text = rand.Cells["Denumire"].Value.ToString();
            txtCategorie.Text = rand.Cells["Categorie"].Value.ToString();
            txtPretPeZi.Text = rand.Cells["PretPeZi"].Value.ToString();
            txtStocTotal.Text = rand.Cells["StocTotal"].Value.ToString();
            txtStocDisponibil.Text = rand.Cells["StocDisponibil"].Value.ToString();
            cmbStare.Text = rand.Cells["Stare"].Value.ToString();
        }

        private bool DateValide()
        {
            // Verifică dacă denumirea este completată.
            if (string.IsNullOrWhiteSpace(txtDenumire.Text))
            {
                MessageBox.Show("Completează denumirea echipamentului.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCategorie.Text))
            {
                MessageBox.Show("Completează categoria echipamentului.");
                return false;
            }

            // Verifică dacă prețul este numeric și mai mare decât 0.
            if (!decimal.TryParse(txtPretPeZi.Text.Trim(), out decimal pretPeZi))
            {
                MessageBox.Show("Prețul pe zi trebuie să fie un număr valid.");
                return false;
            }

            if (pretPeZi <= 0)
            {
                MessageBox.Show("Prețul pe zi trebuie să fie mai mare decât 0.");
                return false;
            }

            // Verifică dacă stocul total este număr întreg valid.
            if (!int.TryParse(txtStocTotal.Text.Trim(), out int stocTotal))
            {
                MessageBox.Show("Stocul total trebuie să fie un număr întreg.");
                return false;
            }

            if (stocTotal < 0)
            {
                MessageBox.Show("Stocul total nu poate fi negativ.");
                return false;
            }

            // Verifică dacă stocul disponibil este număr întreg valid.
            if (!int.TryParse(txtStocDisponibil.Text.Trim(), out int stocDisponibil))
            {
                MessageBox.Show("Stocul disponibil trebuie să fie un număr întreg.");
                return false;
            }

            if (stocDisponibil < 0)
            {
                MessageBox.Show("Stocul disponibil nu poate fi negativ.");
                return false;
            }

            if (stocDisponibil > stocTotal)
            {
                MessageBox.Show("Stocul disponibil nu poate fi mai mare decât stocul total.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbStare.Text))
            {
                MessageBox.Show("Selectează starea echipamentului.");
                return false;
            }

            return true;
        }

        private void CurataCampuri()
        {
            echipamentSelectatId = 0;

            txtDenumire.Clear();
            txtCategorie.Clear();
            txtPretPeZi.Clear();
            txtStocTotal.Clear();
            txtStocDisponibil.Clear();

            cmbStare.SelectedIndex = -1;

            dgvEchipamente.ClearSelection();
        }

        private void FrmEchipamente_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Închide conexiunea cu baza de date când formularul se închide.
            db.Dispose();
        }
    }
}