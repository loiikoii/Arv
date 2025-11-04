using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arv1.Vehicles
{
    internal class Tesla : Electric
    {
        public bool Autopilot { get; set; }
        public Tesla (int _MaxSpeed, int _NumberOfWheels, int _Miles, int _Year, string _Brand, string _Model, bool _VehicleWorking, int _BatteryCharge, bool _Autopilot)
        : base(_MaxSpeed, _NumberOfWheels, _Miles, _Year, _Brand, _Model, _VehicleWorking, _BatteryCharge)
        {
            Autopilot = _Autopilot;
        }
        
        public void choice()
        {
            int drain = rnd.Next(0, BatteryCharge + 5);
            int menuChoice = 0;
            Console.WriteLine($"Vad vill du göra med din {Brand}?\n" +
                $"1. Visa info\n" +
                $"2. Starta bilen\n" +
                $"3. Kolla batteriet\n" +
                $"4. Sätt igång/stäng av autopilot\n" +
                $"5. Tanka\n" +
                $"6. Ladda\n" +
                $"7. Laga bilen");
            if (int.TryParse(Console.ReadLine(), out menuChoice))
            {
                switch (menuChoice)
                {
                    case 1:
                        PrintCar();
                        Console.Write($", {BatteryCharge}% Kvar, Autopilot: {Autopilot}");
                        break;
                    case 2:
                        StartEngine();
                        BatteryCharge = BatteryCharge - drain;
                        if (drain > 40)
                        {
                            Console.WriteLine("Där drogs väldigt mycket på väldigt lite tid... du borde skaffat en vanlig bil istället...");
                        }
                        if (BatteryCharge <= 0)
                        {
                            Console.WriteLine("Din bil är urladdad.");
                            BatteryCharge = 0;
                            VehicleWorking = false;
                        }
                        break;
                    case 3:
                        BatteryLevel();
                        break;
                    case 4:
                        AutopilotToggle();
                        break;
                    case 5:
                        Refuel();
                        break;
                    case 6:
                        Recharge();
                        break;
                    case 7:
                        Repair();
                        break;

                }
            }

        }
        public override void StartEngine() //Starts "Engine sound" override
        {
            if (BatteryCharge != 0) //if the car is charged then start this
            {
            Console.WriteLine("Din tesla startade och du tog en liten runda.\n" +
                "Zzzzt");
            }
            else //Otherwise this
            {
                Console.WriteLine($"Bilen ville inte starta, {BatteryCharge}% av batteriet är kvar");
            }
        }
       public void AutopilotToggle() //Starts/turns off the autopilot.
        {
            if (Autopilot == true)
            {
                Console.WriteLine("Autopilot är nu av");
                Autopilot = false;
            }
            else
            {
                Console.WriteLine("Autopilot är nu på");
                Autopilot = true;
            }
        }

    }
}
