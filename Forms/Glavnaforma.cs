
using Projekat.Config;
using Projekat.Forms;
using Projekat.Models;
using Projekat.Patterns;
using Projekat.Reports;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Projekat.Models;

namespace Projekat.Forms
{
    //IObserver
    public class GlavnaForma : Form, IObserver
    {
        private TabControl tabKontroler;
        private TabPage tabKorisnici;
        private TabPage tabLokacije;
        private TabPage tabResursi;
        private TabPage tabRezervacije;
        private TabPage tabIzvestaji;

        private Label lblBrend;

        // kontrole za tab Korisnici 
        private DataGridView dgvKorisnici;
        private ComboBox cmbFilterClanstvo;
        private ComboBox cmbFilterStatus;
        private ComboBox cmbFilterLokacija;  
        private Button btnDodajKorisnika;
        private Button btnIzmeniKorisnika;
        private Button btnObrisiKorisnika;
        //private Button btnPretrazi;
        private Button btnUndoKorisnik; 
        private Button btnBrziUnosClanstva;
        private Button btnIzmeniClanstvo;
        private Button btnObrisiClanstvo;
        private Button btnUndoClanstvo;

        // --- kontrole za tab Lokacije ---
        private DataGridView dgvLokacije;
        private Button btnDodajLokaciju;
        private Button btnIzmeniLokaciju;
        private Button btnObrisiLokaciju;

        // --- kontrole za tab Resursi ---
        private DataGridView dgvResursi;
        private ComboBox cmbLokacijaFilter;
        private Button btnDodajResurs;
        private Button btnIzmeniResurs;
        private Button btnObrisiResurs;
        private Button btnUndoResurs;  // undo dugme za resurse

        // --- kontrole za tab Rezervacije ---
        private DataGridView dgvRezervacije;
        private ComboBox cmbKorisnikFilter;
        private ComboBox cmbLokacijaRezFilter;  // filter po lokaciji
        private DateTimePicker dtpDatum;
        private Button btnDodajRezervaciju;
        private Button btnIzmeniRezervaciju;
        private Button btnOtkaziRezervaciju;


        // --- kontrole za tab Izvestaji ---
        private ComboBox cmbInterval;
        private Button btnPokreniScheduler;
        private Button btnZaustaviScheduler;
        private Button btnGenerisuSada;
        private Label lblStatusScheduler;
        private ListBox lstLog;

        private AppFasada fasada = AppFasada.Instanca;
        private IzvestajScheduler scheduler;
        private Location aktivnaLokacija = null;
        private Label lblAktivnaLokacija;

        public GlavnaForma()
        {
            InitializeComponent();
            ObserverManager.Instanca.Prijavi(this);
            fasada.RezervacijaServis.ZatvoriProsleRezervacije();
            UcitajSvePodatke();
            
        }

        private void InitializeComponent()
        {
            lblBrend = new Label();
            tabKontroler = new TabControl();

            NapraviTabKorisnici();
            NapraviTabLokacije();
            NapraviTabResursi();
            NapraviTabRezervacije();
            NapraviTabIzvestaji();

            tabKontroler.TabPages.Add(tabKorisnici);
            tabKontroler.TabPages.Add(tabLokacije);
            tabKontroler.TabPages.Add(tabResursi);
            tabKontroler.TabPages.Add(tabRezervacije);
            tabKontroler.TabPages.Add(tabIzvestaji);

            SuspendLayout();

            lblBrend.AutoSize = true;
            lblBrend.Font = new Font("Arial", 16F, FontStyle.Bold);
            lblBrend.ForeColor = Color.DarkBlue;
            lblBrend.Location = new Point(10, 10);
            lblBrend.Name = "lblBrend";
            lblBrend.Size = new Size(0, 26);
            lblBrend.TabIndex = 0;
       
            tabKontroler.Font = new Font("Arial", 9F);
            tabKontroler.Location = new Point(5, 45);
            tabKontroler.Name = "tabKontroler";
            tabKontroler.SelectedIndex = 0;
            tabKontroler.Size = new Size(1080, 610);
            tabKontroler.TabIndex = 1;
         
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1084, 661);
            Controls.Add(lblBrend);
            Controls.Add(tabKontroler);
            Name = "GlavnaForma";
            StartPosition = FormStartPosition.CenterScreen;
            Load += GlavnaForma_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private void NapraviTabKorisnici()
        {
            tabKorisnici = new TabPage("Korisnici");

            Panel gornjPanel = new Panel();
            gornjPanel.Dock = DockStyle.Top;
            gornjPanel.Height = 70;

            Label lbl1 = new Label();
            lbl1.Text = "Lokacija:";
            lbl1.Location = new Point(5, 13);
            lbl1.AutoSize = true;

            cmbFilterLokacija = new ComboBox();
            cmbFilterLokacija.Location = new Point(60, 10);
            cmbFilterLokacija.Width = 140;
            cmbFilterLokacija.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterLokacija.Items.Add("Sve lokacije");
            foreach (Location l in fasada.Lokacije.GetSve())
            {
                cmbFilterLokacija.Items.Add(l);
            }
            cmbFilterLokacija.SelectedIndex = 0;
            cmbFilterLokacija.SelectedIndexChanged += new EventHandler(btnPretrazi_Click);

            Label lbl2 = new Label();
            lbl2.Text = "Clanstvo:";
            lbl2.Location = new Point(210, 13);
            lbl2.AutoSize = true;

            cmbFilterClanstvo = new ComboBox();
            cmbFilterClanstvo.Location = new Point(268, 10);
            cmbFilterClanstvo.Width = 130;
            cmbFilterClanstvo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterClanstvo.Items.Add("Sva clanstva");
            cmbFilterClanstvo.SelectedIndex = 0;
            cmbFilterClanstvo.SelectedIndexChanged += new EventHandler(cmbFilterClanstvo_Changed);

            Label lbl3 = new Label();
            lbl3.Text = "Status:";
            lbl3.Location = new Point(445, 13);
            lbl3.AutoSize = true;

            cmbFilterStatus = new ComboBox();
            cmbFilterStatus.Location = new Point(490, 10);
            cmbFilterStatus.Width = 100;
            cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterStatus.Items.Add("Svi");
            cmbFilterStatus.Items.Add("Active");
            cmbFilterStatus.Items.Add("Paused");
            cmbFilterStatus.Items.Add("Expired");
            cmbFilterStatus.SelectedIndex = 0;
            cmbFilterStatus.SelectedIndexChanged += new EventHandler(btnPretrazi_Click);

            btnDodajKorisnika = new Button();
            btnDodajKorisnika.Text = "Dodaj";
            btnDodajKorisnika.Location = new Point(685, 10);
            btnDodajKorisnika.Size = new Size(65, 26);
            btnDodajKorisnika.BackColor = Color.Green;
            btnDodajKorisnika.ForeColor = Color.White;
            btnDodajKorisnika.Click += new EventHandler(btnDodajKorisnika_Click);

            btnIzmeniKorisnika = new Button();
            btnIzmeniKorisnika.Text = "Izmeni";
            btnIzmeniKorisnika.Location = new Point(760, 10);
            btnIzmeniKorisnika.Size = new Size(65, 26);
            btnIzmeniKorisnika.BackColor = Color.Orange;
            btnIzmeniKorisnika.Click += new EventHandler(btnIzmeniKorisnika_Click);

            btnObrisiKorisnika = new Button();
            btnObrisiKorisnika.Text = "Obrisi";
            btnObrisiKorisnika.Location = new Point(835, 10);
            btnObrisiKorisnika.Size = new Size(65, 26);
            btnObrisiKorisnika.BackColor = Color.Red;
            btnObrisiKorisnika.ForeColor = Color.White;
            btnObrisiKorisnika.Click += new EventHandler(btnObrisiKorisnika_Click);

            btnUndoKorisnik = new Button();
            btnUndoKorisnik.Text = "↩ Undo";
            btnUndoKorisnik.Location = new Point(910, 10);
            btnUndoKorisnik.Size = new Size(90, 26);
            btnUndoKorisnik.BackColor = Color.DimGray;
            btnUndoKorisnik.ForeColor = Color.White;
            btnUndoKorisnik.Enabled = false;
            btnUndoKorisnik.Click += new EventHandler(btnUndoKorisnik_Click);

            btnBrziUnosClanstva = new Button();
            btnBrziUnosClanstva.Text = "+"; 
            btnBrziUnosClanstva.Width = 30;
            btnBrziUnosClanstva.Height = 26;
            btnBrziUnosClanstva.Location = new Point(cmbFilterClanstvo.Right + 5, 10);
            btnBrziUnosClanstva.BackColor = Color.LightBlue;
            btnBrziUnosClanstva.Click += (s, e) => {
                ClanstvoForma forma = new ClanstvoForma(null);
                if (forma.ShowDialog() == DialogResult.OK)
                {
                    
                    ObserverManager.Instanca.ObavestiSve(TipDogadjaja.DodajClanstvo);
                }
            };
            
            int yIspod = cmbFilterClanstvo.Bottom + 5; 
            int pomakLevo = 250;

            btnIzmeniClanstvo = new Button();
            btnIzmeniClanstvo.Text = "Izmeni tip";
            btnIzmeniClanstvo.Size = new Size(95, 26);
            btnIzmeniClanstvo.Location = new Point(btnBrziUnosClanstva.Left-pomakLevo, yIspod);
            btnIzmeniClanstvo.BackColor = Color.Orange;
            btnIzmeniClanstvo.ForeColor = Color.White;
            btnIzmeniClanstvo.Click += new EventHandler(btnIzmeniClanstvo_Click);

            btnObrisiClanstvo = new Button();
            btnObrisiClanstvo.Text = "Obriši tip";
            btnObrisiClanstvo.Size = new Size(95, 26);
            btnObrisiClanstvo.Location = new Point(btnIzmeniClanstvo.Right + 5, yIspod); 
            btnObrisiClanstvo.BackColor = Color.Red;
            btnObrisiClanstvo.ForeColor = Color.White;
            btnObrisiClanstvo.Click += new EventHandler(btnObrisiClanstvo_Click);

            btnUndoClanstvo = new Button();
            btnUndoClanstvo.Text = "↩ Undo";
            btnUndoClanstvo.Size = new Size(95, 26);
            btnUndoClanstvo.Location = new Point(btnObrisiClanstvo.Right + 5, yIspod); 
            btnUndoClanstvo.BackColor = Color.DimGray;
            btnUndoClanstvo.ForeColor = Color.White;
            btnUndoClanstvo.Enabled = false;
            btnUndoClanstvo.Click += new EventHandler(btnUndoClanstvo_Click);

            gornjPanel.Controls.Add(lbl1);
            gornjPanel.Controls.Add(cmbFilterLokacija);
            gornjPanel.Controls.Add(lbl2);
            gornjPanel.Controls.Add(cmbFilterClanstvo);
            gornjPanel.Controls.Add(btnBrziUnosClanstva);
            gornjPanel.Controls.Add(btnIzmeniClanstvo);
            gornjPanel.Controls.Add(btnObrisiClanstvo);
            gornjPanel.Controls.Add(lbl3);
            gornjPanel.Controls.Add(cmbFilterStatus);
            gornjPanel.Controls.Add(btnDodajKorisnika);
            gornjPanel.Controls.Add(btnIzmeniKorisnika);
            gornjPanel.Controls.Add(btnObrisiKorisnika);
            gornjPanel.Controls.Add(btnUndoKorisnik);
            gornjPanel.Controls.Add(btnUndoClanstvo);
          
            dgvKorisnici = NapraviGrid();
            dgvKorisnici.Dock = DockStyle.Fill;
            tabKorisnici.Controls.Add(dgvKorisnici);
            tabKorisnici.Controls.Add(gornjPanel);
        }

        private void NapraviTabLokacije()
        {
            tabLokacije = new TabPage("Lokacije");

            Panel gornjPanel = new Panel();
            gornjPanel.Dock = DockStyle.Top;
            gornjPanel.Height = 45;

            btnDodajLokaciju = new Button();
            btnDodajLokaciju.Text = "Dodaj";
            btnDodajLokaciju.Location = new Point(5, 10);
            btnDodajLokaciju.Size = new Size(70, 26);
            btnDodajLokaciju.BackColor = Color.Green;
            btnDodajLokaciju.ForeColor = Color.White;
            btnDodajLokaciju.Click += new EventHandler(btnDodajLokaciju_Click);

            btnIzmeniLokaciju = new Button();
            btnIzmeniLokaciju.Text = "Izmeni";
            btnIzmeniLokaciju.Location = new Point(85, 10);
            btnIzmeniLokaciju.Size = new Size(70, 26);
            btnIzmeniLokaciju.BackColor = Color.Orange;
            btnIzmeniLokaciju.Click += new EventHandler(btnIzmeniLokaciju_Click);

            btnObrisiLokaciju = new Button();
            btnObrisiLokaciju.Text = "Obrisi";
            btnObrisiLokaciju.Location = new Point(165, 10);
            btnObrisiLokaciju.Size = new Size(70, 26);
            btnObrisiLokaciju.BackColor = Color.Red;
            btnObrisiLokaciju.ForeColor = Color.White;
            btnObrisiLokaciju.Click += new EventHandler(btnObrisiLokaciju_Click);

            Button btnPostavljAktivnu = new Button();
            btnPostavljAktivnu.Text = "★ Postavi aktivnu";
            btnPostavljAktivnu.Location = new Point(255, 10);
            btnPostavljAktivnu.Size = new Size(130, 26);
            btnPostavljAktivnu.BackColor = Color.DarkBlue;
            btnPostavljAktivnu.ForeColor = Color.White;
            btnPostavljAktivnu.Click += new EventHandler(btnPostavljAktivnu_Click);

            lblAktivnaLokacija = new Label();
            lblAktivnaLokacija.Text = "Aktivna lokacija: (nije izabrana)";
            lblAktivnaLokacija.Location = new Point(400, 14);
            lblAktivnaLokacija.AutoSize = true;
            lblAktivnaLokacija.ForeColor = Color.DarkBlue;
            lblAktivnaLokacija.Font = new Font("Arial", 9, FontStyle.Bold);

            gornjPanel.Controls.Add(btnDodajLokaciju);
            gornjPanel.Controls.Add(btnIzmeniLokaciju);
            gornjPanel.Controls.Add(btnObrisiLokaciju);
            gornjPanel.Controls.Add(btnPostavljAktivnu);
            gornjPanel.Controls.Add(lblAktivnaLokacija);

            dgvLokacije = NapraviGrid();
            dgvLokacije.Dock = DockStyle.Fill;

            tabLokacije.Controls.Add(dgvLokacije);
            tabLokacije.Controls.Add(gornjPanel);
        }

        private void NapraviTabResursi()
        {
            tabResursi = new TabPage("Resursi");

            Panel gornjPanel = new Panel();
            gornjPanel.Dock = DockStyle.Top;
            gornjPanel.Height = 45;

            Label lbl = new Label();
            lbl.Text = "Lokacija:";
            lbl.Location = new Point(5, 13);
            lbl.AutoSize = true;

            cmbLokacijaFilter = new ComboBox();
            cmbLokacijaFilter.Location = new Point(65, 10);
            cmbLokacijaFilter.Width = 200;
            cmbLokacijaFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLokacijaFilter.Items.Add("Sve lokacije");
            cmbLokacijaFilter.SelectedIndex = 0;
            cmbLokacijaFilter.SelectedIndexChanged += new EventHandler(cmbLokacijaFilter_Changed);

            btnDodajResurs = new Button();
            btnDodajResurs.Text = "Dodaj";
            btnDodajResurs.Location = new Point(280, 10);
            btnDodajResurs.Size = new Size(70, 26);
            btnDodajResurs.BackColor = Color.Green;
            btnDodajResurs.ForeColor = Color.White;
            btnDodajResurs.Click += new EventHandler(btnDodajResurs_Click);

            btnIzmeniResurs = new Button();
            btnIzmeniResurs.Text = "Izmeni";
            btnIzmeniResurs.Location = new Point(360, 10);
            btnIzmeniResurs.Size = new Size(70, 26);
            btnIzmeniResurs.BackColor = Color.Orange;
            btnIzmeniResurs.Click += new EventHandler(btnIzmeniResurs_Click);

            btnObrisiResurs = new Button();
            btnObrisiResurs.Text = "Obrisi";
            btnObrisiResurs.Location = new Point(440, 10);
            btnObrisiResurs.Size = new Size(70, 26);
            btnObrisiResurs.BackColor = Color.Red;
            btnObrisiResurs.ForeColor = Color.White;
            btnObrisiResurs.Click += new EventHandler(btnObrisiResurs_Click);

            btnUndoResurs = new Button();
            btnUndoResurs.Text = "↩ Undo";
            btnUndoResurs.Location = new Point(520, 10);
            btnUndoResurs.Size = new Size(100, 26);
            btnUndoResurs.BackColor = Color.DimGray;
            btnUndoResurs.ForeColor = Color.White;
            btnUndoResurs.Enabled = false;
            btnUndoResurs.Click += new EventHandler(btnUndoResurs_Click);

            gornjPanel.Controls.Add(lbl);
            gornjPanel.Controls.Add(cmbLokacijaFilter);
            gornjPanel.Controls.Add(btnDodajResurs);
            gornjPanel.Controls.Add(btnIzmeniResurs);
            gornjPanel.Controls.Add(btnObrisiResurs);
            gornjPanel.Controls.Add(btnUndoResurs);

            dgvResursi = NapraviGrid();
            dgvResursi.Dock = DockStyle.Fill;

            tabResursi.Controls.Add(dgvResursi);
            tabResursi.Controls.Add(gornjPanel);
            dgvResursi.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex < 0 || e.RowIndex < 0) return;
                if (dgvResursi.Columns[e.ColumnIndex].Name == "Dostupnost" && e.Value != null)
                {
                    if (e.Value.ToString() == "Zauzeto")
                    {
                        e.CellStyle.ForeColor = System.Drawing.Color.Red;
                        e.CellStyle.Font = new System.Drawing.Font("Arial", 9, System.Drawing.FontStyle.Bold);
                    }
                    else
                    {
                        e.CellStyle.ForeColor = System.Drawing.Color.Green;
                        e.CellStyle.Font = new System.Drawing.Font("Arial", 9, System.Drawing.FontStyle.Bold);
                    }
                }
            };
        }

        private void NapraviTabRezervacije()
        {
            tabRezervacije = new TabPage("Rezervacije");

            Panel gornjPanel = new Panel();
            gornjPanel.Dock = DockStyle.Top;
            gornjPanel.Height = 45;

            Label lbl1 = new Label();
            lbl1.Text = "Korisnik:";
            lbl1.Location = new Point(5, 13);
            lbl1.AutoSize = true;

            cmbKorisnikFilter = new ComboBox();
            cmbKorisnikFilter.Location = new Point(65, 10);
            cmbKorisnikFilter.Width = 160;
            cmbKorisnikFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKorisnikFilter.Items.Add("Svi korisnici");
            cmbKorisnikFilter.SelectedIndex = 0;
            cmbKorisnikFilter.SelectedIndexChanged += new EventHandler(cmbKorisnikFilter_Changed);

            Label lbl2 = new Label();
            lbl2.Text = "Lokacija:";
            lbl2.Location = new Point(235, 13);
            lbl2.AutoSize = true;

            cmbLokacijaRezFilter = new ComboBox();
            cmbLokacijaRezFilter.Location = new Point(290, 10);
            cmbLokacijaRezFilter.Width = 160;
            cmbLokacijaRezFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLokacijaRezFilter.Items.Add("Sve lokacije");
            cmbLokacijaRezFilter.SelectedIndex = 0;
            cmbLokacijaRezFilter.SelectedIndexChanged += new EventHandler(cmbLokacijaRezFilter_Changed);

            Label lbl3 = new Label();
            lbl3.Text = "Datum:";
            lbl3.Location = new Point(445, 13);
            lbl3.AutoSize = true;

            dtpDatum = new DateTimePicker();
            dtpDatum.Location = new Point(505, 10);
            dtpDatum.Width = 110;
            dtpDatum.Format = DateTimePickerFormat.Short;
            dtpDatum.ValueChanged += new EventHandler(dtpDatum_Changed);

            btnDodajRezervaciju = new Button();
            btnDodajRezervaciju.Text = "Dodaj";
            btnDodajRezervaciju.Location = new Point(630, 10);
            btnDodajRezervaciju.Size = new Size(65, 26);
            btnDodajRezervaciju.BackColor = Color.Green;
            btnDodajRezervaciju.ForeColor = Color.White;
            btnDodajRezervaciju.Click += new EventHandler(btnDodajRezervaciju_Click);

            btnIzmeniRezervaciju = new Button();
            btnIzmeniRezervaciju.Text = "Izmeni";
            btnIzmeniRezervaciju.Location = new Point(705, 10);
            btnIzmeniRezervaciju.Size = new Size(65, 26);
            btnIzmeniRezervaciju.BackColor = Color.Orange;
            btnIzmeniRezervaciju.Click += new EventHandler(btnIzmeniRezervaciju_Click);

            btnOtkaziRezervaciju = new Button();
            btnOtkaziRezervaciju.Text = "Otkazi";
            btnOtkaziRezervaciju.Location = new Point(778, 10);
            btnOtkaziRezervaciju.Size = new Size(65, 26);
            btnOtkaziRezervaciju.BackColor = Color.Red;
            btnOtkaziRezervaciju.ForeColor = Color.White;
            btnOtkaziRezervaciju.Click += new EventHandler(btnOtkaziRezervaciju_Click);

            gornjPanel.Controls.Add(lbl1);
            gornjPanel.Controls.Add(cmbKorisnikFilter);
            gornjPanel.Controls.Add(lbl2);
            gornjPanel.Controls.Add(cmbLokacijaRezFilter);
            gornjPanel.Controls.Add(lbl3);
            gornjPanel.Controls.Add(dtpDatum);
            gornjPanel.Controls.Add(btnDodajRezervaciju);
            gornjPanel.Controls.Add(btnIzmeniRezervaciju);
            gornjPanel.Controls.Add(btnOtkaziRezervaciju);

            dgvRezervacije = NapraviGrid();
            dgvRezervacije.Dock = DockStyle.Fill;

            tabRezervacije.Controls.Add(dgvRezervacije);
            tabRezervacije.Controls.Add(gornjPanel);
        }

        private void NapraviTabIzvestaji()
        {
            tabIzvestaji = new TabPage("Izvestaji");

            Label lbl = new Label();
            lbl.Text = "Automatski interval:";
            lbl.Location = new Point(10, 15);
            lbl.AutoSize = true;

            cmbInterval = new ComboBox();
            cmbInterval.Location = new Point(155, 12);
            cmbInterval.Width = 130;
            cmbInterval.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbInterval.Items.Add("1 sat");
            cmbInterval.Items.Add("5 sati");
            cmbInterval.Items.Add("1 dan");
            cmbInterval.Items.Add("1 nedelja");
            cmbInterval.Items.Add("1 mesec");
            cmbInterval.SelectedIndex = 0;

            btnPokreniScheduler = new Button();
            btnPokreniScheduler.Text = "Pokreni";
            btnPokreniScheduler.Location = new Point(300, 10);
            btnPokreniScheduler.Size = new Size(85, 26);
            btnPokreniScheduler.BackColor = Color.Green;
            btnPokreniScheduler.ForeColor = Color.White;
            btnPokreniScheduler.Click += new EventHandler(btnPokreniScheduler_Click);

            btnZaustaviScheduler = new Button();
            btnZaustaviScheduler.Text = "Zaustavi";
            btnZaustaviScheduler.Location = new Point(395, 10);
            btnZaustaviScheduler.Size = new Size(85, 26);
            btnZaustaviScheduler.BackColor = Color.Red;
            btnZaustaviScheduler.ForeColor = Color.White;
            btnZaustaviScheduler.Click += new EventHandler(btnZaustaviScheduler_Click);

            btnGenerisuSada = new Button();
            btnGenerisuSada.Text = "Generisi sada";
            btnGenerisuSada.Location = new Point(490, 10);
            btnGenerisuSada.Size = new Size(110, 26);
            btnGenerisuSada.Click += new EventHandler(btnGenerisuSada_Click);

            lblStatusScheduler = new Label();
            lblStatusScheduler.Text = "Status: Neaktivan";
            lblStatusScheduler.Location = new Point(10, 50);
            lblStatusScheduler.AutoSize = true;
            lblStatusScheduler.ForeColor = Color.Gray;

            lstLog = new ListBox();
            lstLog.Location = new Point(10, 75);
            lstLog.Size = new Size(1040, 480);
            lstLog.Font = new Font("Courier New", 9);

            tabIzvestaji.Controls.Add(lbl);
            tabIzvestaji.Controls.Add(cmbInterval);
            tabIzvestaji.Controls.Add(btnPokreniScheduler);
            tabIzvestaji.Controls.Add(btnZaustaviScheduler);
            tabIzvestaji.Controls.Add(btnGenerisuSada);
            tabIzvestaji.Controls.Add(lblStatusScheduler);
            tabIzvestaji.Controls.Add(lstLog);
        }

        // =====================================================
        // UCITAVANJE PODATAKA
        // =====================================================

        private void UcitajSvePodatke()
        {
            UcitajClanstvaZaFilter();
            UcitajLokacijeZaKorisnikFilter();
            UcitajKorisnike();
            UcitajLokacije();
            UcitajLokacijeZaFilter();
            UcitajResurse();
            UcitajKorisnikeZaFilter();
            UcitajRezervacije();
        }

        private void UcitajClanstvaZaFilter()
        {
            cmbFilterClanstvo.Items.Clear();
            cmbFilterClanstvo.Items.Add("Sva clanstva");
            List<MembershipType> clanstva = fasada.Clanstva.GetSve();
            foreach (MembershipType c in clanstva)
                cmbFilterClanstvo.Items.Add(c);
            cmbFilterClanstvo.SelectedIndex = 0;
        }

        private void UcitajLokacijeZaKorisnikFilter()
        {
            int index = cmbFilterLokacija != null ? cmbFilterLokacija.SelectedIndex : 0;
            cmbFilterLokacija.Items.Clear();
            cmbFilterLokacija.Items.Add("Sve lokacije");
            List<Location> lokacije = fasada.Lokacije.GetSve();
            foreach (Location l in lokacije)
                cmbFilterLokacija.Items.Add(l);
            cmbFilterLokacija.SelectedIndex = index < cmbFilterLokacija.Items.Count ? index : 0;
        }

        private void UcitajKorisnike()
        {
            int? clanstvoId = null;
            if (cmbFilterClanstvo.SelectedIndex > 0)
                clanstvoId = ((MembershipType)cmbFilterClanstvo.SelectedItem).Id;

            string status = null;
            if (cmbFilterStatus.SelectedIndex > 0)
                status = cmbFilterStatus.SelectedItem.ToString();

            int? lokacijaId = null;
            if (cmbFilterLokacija.SelectedIndex > 0)
                lokacijaId = ((Location)cmbFilterLokacija.SelectedItem).Id;

            List<User> korisnici = fasada.Korisnici.GetFiltered(clanstvoId, status, lokacijaId);
            List<MembershipType> clanstva = fasada.Clanstva.GetSve();

            DataTable tabela = new DataTable();
            tabela.Columns.Add("Id", typeof(int));
            tabela.Columns.Add("Ime");
            tabela.Columns.Add("Prezime");
            tabela.Columns.Add("Email");
            tabela.Columns.Add("Telefon");
            tabela.Columns.Add("Clanstvo");
            tabela.Columns.Add("Pocetak clanstva");
            tabela.Columns.Add("Istek clanstva");
            tabela.Columns.Add("Status");

            foreach (User k in korisnici)
            {
                string nazivClanstva = "-";
                foreach (MembershipType c in clanstva)
                {
                    if (c.Id == k.MembershipTypeId) { nazivClanstva = c.Name; break; }
                }
                tabela.Rows.Add(k.Id, k.FirstName, k.LastName, k.Email, k.Phone,
                    nazivClanstva,
                    k.MembershipStart.ToString("dd.MM.yyyy"),
                    k.MembershipEnd.ToString("dd.MM.yyyy"),
                    k.Status.ToString());
            }

            dgvKorisnici.DataSource = tabela;
            if (dgvKorisnici.Columns["Id"] != null)
                dgvKorisnici.Columns["Id"].Visible = false;
        }
        private int GetSelectedId(DataGridView dgv)
        {
            if (dgv.CurrentRow == null) return -1;
            var cell = dgv.CurrentRow.Cells["Id"];
            if (cell == null || cell.Value == null) return -1;
            return (int)cell.Value;
        }

        private void RestoreSelection(DataGridView dgv, int id)
        {
            if (id < 0) return;
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if ((int)row.Cells["Id"].Value == id)
                {
                    dgv.CurrentCell = row.Cells[1]; // bilo koja vidljiva kolona
                    break;
                }
            }
        }
        private void UcitajLokacije()
        {
            int selId = GetSelectedId(dgvLokacije);
            List<Location> lokacije = fasada.Lokacije.GetSve();
            List<Resource> resursi = fasada.Resursi.GetSve();
            List<Reservation> rezervacije = fasada.Rezervacije.GetSve();

            DataTable tabela = new DataTable();
            tabela.Columns.Add("Id", typeof(int));
            tabela.Columns.Add("Naziv");
            tabela.Columns.Add("Adresa");
            tabela.Columns.Add("Grad");
            tabela.Columns.Add("Radno vreme");
            tabela.Columns.Add("Ukupno resursa", typeof(int));
            tabela.Columns.Add("Zauzeto", typeof(int));
            tabela.Columns.Add("Zauzetost %");

            DateTime sad = DateTime.Now;

            foreach (Location l in lokacije)
            {
                int ukupnoResursa = 0;
                int zauzeto = 0;

                foreach (Resource r in resursi)
                {
                    if (r.LocationId == l.Id)
                    {
                        ukupnoResursa++;
                        foreach (Reservation rez in rezervacije)
                        {
                            if (rez.ResourceId == r.Id && rez.Status == ReservationStatus.Active)
                            {
                                zauzeto++;
                                break;
                            }
                        }
                    }
                }

                double procenat = ukupnoResursa > 0 ? (double)zauzeto / ukupnoResursa * 100 : 0;
                tabela.Rows.Add(l.Id, l.Name, l.Address, l.City, l.WorkingHours,
                    ukupnoResursa, zauzeto, procenat.ToString("F0") + "%");
            }

            dgvLokacije.DataSource = tabela;
            if (dgvLokacije.Columns["Id"] != null)
                dgvLokacije.Columns["Id"].Visible = false;
            RestoreSelection(dgvLokacije, selId);
        }

        private void UcitajLokacijeZaFilter()
        {
            int indexRez = cmbLokacijaRezFilter != null ? cmbLokacijaRezFilter.SelectedIndex : 0;
            int indexRes = cmbLokacijaFilter != null ? cmbLokacijaFilter.SelectedIndex : 0;

            List<Location> lokacije = fasada.Lokacije.GetSve();

            cmbLokacijaFilter.Items.Clear();
            cmbLokacijaFilter.Items.Add("Sve lokacije");
            foreach (Location l in lokacije) cmbLokacijaFilter.Items.Add(l);
            cmbLokacijaFilter.SelectedIndex = indexRes < cmbLokacijaFilter.Items.Count ? indexRes : 0;

            cmbLokacijaRezFilter.Items.Clear();
            cmbLokacijaRezFilter.Items.Add("Sve lokacije");
            foreach (Location l in lokacije) cmbLokacijaRezFilter.Items.Add(l);
            cmbLokacijaRezFilter.SelectedIndex = indexRez < cmbLokacijaRezFilter.Items.Count ? indexRez : 0;
        }

        private void UcitajResurse()
        {
            int selId = GetSelectedId(dgvResursi);
            List<Resource> resursi;

            if (cmbLokacijaFilter.SelectedIndex > 0)
            {
                Location izabrana = (Location)cmbLokacijaFilter.SelectedItem;
                resursi = fasada.Resursi.GetByLokacija(izabrana.Id);
            }
            else
            {
                resursi = fasada.Resursi.GetSve();
            }
            DateTime sad = DateTime.Now;
            List<Reservation> aktivne = fasada.Rezervacije.GetSve()
                .FindAll(r => r.Status == ReservationStatus.Active);
            DataTable tabela = new DataTable();
            tabela.Columns.Add("Id", typeof(int));
            tabela.Columns.Add("Naziv");
            tabela.Columns.Add("Tip");
            tabela.Columns.Add("Podtip");
            tabela.Columns.Add("Kapacitet");
            tabela.Columns.Add("Dostupnost");
            tabela.Columns.Add("Projektor");
            tabela.Columns.Add("TV");
            tabela.Columns.Add("Tabla");
            tabela.Columns.Add("Online");
            tabela.Columns.Add("Opis");

            foreach (Resource r in resursi)
            {
                bool zauzet = aktivne.Exists(rez => rez.ResourceId == r.Id);
                tabela.Rows.Add(
                    r.Id, r.Name, r.Type.ToString(),
                    r.DeskSubType ?? "-",
                    r.Capacity.HasValue ? r.Capacity.Value.ToString() : "-",
                    zauzet ? "Zauzeto" : "Slobodno",
                    r.HasProjector ? "Da" : "Ne",
                    r.HasTV ? "Da" : "Ne",
                    r.HasWhiteboard ? "Da" : "Ne",
                    r.HasOnlineEquipment ? "Da" : "Ne",
                    r.Description ?? ""
                );
            }

            dgvResursi.DataSource = tabela;
            if (dgvResursi.Columns["Id"] != null)
                dgvResursi.Columns["Id"].Visible = false;
            RestoreSelection(dgvResursi, selId);
        }

        private void UcitajKorisnikeZaFilter()
        {
            int index = cmbKorisnikFilter != null ? cmbKorisnikFilter.SelectedIndex : 0;

            cmbKorisnikFilter.Items.Clear();
            cmbKorisnikFilter.Items.Add("Svi korisnici");
            List<User> korisnici = fasada.Korisnici.GetSve();
            foreach (User k in korisnici) cmbKorisnikFilter.Items.Add(k);
            cmbKorisnikFilter.SelectedIndex = index < cmbKorisnikFilter.Items.Count ? index : 0;
        }

        private void UcitajRezervacije()
        {
            int selId = GetSelectedId(dgvRezervacije);
            List<Reservation> rezervacije;

            if (cmbLokacijaRezFilter.SelectedIndex > 0)
            {
                Location izabrana = (Location)cmbLokacijaRezFilter.SelectedItem;
                rezervacije = fasada.Rezervacije.GetByLokacijaIDatum(izabrana.Id, dtpDatum.Value);
            }
            else
            {
                rezervacije = fasada.Rezervacije.GetSve();
            }
            if (cmbKorisnikFilter.SelectedIndex > 0)
            {
                User izabrani = (User)cmbKorisnikFilter.SelectedItem;
                rezervacije = rezervacije.FindAll(r => r.UserId == izabrani.Id);
            }
           
            List<User> korisnici = fasada.Korisnici.GetSve();
            List<Resource> resursi = fasada.Resursi.GetSve();
            List<Location> lokacije = fasada.Lokacije.GetSve();

            DataTable tabela = new DataTable();
            tabela.Columns.Add("Id", typeof(int));
            tabela.Columns.Add("Korisnik");
            tabela.Columns.Add("Resurs");
            tabela.Columns.Add("Lokacija");
            tabela.Columns.Add("Pocetak");
            tabela.Columns.Add("Kraj");
            tabela.Columns.Add("Trajanje (h)");
            tabela.Columns.Add("Status");

            foreach (Reservation r in rezervacije)
            {
                string imeKorisnika = "-";
                foreach (User k in korisnici)
                    if (k.Id == r.UserId) { imeKorisnika = k.FullName; break; }

                string nazivResursa = "-";
                string nazivLokacije = "-";
                foreach (Resource res in resursi)
                {
                    if (res.Id == r.ResourceId)
                    {
                        nazivResursa = res.Name;
                        foreach (Location l in lokacije)
                            if (l.Id == res.LocationId) { nazivLokacije = l.Name; break; }
                        break;
                    }
                }

                tabela.Rows.Add(
                    r.Id, imeKorisnika, nazivResursa, nazivLokacije,
                    r.StartTime.ToString("dd.MM HH:mm"),
                    r.EndTime.ToString("dd.MM HH:mm"),
                    r.DurationHours.ToString("F1"),
                    r.Status.ToString()
                );
            }

            dgvRezervacije.DataSource = tabela;
            if (dgvRezervacije.Columns["Id"] != null)
                dgvRezervacije.Columns["Id"].Visible = false;
            RestoreSelection(dgvRezervacije, selId);
        }


        private void AzurirajUndoDugmad()
        {
            bool mozeKorisnikResurs = fasada.Istorija.MozePonistiti;
            bool mozeClanstvo = fasada.IstorijaClanstva.MozePonistiti;

            btnUndoKorisnik.Enabled = mozeKorisnikResurs;
            btnUndoResurs.Enabled = mozeKorisnikResurs;
            btnUndoClanstvo.Enabled = mozeClanstvo;

            btnUndoKorisnik.Text = mozeKorisnikResurs ? "↩ " + fasada.Istorija.OpisPoslednje() : "↩ Undo";
            btnUndoResurs.Text = mozeKorisnikResurs ? "↩ " + fasada.Istorija.OpisPoslednje() : "↩ Undo";
            btnUndoClanstvo.Text = mozeClanstvo ? "↩ " + fasada.IstorijaClanstva.OpisPoslednje() : "↩ Undo";
        }

        private void btnPostavljAktivnu_Click(object sender, EventArgs e)
        {
            if (dgvLokacije.CurrentRow == null) { MessageBox.Show("Izaberite lokaciju!"); return; }

            int id = (int)dgvLokacije.CurrentRow.Cells["Id"].Value;
            aktivnaLokacija = fasada.Lokacije.GetById(id);

            lblAktivnaLokacija.Text = "Aktivna lokacija: " + aktivnaLokacija.Name + " (" + aktivnaLokacija.City + ")";

            for (int i = 0; i < cmbLokacijaFilter.Items.Count; i++)
            {
                if (cmbLokacijaFilter.Items[i] is Location l && l.Id == aktivnaLokacija.Id)
                {
                    cmbLokacijaFilter.SelectedIndex = i;
                    break;
                }
            }
            for (int i = 0; i < cmbLokacijaRezFilter.Items.Count; i++)
            {
                if (cmbLokacijaRezFilter.Items[i] is Location l && l.Id == aktivnaLokacija.Id)
                {
                    cmbLokacijaRezFilter.SelectedIndex = i;
                    break;
                }
            }
            MessageBox.Show("Aktivna lokacija postavljena: " + aktivnaLokacija.Name, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // =====================================================
        // OBSERVER IMPLEMENTACIJA - dvosmerna sinhronizacija
        // =====================================================
        public void Osvezi(TipDogadjaja tip)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<TipDogadjaja>(Osvezi), tip);
                return;
            }
            if (tip == TipDogadjaja.DodajClanstvo)
            {
                UcitajClanstvaZaFilter();
                UcitajKorisnike();
            }
            else if (tip == TipDogadjaja.KorisnikDodat || tip == TipDogadjaja.KorisnikIzmenjen || tip == TipDogadjaja.KorisnikObrisan)
            {
                UcitajKorisnike();
                UcitajKorisnikeZaFilter();
                UcitajRezervacije();
            }
            else if (tip == TipDogadjaja.LokacijaDodata || tip == TipDogadjaja.LokacijaIzmenjena || tip == TipDogadjaja.LokacijaObrisana)
            {
                UcitajLokacije();
                UcitajLokacijeZaFilter();
                UcitajLokacijeZaKorisnikFilter();
                UcitajResurse();
                UcitajRezervacije();
            }
            else if (tip == TipDogadjaja.ResursDodat || tip == TipDogadjaja.ResursIzmenjen || tip == TipDogadjaja.ResursObrisan)
            {
                UcitajResurse();
                UcitajLokacije();
                UcitajRezervacije();
            }
            else if (tip == TipDogadjaja.RezervacijaKreirana || tip == TipDogadjaja.RezervacijaIzmenjena || tip == TipDogadjaja.RezervacijaOtkazana)
            {
                UcitajRezervacije();
                UcitajLokacije();
            }
            
            AzurirajUndoDugmad();
        }

        // =====================================================
        // CLICK HANDLERI - KORISNICI
        // =====================================================


        private void btnPretrazi_Click(object sender, EventArgs e)
        {
            UcitajKorisnike();
        }

        private void btnDodajKorisnika_Click(object sender, EventArgs e)
        {
            KorisnikForma forma = new KorisnikForma(null);
            forma.ShowDialog();
        }

        private void btnIzmeniKorisnika_Click(object sender, EventArgs e)
        {
            if (dgvKorisnici.CurrentRow == null) { MessageBox.Show("Izaberite korisnika!"); return; }

            int id = (int)dgvKorisnici.CurrentRow.Cells["Id"].Value;
            User korisnik = fasada.Korisnici.GetById(id);

            KorisnikForma forma = new KorisnikForma(korisnik);
            forma.ShowDialog();
        }

        private void btnObrisiKorisnika_Click(object sender, EventArgs e)
        {
            if (dgvKorisnici.CurrentRow == null) { MessageBox.Show("Izaberite korisnika!"); return; }

            if (MessageBox.Show("Da li ste sigurni?\nMozete koristiti Undo da ga vratite.", "Brisanje", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                int id = (int)dgvKorisnici.CurrentRow.Cells["Id"].Value;
                User korisnik = fasada.Korisnici.GetById(id);

                try
                {
                    ObrisiKorisnikaKomanda komanda = new ObrisiKorisnikaKomanda(fasada.Korisnici, korisnik);
                    fasada.Istorija.Izvrsi(komanda);
                    AzurirajUndoDugmad();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

       
        private void btnUndoKorisnik_Click(object sender, EventArgs e)
        {
            fasada.Istorija.PonitiPoslednju();
            AzurirajUndoDugmad();
        }

        private void cmbFilterClanstvo_Changed(object sender, EventArgs e)
        {
            UcitajKorisnike();
        }


        // CLICK HANDLERI - TIPOVI CLANSTVA

        private void btnObrisiClanstvo_Click(object sender, EventArgs e)
        {
           
            if (cmbFilterClanstvo.SelectedIndex > 0)
            {
                var selektovano = (MembershipType)cmbFilterClanstvo.SelectedItem;
                var rezultat = MessageBox.Show($"Da li ste sigurni da želite da obrišete paket: {selektovano.Name}?",
                                               "Potvrda brisanja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (rezultat == DialogResult.Yes)
                {
                    try
                    {
                       
                        var komanda = new ObrisiClanstvoKomanda(AppFasada.Instanca.Clanstva, selektovano);


                        AppFasada.Instanca.IstorijaClanstva.Izvrsi(komanda);
                        AzurirajUndoDugmad();

                        
                        lstLog.Items.Insert(0, $"[{DateTime.Now:HH:mm}] {komanda.Opis} (Uspešno)");
                    }
                    catch (Exception ex)
                    {
                         MessageBox.Show("Greška pri brisanju: Članstvo je verovatno dodeljeno korisnicima.",
                                        "Sistemska zabrana", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Molimo izaberite članstvo iz liste za brisanje.", "Napomena");
            }
        }

     
        private void btnDodajNovoClanstvo_Click(object sender, EventArgs e)
        {
           
            ClanstvoForma forma = new ClanstvoForma(null);
            forma.ShowDialog();
        }
        

        private void btnIzmeniClanstvo_Click(object sender, EventArgs e)
        {
            
            if (cmbFilterClanstvo.SelectedIndex > 0)
            {
                var selektovano = (MembershipType)cmbFilterClanstvo.SelectedItem;
                ClanstvoForma forma = new ClanstvoForma(selektovano);

                if (forma.ShowDialog() == DialogResult.OK)
                {
                    
                    UcitajClanstvaZaFilter();
                }
            }
            else
            {
                MessageBox.Show("Molimo izaberite članstvo!");
            }
        }

        private void btnUndoClanstvo_Click(object sender, EventArgs e)
        {
            fasada.IstorijaClanstva.PonitiPoslednju();
            AzurirajUndoDugmad();
        }


        // CLICK HANDLERI - LOKACIJE

        private void btnDodajLokaciju_Click(object sender, EventArgs e)
        {
            LokacijaForma forma = new LokacijaForma(null);
            if (forma.ShowDialog() == DialogResult.OK)
            {
                fasada.Lokacije.ObrisiKes();
                ObserverManager.Instanca.ObavestiSve(TipDogadjaja.LokacijaDodata);
            }
        }

        private void btnIzmeniLokaciju_Click(object sender, EventArgs e)
        {
            if (dgvLokacije.CurrentRow == null) { MessageBox.Show("Izaberite lokaciju!"); return; }

            int id = (int)dgvLokacije.CurrentRow.Cells["Id"].Value;
            Location lokacija = fasada.Lokacije.GetById(id);

            LokacijaForma forma = new LokacijaForma(lokacija);
            if (forma.ShowDialog() == DialogResult.OK) 
            {
                fasada.Lokacije.ObrisiKes();
                ObserverManager.Instanca.ObavestiSve(TipDogadjaja.LokacijaIzmenjena);
            }
        }

        private void btnObrisiLokaciju_Click(object sender, EventArgs e)
        {
           if (dgvLokacije.CurrentRow == null) { MessageBox.Show("Izaberite lokaciju!"); return; }

           if (MessageBox.Show("Obrisati lokaciju?", "Potvrda", MessageBoxButtons.YesNo) == DialogResult.Yes)
           {
            int id = (int)dgvLokacije.CurrentRow.Cells["Id"].Value;
            try
            {
              fasada.Lokacije.Obrisi(id);
              MessageBox.Show("Lokacija uspešno obrisana.");
              ObserverManager.Instanca.ObavestiSve(TipDogadjaja.LokacijaObrisana);
            }
            catch (Exception ex)
            {
               MessageBox.Show(ex.Message);
            }
           }  
        }
    

        // =====================================================
        // CLICK HANDLERI - RESURSI
        // =====================================================

        private void cmbLokacijaFilter_Changed(object sender, EventArgs e)
        {
            UcitajResurse();
        }

        private void btnDodajResurs_Click(object sender, EventArgs e)
        {
            ResursForma forma = new ResursForma(null);
            if (forma.ShowDialog() == DialogResult.OK)
                ObserverManager.Instanca.ObavestiSve(TipDogadjaja.ResursDodat);
        }

        private void btnIzmeniResurs_Click(object sender, EventArgs e)
        {
            if (dgvResursi.CurrentRow == null) { MessageBox.Show("Izaberite resurs!"); return; }

            int id = (int)dgvResursi.CurrentRow.Cells["Id"].Value;
            Resource resurs = fasada.Resursi.GetById(id);

            ResursForma forma = new ResursForma(resurs);
            if (forma.ShowDialog() == DialogResult.OK)
                ObserverManager.Instanca.ObavestiSve(TipDogadjaja.ResursIzmenjen);
        }

        private void btnObrisiResurs_Click(object sender, EventArgs e)
        {
            if (dgvResursi.CurrentRow == null) { MessageBox.Show("Izaberite resurs!"); return; }

            if (MessageBox.Show("Obrisati resurs? Mozete koristiti Undo.", "Potvrda", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int id = (int)dgvResursi.CurrentRow.Cells["Id"].Value;
                Resource resurs = fasada.Resursi.GetById(id);

                try
                {
                    ObrisiResursKomanda komanda = new ObrisiResursKomanda(fasada.Resursi, resurs);
                    fasada.Istorija.Izvrsi(komanda);
                    AzurirajUndoDugmad();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Brisanje nije moguće", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnUndoResurs_Click(object sender, EventArgs e)
        {
            fasada.Istorija.PonitiPoslednju();
            AzurirajUndoDugmad();
        }

        // =====================================================
        // CLICK HANDLERI - REZERVACIJE
        // =====================================================

        private void cmbKorisnikFilter_Changed(object sender, EventArgs e)
        {
            UcitajRezervacije();
        }

        private void cmbLokacijaRezFilter_Changed(object sender, EventArgs e)
        {
            UcitajRezervacije();
        }

        private void dtpDatum_Changed(object sender, EventArgs e)
        {
            if (cmbLokacijaRezFilter.SelectedIndex > 0)
                UcitajRezervacije();
        }

        private void btnDodajRezervaciju_Click(object sender, EventArgs e)
        {
            RezervacijaForma forma = new RezervacijaForma(null);
            forma.ShowDialog();
        }

        private void btnIzmeniRezervaciju_Click(object sender, EventArgs e)
        {
            if (dgvRezervacije.CurrentRow == null) { MessageBox.Show("Izaberite rezervaciju!"); return; }

            int id = (int)dgvRezervacije.CurrentRow.Cells["Id"].Value;
            Reservation rez = fasada.Rezervacije.GetById(id);

            RezervacijaForma forma = new RezervacijaForma(rez);
            forma.ShowDialog();
        }

        private void btnOtkaziRezervaciju_Click(object sender, EventArgs e)
        {
            if (dgvRezervacije.CurrentRow == null) { MessageBox.Show("Izaberite rezervaciju!"); return; }

            if (MessageBox.Show("Otkazati rezervaciju?", "Potvrda", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int id = (int)dgvRezervacije.CurrentRow.Cells["Id"].Value;
                fasada.RezervacijaServis.OtkaziRezervaciju(id);
            }
        }

        // =====================================================
        // CLICK HANDLERI - IZVESTAJI
        // =====================================================

        private void btnPokreniScheduler_Click(object sender, EventArgs e)
        {
            IzvestajInterval interval = IzvestajInterval.JedanSat;
            if (cmbInterval.SelectedIndex == 0) interval = IzvestajInterval.JedanSat;
            else if (cmbInterval.SelectedIndex == 1) interval = IzvestajInterval.PetSati;
            else if (cmbInterval.SelectedIndex == 2) interval = IzvestajInterval.JedanDan;
            else if (cmbInterval.SelectedIndex == 3) interval = IzvestajInterval.JednaNedelja;
            else if (cmbInterval.SelectedIndex == 4) interval = IzvestajInterval.JedanMesec;

            scheduler = new IzvestajScheduler();
            scheduler.Pokreni(interval);

            lblStatusScheduler.Text = "Status: Aktivan (" + cmbInterval.Text + ")";
            lblStatusScheduler.ForeColor = Color.Green;
        }

        private void btnZaustaviScheduler_Click(object sender, EventArgs e)
        {
            if (scheduler != null) scheduler.Zaustavi();
            lblStatusScheduler.Text = "Status: Neaktivan";
            lblStatusScheduler.ForeColor = Color.Gray;
        }

        private void btnGenerisuSada_Click(object sender, EventArgs e)
        {
            IzvestajGenerator gen = new IzvestajGenerator();
            DateTime sad = DateTime.Now;
            string fajl = gen.GenerisuMesecniIzvestaj(sad.Year, sad.Month);
            lstLog.Items.Insert(0, "[" + sad.ToString("dd.MM HH:mm") + "] Generisan: " + fajl);
            MessageBox.Show("Izvestaj sacuvan:\n" + fajl, "Izvestaj", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private DataGridView NapraviGrid()
        {
            DataGridView dgv = new DataGridView();
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = Color.White;
            dgv.RowHeadersVisible = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkBlue;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9, FontStyle.Bold);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.LightBlue;
            return dgv;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            ObserverManager.Instanca.Odjavi(this);
            if (scheduler != null) scheduler.Zaustavi();
            if (timerOsvezavanja != null) timerOsvezavanja.Stop();
            base.OnFormClosed(e);
        }
        private System.Windows.Forms.Timer timerOsvezavanja;
        private void GlavnaForma_Load(object sender, EventArgs e)
        {
            lblBrend.Text = AppConfig.Instanca.NazivBrenda;
            this.Text = AppConfig.Instanca.NazivBrenda + " - Administracija";

            timerOsvezavanja = new System.Windows.Forms.Timer();
            timerOsvezavanja.Interval = 5000; 
            timerOsvezavanja.Tick += (s, ev) => {
                fasada.RezervacijaServis.ZatvoriProsleRezervacije();
                UcitajResurse();
                UcitajLokacije();
                UcitajRezervacije();
            };
            timerOsvezavanja.Start();
        }
    }
}