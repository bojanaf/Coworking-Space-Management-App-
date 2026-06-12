using Projekat.Models;
using Projekat.Patterns;
using Projekat.Models;
using Projekat.Patterns;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Projekat.Forms
{
    public class ClanstvoForma : Form
    {
        private TextBox txtNaziv, txtCena, txtSati, txtTrajanje,txtSalaSati;
        private CheckBox chkSale;
        private Button btnSacuvaj;
        private MembershipType _postojeci;
        public ClanstvoForma(MembershipType mt) 
        {
            this._postojeci = mt;
            this.Text = "Definisanje tipa članstva";
            this.Size = new Size(300, 350);
            this.StartPosition = FormStartPosition.CenterParent;

            Label l1 = new Label { Text = "Naziv paketa:", Location = new Point(10, 20), AutoSize = true };
            txtNaziv = new TextBox { Location = new Point(120, 17), Width = 150 };

            Label l2 = new Label { Text = "Cena:", Location = new Point(10, 60), AutoSize = true };
            txtCena = new TextBox { Location = new Point(120, 57), Width = 150 };

            Label l3 = new Label { Text = "Max sati/mes:", Location = new Point(10, 100), AutoSize = true };
            txtSati = new TextBox { Location = new Point(120, 97), Width = 150 };

            Label l4 = new Label { Text = "Trajanje (dana):", Location = new Point(10, 140), AutoSize = true };
            txtTrajanje = new TextBox { Location = new Point(120, 137), Width = 150 };

            Label l5 = new Label { Text = "Sati sale/mesečno:", Location = new Point(10, 180), AutoSize = true };
            txtSalaSati = new TextBox { Location = new Point(120, 177), Width = 150 };

            chkSale = new CheckBox { Text = "Uključuje sale za sastanke", Location = new Point(120, 210), AutoSize = true };

            btnSacuvaj = new Button { Text = _postojeci == null ? "Sačuvaj" : "Izmeni", Location = new Point(120, 230), Size = new Size(100, 35), BackColor = Color.Green, ForeColor = Color.White };
            btnSacuvaj.Click += BtnSacuvaj_Click;

            this.Controls.AddRange(new Control[] { l1, txtNaziv, l2, txtCena, l3, txtSati, l4, txtTrajanje, l5, txtSalaSati, chkSale, btnSacuvaj });
            
            if (_postojeci != null)
            {
                txtNaziv.Text = _postojeci.Name;
                txtCena.Text = _postojeci.Price.ToString();
                txtSati.Text = _postojeci.MaxMonthlyHours.ToString();
                txtTrajanje.Text = _postojeci.DurationDays.ToString();
                txtSalaSati.Text = _postojeci.MeetingRoomHoursPerMonth.ToString();
                chkSale.Checked = _postojeci.IncludesMeetingRooms;
            }
        }


     

        private void BtnSacuvaj_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNaziv.Text) ||
                string.IsNullOrWhiteSpace(txtCena.Text) ||
                string.IsNullOrWhiteSpace(txtSati.Text) ||
                string.IsNullOrWhiteSpace(txtTrajanje.Text) ||
                string.IsNullOrWhiteSpace(txtSalaSati.Text))
            {
                MessageBox.Show("Sva polja moraju biti popunjena.", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                
                if (_postojeci == null) _postojeci = new MembershipType();

                _postojeci.Name = txtNaziv.Text;
                _postojeci.Price = decimal.Parse(txtCena.Text);
                _postojeci.MaxMonthlyHours = int.Parse(txtSati.Text);
                _postojeci.DurationDays = int.Parse(txtTrajanje.Text);
                _postojeci.IncludesMeetingRooms = chkSale.Checked;
                _postojeci.MeetingRoomHoursPerMonth = int.Parse(txtSalaSati.Text);

                
                if (_postojeci.Id == 0)
                {
                    AppFasada.Instanca.Clanstva.Dodaj(_postojeci);
                }
                else
                {
                    AppFasada.Instanca.Clanstva.Izmeni(_postojeci);
                }

                ObserverManager.Instanca.ObavestiSve(TipDogadjaja.DodajClanstvo);

                MessageBox.Show("Podaci su uspešno sačuvani!", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška: " + ex.Message, "Sistemska greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}

