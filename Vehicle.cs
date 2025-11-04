using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Arv1.Vehicles;

namespace Arv1
{
    internal class Vehicle
    {
        public Random rnd = new Random();
        public int MaxSpeed { get; set; }
        public int NumberOfWheels { get; set; }
        public int Miles { get; set; }
        public int Year { get; set; }
        public int Brakes { get; set; }

        public string Brand { get; set; }
        public string Model { get; set; }
        public bool VehicleWorking { get; set; }
        public Vehicle(int _MaxSpeed, int _NumberOfWheels, int _Miles, int _Year, string _Brand, string _Model, bool _VehicleWorking)
        {
            MaxSpeed = _MaxSpeed;
            NumberOfWheels = _NumberOfWheels;
            Miles = _Miles;
            Year = _Year;
            Brand = _Brand;
            Model = _Model;
            VehicleWorking = _VehicleWorking;
        }
        public virtual void StartEngine() 
        {
            Console.WriteLine("Du försökte starta en bil dom inte finns"); 
        }

        public void PrintCar() //Prints all info about selected car
        {
            Console.Write($"Märke: {Brand}, Modell: {Model}, År: {Year}, Maxhastighet {MaxSpeed}km/h, Mil: {Miles}, Däck: {NumberOfWheels}st");
            if (VehicleWorking == false)
            {
                Console.WriteLine("Din bil funkar inte, ");
            }

        }
        public void Repair() //Repair brakes and the Mercedes' parking fails
        {
            Console.Clear();
            Brakes = 101;
            VehicleWorking = true;
            Console.WriteLine("Din bil är nu lagad");
        }
       
    }
}
