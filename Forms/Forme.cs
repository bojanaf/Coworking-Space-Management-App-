using Projekat.Models;
using Projekat.Patterns;
using Projekat.Models;
using Projekat.Patterns;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Projekat.Forms
{
    // =====================================================
    // FORMA ZA KORISNIKA
    // =====================================================
    public class KorisnikForma : Form
    {
        private User korisnik;  // null ako dodajemo novog
        private AppFasada fasada = AppFasada.Instanca;

        private Label lblIme, lblPrezime, lblEmail, lblTelefon;
        private Label lblClanstvo, lblPocetak, lblIstek, lblStatus;
        private TextBox txtIme, txtPrezime, txtEmail, txtTelefon;
        private ComboBox cmbClanstvo, cmbStatus;
        private DateTimePicker dtpPocetak, dtpIstek;
        private Button btnSacuvaj, btnOtkazi;

        private bool ucitavanjeForme = false;

        public KorisnikForma(User k)
        {
            ucitavanjeForme = true;
            korisnik = k;
            InitializeComponent();

            if (korisnik != null)
            {
                PuniPolja();
            }
            ucitavanjeForme = false;
        }

        private void InitializeComponent()
        {
            if (korisnik == null)
                this.Text = "Novi korisnik";
            else
                this.Text = "Izmena korisnika";

            this.Size = new Size(450, 360);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // labele i polja
            lblIme = new Label(); lblIme.Text = "Ime:"; lblIme.Location = new Point(10, 15); lblIme.AutoSize = true;
            txtIme = new TextBox(); txtIme.Location = new Point(150, 12); txtIme.Size = new Size(260, 22);

            lblPrezime = new Label(); lblPrezime.Text = "Prezime:"; lblPrezime.Location = new Point(10, 45); lblPrezime.AutoSize = true;
            txtPrezime = new TextBox(); txtPrezime.Location = new Point(150, 42); txtPrezime.Size = new Size(260, 22);

            lblEmail = new Label(); lblEmail.Text = "Email:"; lblEmail.Location = new Point(10, 75); lblEmail.AutoSize = true;
            txtEmail = new TextBox(); txtEmail.Location = new Point(150, 72); txtEmail.Size = new Size(260, 22);

            lblTelefon = new Label(); lblTelefon.Text = "Telefon:"; lblTelefon.Location = new Point(10, 105); lblTelefon.AutoSize = true;
            txtTelefon = new TextBox(); txtTelefon.Location = new Point(150, 102); txtTelefon.Size = new Size(260, 22);

            lblClanstvo = new Label(); lblClanstvo.Text = "Tip clanstva:"; lblClanstvo.Location = new Point(10, 135); lblClanstvo.AutoSize = true;
            cmbClanstvo = new ComboBox(); cmbClanstvo.Location = new Point(150, 132); cmbClanstvo.Size = new Size(260, 22);
            cmbClanstvo.DropDownStyle = ComboBoxStyle.DropDownList;

            // punimo combox sa clanstvima
            foreach (var c in fasada.Clanstva.GetSve())
                cmbClanstvo.Items.Add(c);

            lblPocetak = new Label(); lblPocetak.Text = "Pocetak clanstva:"; lblPocetak.Location = new Point(10, 168); lblPocetak.AutoSize = true;
            dtpPocetak = new DateTimePicker(); dtpPocetak.Location = new Point(150, 165); dtpPocetak.Width = 180; dtpPocetak.Format = DateTimePickerFormat.Short;
            dtpPocetak.Enabled = false;

            lblIstek = new Label(); lblIstek.Text = "Istek clanstva:"; lblIstek.Location = new Point(10, 200); lblIstek.AutoSize = true;
            dtpIstek = new DateTimePicker(); dtpIstek.Location = new Point(150, 197); dtpIstek.Width = 180; dtpIstek.Format = DateTimePickerFormat.Short;
            dtpIstek.Value = DateTime.Now.AddMonths(1);
            dtpIstek.Enabled = false;

            lblStatus = new Label(); lblStatus.Text = "Status:"; lblStatus.Location = new Point(10, 233); lblStatus.AutoSize = true;
            cmbStatus = new ComboBox(); cmbStatus.Location = new Point(150, 230); cmbStatus.Size = new Size(180, 22);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.Add("Active");
            cmbStatus.Items.Add("Paused");
            cmbStatus.Items.Add("Expired");
            cmbStatus.SelectedIndex = 0;

            cmbClanstvo.SelectedIndexChanged += CmbClanstvo_SelectedIndexChanged;

            // dugmici
            btnSacuvaj = new Button();
            btnSacuvaj.Text = "Sacuvaj";
            btnSacuvaj.Location = new Point(150, 270);
            btnSacuvaj.Size = new Size(90, 30);
            btnSacuvaj.BackColor = Color.DarkBlue;
            btnSacuvaj.ForeColor = Color.White;
            btnSacuvaj.Click += new EventHandler(btnSacuvaj_Click);

            btnOtkazi = new Button();
            btnOtkazi.Text = "Otkazi";
            btnOtkazi.Location = new Point(250, 270);
            btnOtkazi.Size = new Size(90, 30);
            btnOtkazi.DialogResult = DialogResult.Cancel;

            // dodajemo sve kontrole
            this.Controls.Add(lblIme); this.Controls.Add(txtIme);
            this.Controls.Add(lblPrezime); this.Controls.Add(txtPrezime);
            this.Controls.Add(lblEmail); this.Controls.Add(txtEmail);
            this.Controls.Add(lblTelefon); this.Controls.Add(txtTelefon);
            this.Controls.Add(lblClanstvo); this.Controls.Add(cmbClanstvo);
            this.Controls.Add(lblPocetak); this.Controls.Add(dtpPocetak);
            this.Controls.Add(lblIstek); this.Controls.Add(dtpIstek);
            this.Controls.Add(lblStatus); this.Controls.Add(cmbStatus);
            this.Controls.Add(btnSacuvaj); this.Controls.Add(btnOtkazi);
        }

        private void CmbClanstvo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ucitavanjeForme) return;

            if (cmbClanstvo.SelectedItem is MembershipType izabrano)
            {
                // Početak je danas
                dtpPocetak.Value = DateTime.Now;

                // Istek je danas + DurationDays iz baze
                dtpIstek.Value = DateTime.Now.AddDays(izabrano.DurationDays);
            }
        }

        private void PuniPolja()
        {
            txtIme.Text = korisnik.FirstName;
            txtPrezime.Text = korisnik.LastName;
            txtEmail.Text = korisnik.Email;
            txtTelefon.Text = korisnik.Phone;

            cmbClanstvo.SelectedIndexChanged -= CmbClanstvo_SelectedIndexChanged;

            if (korisnik.MembershipStart != DateTime.MinValue)
                dtpPocetak.Value = korisnik.MembershipStart;

            if (korisnik.MembershipEnd != DateTime.MinValue)
                dtpIstek.Value = korisnik.MembershipEnd;

            // biramo odgovarajuce clanstvo u combu
            for (int i = 0; i < cmbClanstvo.Items.Count; i++)
            {
                MembershipType c = (MembershipType)cmbClanstvo.Items[i];
                if (c.Id == korisnik.MembershipTypeId)
                {
                    cmbClanstvo.SelectedIndex = i;
                    break;
                }
            }

            cmbClanstvo.SelectedIndexChanged += CmbClanstvo_SelectedIndexChanged;

            // status
            for (int i = 0; i < cmbStatus.Items.Count; i++)
            {
                if (cmbStatus.Items[i].ToString() == korisnik.Status.ToString())
                {
                    cmbStatus.SelectedIndex = i;
                    break;
                }
            }
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            if (txtIme.Text.Trim() == "" || txtPrezime.Text.Trim() == "" || txtEmail.Text.Trim() == "")
            {
                MessageBox.Show("Ime, prezime i email su obavezni!");
                return;
            }

            try {
                if (korisnik == null)
                    korisnik = new User();

                korisnik.FirstName = txtIme.Text.Trim();
                korisnik.LastName = txtPrezime.Text.Trim();
                korisnik.Email = txtEmail.Text.Trim();
                korisnik.Phone = txtTelefon.Text.Trim();
                korisnik.MembershipStart = dtpPocetak.Value;
                korisnik.MembershipEnd = dtpIstek.Value;
                korisnik.Status = (AccountStatus)Enum.Parse(typeof(AccountStatus), cmbStatus.SelectedItem.ToString());

                if (cmbClanstvo.SelectedItem != null)
                {
                    MembershipType izabrano = (MembershipType)cmbClanstvo.SelectedItem;
                    korisnik.MembershipTypeId = izabrano.Id;
                }

                if (korisnik.Id == 0)
                    fasada.Korisnici.Dodaj(korisnik);
                else
                    fasada.Korisnici.Izmeni(korisnik);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch(Exception ex)
            {
                MessageBox.Show("Greška: " + ex.Message, "Problem pri čuvanju", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // =====================================================
    // FORMA ZA LOKACIJU
    // =====================================================
    public class LokacijaForma : Form
    {
        private Location lokacija;
        private AppFasada fasada = AppFasada.Instanca;

        private TextBox txtNaziv, txtAdresa, txtGrad, txtRadnoVreme, txtOpis;
        private NumericUpDown numKapacitet;
        private DateTimePicker dtpOtvara, dtpZatvara;
        private Button btnSacuvaj, btnOtkazi;

        public LokacijaForma(Location l)
        {
            lokacija = l;
            InitializeComponent();
            if (lokacija != null) PuniPolja();
        }

        private void InitializeComponent()
        {
            this.Text = lokacija == null ? "Nova lokacija" : "Izmena lokacije";
            this.Size = new Size(450, 380);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            int y = 12;
            int razmak = 35;

            DodajLabel("Naziv:", 10, y); txtNaziv = DodajTextBox(150, y); y += razmak;
            DodajLabel("Adresa:", 10, y); txtAdresa = DodajTextBox(150, y); y += razmak;
            DodajLabel("Grad:", 10, y); txtGrad = DodajTextBox(150, y); y += razmak;
            DodajLabel("Radno vreme:", 10, y); txtRadnoVreme = DodajTextBox(150, y); y += razmak;

            DodajLabel("Otvara u:", 10, y);
            dtpOtvara = new DateTimePicker();
            dtpOtvara.Location = new Point(150, y);
            dtpOtvara.Width = 130;
            dtpOtvara.Format = DateTimePickerFormat.Time;
            dtpOtvara.ShowUpDown = true;
            this.Controls.Add(dtpOtvara);
            y += razmak;

            DodajLabel("Zatvara u:", 10, y);
            dtpZatvara = new DateTimePicker();
            dtpZatvara.Location = new Point(150, y);
            dtpZatvara.Width = 130;
            dtpZatvara.Format = DateTimePickerFormat.Time;
            dtpZatvara.ShowUpDown = true;
            this.Controls.Add(dtpZatvara);
            y += razmak;

            DodajLabel("Maks. kapacitet:", 10, y);
            numKapacitet = new NumericUpDown();
            numKapacitet.Location = new Point(150, y);
            numKapacitet.Width = 100;
            numKapacitet.Minimum = 1;
            numKapacitet.Maximum = 1000;
            numKapacitet.Value = 50;
            this.Controls.Add(numKapacitet);
            y += razmak;

            DodajLabel("Opis:", 10, y); txtOpis = DodajTextBox(150, y); y += razmak;

            btnSacuvaj = new Button();
            btnSacuvaj.Text = "Sacuvaj";
            btnSacuvaj.Location = new Point(150, y);
            btnSacuvaj.Size = new Size(90, 28);
            btnSacuvaj.BackColor = Color.DarkBlue;
            btnSacuvaj.ForeColor = Color.White;
            btnSacuvaj.Click += new EventHandler(btnSacuvaj_Click);

            btnOtkazi = new Button();
            btnOtkazi.Text = "Otkazi";
            btnOtkazi.Location = new Point(250, y);
            btnOtkazi.Size = new Size(90, 28);
            btnOtkazi.DialogResult = DialogResult.Cancel;

            this.Controls.Add(btnSacuvaj);
            this.Controls.Add(btnOtkazi);
        }

        private Label DodajLabel(string tekst, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = tekst;
            lbl.Location = new Point(x, y + 3);
            lbl.AutoSize = true;
            this.Controls.Add(lbl);
            return lbl;
        }

        private TextBox DodajTextBox(int x, int y)
        {
            TextBox txt = new TextBox();
            txt.Location = new Point(x, y);
            txt.Size = new Size(260, 22);
            this.Controls.Add(txt);
            return txt;
        }

        private void PuniPolja()
        {
            txtNaziv.Text = lokacija.Name;
            txtAdresa.Text = lokacija.Address;
            txtGrad.Text = lokacija.City;
            txtRadnoVreme.Text = lokacija.WorkingHours;
            numKapacitet.Value = Math.Max(1, lokacija.MaxCapacity);
            txtOpis.Text = lokacija.Description;
            dtpOtvara.Value = DateTime.Today.Add(lokacija.OpenTime);
            dtpZatvara.Value = DateTime.Today.Add(lokacija.CloseTime);
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            if (txtNaziv.Text.Trim() == "")
            {
                MessageBox.Show("Naziv lokacije je obavezan!");
                return;
            }

            if (lokacija == null)
                lokacija = new Location();

            lokacija.Name = txtNaziv.Text.Trim();
            lokacija.Address = txtAdresa.Text.Trim();
            lokacija.City = txtGrad.Text.Trim();
            lokacija.WorkingHours = txtRadnoVreme.Text.Trim();
            lokacija.MaxCapacity = (int)numKapacitet.Value;
            lokacija.Description = txtOpis.Text.Trim();
            lokacija.OpenTime = dtpOtvara.Value.TimeOfDay;
            lokacija.CloseTime = dtpZatvara.Value.TimeOfDay;

            if (lokacija.Id == 0)
                fasada.Lokacije.Dodaj(lokacija);
            else
                fasada.Lokacije.Izmeni(lokacija);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }

    // =====================================================
    // FORMA ZA RESURS
    // =====================================================
    public class ResursForma : Form
    {
        private Resource resurs;
        private AppFasada fasada = AppFasada.Instanca;

        private TextBox txtNaziv, txtOpis;
        private ComboBox cmbLokacija, cmbTip, cmbPodtip;
        private NumericUpDown numKapacitet;
        private CheckBox chkProjektor, chkTV, chkTabla, chkOnline;
        private Label lblKapacitet, lblPodtip;
        private Button btnSacuvaj, btnOtkazi;

        public ResursForma(Resource r)
        {
            resurs = r;
            InitializeComponent();
            if (resurs != null) PuniPolja();
        }

        private void InitializeComponent()
        {
            this.Text = resurs == null ? "Novi resurs" : "Izmena resursa";
            this.Size = new Size(450, 420);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // naziv
            this.Controls.Add(new Label { Text = "Naziv:", Location = new Point(10, 15), AutoSize = true });
            txtNaziv = new TextBox { Location = new Point(150, 12), Size = new Size(260, 22) };
            this.Controls.Add(txtNaziv);

            // lokacija
            this.Controls.Add(new Label { Text = "Lokacija:", Location = new Point(10, 48), AutoSize = true });
            cmbLokacija = new ComboBox { Location = new Point(150, 45), Size = new Size(260, 22), DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var l in fasada.Lokacije.GetSve())
                cmbLokacija.Items.Add(l);
            this.Controls.Add(cmbLokacija);

            // tip resursa
            this.Controls.Add(new Label { Text = "Tip resursa:", Location = new Point(10, 80), AutoSize = true });
            cmbTip = new ComboBox { Location = new Point(150, 77), Size = new Size(260, 22), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTip.Items.Add("HotDesk");
            cmbTip.Items.Add("DedicatedDesk");
            cmbTip.Items.Add("PrivateOffice");
            cmbTip.Items.Add("MeetingRoom");
            cmbTip.SelectedIndex = 0;
            cmbTip.SelectedIndexChanged += new EventHandler(cmbTip_Changed);
            this.Controls.Add(cmbTip);

            // pod-tip (samo za stolove)
            lblPodtip = new Label { Text = "Pod-tip:", Location = new Point(10, 112), AutoSize = true };
            cmbPodtip = new ComboBox { Location = new Point(150, 109), Size = new Size(200, 22), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPodtip.Items.Add("HotDesk");
            cmbPodtip.Items.Add("DedicatedDesk");
            this.Controls.Add(lblPodtip);
            this.Controls.Add(cmbPodtip);

            // kapacitet (samo za sale)
            lblKapacitet = new Label { Text = "Kapacitet:", Location = new Point(10, 145), AutoSize = true };
            numKapacitet = new NumericUpDown { Location = new Point(150, 142), Width = 80, Minimum = 1, Maximum = 500, Value = 10 };
            this.Controls.Add(lblKapacitet);
            this.Controls.Add(numKapacitet);

            // oprema za sale
            this.Controls.Add(new Label { Text = "Oprema:", Location = new Point(10, 180), AutoSize = true });
            chkProjektor = new CheckBox { Text = "Projektor", Location = new Point(150, 178), AutoSize = true };
            chkTV = new CheckBox { Text = "TV", Location = new Point(150, 200), AutoSize = true };
            chkTabla = new CheckBox { Text = "Tabla", Location = new Point(150, 222), AutoSize = true };
            chkOnline = new CheckBox { Text = "Online oprema", Location = new Point(150, 244), AutoSize = true };
            this.Controls.Add(chkProjektor);
            this.Controls.Add(chkTV);
            this.Controls.Add(chkTabla);
            this.Controls.Add(chkOnline);

            // opis
            this.Controls.Add(new Label { Text = "Opis:", Location = new Point(10, 278), AutoSize = true });
            txtOpis = new TextBox { Location = new Point(150, 275), Size = new Size(260, 22) };
            this.Controls.Add(txtOpis);

            // dugmici
            btnSacuvaj = new Button { Text = "Sacuvaj", Location = new Point(150, 315), Size = new Size(90, 28) };
            btnSacuvaj.BackColor = Color.DarkBlue; btnSacuvaj.ForeColor = Color.White;
            btnSacuvaj.Click += new EventHandler(btnSacuvaj_Click);

            btnOtkazi = new Button { Text = "Otkazi", Location = new Point(250, 315), Size = new Size(90, 28), DialogResult = DialogResult.Cancel };

            this.Controls.Add(btnSacuvaj);
            this.Controls.Add(btnOtkazi);

            AzurirajPolja();
        }

        // menjamo koja polja su vidljiva u zavisnosti od tipa
        private void cmbTip_Changed(object sender, EventArgs e)
        {
            AzurirajPolja();
        }

        private void AzurirajPolja()
        {
            bool jeSala = cmbTip.SelectedItem != null && cmbTip.SelectedItem.ToString() == "MeetingRoom";

            // za sale prikazujemo opremu i kapacitet
            numKapacitet.Enabled = jeSala;
            chkProjektor.Enabled = jeSala;
            chkTV.Enabled = jeSala;
            chkTabla.Enabled = jeSala;
            chkOnline.Enabled = jeSala;

            // za stolove prikazujemo podtip
            cmbPodtip.Enabled = !jeSala;
        }

        private void PuniPolja()
        {
            txtNaziv.Text = resurs.Name;
            txtOpis.Text = resurs.Description;

            if (resurs.Capacity.HasValue)
                numKapacitet.Value = resurs.Capacity.Value;

            chkProjektor.Checked = resurs.HasProjector;
            chkTV.Checked = resurs.HasTV;
            chkTabla.Checked = resurs.HasWhiteboard;
            chkOnline.Checked = resurs.HasOnlineEquipment;

            // biramo lokaciju
            for (int i = 0; i < cmbLokacija.Items.Count; i++)
            {
                Location l = (Location)cmbLokacija.Items[i];
                if (l.Id == resurs.LocationId)
                {
                    cmbLokacija.SelectedIndex = i;
                    break;
                }
            }

            // biramo tip
            for (int i = 0; i < cmbTip.Items.Count; i++)
            {
                if (cmbTip.Items[i].ToString() == resurs.Type.ToString())
                {
                    cmbTip.SelectedIndex = i;
                    break;
                }
            }

            // podtip
            if (resurs.DeskSubType != null)
            {
                for (int i = 0; i < cmbPodtip.Items.Count; i++)
                {
                    if (cmbPodtip.Items[i].ToString() == resurs.DeskSubType)
                    {
                        cmbPodtip.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            if (txtNaziv.Text.Trim() == "" || cmbLokacija.SelectedItem == null)
            {
                MessageBox.Show("Naziv i lokacija su obavezni!");
                return;
            }

            if (resurs == null)
                resurs = new Resource();

            resurs.Name = txtNaziv.Text.Trim();
            resurs.Description = txtOpis.Text.Trim();
            resurs.LocationId = ((Location)cmbLokacija.SelectedItem).Id;
            resurs.Type = (ResourceType)Enum.Parse(typeof(ResourceType), cmbTip.SelectedItem.ToString());
            resurs.Capacity = (int)numKapacitet.Value;
            resurs.HasProjector = chkProjektor.Checked;
            resurs.HasTV = chkTV.Checked;
            resurs.HasWhiteboard = chkTabla.Checked;
            resurs.HasOnlineEquipment = chkOnline.Checked;

            if (cmbPodtip.SelectedItem != null)
                resurs.DeskSubType = cmbPodtip.SelectedItem.ToString();

            if (resurs.Id == 0)
                fasada.Resursi.Dodaj(resurs);
            else
                fasada.Resursi.Izmeni(resurs);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }

    // =====================================================
    // FORMA ZA REZERVACIJU
    // =====================================================
    public class RezervacijaForma : Form
    {
        private Reservation rezervacija;
        private AppFasada fasada = AppFasada.Instanca;

        private ComboBox cmbKorisnik, cmbLokacija, cmbResurs;
        private DateTimePicker dtpPocetak, dtpKraj;
        private NumericUpDown numBrojUcesnika;
        private Label lblBrojUcesnika;
        private Button btnSacuvaj, btnOtkazi;

        public RezervacijaForma(Reservation r)
        {
            rezervacija = r;
            InitializeComponent();
            if (rezervacija != null) PuniPolja();
        }

        private void InitializeComponent()
        {
            this.Text = rezervacija == null ? "Nova rezervacija" : "Izmena rezervacije";
            this.Size = new Size(450, 350);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            this.Controls.Add(new Label { Text = "Korisnik:", Location = new Point(10, 15), AutoSize = true });
            cmbKorisnik = new ComboBox { Location = new Point(150, 12), Size = new Size(260, 22), DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var k in fasada.Korisnici.GetSve())
                cmbKorisnik.Items.Add(k);
            this.Controls.Add(cmbKorisnik);

            this.Controls.Add(new Label { Text = "Lokacija:", Location = new Point(10, 48), AutoSize = true });
            cmbLokacija = new ComboBox { Location = new Point(150, 45), Size = new Size(260, 22), DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var l in fasada.Lokacije.GetSve())
                cmbLokacija.Items.Add(l);
            cmbLokacija.SelectedIndexChanged += new EventHandler(cmbLokacija_Changed);
            this.Controls.Add(cmbLokacija);

            this.Controls.Add(new Label { Text = "Resurs:", Location = new Point(10, 80), AutoSize = true });
            cmbResurs = new ComboBox { Location = new Point(150, 77), Size = new Size(260, 22), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbResurs.SelectedIndexChanged += new EventHandler(cmbResurs_Changed);
            this.Controls.Add(cmbResurs);

            this.Controls.Add(new Label { Text = "Pocetak:", Location = new Point(10, 115), AutoSize = true });
            dtpPocetak = new DateTimePicker
            {
                Location = new Point(150, 112),
                Width = 200,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm"
            };
            this.Controls.Add(dtpPocetak);

            this.Controls.Add(new Label { Text = "Kraj:", Location = new Point(10, 148), AutoSize = true });
            dtpKraj = new DateTimePicker
            {
                Location = new Point(150, 145),
                Width = 200,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm",
                Value = DateTime.Now.AddHours(1)
            };
            this.Controls.Add(dtpKraj);

            // broj ucesnika - vidljivo samo za sale za sastanke
            lblBrojUcesnika = new Label { Text = "Broj ucesnika:", Location = new Point(10, 182), AutoSize = true };
            lblBrojUcesnika.Visible = false;
            this.Controls.Add(lblBrojUcesnika);

            numBrojUcesnika = new NumericUpDown
            {
                Location = new Point(150, 180),
                Width = 100,
                Minimum = 1,
                Maximum = 100,
                Value = 1
            };
            numBrojUcesnika.Visible = false;
            this.Controls.Add(numBrojUcesnika);

            btnSacuvaj = new Button { Text = "Sacuvaj", Location = new Point(150, 225), Size = new Size(90, 28) };
            btnSacuvaj.BackColor = Color.DarkBlue; btnSacuvaj.ForeColor = Color.White;
            btnSacuvaj.Click += new EventHandler(btnSacuvaj_Click);

            btnOtkazi = new Button { Text = "Otkazi", Location = new Point(250, 225), Size = new Size(90, 28), DialogResult = DialogResult.Cancel };

            this.Controls.Add(btnSacuvaj);
            this.Controls.Add(btnOtkazi);
        }

        private void cmbLokacija_Changed(object sender, EventArgs e)
        {
            if (cmbLokacija.SelectedItem == null) return;
            Location izabrana = (Location)cmbLokacija.SelectedItem;
            cmbResurs.Items.Clear();
            foreach (var r in fasada.Resursi.GetByLokacija(izabrana.Id))
                cmbResurs.Items.Add(r);
        }

        private void cmbResurs_Changed(object sender, EventArgs e)
        {
            // prikazujemo polje za broj ucesnika samo kad je sala izabrana
            if (cmbResurs.SelectedItem == null) return;
            Resource r = (Resource)cmbResurs.SelectedItem;
            bool jeSala = r.Type == ResourceType.MeetingRoom;
            lblBrojUcesnika.Visible = jeSala;
            numBrojUcesnika.Visible = jeSala;
        }

        private void PuniPolja()
        {
            dtpPocetak.Value = rezervacija.StartTime;
            dtpKraj.Value = rezervacija.EndTime;

            if (rezervacija.BrojUcesnika.HasValue)
                numBrojUcesnika.Value = rezervacija.BrojUcesnika.Value;

            for (int i = 0; i < cmbKorisnik.Items.Count; i++)
            {
                User k = (User)cmbKorisnik.Items[i];
                if (k.Id == rezervacija.UserId) { cmbKorisnik.SelectedIndex = i; break; }
            }

            Resource r = fasada.Resursi.GetById(rezervacija.ResourceId);
            if (r != null)
            {
                for (int i = 0; i < cmbLokacija.Items.Count; i++)
                {
                    Location l = (Location)cmbLokacija.Items[i];
                    if (l.Id == r.LocationId) { cmbLokacija.SelectedIndex = i; break; }
                }

                for (int i = 0; i < cmbResurs.Items.Count; i++)
                {
                    Resource res = (Resource)cmbResurs.Items[i];
                    if (res.Id == r.Id) { cmbResurs.SelectedIndex = i; break; }
                }
            }
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            if (cmbKorisnik.SelectedItem == null || cmbResurs.SelectedItem == null)
            {
                MessageBox.Show("Korisnik i resurs su obavezni!");
                return;
            }

            if (dtpPocetak.Value >= dtpKraj.Value)
            {
                MessageBox.Show("Kraj rezervacije mora biti posle pocetka!");
                return;
            }

            var builder = new RezervacijaBuilder();
            User korisnik = (User)cmbKorisnik.SelectedItem;
            Resource resurs = (Resource)cmbResurs.SelectedItem;

            Reservation novaRez;
            try
            {
                novaRez = builder
                    .ZaKorisnika(korisnik.Id)
                    .ZaResurs(resurs.Id)
                    .OdVremena(dtpPocetak.Value)
                    .DoVremena(dtpKraj.Value)
                    .Napravi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greska: " + ex.Message);
                return;
            }

            // postavljamo broj ucesnika ako je sala
            if (resurs.Type == ResourceType.MeetingRoom && numBrojUcesnika.Visible)
                novaRez.BrojUcesnika = (int)numBrojUcesnika.Value;

            if (rezervacija != null)
            {
                novaRez.Id = rezervacija.Id;
                novaRez.Status = rezervacija.Status;
            }

            string greska;
            if (rezervacija == null)
                greska = fasada.RezervacijaServis.KreirajRezervaciju(novaRez);
            else
                greska = fasada.RezervacijaServis.IzmeniRezervaciju(novaRez);

            if (greska != null)
            {
                MessageBox.Show(greska, "Greska pri rezervaciji", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}