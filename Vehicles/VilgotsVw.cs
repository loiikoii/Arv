using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Arv1.Vehicles
{
    internal class VilgotsVw : Vehicle
    {

        //public int Brakes { get; set; }
        public VilgotsVw(int _MaxSpeed, int _NumberOfWheels, int _Miles, int _Year, string _Brand, string _Model, bool _VehicleWorking, int _Brakes)
        : base(_MaxSpeed, _NumberOfWheels, _Miles, _Year, _Brand, _Model, _VehicleWorking)
        {
            Brakes = _Brakes;
        }
        public void choice()
        {
            int menuChoice = 0;
            Console.WriteLine($"Vad vill du göra med din {Brand}?\n" +
                $"1. Visa info\n" +
                $"2. Starta bilen\n" +
                $"3. Checka bromsarna\n" +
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
                        SpecialAddition();
                        break;
                    case 4:
                        Repair();
                        break;
                }
            }

        }
        public override void StartEngine() //Starts enginesound override
        {
            Console.WriteLine($"Din {Brand} {Model} startade");
            Console.WriteLine("Brum");
        }
        
        public void SpecialAddition() //Checks the brake durability left.
        {
            int brake = rnd.Next(1, Brakes);
            Console.WriteLine($"Dina bromsar är på {brake}%");
            if (brake! < 35)
            {
                Console.WriteLine("Nu måste du byta dina bromsar igen :(");
            }
            Brakes = brake;
        }
    }
}
