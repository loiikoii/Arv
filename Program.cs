using Arv1.Vehicles;

namespace Arv1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            var Vw = new VilgotsVw(183, 4, 10000, 2007, "Volkswagen", "Golf 1.6", true, 100 );
            var mercedes = new Mercedes(250, 4, 20000, 2017, "Mercedes", "GLS", true, "Comfort");
            var reliant = new Reliant(250, 3, 100000, 1973, "Reliant", "Robin", true, 0 );
            var porsche = new Porsche(312, 4, 30000, 2022, "Porsche", "911 Carrera GTS", true, 0);
            var tesla = new Tesla(262, 4, 20000, 2017, "Tesla", "X", true, 100, false);




            int choice = 0;
            while (choice != 6) //Start choice menu.
            {
                Console.Clear();
                Console.WriteLine("1. Volkswagen Golf\n" +
                    "2. Mercedes GLS\n" +
                    "3. Reliant Robin\n" +
                    "4. Porsche 911 Carrera\n" +
                    "5. Tesla model X");
                Console.WriteLine("Vilken vill du se?");

                if (int.TryParse(Console.ReadLine(), out choice))
                {

                    switch (choice)
                    {
                        case 1:
                            Vw.choice();
                            Console.ReadKey();
                            break;
                        case 2:

                            mercedes.choice();
                            Console.ReadKey();
                            break;
                        case 3:
                            reliant.choice();
                            Console.ReadKey();
                            break;
                        case 4:
                            porsche.choice();
                            Console.ReadKey();
                            break;
                        case 5:
                            tesla.choice();                            
                            Console.ReadKey();
                            break;

                        case 6:
                            break;

                    }
                }
            }

        }
       

    }
}
