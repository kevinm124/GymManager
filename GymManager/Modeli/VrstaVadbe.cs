namespace GymManager.Modeli
{
    // Vrsta vadbe (npr. Joga, 60 min, zelena) – vrstica iz tabele "vrste_vadb"
    public class VrstaVadbe
    {
        public int Id { get; set; }
        public string Naziv { get; set; }
        public string Opis { get; set; }
        public string Barva { get; set; }       // npr. "#22C55E"
        public int TrajanjeMin { get; set; }

        // Kaj se izpiše v ComboBoxu
        public override string ToString()
        {
            return Naziv + "  (" + TrajanjeMin + " min)";
        }
    }
}
