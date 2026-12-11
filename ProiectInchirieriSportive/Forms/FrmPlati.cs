using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows.Forms;
using ProiectInchirieriSportive.Data;
using ProiectInchirieriSportive.Models;

namespace ProiectInchirieriSportive.Forms
{
    public partial class FrmPlati : Form
    {
        private readonly AppDbContext db = new AppDbContext();

        // Reține ID-ul plății selectate din tabel.
        // Dacă este 0, nu este selectată nicio plată.
        private int plataSelectataId = 0;

        public FrmPlati()
        {
            InitializeComponent();

            ConfigureazaFormular();
            IncarcaComboBoxuri();
            IncarcaPlati();
        }

        private void ConfigureazaFormular()
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Se încarcă metodele de plată disponibile.
            cmbMetodaPlata.Items.Clear();
            cmbMetodaPlata.Items.Add("Cash");
            cmbMetodaPlata.Items.Add("Card");
            cmbMetodaPlata.Items.Add("Transfer bancar");
            cmbMetodaPlata.SelectedIndex = -1;

            // Setări pentru tabelul de plăți.
            dgvPlati.ReadOnly = true;
            dgvPlati.AllowUserToAddRows = false;
            dgvPlati.AllowUserToDeleteRows = false;
            dgvPlati.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPlati.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void IncarcaComboBoxuri()
        {
            // Încarcă în ComboBox toate închirierile disponibile,
            // împreună cu numele clientului, echipamentul și costul total.
            var inchirieri = db.Inchirieri
                .Include(i => i.Client)
                .Include(i => i.Echipament)
                .OrderByDescending(i => i.Id)
                .Select(i => new
                {
                    i.Id,
                    Afisare = "ID " + i.Id + " - " +
                              i.Client.Nume + " " + i.Client.Prenume + " - " +
                              i.Echipament.Denumire + " - " +
                              i.CostTotal + " RON"
                })
                .ToList();

            cmbInchiriere.DataSource = inchirieri;
            cmbInchiriere.DisplayMember = "Afisare";
            cmbInchiriere.ValueMember = "Id";
            cmbInchiriere.SelectedIndex = -1;
        }

        private void IncarcaPlati()
        {
            // Încarcă toate plățile împreună cu datele închirierii,
            // clientului și echipamentului asociat.
            dgvPlati.DataSource = db.Plati
                .Include(p => p.Inchiriere)
                    .ThenInclude(i => i.Client)
                .Include(p => p.Inchiriere)
                    .ThenInclude(i => i.Echipament)
                .OrderByDescending(p => p.Id)
                .Select(p => new
                {
                    p.Id,
                    InchiriereId = p.InchiriereId,
                    Client = p.Inchiriere.Client.Nume + " " + p.Inchiriere.Client.Prenume,
                    Echipament = p.Inchiriere.Echipament.Denumire,
                    p.Suma,
                    p.DataPlata,
                    p.MetodaPlata
                })
                .ToList();

            dgvPlati.ClearSelection();
            plataSelectataId = 0;
        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            if (!DateValide())
            {
                return;
            }

            // Creează o plată nouă pentru închirierea selectată.
            Plata plata = new Plata
            {
                InchiriereId = Convert.ToInt32(cmbInchiriere.SelectedValue),
                Suma = decimal.Parse(txtSuma.Text.Trim()),
                DataPlata = dtpDataPlata.Value.Date,
                MetodaPlata = cmbMetodaPlata.Text
            };

            db.Plati.Add(plata);
            db.SaveChanges();

            MessageBox.Show("Plata a fost adăugată cu succes.");

            CurataCampuri();
            IncarcaPlati();
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (plataSelectataId == 0)
            {
                MessageBox.Show("Selectează o plată din tabel.");
                return;
            }

            if (!DateValide())
            {
                return;
            }

            // Caută plata selectată în baza de date.
            Plata plata = db.Plati.FirstOrDefault(p => p.Id == plataSelectataId);

            if (plata == null)
            {
                MessageBox.Show("Plata nu a fost găsită.");
                return;
            }

            // Actualizează plata cu datele introduse în formular.
            plata.InchiriereId = Convert.ToInt32(cmbInchiriere.SelectedValue);
            plata.Suma = decimal.Parse(txtSuma.Text.Trim());
            plata.DataPlata = dtpDataPlata.Value.Date;
            plata.MetodaPlata = cmbMetodaPlata.Text;

            db.SaveChanges();

            MessageBox.Show("Plata a fost modificată cu succes.");

            CurataCampuri();
            IncarcaPlati();
        }

        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (plataSelectataId == 0)
            {
                MessageBox.Show("Selectează o plată din tabel.");
                return;
            }

            DialogResult rezultat = MessageBox.Show(
                "Sigur vrei să ștergi această plată?",
                "Confirmare ștergere",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (rezultat == DialogResult.No)
            {
                return;
            }

            // Caută plata selectată și o elimină din baza de date.
            Plata plata = db.Plati.FirstOrDefault(p => p.Id == plataSelectataId);

            if (plata == null)
            {
                MessageBox.Show("Plata nu a fost găsită.");
                return;
            }

            db.Plati.Remove(plata);
            db.SaveChanges();

            MessageBox.Show("Plata a fost ștearsă cu succes.");

            CurataCampuri();
            IncarcaPlati();
        }

        private void btnCauta_Click(object sender, EventArgs e)
        {
            string cautare = txtCautare.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(cautare))
            {
                IncarcaPlati();
                return;
            }

            // Caută plăți după numele clientului, echipament sau metoda de plată.
            dgvPlati.DataSource = db.Plati
                .Include(p => p.Inchiriere)
                    .ThenInclude(i => i.Client)
                .Include(p => p.Inchiriere)
                    .ThenInclude(i => i.Echipament)
                .Where(p =>
                    p.Inchiriere.Client.Nume.ToLower().Contains(cautare) ||
                    p.Inchiriere.Client.Prenume.ToLower().Contains(cautare) ||
                    p.Inchiriere.Echipament.Denumire.ToLower().Contains(cautare) ||
                    p.MetodaPlata.ToLower().Contains(cautare))
                .OrderByDescending(p => p.Id)
                .Select(p => new
                {
                    p.Id,
                    InchiriereId = p.InchiriereId,
                    Client = p.Inchiriere.Client.Nume + " " + p.Inchiriere.Client.Prenume,
                    Echipament = p.Inchiriere.Echipament.Denumire,
                    p.Suma,
                    p.DataPlata,
                    p.MetodaPlata
                })
                .ToList();

            dgvPlati.ClearSelection();
            plataSelectataId = 0;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtCautare.Clear();
            IncarcaPlati();
        }

        private void btnCurata_Click(object sender, EventArgs e)
        {
            CurataCampuri();
        }

        private void dgvPlati_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            int id = Convert.ToInt32(dgvPlati.Rows[e.RowIndex].Cells["Id"].Value);

            Plata plata = db.Plati.FirstOrDefault(p => p.Id == id);

            if (plata == null)
            {
                return;
            }

            // Datele plății selectate sunt copiate în câmpurile formularului.
            plataSelectataId = plata.Id;

            cmbInchiriere.SelectedValue = plata.InchiriereId;
            txtSuma.Text = plata.Suma.ToString("0.00");
            dtpDataPlata.Value = plata.DataPlata;
            cmbMetodaPlata.Text = plata.MetodaPlata;
        }

        private bool DateValide()
        {
            // Verifică dacă a fost selectată o închiriere.
            if (cmbInchiriere.SelectedValue == null)
            {
                MessageBox.Show("Selectează închirierea.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSuma.Text))
            {
                MessageBox.Show("Completează suma plății.");
                return false;
            }

            // Verifică dacă suma introdusă este numerică.
            if (!decimal.TryParse(txtSuma.Text.Trim(), out decimal suma))
            {
                MessageBox.Show("Suma trebuie să fie un număr valid.");
                return false;
            }

            if (suma <= 0)
            {
                MessageBox.Show("Suma trebuie să fie mai mare decât 0.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbMetodaPlata.Text))
            {
                MessageBox.Show("Selectează metoda de plată.");
                return false;
            }

            return true;
        }

        private void CurataCampuri()
        {
            plataSelectataId = 0;

            cmbInchiriere.SelectedIndex = -1;
            txtSuma.Clear();
            dtpDataPlata.Value = DateTime.Now;
            cmbMetodaPlata.SelectedIndex = -1;

            dgvPlati.ClearSelection();
        }

        private void FrmPlati_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Eliberează contextul bazei de date când formularul este închis.
            db.Dispose();
        }
    }
}