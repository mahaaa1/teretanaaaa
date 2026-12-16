using System.Drawing;
using System.Windows.Forms;

partial class TeretanaForma
{
    private TextBox imePrezime;
    private TextBox telefon;
    private ComboBox vrsta;
    private ComboBox trajanje;
    private DateTimePicker pocetak;
    private CheckBox sauna;
    private CheckBox trener;
    private Label cijena;
    private ListBox clanovi;
    private Button dodaj;
    private Button provjeri;
    private Label labelImePrezime;
    private Label labelTelefon;
    private Label labelVrsta;
    private Label labelTrajanje;
    private Label labelPocetak;

    private void InitializeComponent()
    {
        imePrezime = new TextBox();
        telefon = new TextBox();
        vrsta = new ComboBox();
        trajanje = new ComboBox();
        pocetak = new DateTimePicker();
        sauna = new CheckBox();
        trener = new CheckBox();
        cijena = new Label();
        clanovi = new ListBox();
        dodaj = new Button();
        provjeri = new Button();
        labelImePrezime = new Label();
        labelTelefon = new Label();
        labelVrsta = new Label();
        labelTrajanje = new Label();
        labelPocetak = new Label();
        SuspendLayout();

        this.Text = "Upravljanje teretanom";
        ClientSize = new Size(700, 480);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);

        labelImePrezime.Text = "Ime i prezime";
        labelImePrezime.AutoSize = true;
        labelImePrezime.Location = new Point(20, 24);
        imePrezime.Location = new Point(185, 20);
        imePrezime.Size = new Size(230, 28);
        Controls.Add(labelImePrezime);
        Controls.Add(imePrezime);

        labelTelefon.Text = "Kontakt telefon";
        labelTelefon.AutoSize = true;
        labelTelefon.Location = new Point(20, 59);
        telefon.Location = new Point(185, 55);
        telefon.Size = new Size(230, 28);
        Controls.Add(labelTelefon);
        Controls.Add(telefon);

        labelVrsta.Text = "Vrsta članarine";
        labelVrsta.AutoSize = true;
        labelVrsta.Location = new Point(20, 94);
        vrsta.Location = new Point(185, 90);
        vrsta.Size = new Size(230, 28);
        Controls.Add(labelVrsta);
        Controls.Add(vrsta);

        labelTrajanje.Text = "Trajanje u mjesecima";
        labelTrajanje.AutoSize = true;
        labelTrajanje.Location = new Point(20, 129);
        trajanje.Location = new Point(185, 125);
        trajanje.Size = new Size(230, 28);
        Controls.Add(labelTrajanje);
        Controls.Add(trajanje);

        labelPocetak.Text = "Datum početka";
        labelPocetak.AutoSize = true;
        labelPocetak.Location = new Point(20, 164);
        pocetak.Location = new Point(185, 160);
        pocetak.Size = new Size(230, 28);
        Controls.Add(labelPocetak);
        Controls.Add(pocetak);

        vrsta.DropDownStyle = ComboBoxStyle.DropDownList;
        vrsta.Items.AddRange(new object[] { "Osnovna", "Premium" });
        vrsta.SelectedIndex = 0;

        trajanje.DropDownStyle = ComboBoxStyle.DropDownList;
        trajanje.Items.AddRange(new object[] { 1, 3, 6, 12 });
        trajanje.SelectedIndex = 0;
        pocetak.Format = DateTimePickerFormat.Short;

        sauna.Text = "Sauna (+10 KM mjesečno)";
        sauna.AutoSize = true;
        sauna.Location = new Point(20, 200);
        Controls.Add(sauna);

        trener.Text = "Personalni trener (+25 KM mjesečno)";
        trener.AutoSize = true;
        trener.Location = new Point(20, 228);
        Controls.Add(trener);

        cijena.AutoSize = true;
        cijena.Location = new Point(20, 264);
        Controls.Add(cijena);

        dodaj.Text = "Dodaj člana";
        dodaj.Location = new Point(20, 298);
        dodaj.Size = new Size(130, 32);
        dodaj.Click += DodajClana;
        Controls.Add(dodaj);

        provjeri.Text = "Provjeri istek";
        provjeri.Location = new Point(160, 298);
        provjeri.Size = new Size(140, 32);
        provjeri.Click += ProvjeriIstek;
        Controls.Add(provjeri);

        clanovi.Location = new Point(20, 344);
        clanovi.Size = new Size(660, 115);
        clanovi.HorizontalScrollbar = true;
        Controls.Add(clanovi);

        vrsta.SelectedIndexChanged += OsvjeziCijenu;
        trajanje.SelectedIndexChanged += OsvjeziCijenu;
        sauna.CheckedChanged += OsvjeziCijenu;
        trener.CheckedChanged += OsvjeziCijenu;

        ResumeLayout(false);
        PerformLayout();
    }
}
