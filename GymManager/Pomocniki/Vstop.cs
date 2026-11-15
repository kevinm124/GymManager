using System;
using GymManager.Baza;
using GymManager.Modeli;

namespace GymManager.Pomocniki
{
    // Pravila za vstop v fitnes (prihod).
    // Uporablja jih receptor v Evidenci obiskov, v fazi 13 pa še kiosk s QR kodo,
    // zato so na enem mestu (enaka pravila povsod).
    public static class Vstop
    {
        // Ali sme član (clanId) zdaj vstopiti? Vrni null, če sme, sicer RAZLOG (besedilo).
      
        public static string PreveriVstop(int clanId)
        {
            var clan = UporabnikiBaza.PoisciPoId(clanId);
            if (!clan.Aktiven)
            {
                return Jezik.T("Račun člana ni aktiven.");
            }

            var odprt = ObiskiBaza.OdprtObisk(clanId);
            if (odprt != null)
            {
                return Jezik.T("Član je že v fitnesu (prihod ob {0}).", Oblika.Ura(odprt.Prihod));
            }

            if (ClanarineBaza.VeljaNaDan(clanId, DateTime.Today))
            {
                return null;
            }

            var c = ClanarineBaza.ZadnjaClanarina(clanId);
            if (c == null)
            {
                return Jezik.T("Član nima članarine.");
            }

            switch (c.Status)
            {
                case "caka_placilo":
                    return Jezik.T("Članarina čaka na plačilo.");
                case "zamrznjena":
                    return Jezik.T("Članarina je zamrznjena.");
                case "aktivna":
                    return Jezik.T("Članarina začne veljati {0}.", Oblika.Datum(c.DatumOd.Value));
                default:
                     return Jezik.T("Članarina je potekla dne {0}.", Oblika.Datum(c.DatumDo.Value));
            }
        }
    }
}
