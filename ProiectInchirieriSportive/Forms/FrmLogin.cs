using ProiectInchirieriSportive.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ProiectInchirieriSportive.Forms
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();

            // Parola este ascunsă implicit la deschiderea formularului.
            txtParola.UseSystemPasswordChar = true;

            // Leagă checkbox-ul de metoda care afișează/ascunde parola.
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

            // Setează imaginea de fundal pentru formularul de login.
            this.BackgroundImage = ProiectInchirieriSportive.Properties.Resources.bg_login;
            this.BackgroundImageLayout = ImageLayout.Stretch;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Preia datele introduse în câmpurile de login.
            string username = txtEmail.Text.Trim();
            string parola = txtParola.Text.Trim();

            // Verifică dacă utilizatorul a completat ambele câmpuri.
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(parola))
            {
                MessageBox.Show(
                    "Completează username-ul și parola!",
                    "Date lipsă",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using (AppDbContext db = new AppDbContext())
            {
                // Se asigură că baza de date există înainte de autentificare.
                db.Database.EnsureCreated();

                // Caută în baza de date un utilizator cu username-ul și parola introduse.
                var utilizator = db.Utilizatori
                    .FirstOrDefault(u => u.Username == username && u.Parola == parola);

                // Dacă nu există utilizatorul, autentificarea eșuează.
                if (utilizator == null)
                {
                    MessageBox.Show(
                        "Username sau parolă greșită!",
                        "Autentificare eșuată",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                // În funcție de rol, se deschide formularul corespunzător.
                if (utilizator.Rol == "Administrator")
                {
                    FrmMain frm = new FrmMain(utilizator);
                    frm.Show();
                    this.Hide();
                }
                else if (utilizator.Rol == "Angajat")
                {
                    FrmStaffMain frm = new FrmStaffMain();
                    frm.Show();
                    this.Hide();
                }
                else if (utilizator.Rol == "Client")
                {
                    FrmClientMain frm = new FrmClientMain(utilizator.Id);
                    frm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show(
                        "Rol necunoscut în baza de date!",
                        "Eroare rol",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Deschide formularul pentru crearea unui cont nou de client.
            FrmRegisterClient frm = new FrmRegisterClient();

            this.Hide();
            frm.ShowDialog();

            // Dacă utilizatorul nu a creat contul, se revine la formularul de login.
            if (frm.ContCreat == false)
            {
                this.Show();
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            // Dacă checkbox-ul este bifat, parola devine vizibilă.
            // Dacă nu este bifat, parola rămâne ascunsă.
            txtParola.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
    }
}