using System;
using System.Linq;

namespace Ödev
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int alt, üst;
            
            
            Console.Write("Alt sınırı girin(1-100): ");
            if (!int.TryParse(Console.ReadLine(), out alt))
            {
                Console.WriteLine("Hata: Geçersiz giriş!");
                return;
            }

            Console.Write("Üst sınırı girin(1-100): ");
            if (!int.TryParse(Console.ReadLine(), out üst))
            {
                Console.WriteLine("Hata: Geçersiz giriş!");
                return;
            }

            if (alt < 1 || üst > 100)
            {
                Console.WriteLine("Hata: Alt sınır 1'den küçük, üst sınır 100'den büyük olamaz!");
                return;
            }
            else if (alt > üst)
            {
                Console.WriteLine("Hata: Alt sınır, üst sınırdan büyük olamaz!");
                return;
            }

            Random rnd = new Random();
            int[] dizi = new int[10];
            
            int[] tekler = new int[dizi.Length];
            int[] ciftler = new int[dizi.Length];
            int tekSayac = 0;
            int ciftSayac = 0;

            for (int i = 0; i < dizi.Length; i++)
            {
                dizi[i] = rnd.Next(alt, üst + 1);

                if (dizi[i] % 2 == 0)
                {
                    ciftler[ciftSayac++] = dizi[i];
                }
                else 
                {
                    tekler[tekSayac++] = dizi[i];
                }
            }
            
            DiziYazdir(dizi);
            Console.WriteLine("En büyük değer: " + EnBuyukDeger(dizi));
            Console.WriteLine("En küçük değer: " + EnKucukDeger(dizi));

            Console.WriteLine("Tek sayılar:");
            for (int i = 0; i < tekSayac; i++) 
            {
                Console.Write(tekler[i] + " ");
            }
            
            Console.WriteLine("\nÇift sayılar:");
            for (int i = 0; i < ciftSayac; i++)
            {
                Console.Write(ciftler[i] + " ");
            }

            Console.WriteLine();

        }
        static void DiziYazdir(int[] dizi)
        {
            Console.WriteLine("Dizi elemanları:");
            foreach (var item in dizi)
            {
                Console.Write(item + " ");
            }
            
            Console.WriteLine();
        }

        static int EnBuyukDeger(int[] dizi)
        {
            return dizi.Max();
        }

        static int EnKucukDeger(int[] dizi)
        {
            return dizi.Min();
        }
    }
}












                    

