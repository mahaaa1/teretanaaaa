using System;
using System.Windows.Forms;

partial class TeretanaForma : Form
{
    public TeretanaForma()
    {
        InitializeComponent();
        pocetak.MaxDate = DateTime.Today;
        PrikaziCijenu();
    }

    private int IzracunajCijenu()
    {
        int mjesecnaCijena = 30;
        if (vrsta.SelectedIndex == 1)
            mjesecnaCijena = 45;
        if (sauna.Checked)
            mjesecnaCijena += 10;
        if (trener.Checked)
            mjesecnaCijena += 25;

        int brojMjeseci = (int)trajanje.SelectedItem;
        return mjesecnaCijena * brojMjeseci;
    }

    private void OsvjeziCijenu(object sender, EventArgs e)
    {
        PrikaziCijenu();
    }

    private void PrikaziCijenu()
    {
        cijena.Text = "Ukupna cijena: " + IzracunajCijenu() + " KM";
    }

    private void DodajClana(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(imePrezime.Text) ||
            string.IsNullOrWhiteSpace(telefon.Text))
        {
            MessageBox.Show("Upiši ime, prezime i kontakt telefon.");
            return;
        }

        Clan clan = new Clan();
        clan.ImePrezime = imePrezime.Text.Trim();
        clan.Telefon = telefon.Text.Trim();
        clan.Vrsta = vrsta.Text;
        clan.Cijena = IzracunajCijenu();

        // Na datum isteka članarina više ne važi.
        int brojMjeseci = (int)trajanje.SelectedItem;
        clan.DatumIsteka = pocetak.Value.Date.AddMonths(brojMjeseci);

        clanovi.Items.Add(clan);
        clanovi.SelectedIndex = clanovi.Items.Count - 1;

        imePrezime.Clear();
        telefon.Clear();
        imePrezime.Focus();
    }

    private void ProvjeriIstek(object sender, EventArgs e)
    {
        Clan clan = clanovi.SelectedItem as Clan;
        if (clan == null)
        {
            MessageBox.Show("Prvo odaberi člana iz liste.");
            return;
        }

        string datum = clan.DatumIsteka.ToString("dd.MM.yyyy.");
        if (DateTime.Today >= clan.DatumIsteka)
            MessageBox.Show("Članarina je istekla " + datum);
        else
            MessageBox.Show("Datum isteka članarine je " + datum);
    }
}

class Clan
{
    public string ImePrezime = "";
    public string Telefon = "";
    public string Vrsta = "";
    public int Cijena;
    public DateTime DatumIsteka;

    // ListBox prikazuje ovaj tekst za svakog člana.
    public override string ToString()
    {
        return ImePrezime + " | " + Telefon + " | " + Vrsta + " | " +
            Cijena + " KM | Istek: " + DatumIsteka.ToString("dd.MM.yyyy.");
    }
}

class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new TeretanaForma());
    }
}
