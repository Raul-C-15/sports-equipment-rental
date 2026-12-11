using System;
using System.Linq;
using System.Windows.Forms;
using ProiectInchirieriSportive.Data;
using ProiectInchirieriSportive.Models;

namespace ProiectInchirieriSportive.Forms
{
    public partial class FrmUtilizatori : Form
    {
        private readonly AppDbContext db = new AppDbContext();

        // Reține ID-ul utilizatorului selectat din tabel.
        // Dacă este 0, înseamnă că nu este selectat niciun utilizator.
        private int utilizatorSelectatId = 0;

        public FrmUtilizatori()
        {
            InitializeComponent();

            ConfigureazaFormular();
            IncarcaUtilizatori();
        }

        private void ConfigureazaFormular()
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Rolurile disponibile pentru utilizatorii aplicației.
            cmbRol.Items.Clear();
            cmbRol.Items.Add("Administrator");
            cmbRol.Items.Add("Angajat");
            cmbRol.Items.Add("Client");
            cmbRol.SelectedIndex = -1;

            // Setări pentru tabelul de utilizatori.
            dgvUtilizatori.ReadOnly = true;
            dgvUtilizatori.AllowUserToAddRows = false;
            dgvUtilizatori.AllowUserToDeleteRows = false;
            dgvUtilizatori.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUtilizatori.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUtilizatori.ClearSelection();
        }

        private void IncarcaUtilizatori()
        {
            // Încarcă toți utilizatorii din baza de date.
            dgvUtilizatori.DataSource = db.Utilizatori
                .OrderBy(u => u.Id)
                .Select(u => new
                {
                    u.Id,
                    u.Username,
                    u.Parola,
                    u.Rol
                })
                .ToList();

            dgvUtilizatori.ClearSelection();
            utilizatorSelectatId = 0;
        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            if (!DateValide())
            {
                return;
            }

            string username = txtUsername.Text.Trim();

            // Verifică dacă există deja un utilizator cu același username.
            bool existaUsername = db.Utilizatori
                .Any(u => u.Username.ToLower() == username.ToLower());

            if (existaUsername)
            {
                MessageBox.Show("Există deja un utilizator cu acest username.");
                return;
            }

            // Creează utilizatorul nou cu datele introduse în formular.
            Utilizator utilizator = new Utilizator
            {
                Username = username,
                Parola = txtParola.Text.Trim(),
                Rol = cmbRol.Text
            };

            db.Utilizatori.Add(utilizator);
            db.SaveChanges();

            // Dacă utilizatorul adăugat are rol de Client,
            // creăm și o înregistrare în tabela Clienti.
            if (utilizator.Rol == "Client")
            {
                bool existaClient = db.Clienti
                    .Any(c => c.Email.ToLower() == utilizator.Username.ToLower());

                if (!existaClient)
                {
                    Client client = new Client
                    {
                        Nume = "Client",
                        Prenume = "Nou",
                        Telefon = "-",
                        Email = utilizator.Username
                    };

                    db.Clienti.Add(client);
                    db.SaveChanges();
                }
            }

            MessageBox.Show("Utilizatorul a fost adăugat cu succes.");

            CurataCampuri();
            IncarcaUtilizatori();
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (utilizatorSelectatId == 0)
            {
                MessageBox.Show("Selectează un utilizator din tabel.");
                return;
            }

            if (!DateValide())
            {
                return;
            }

            // Caută utilizatorul selectat după ID.
            Utilizator utilizator = db.Utilizatori
                .FirstOrDefault(u => u.Id == utilizatorSelectatId);

            if (utilizator == null)
            {
                MessageBox.Show("Utilizatorul nu a fost găsit.");
                return;
            }

            string usernameNou = txtUsername.Text.Trim();

            // Verifică dacă noul username este deja folosit de alt utilizator.
            bool usernameFolositDeAltUtilizator = db.Utilizatori
                .Any(u => u.Id != utilizatorSelectatId &&
                          u.Username.ToLower() == usernameNou.ToLower());

            if (usernameFolositDeAltUtilizator)
            {
                MessageBox.Show("Acest username este deja folosit de alt utilizator.");
                return;
            }

            string usernameVechi = utilizator.Username;
            string rolVechi = utilizator.Rol;

            // Actualizează utilizatorul selectat.
            utilizator.Username = usernameNou;
            utilizator.Parola = txtParola.Text.Trim();
            utilizator.Rol = cmbRol.Text;

            db.SaveChanges();

            // Dacă utilizatorul este client, sincronizăm și tabela Clienti.
            if (utilizator.Rol == "Client")
            {
                Client client = db.Clienti
                    .FirstOrDefault(c => c.Email.ToLower() == usernameVechi.ToLower());

                if (client == null)
                {
                    client = new Client
                    {
                        Nume = "Client",
                        Prenume = "Nou",
                        Telefon = "-",
                        Email = utilizator.Username
                    };

                    db.Clienti.Add(client);
                }
                else
                {
                    client.Email = utilizator.Username;
                }

                db.SaveChanges();
            }

            MessageBox.Show("Utilizatorul a fost modificat cu succes.");

            CurataCampuri();
            IncarcaUtilizatori();
        }

        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (utilizatorSelectatId == 0)
            {
                MessageBox.Show("Selectează un utilizator din tabel.");
                return;
            }

            // Protejează contul principal de administrator.
            if (utilizatorSelectatId == 1)
            {
                MessageBox.Show("Utilizatorul admin principal nu poate fi șters.");
                return;
            }

            DialogResult rezultat = MessageBox.Show(
                "Sigur vrei să ștergi acest utilizator?",
                "Confirmare ștergere",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (rezultat == DialogResult.No)
            {
                return;
            }

            Utilizator utilizator = db.Utilizatori
                .FirstOrDefault(u => u.Id == utilizatorSelectatId);

            if (utilizator == null)
            {
                MessageBox.Show("Utilizatorul nu a fost găsit.");
                return;
            }

            // Șterge utilizatorul din baza de date.
            db.Utilizatori.Remove(utilizator);
            db.SaveChanges();

            MessageBox.Show("Utilizatorul a fost șters cu succes.");

            CurataCampuri();
            IncarcaUtilizatori();
        }

        private void btnCauta_Click(object sender, EventArgs e)
        {
            string cautare = txtCautare.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(cautare))
            {
                IncarcaUtilizatori();
                return;
            }

            // Caută utilizatori după username sau rol.
            dgvUtilizatori.DataSource = db.Utilizatori
                .Where(u =>
                    u.Username.ToLower().Contains(cautare) ||
                    u.Rol.ToLower().Contains(cautare))
                .OrderBy(u => u.Id)
                .Select(u => new
                {
                    u.Id,
                    u.Username,
                    u.Parola,
                    u.Rol
                })
                .ToList();

            dgvUtilizatori.ClearSelection();
            utilizatorSelectatId = 0;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtCautare.Clear();
            IncarcaUtilizatori();
        }

        private void btnCurata_Click(object sender, EventArgs e)
        {
            CurataCampuri();
        }

        private void dgvUtilizatori_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow rand = dgvUtilizatori.Rows[e.RowIndex];

            // Copiază datele utilizatorului selectat în câmpurile formularului.
            utilizatorSelectatId = Convert.ToInt32(rand.Cells["Id"].Value);

            txtUsername.Text = rand.Cells["Username"].Value.ToString();
            txtParola.Text = rand.Cells["Parola"].Value.ToString();
            cmbRol.Text = rand.Cells["Rol"].Value.ToString();
        }

        private bool DateValide()
        {
            // Verifică dacă username-ul este completat.
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Completează username-ul.");
                return false;
            }

            // Verifică dacă parola este completată.
            if (string.IsNullOrWhiteSpace(txtParola.Text))
            {
                MessageBox.Show("Completează parola.");
                return false;
            }

            // Verifică dacă a fost selectat rolul.
            if (string.IsNullOrWhiteSpace(cmbRol.Text))
            {
                MessageBox.Show("Selectează rolul utilizatorului.");
                return false;
            }

            return true;
        }

        private void CurataCampuri()
        {
            utilizatorSelectatId = 0;

            txtUsername.Clear();
            txtParola.Clear();
            cmbRol.SelectedIndex = -1;

            dgvUtilizatori.ClearSelection();
        }

        private void FrmUtilizatori_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Eliberează contextul bazei de date când formularul se închide.
            db.Dispose();
        }
    }
}