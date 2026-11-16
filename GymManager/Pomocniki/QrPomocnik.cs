using System.Drawing;
using QRCoder;
using ZXing;

namespace GymManager.Pomocniki
{
    // Ustvarjanje in branje QR kod.
    //   QRCoder  -> iz besedila naredi sliko QR kode (za profil člana in člansko kartico)
    //   ZXing    -> iz slike (npr. s kamere v kiosku) prebere besedilo QR kode
    public static class QrPomocnik
    {
        // Naredi sliko QR kode. pikslovNaKvadratek = velikost enega "kvadratka" kode v pikslih.
        // Koda je črna na beli podlagi (tako jo kamere in telefoni najlažje preberejo, tudi v temni temi).
        public static Bitmap UstvariQr(string besedilo, int pikslovNaKvadratek)
        {
            using (QRCodeGenerator generator = new QRCodeGenerator())
            using (QRCodeData podatki = generator.CreateQrCode(besedilo, QRCodeGenerator.ECCLevel.Q))
            using (QRCode koda = new QRCode(podatki))
            {
                return koda.GetGraphic(pikslovNaKvadratek, Color.Black, Color.White, true);
            }
        }

        // Poskusi prebrati QR kodo s slike. Vrne besedilo ali null, če kode ni.
        public static string PreberiQr(Bitmap slika)
        {
            BarcodeReader bralec = new BarcodeReader();
            bralec.Options.PossibleFormats = new[] { BarcodeFormat.QR_CODE };
            bralec.Options.TryHarder = true;     // bolj natančno (počasneje), ker je slika s kamere lahko slaba
            bralec.AutoRotate = true;

            Result rezultat = bralec.Decode(slika);
            return rezultat == null ? null : rezultat.Text;
        }
    }
}
