using System;

namespace TP_MODUL6_1302223082
{
    class Program
    {
        static void Main(string[] args)
        {
            // Inisialisasi Objek (C.6)
            SayaMusicTrack lagu = new SayaMusicTrack("Lagu Tradisional Sulawesi");

            Console.WriteLine("=== Testing Play Count Normal ===");
            lagu.IncreasePlayCount(1000000);
            lagu.PrintTrackDetails();

            Console.WriteLine("\n=== Testing Overflow (E.3) ===");
            // Loop untuk memicu overflow (melewati 2,1 Miliar)
            for (int i = 0; i < 220; i++)
            {
                lagu.IncreasePlayCount(10000000);
            }
            lagu.PrintTrackDetails();
        }
    }
}