using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eletmodprofil
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Életmód és Étrend Kalkulátor - Adatbekérés ===\n");

            char nem = BekerKarakter("Nem (F - Férfi, N - Nő): ", new[] { 'F', 'N'});

            int eletkor = BekerEgesz("Életkor (14 - 100 év): ", 14, 100);

            int magassag = BekerEgesz("Testmagasság (cm): ", 100, 250);

            double jelenlegiSuly = BekerTort("Jelenlegi testsúly (kg): ", 30.0, 300.0);

            Console.WriteLine("\nAktivitási szint:");
            Console.WriteLine("1 - Ülőmunka, minimális mozgás");
            Console.WriteLine("2 - Enyhén aktív – heti 1–2 edzés");
            Console.WriteLine("3 - Mérsékelten aktív – heti 3–4 edzés");
            Console.WriteLine("4 - Nagyon aktív – heti 5–6 edzés");
            Console.WriteLine("5 - Extrém aktív – fizikai munka vagy napi 2 edzés");
            int aktivitasValasztas = BekerEgesz("Válassz (1-5): ", 1, 5);

            double[] szorzok = { 1.2, 1.375, 1.55, 1.725, 1.9 };
            double aktivitasSzorzo = szorzok[aktivitasValasztas - 1];

            Console.WriteLine("\nFő cél:");
            Console.WriteLine("1 - Fogyás");
            Console.WriteLine("2 - Súlytartás");
            Console.WriteLine("3 - Izomtömeg-növelés");
            int foCel = BekerEgesz("Válassz (1-3): ", 1, 3);

            double? celSuly = null;
            if (foCel == 1)
            {
                celSuly = BekerTort($"Céltestsúly (kg, kisebb mint {jelenlegiSuly} kg): ", 30.0, jelenlegiSuly - 0.1);
            }
            else if (foCel == 3)
            {
                celSuly = BekerTort($"Céltestsúly (kg, nagyobb mint {jelenlegiSuly} kg): ", jelenlegiSuly + 0.1, 300.0);
            }

            Console.WriteLine("\nÉtrendi preferencia:");
            Console.WriteLine("1 - Kiegyensúlyozott");
            Console.WriteLine("2 - Alacsony szénhidrátos / Low-carb");
            Console.WriteLine("3 - Sportolói / Magas fehérjetartalmú");
            int etrend = BekerEgesz("Válassz (1-3): ", 1, 3);

            int kave = BekerEgesz("\nNapi kávéfogyasztás (csésze, min. 0): ", 0, 20);

            double alvas = BekerTort("Átlagos napi alvásidő (óra): ", 0.0, 24.0);

            char dohanyzikChar = BekerKarakter("Dohányzik-e? (I/N): ", new[] { 'I', 'N' });
            bool dohanyzik = (dohanyzikChar == 'I');

            double magassagMeterben = magassag / 100.0;
            double bmi =Math.Round(jelenlegiSuly / (magassagMeterben * magassagMeterben),2);

            double bmr;
            if (nem == 'F')
            {
                bmr = (10 * jelenlegiSuly) + (6.25 * magassag) - (5 * eletkor) + 5;
            }
            else
            {
                bmr = (10 * jelenlegiSuly) + (6.25 * magassag) - (5 * eletkor) - 161;
            }
            bmr = Math.Round(bmr, 2);
            


            Console.WriteLine("\n--- RÖGZÍTETT ADATOK ---");
            Console.WriteLine($"Nem: {(nem == 'F' ? "Férfi" : "Nő")}");
            Console.WriteLine($"Életkor: {eletkor} év | Magasság: {magassag} cm | Jelenlegi súly: {jelenlegiSuly} kg");
            Console.WriteLine($"Aktivitási szorzó: {aktivitasSzorzo}");
            Console.WriteLine($"Cél: {(foCel == 1 ? "Fogyás" : foCel == 2 ? "Súlytartás" : "Izomtömeg-növelés")}");
            if (celSuly.HasValue) Console.WriteLine($"Céltestsúly: {celSuly.Value} kg");
            Console.WriteLine($"Étrend típusa: {etrend}. opció");
            Console.WriteLine($"Kávé: {kave} csésze/nap | Alvás: {alvas} óra/nap | Dohányzik: {(dohanyzik ? "Igen" : "Nem")}");
            Console.WriteLine($"a bmi adat: {bmi}");
            Console.WriteLine($"a bmr adat: {bmr}");
            Console.ReadKey();
        }

        //$\text{BMI} = \frac{\text{súly (kg)}}{(\text{magasság (m)})^2}$
        static char BekerKarakter(string uzenet, char[] ervenyesKarakterek)
        {
            while (true)
            {
                Console.Write(uzenet);
                string bemenet = Console.ReadLine()?.Trim().ToUpper();
                if (!string.IsNullOrEmpty(bemenet) && bemenet.Length == 1 && Array.Exists(ervenyesKarakterek, c => c == bemenet[0]))
                {
                    return bemenet[0];
                }
                Console.WriteLine("Hibás bevitel! Próbáld újra.");
            }
        }

        static int BekerEgesz(string uzenet, int min, int max)
        {
            while (true)
            {
                Console.Write(uzenet);
                if (int.TryParse(Console.ReadLine(), out int ertek) && ertek >= min && ertek <= max)
                {
                    return ertek;
                }
                Console.WriteLine($"Hibás bevitel! Adj meg egy egész számot {min} és {max} között.");
            }
        }

        static double BekerTort(string uzenet, double min, double max)
        {
            while (true)
            {
                Console.Write(uzenet);
                string bemenet = Console.ReadLine()?.Replace(',', '.');
                if (double.TryParse(bemenet,  out double ertek) && ertek >= min && ertek <= max)
                {
                    return ertek;
                }
                Console.WriteLine($"Hibás bevitel! Adj meg egy számot {min} és {max} között.");
            }
        }

        }
    }

