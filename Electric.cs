using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arv1
{
    internal class Electric : Vehicle
    {
        public int BatteryCharge { get; set; }
        public Electric(int _MaxSpeed, int _NumberOfWheels, int _Miles, int _Year, string _Brand, string _Model, bool _VehicleWorking, int _BatteryCharge)
        : base(_MaxSpeed, _NumberOfWheels, _Miles, _Year, _Brand, _Model, _VehicleWorking)
        {
            BatteryCharge = _BatteryCharge;
        }
        public void Refuel() 
        {
            Console.WriteLine("*Folk kollade konstigt på dig när du försökte hälla bensin i din elbil*");
        }
        public void Recharge() //Recharges the battery to 100%
        {
            Console.WriteLine("Nu är sladden i, nu måste man bara vänta i en evighet.");
            Spinner("Charging", 16, 80);

        }
        public void BatteryLevel() //Prints Battery level
        {

            Console.WriteLine($"Du har {BatteryCharge}% Kvar");
        }

        public void Spinner(string prefix, int spins = 12, int delayMs = 100) //Random false loading
        {
            char[] spin = new char[] { '|', '/', '-', '\\' };
            for (int i = 0; i < spins; i++)
            {
                Console.Write($"\r{prefix} {spin[i % spin.Length]}");
                Thread.Sleep(delayMs);
            }
            Console.WriteLine();
            Console.WriteLine("Klar! Din bil är nu på 100%");
            BatteryCharge = 100;
        }
    }
}
