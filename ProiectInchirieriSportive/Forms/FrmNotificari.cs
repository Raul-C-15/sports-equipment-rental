using System;
using System.Linq;
using System.Windows.Forms;
using ProiectInchirieriSportive.Data;
using ProiectInchirieriSportive.Models;

namespace ProiectInchirieriSportive.Forms
{
    public partial class FrmNotificari : Form
    {
        private readonly AppDbContext db = new AppDbContext();

        // Reține ID-ul notificării selectate din tabel.
        // Dacă este 0, nu este selectată nicio notificare.
        private int notificareSelectataId = 0;

        public FrmNotificari()
        {
            InitializeComponent();

            ConfigureazaFormular();
            IncarcaNotificari();
        }

        private void ConfigureazaFormular()
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Setări pentru tabelul în care se afișează notificările.
            dgvNotificari.ReadOnly = true;
            dgvNotificari.AllowUserToAddRows = false;
            dgvNotificari.AllowUserToDeleteRows = false;
            dgvNotificari.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNotificari.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void IncarcaNotificari()
        {
            // Încarcă toate notificările, ordonate descrescător după dată.
            dgvNotificari.DataSource = db.Notificari
                .OrderByDescending(n => n.DataNotificare)
                .Select(n => new
                {
                    n.Id,
                    n.Titlu,
                    n.Mesaj,
                    n.DataNotificare,
                    n.Citita,
                    n.ClientId,
                    n.DestinatarRol
                })
                .ToList();

            dgvNotificari.ClearSelection();
            notificareSelectataId = 0;
        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            if (!DateValide())
            {
                return;
            }

            // Creează o notificare nouă cu datele introduse în formular.
            Notificare notificare = new Notificare
            {
                Titlu = txtTitlu.Text.Trim(),
                Mesaj = txtMesaj.Text.Trim(),
                DataNotificare = dtpDataNotificare.Value.Date,
                Citita = chkCitita.Checked,

                // Pentru notificările adăugate manual din admin,
                // le setăm ca notificări generale pentru angajați.
                ClientId = null,
                DestinatarRol = "Angajat"
            };

            db.Notificari.Add(notificare);
            db.SaveChanges();

            MessageBox.Show("Notificarea a fost adăugată cu succes.");

            CurataCampuri();
            IncarcaNotificari();
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (notificareSelectataId == 0)
            {
                MessageBox.Show("Selectează o notificare din tabel.");
                return;
            }

            if (!DateValide())
            {
                return;
            }

            Notificare notificare = db.Notificari
                .FirstOrDefault(n => n.Id == notificareSelectataId);

            if (notificare == null)
            {
                MessageBox.Show("Notificarea nu a fost găsită.");
                return;
            }

            // Actualizează notificarea selectată cu datele din formular.
            notificare.Titlu = txtTitlu.Text.Trim();
            notificare.Mesaj = txtMesaj.Text.Trim();
            notificare.DataNotificare = dtpDataNotificare.Value.Date;
            notificare.Citita = chkCitita.Checked;

            // Dacă notificarea nu avea destinatar, o păstrăm ca notificare pentru angajați.
            if (string.IsNullOrWhiteSpace(notificare.DestinatarRol))
            {
                notificare.DestinatarRol = "Angajat";
            }

            db.SaveChanges();

            MessageBox.Show("Notificarea a fost modificată cu succes.");

            CurataCampuri();
            IncarcaNotificari();
        }

        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (notificareSelectataId == 0)
            {
                MessageBox.Show("Selectează o notificare din tabel.");
                return;
            }

            DialogResult rezultat = MessageBox.Show(
                "Sigur vrei să ștergi această notificare?",
                "Confirmare ștergere",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (rezultat == DialogResult.No)
            {
                return;
            }

            Notificare notificare = db.Notificari
                .FirstOrDefault(n => n.Id == notificareSelectataId);

            if (notificare == null)
            {
                MessageBox.Show("Notificarea nu a fost găsită.");
                return;
            }

            db.Notificari.Remove(notificare);
            db.SaveChanges();

            MessageBox.Show("Notificarea a fost ștearsă cu succes.");

            CurataCampuri();
            IncarcaNotificari();
        }

        private void btnCauta_Click(object sender, EventArgs e)
        {
            string cautare = txtCautare.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(cautare))
            {
                IncarcaNotificari();
                return;
            }

            // Caută notificări după titlu sau mesaj.
            dgvNotificari.DataSource = db.Notificari
                .Where(n =>
                    n.Titlu.ToLower().Contains(cautare) ||
                    n.Mesaj.ToLower().Contains(cautare))
                .OrderByDescending(n => n.DataNotificare)
                .Select(n => new
                {
                    n.Id,
                    n.Titlu,
                    n.Mesaj,
                    n.DataNotificare,
                    n.Citita,
                    n.ClientId,
                    n.DestinatarRol
                })
                .ToList();

            dgvNotificari.ClearSelection();
            notificareSelectataId = 0;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtCautare.Clear();
            IncarcaNotificari();
        }

        private void btnCurata_Click(object sender, EventArgs e)
        {
            CurataCampuri();
        }

        private void dgvNotificari_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow rand = dgvNotificari.Rows[e.RowIndex];

            // Copiază datele notificării selectate în câmpurile formularului.
            notificareSelectataId = Convert.ToInt32(rand.Cells["Id"].Value);

            txtTitlu.Text = rand.Cells["Titlu"].Value.ToString();
            txtMesaj.Text = rand.Cells["Mesaj"].Value.ToString();
            dtpDataNotificare.Value = Convert.ToDateTime(rand.Cells["DataNotificare"].Value);
            chkCitita.Checked = Convert.ToBoolean(rand.Cells["Citita"].Value);
        }

        private bool DateValide()
        {
            // Verifică dacă titlul notificării este completat.
            if (string.IsNullOrWhiteSpace(txtTitlu.Text))
            {
                MessageBox.Show("Completează titlul notificării.");
                return false;
            }

            // Verifică dacă mesajul notificării este completat.
            if (string.IsNullOrWhiteSpace(txtMesaj.Text))
            {
                MessageBox.Show("Completează mesajul notificării.");
                return false;
            }

            return true;
        }

        private void CurataCampuri()
        {
            notificareSelectataId = 0;

            txtTitlu.Clear();
            txtMesaj.Clear();
            dtpDataNotificare.Value = DateTime.Now;
            chkCitita.Checked = false;

            dgvNotificari.ClearSelection();
        }

        private void FrmNotificari_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Eliberează contextul bazei de date la închiderea formularului.
            db.Dispose();
        }
    }
}