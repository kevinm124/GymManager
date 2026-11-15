using System;
using GymManager.Baza;
using GymManager.Modeli;

namespace GymManager.Pomocniki
{
    // Poslovna pravila za prijavo in odjavo z vadbe.
    // Obe metodi vrneta null, če je vse v redu, sicer besedilo napake (pokaže se v MessageBoxu).
    // Uporabljata ju član (razdelek "Vadbe") in receptor (okno "Prijavljeni").
    public static class PrijavaNaVadbo
    {
        // Ali se član sme prijaviti na termin? Preveri po vrsti: vadba ni odpovedana, se še ni začela,
        // član ima na dan vadbe veljavno članarino, še ni prijavljen in vadba ni polna.
        public static string PreveriPrijavo(TerminVadbe t, int clanId)
        {
            if (t.Odpovedan)
            {
                return Jezik.T("Vadba je odpovedana.");
            }

            if (t.Zacetek <= DateTime.Now)
            {
                return Jezik.T("Na vadbo, ki se je že začela, se ni mogoče prijaviti.");
            }

            if (!ClanarineBaza.VeljaNaDan(clanId, t.Zacetek))
            {
                return Jezik.T("Za prijavo na vadbo potrebuješ veljavno članarino.");
            }

            if (VadbeBaza.JePrijavljen(t.Id, clanId))
            {
                return Jezik.T("Na to vadbo si že prijavljen.");
            }

            if (t.JePoln)
            {
                return Jezik.T("Vadba je polna.");
            }

            return null;
        }

        // Odjava je mogoča samo, če je član prijavljen in se vadba še ni začela
        public static string PreveriOdjavo(TerminVadbe t, int clanId)
        {
            if (!VadbeBaza.JePrijavljen(t.Id, clanId))
            {
                return Jezik.T("Na to vadbo nisi prijavljen.");
            }

            if (t.Zacetek <= DateTime.Now)
            {
                return Jezik.T("Odjava je mogoča samo do začetka vadbe.");
            }

            return null;
        }
    }
}
