namespace GymManager.Modeli
{
    // Ena vrstica iz tabele "vrste_clanarin" (npr. Mesečna, 30 dni, 45 €)
    public class VrstaClanarine
    {
        public int Id { get; set; }
        public string Naziv { get; set; }
        public int TrajanjeDni { get; set; }
        public double Cena { get; set; }
        public string Opis { get; set; }
        public bool Priporocena { get; set; }
        public bool Aktivna { get; set; }

        // Kaj se izpiše, ko je objekt v ComboBoxu
        public override string ToString()
        {
            return Pomocniki.Jezik.T(Naziv) + "  –  " + Pomocniki.Oblika.Cena(Cena);
        }
    }
}
