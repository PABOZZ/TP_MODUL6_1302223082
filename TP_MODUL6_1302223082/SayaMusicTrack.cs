using System;
using System.Diagnostics;

namespace TP_MODUL6_1302223082
{
    public class SayaMusicTrack
    {
        private int id;
        private int playCount;
        private string title;

        public SayaMusicTrack(string title)
        {
            // Precondition (E.1.a & E.1.b)
            Debug.Assert(title != null, "Judul track tidak boleh null.");
            Debug.Assert(title.Length <= 100, "Judul track maksimal 100 karakter.");

            this.title = title;
            this.playCount = 0;

            // Generate ID 5 digit random (C.3)
            Random random = new Random();
            this.id = random.Next(10000, 100000);
        }

        public void IncreasePlayCount(int count)
        {
            // Precondition (E.1.c)
            Debug.Assert(count <= 10000000, "Input penambahan play count maksimal 10.000.000.");

            // Exception Handling Overflow (E.2.a)
            try
            {
                checked
                {
                    this.playCount += count;
                }
            }
            catch (OverflowException)
            {
                Console.WriteLine("Peringatan: Terjadi Overflow pada Play Count!");
            }
        }

        public void PrintTrackDetails()
        {
            Console.WriteLine($"ID: {id} | Judul: {title} | Play Count: {playCount}");
        }
    }
}