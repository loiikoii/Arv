using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arv1.Vehicles
{
    internal class Reliant : Vehicle
    {
        public int SuccessfulCurves { get; set; }
        public Reliant(int _MaxSpeed, int _NumberOfWheels, int _Miles, int _Year, string _Brand, string _Model, bool _VehicleWorking, int _SuccessfulCurves)
        : base(_MaxSpeed, _NumberOfWheels, _Miles, _Year, _Brand, _Model, _VehicleWorking)
        {
            SuccessfulCurves = _SuccessfulCurves;

        }
        public void choice() 
        {
            int menuChoice = 0;
            Console.WriteLine($"Vad vill du göra med din {Brand}?\n" +
                $"1. Visa info\n" +
                $"2. Starta bilen\n" +
                $"3. Utmana en kurva\n" +
                $"4. Laga bilen");
            if (int.TryParse(Console.ReadLine(), out menuChoice))
            {
                switch (menuChoice)
                {
                    case 1:
                        PrintCar();
                        break;
                    case 2:
                        StartEngine();
                        break;
                    case 3:
                        Curve();
                        break;
                    case 4:
                        Repair();
                        break;
                }
            }

        }
       public override void StartEngine() //Starts enginesound override
        {
            if (VehicleWorking == false)
            {
                Console.WriteLine("Din bil funkar inte, ");
            }
            else
            {
                Console.WriteLine($"Din {Brand} {Model} startade");
                Console.WriteLine("Brrrrrrr!");
            }

        }
        public void Curve() //It's challenging taking a curve in a 3-wheeled car
        {
            Random rnd = new Random();
            int curve = rnd.Next(1, 4);
            if (curve < 2)
            {
                Console.WriteLine("Din bil välte, varför skaffade du dig en trehjult bil?");
            }
            else
            {
                Console.WriteLine("Funka perfekt!");
                SuccessfulCurves++;
            }
            Console.WriteLine($"Din {Brand} Har klarat {SuccessfulCurves} antal snava kurvor");
        }
    }
}
