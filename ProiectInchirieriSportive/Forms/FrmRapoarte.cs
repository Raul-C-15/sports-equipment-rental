using System;
using System.Linq;
using System.Windows.Forms;
using ProiectInchirieriSportive.Data;
using ProiectInchirieriSportive.Models;

namespace ProiectInchirieriSportive.Forms
{
    public partial class FrmRapoarte : Form
    {
        private readonly AppDbContext db = new AppDbContext();

        // Reține ID-ul raportului selectat din tabel.
        // Dacă este 0, nu este selectat niciun raport.
        private int raportSelectatId = 0;

        public FrmRapoarte()
        {
            InitializeComponent();

            ConfigureazaFormular();
            IncarcaRapoarte();
        }

        private void ConfigureazaFormular()
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Setări pentru tabelul în care se afișează rapoartele.
            dgvRapoarte.ReadOnly = true;
            dgvRapoarte.AllowUserToAddRows = false;
            dgvRapoarte.AllowUserToDeleteRows = false;
            dgvRapoarte.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRapoarte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void IncarcaRapoarte()
        {
            // Încarcă rapoartele din baza de date,
            // ordonate descrescător după data generării.
            dgvRapoarte.DataSource = db.Rapoarte
                .OrderByDescending(r => r.DataGenerare)
                .Select(r => new
                {
                    r.Id,
                    r.Titlu,
                    r.Descriere,
                    r.DataGenerare
                })
                .ToList();

            dgvRapoarte.ClearSelection();
            raportSelectatId = 0;
        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            if (!DateValide())
            {
                return;
            }

            // Creează un raport nou cu datele introduse în formular.
            Raport raport = new Raport
            {
                Titlu = txtTitlu.Text.Trim(),
                Descriere = txtDescriere.Text.Trim(),
                DataGenerare = dtpDataGenerare.Value.Date
            };

            db.Rapoarte.Add(raport);
            db.SaveChanges();

            MessageBox.Show("Raportul a fost adăugat cu succes.");

            CurataCampuri();
            IncarcaRapoarte();
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (raportSelectatId == 0)
            {
                MessageBox.Show("Selectează un raport din tabel.");
                return;
            }

            if (!DateValide())
            {
                return;
            }

            // Caută raportul selectat în baza de date.
            Raport raport = db.Rapoarte.FirstOrDefault(r => r.Id == raportSelectatId);

            if (raport == null)
            {
                MessageBox.Show("Raportul nu a fost găsit.");
                return;
            }

            // Actualizează raportul cu datele introduse în formular.
            raport.Titlu = txtTitlu.Text.Trim();
            raport.Descriere = txtDescriere.Text.Trim();
            raport.DataGenerare = dtpDataGenerare.Value.Date;

            db.SaveChanges();

            MessageBox.Show("Raportul a fost modificat cu succes.");

            CurataCampuri();
            IncarcaRapoarte();
        }

        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (raportSelectatId == 0)
            {
                MessageBox.Show("Selectează un raport din tabel.");
                return;
            }

            DialogResult rezultat = MessageBox.Show(
                "Sigur vrei să ștergi acest raport?",
                "Confirmare ștergere",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (rezultat == DialogResult.No)
            {
                return;
            }

            // Caută raportul selectat și îl elimină din baza de date.
            Raport raport = db.Rapoarte.FirstOrDefault(r => r.Id == raportSelectatId);

            if (raport == null)
            {
                MessageBox.Show("Raportul nu a fost găsit.");
                return;
            }

            db.Rapoarte.Remove(raport);
            db.SaveChanges();

            MessageBox.Show("Raportul a fost șters cu succes.");

            CurataCampuri();
            IncarcaRapoarte();
        }

        private void btnCauta_Click(object sender, EventArgs e)
        {
            string cautare = txtCautare.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(cautare))
            {
                IncarcaRapoarte();
                return;
            }

            // Caută rapoarte după titlu sau descriere.
            dgvRapoarte.DataSource = db.Rapoarte
                .Where(r =>
                    r.Titlu.ToLower().Contains(cautare) ||
                    r.Descriere.ToLower().Contains(cautare))
                .OrderByDescending(r => r.DataGenerare)
                .Select(r => new
                {
                    r.Id,
                    r.Titlu,
                    r.Descriere,
                    r.DataGenerare
                })
                .ToList();

            dgvRapoarte.ClearSelection();
            raportSelectatId = 0;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtCautare.Clear();
            IncarcaRapoarte();
        }

        private void btnCurata_Click(object sender, EventArgs e)
        {
            CurataCampuri();
        }

        private void dgvRapoarte_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow rand = dgvRapoarte.Rows[e.RowIndex];

            // La selectarea unui rând, datele raportului sunt copiate în câmpuri.
            raportSelectatId = Convert.ToInt32(rand.Cells["Id"].Value);

            txtTitlu.Text = rand.Cells["Titlu"].Value.ToString();
            txtDescriere.Text = rand.Cells["Descriere"].Value.ToString();
            dtpDataGenerare.Value = Convert.ToDateTime(rand.Cells["DataGenerare"].Value);
        }

        private bool DateValide()
        {
            // Verifică dacă titlul raportului este completat.
            if (string.IsNullOrWhiteSpace(txtTitlu.Text))
            {
                MessageBox.Show("Completează titlul raportului.");
                return false;
            }

            // Verifică dacă descrierea raportului este completată.
            if (string.IsNullOrWhiteSpace(txtDescriere.Text))
            {
                MessageBox.Show("Completează descrierea raportului.");
                return false;
            }

            return true;
        }

        private void CurataCampuri()
        {
            raportSelectatId = 0;

            txtTitlu.Clear();
            txtDescriere.Clear();
            dtpDataGenerare.Value = DateTime.Now;

            dgvRapoarte.ClearSelection();
        }

        private void FrmRapoarte_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Eliberează contextul bazei de date când formularul se închide.
            db.Dispose();
        }
    }
}