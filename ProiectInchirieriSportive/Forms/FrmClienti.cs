using System;
using System.Linq;
using System.Windows.Forms;
using ProiectInchirieriSportive.Data;
using ProiectInchirieriSportive.Models;

namespace ProiectInchirieriSportive.Forms
{
    public partial class FrmClienti : Form
    {
        private readonly AppDbContext db = new AppDbContext();
        private int clientSelectatId = 0;

        public FrmClienti()
        {
            InitializeComponent();
            IncarcaClienti();
        }

        private void IncarcaClienti()
        {
            dgvClienti.DataSource = db.Clienti
                .Select(c => new
                {
                    c.Id,
                    c.Nume,
                    c.Prenume,
                    c.Telefon,
                    c.Email
                })
                .ToList();

            dgvClienti.ClearSelection();
            clientSelectatId = 0;
        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            if (!DateValide())
            {
                return;
            }

            Client client = new Client
            {
                Nume = txtNume.Text.Trim(),
                Prenume = txtPrenume.Text.Trim(),
                Telefon = txtTelefon.Text.Trim(),
                Email = txtEmail.Text.Trim()
            };

            db.Clienti.Add(client);
            db.SaveChanges();

            MessageBox.Show("Clientul a fost adăugat cu succes.");
            CurataCampuri();
            IncarcaClienti();
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (clientSelectatId == 0)
            {
                MessageBox.Show("Selectează un client din tabel.");
                return;
            }

            if (!DateValide())
            {
                return;
            }

            Client client = db.Clienti.FirstOrDefault(c => c.Id == clientSelectatId);

            if (client == null)
            {
                MessageBox.Show("Clientul nu a fost găsit.");
                return;
            }

            client.Nume = txtNume.Text.Trim();
            client.Prenume = txtPrenume.Text.Trim();
            client.Telefon = txtTelefon.Text.Trim();
            client.Email = txtEmail.Text.Trim();

            db.SaveChanges();

            MessageBox.Show("Clientul a fost modificat cu succes.");
            CurataCampuri();
            IncarcaClienti();
        }

        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (clientSelectatId == 0)
            {
                MessageBox.Show("Selectează un client din tabel.");
                return;
            }

            DialogResult rezultat = MessageBox.Show(
                "Sigur vrei să ștergi acest client?",
                "Confirmare ștergere",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (rezultat == DialogResult.No)
            {
                return;
            }

            Client client = db.Clienti.FirstOrDefault(c => c.Id == clientSelectatId);

            if (client == null)
            {
                MessageBox.Show("Clientul nu a fost găsit.");
                return;
            }

            db.Clienti.Remove(client);
            db.SaveChanges();

            MessageBox.Show("Clientul a fost șters cu succes.");
            CurataCampuri();
            IncarcaClienti();
        }

        private void btnCauta_Click(object sender, EventArgs e)
        {
            string cautare = txtCautare.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(cautare))
            {
                IncarcaClienti();
                return;
            }

            dgvClienti.DataSource = db.Clienti
                .Where(c =>
                    c.Nume.ToLower().Contains(cautare) ||
                    c.Prenume.ToLower().Contains(cautare) ||
                    c.Telefon.ToLower().Contains(cautare) ||
                    c.Email.ToLower().Contains(cautare))
                .Select(c => new
                {
                    c.Id,
                    c.Nume,
                    c.Prenume,
                    c.Telefon,
                    c.Email
                })
                .ToList();

            dgvClienti.ClearSelection();
            clientSelectatId = 0;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtCautare.Clear();
            IncarcaClienti();
        }

        private void btnCurata_Click(object sender, EventArgs e)
        {
            CurataCampuri();
        }

        private void dgvClienti_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow rand = dgvClienti.Rows[e.RowIndex];

            clientSelectatId = Convert.ToInt32(rand.Cells["Id"].Value);

            txtNume.Text = rand.Cells["Nume"].Value.ToString();
            txtPrenume.Text = rand.Cells["Prenume"].Value.ToString();
            txtTelefon.Text = rand.Cells["Telefon"].Value.ToString();
            txtEmail.Text = rand.Cells["Email"].Value.ToString();
        }

        private bool DateValide()
        {
            if (string.IsNullOrWhiteSpace(txtNume.Text))
            {
                MessageBox.Show("Completează numele clientului.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPrenume.Text))
            {
                MessageBox.Show("Completează prenumele clientului.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTelefon.Text))
            {
                MessageBox.Show("Completează telefonul clientului.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Completează emailul clientului.");
                return false;
            }

            return true;
        }

        private void CurataCampuri()
        {
            clientSelectatId = 0;

            txtNume.Clear();
            txtPrenume.Clear();
            txtTelefon.Clear();
            txtEmail.Clear();

            dgvClienti.ClearSelection();
        }

        private void FrmClienti_FormClosing(object sender, FormClosingEventArgs e)
        {
            db.Dispose();
        }
    }
}