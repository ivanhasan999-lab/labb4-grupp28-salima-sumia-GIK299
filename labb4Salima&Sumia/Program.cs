using System;
using System.Collections.Generic;

namespace labbb4
{
    // enum som innehåller olika kön
    public enum Gender
    {
        Kvinna,
        Man,
        IckeBinar,
        Annan
    }

    // struct som innehåller information om hår
    public struct Hair
    {
        public string Langd { get; set; }
        public string Farg { get; set; }

        public override string ToString()
        {
            return "Hårlängd: " + Langd + ", Hårfärg: " + Farg;
        }
    }

    // klass som beskriver en person
    public class Person
    {
        public string Namn { get; set; }
        public Gender Kon { get; set; }
        public Hair Har { get; set; }
        public DateTime Fodelsedag { get; set; }
        public string Ogonfarg { get; set; }

        public override string ToString()
        {
            return "Namn: " + Namn +
                   "\nKön: " + Kon +
                   "\nFödelsedag: " + Fodelsedag.ToShortDateString() +
                   "\nÖgonfärg: " + Ogonfarg +
                   "\n" + Har.ToString();
        }
    }

    class Program
    {
        // en lista som sparar alla personer som läggs till den
        static List<Person> personer = new List<Person>();

        static void Main(string[] args)
        {
            // detta är en bool som styr om programmet ska fortsätta köra eller inte
            bool run = true;

            while (run)
            {
                Console.WriteLine("MENY");
                Console.WriteLine("1. Lägg till person");
                Console.WriteLine("2. Visa alla personer");
                Console.WriteLine("3. Avsluta");
                Console.Write("Välj: ");

                // Läser in användarens val
                string val = Console.ReadLine();

                switch (val)
                {
                    case "1":
                        AddPerson();
                        break;

                    case "2":
                        ListPersons();
                        break;

                    case "3":
                        run = false;
                        break;

                    default:
                        // Om användaren skriver något annat än det som finns i menyn
                        Console.WriteLine("Fel val. Tryck Enter.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        //  FÖR ATT LÄGGA TILL EN PERSON
        static void AddPerson()
        {
            // Skapar ett nytt person objekt
            Person p = new Person();

            Console.Write("Namn: ");
            p.Namn = Console.ReadLine();

            // Läser in kön
            while (true)
            {
                Console.Write("Kön (0=Kvinna, 1=Man, 2=IckeBinar, 3=Annan): ");

                try
                {
                    int kon = int.Parse(Console.ReadLine());

                    if (kon >= 0 && kon <= 3)
                    {
                        p.Kon = (Gender)kon;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Fel. Skriv en siffra mellan 0 och 3.");
                    }
                }
                catch
                {
                    Console.WriteLine("Fel. Du måste skriva en siffra.");
                }
            }

            // Skapar ett Hair objekt
            Hair har = new Hair();

            Console.Write("Hårlängd: ");
            har.Langd = Console.ReadLine();

            Console.Write("Hårfärg: ");
            har.Farg = Console.ReadLine();

            // Sparar hår informationen i personen
            p.Har = har;


            // Här kollar vi att användaren skriver datumet på rätt sätt så programmet inte stannar
            Console.Write("Födelsedatum (yyyy-mm-dd): ");
            DateTime datum;

            while (!DateTime.TryParse(Console.ReadLine(), out datum))
            {
                Console.Write("Fel format! Skriv igen (yyyy-mm-dd): ");
            }

            p.Fodelsedag = datum;


            Console.Write("Ögonfärg: ");
            p.Ogonfarg = Console.ReadLine();

            // Lägger till personen i listan
            personer.Add(p);

            Console.WriteLine("Personen är tillagd");
            Console.WriteLine("Tryck Enter för att fortsätta.");
            Console.ReadLine();
        }

        //  FÖR ATT VISA ALLA PERSONER
        static void ListPersons()
        {
            if (personer.Count == 0)
            {
                Console.WriteLine("Inga personer finns.");
            }
            else
            {
                // Loopar igenom alla personer i listan
                foreach (Person p in personer)
                {
                    Console.WriteLine(p.ToString());
                    Console.WriteLine("--------------------");
                }
            }

            Console.WriteLine("Tryck Enter för att fortsätta.");
            Console.ReadLine();
        }
    }
}