using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arv1.Vehicles
{
    internal class Porsche : Vehicle
    {
        public int Fines { get; set; }


        public Porsche(int _MaxSpeed, int _NumberOfWheels, int _Miles, int _Year, string _Brand, string _Model, bool _VehicleWorking, int _Fines)
            : base(_MaxSpeed, _NumberOfWheels, _Miles, _Year, _Brand, _Model, _VehicleWorking)
        {
            Fines = _Fines;
        }
        public void choice()
        {
            int menuChoice = 0;
            Console.WriteLine($"Vad vill du göra med din {Brand}?\n" +
                $"1. Visa info\n" +
                $"2. Starta bilen\n" +
                $"3. Testa sportläget\n" +
                $"4. Laga bilen");
            if (int.TryParse(Console.ReadLine(), out menuChoice))
            {
                switch (menuChoice)
                {
                    case 1:
                        PrintCar();
                        Console.Write($", Totalt i böter: {Fines}kr");
                        break;
                    case 2:
                        StartEngine();
                        break;
                    case 3:
                        SportMode();
                        break;
                    case 4:
                        Repair();
                        break;
                }
            }
        }
        public override void StartEngine()
        {
            Console.WriteLine("Din Porsche startade");
            Console.WriteLine("VROOOOOM");
        }
        public void SportMode()
        {
            int speed = rnd.Next(120, MaxSpeed);
            int outcome = rnd.Next(1, 10);
            if (outcome > 5)
            {
                Console.WriteLine($"Du kom upp i {speed} innan polisen kom ikapp");
                Console.WriteLine("Du fick 2000kr böter");
                Fines = Fines + 2000;
            }
            else
            {
                Console.WriteLine($"Du kom lätt upp i {speed} utan konsekvenser");
            }
        }
    }
}
