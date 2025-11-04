using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arv1.Vehicles
{
    internal class Mercedes : Vehicle
    {
        public string SuspensionMode { get; set; }
        public Mercedes(int _MaxSpeed, int _NumberOfWheels, int _Miles, int _Year, string _Brand, string _Model, bool _VehicleWorking, string _SuspensionMode)
        : base(_MaxSpeed, _NumberOfWheels, _Miles, _Year, _Brand, _Model, _VehicleWorking)
        {
            SuspensionMode = _SuspensionMode;
        }
        public void choice()
        {
            int menuChoice = 0;
            Console.WriteLine($"Vad vill du göra med din {Brand}?\n" +
                $"1. Visa info\n" +
                $"2. Starta bilen\n" +
                $"3. Starta Autopark\n" +
                $"4. Ändra fjädringsläge\n" +
                $"5. Laga bilen");
            if (int.TryParse(Console.ReadLine(), out menuChoice))
            {
                switch (menuChoice)
                {
                    case 1:
                        PrintCar();
                        Console.Write($", {SuspensionMode}-läge");
                        break;
                    case 2:
                        StartEngine();
                        break;
                    case 3:
                        AutoPark();
                        break;
                    case 4:
                        Suspension();
                        break;
                    case 5:
                        Repair();
                        break;

                }
            }

        }
        public override void StartEngine() //Starts the Engine sound override
        {
            if (VehicleWorking == false)
            {
                Console.WriteLine("Din bil funkar inte.");
            }
            else
            {
                Console.WriteLine($"Din {Brand} {Model} startade");
                Console.WriteLine("VROOM VROOM!");
            }
        }

        public void AutoPark() //Starts the Autopark function (Which I hope it has)
        {
            if (VehicleWorking)
            {
                Console.WriteLine("Din auto parkering startar.");
                int autoPark = rnd.Next(1, 10);
                if (autoPark! < 6)
                {
                    int option = rnd.Next(1, 4);
                    if (option == 1)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Autoparkeringen failade och du krockade med en stolpe");
                        VehicleWorking = false;
                        Console.ResetColor();
                    }
                    else if (option == 2)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Autoparkeringen failade och du krockade med en bil bakom dig, det här blir dyrt...");
                        VehicleWorking = false;
                        Console.ResetColor();
                    }
                    else if (option == 3)
                    {
                        Console.WriteLine("Autoparkeringen failade och du körde på en kant, ingen stor fara.");
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Snygg parkering!");
                    Console.ResetColor();
                }

            }
            else
            {
                Console.WriteLine("Din bil funkar inte.");
            }
        }
        public void Suspension() //Choose what suspension level you want, doesn't matter that much.
        {
            Console.WriteLine("Vilket läge vill du ha?\n" +
                "1. Comfort\n" +
                "2. Sport\n" +
                "3. Off-road");
            if (int.TryParse(Console.ReadLine(), out int choice)){
                switch (choice)
                {
                    case 1:
                        SuspensionMode = "Comfort";
                        break;
                    case 2:
                        SuspensionMode = "Sport";
                        break;
                    case 3:
                        SuspensionMode = "Off-Road";
                        break;
                }
                Console.WriteLine($"Läget är nu: {SuspensionMode}");

            }
        }

    }
}
