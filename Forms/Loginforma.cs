using System;
using System.Drawing;
using System.Windows.Forms;
using Projekat.BLL;
using Projekat.Config;

namespace Projekat.Forms
{
    public class LoginForma : Form
    {
        private Label lblNaslov;
        private Label lblBrend;
        private Label lblUsername;
        private Label lblLozinka;
        private Label lblGreska;
        private TextBox txtUsername;
        private TextBox txtLozinka;
        private Button btnPrijava;

        public LoginForma()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Prijava";
            this.Size = new Size(400, 320);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.WhiteSmoke;

            lblBrend = new Label();
            lblBrend.Text = AppConfig.Instanca.NazivBrenda;
            lblBrend.Font = new Font("Arial", 18, FontStyle.Bold);
            lblBrend.ForeColor = Color.DarkBlue;
            lblBrend.Location = new Point(30, 20);
            lblBrend.AutoSize = true;

            lblNaslov = new Label();
            lblNaslov.Text = "Administrator prijava";
            lblNaslov.Font = new Font("Arial", 10);
            lblNaslov.ForeColor = Color.Gray;
            lblNaslov.Location = new Point(32, 55);
            lblNaslov.AutoSize = true;

            lblUsername = new Label();
            lblUsername.Text = "Korisnicko ime:";
            lblUsername.Location = new Point(30, 100);
            lblUsername.AutoSize = true;

            txtUsername = new TextBox();
            txtUsername.Location = new Point(30, 120);
            txtUsername.Size = new Size(320, 25);

            lblLozinka = new Label();
            lblLozinka.Text = "Lozinka:";
            lblLozinka.Location = new Point(30, 155);
            lblLozinka.AutoSize = true;

            txtLozinka = new TextBox();
            txtLozinka.Location = new Point(30, 175);
            txtLozinka.Size = new Size(320, 25);
            txtLozinka.PasswordChar = '*';

            lblGreska = new Label();
            lblGreska.Text = "";
            lblGreska.ForeColor = Color.Red;
            lblGreska.Location = new Point(30, 210);
            lblGreska.Size = new Size(320, 20);

            btnPrijava = new Button();
            btnPrijava.Text = "Prijavi se";
            btnPrijava.Location = new Point(30, 235);
            btnPrijava.Size = new Size(320, 35);
            btnPrijava.BackColor = Color.DarkBlue;
            btnPrijava.ForeColor = Color.White;
            btnPrijava.FlatStyle = FlatStyle.Flat;
            btnPrijava.Click += new EventHandler(btnPrijava_Click);

            txtLozinka.KeyPress += new KeyPressEventHandler(txtLozinka_KeyPress);

            this.Controls.Add(lblBrend);
            this.Controls.Add(lblNaslov);
            this.Controls.Add(lblUsername);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblLozinka);
            this.Controls.Add(txtLozinka);
            this.Controls.Add(lblGreska);
            this.Controls.Add(btnPrijava);
        }

        private void btnPrijava_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string lozinka = txtLozinka.Text;

            if (username == "" || lozinka == "")
            {
                lblGreska.Text = "Unesite korisnicko ime i lozinku!";
                return;
            }

            AuthServis auth = new AuthServis();
            bool uspesno = auth.Prijavi(username, lozinka);

            if (uspesno)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                lblGreska.Text = "Pogresno korisnicko ime ili lozinka!";
                txtLozinka.Clear();
            }
        }

        private void txtLozinka_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnPrijava_Click(sender, e);
            }
        }
    }
}