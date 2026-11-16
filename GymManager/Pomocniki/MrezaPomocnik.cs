using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace GymManager.Pomocniki
{
    // Poišče lokalni IPv4 naslov računalnika (npr. 192.168.1.23), da ga telefon v istem omrežju najde.
    public static class MrezaPomocnik
    {
        // Vrne null, če računalnik ni povezan v nobeno omrežje
        public static string LokalniIp()
        {
            foreach (NetworkInterface vmesnik in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (vmesnik.OperationalStatus != OperationalStatus.Up)
                    continue;
                if (vmesnik.NetworkInterfaceType == NetworkInterfaceType.Loopback
                    || vmesnik.NetworkInterfaceType == NetworkInterfaceType.Tunnel)
                    continue;

                IPInterfaceProperties lastnosti = vmesnik.GetIPProperties();

                // Pravi Wi-Fi ali kabel ima privzeti prehod (router ali telefon s hotspotom).
                // Navidezni vmesniki (VirtualBox, Hyper-V ...) ga nimajo, zato jih preskočimo.
                if (lastnosti.GatewayAddresses.Count == 0)
                    continue;

                foreach (UnicastIPAddressInformation naslov in lastnosti.UnicastAddresses)
                {
                    if (naslov.Address.AddressFamily == AddressFamily.InterNetwork)
                        return naslov.Address.ToString();
                }
            }
            return null;
        }
    }
}
