using ProiectInchirieriSportive.Data;
using ProiectInchirieriSportive.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ProiectInchirieriSportive.Forms
{
    public partial class FrmRegisterClient : Form
    {
        // Această proprietate este folosită în FrmLogin ca să știm
        // dacă utilizatorul a creat contul sau doar a închis formularul.
        public bool ContCreat { get; private set; } = false;

        public FrmRegisterClient()
        {
            InitializeComponent();

            // Leagă butonul de întoarcere la login de metoda corespunzătoare.
            btnBackToLogin.Click += btnBackToLogin_Click;

            // Setează imaginea de fundal pentru formularul de înregistrare.
            this.BackgroundImage = ProiectInchirieriSportive.Properties.Resources.bg_register;
            this.BackgroundImageLayout = ImageLayout.Stretch;
        }

        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            // Închide formularul de register și revine la login.
            this.Close();
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            // Preia datele completate de utilizator.
            string username = txtEmail.Text.Trim();
            string parola = txtParola.Text.Trim();
            string confirmaParola = txtConfirmaParola.Text.Trim();

            // Verifică dacă toate câmpurile au fost completate.
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(parola) ||
                string.IsNullOrWhiteSpace(confirmaParola))
            {
                MessageBox.Show(
                    "Completează toate câmpurile!",
                    "Date lipsă",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Verifică dacă parola și confirmarea parolei sunt identice.
            if (parola != confirmaParola)
            {
                MessageBox.Show(
                    "Parolele nu coincid!",
                    "Eroare parolă",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using (AppDbContext db = new AppDbContext())
            {
                // Verifică dacă există deja un utilizator cu același username.
                bool existaUtilizator = db.Utilizatori
                    .Any(u => u.Username == username);

                if (existaUtilizator)
                {
                    MessageBox.Show(
                        "Există deja un cont cu acest username!",
                        "Cont existent",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Creează utilizatorul nou cu rol de Client.
                Utilizator utilizatorNou = new Utilizator
                {
                    Username = username,
                    Parola = parola,
                    Rol = "Client"
                };

                db.Utilizatori.Add(utilizatorNou);
                db.SaveChanges();

                // Creează și o înregistrare în tabela Clienti.
                // Deoarece formularul are doar email și parolă, numele și telefonul sunt completate temporar.
                Client clientNou = new Client
                {
                    Nume = "Client",
                    Prenume = "Nou",
                    Telefon = "-",
                    Email = username
                };

                db.Clienti.Add(clientNou);
                db.SaveChanges();

                ContCreat = true;

                MessageBox.Show(
                    "Contul a fost creat cu succes!",
                    "Succes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // După creare, clientul este trimis direct în formularul principal de client.
                FrmClientMain frm = new FrmClientMain(utilizatorNou.Id);
                frm.Show();

                this.Close();
            }
        }
    }
}