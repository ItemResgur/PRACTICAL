using System;
using System.Collections.Generic;

namespace TransportSystem
{
    public interface IDrivable { void Drive(); }
    public interface IFuelable { void Refuel(); }
    public interface IMaintainable { void Service(); }
    public interface ICargo { void LoadCargo(double weight); }
    public interface IPassenger { void BoardPassenger(int count); }

    public abstract class Vehicle
    {
        private string model;
        private string brand;

        public Vehicle(string b, string m)
        {
            brand = b;
            model = m;
        }

        public string GetName()
        {
            return brand + " " + model;
        }

        public abstract void ShowInfo();
    }

    public class Truck : Vehicle, IDrivable, IFuelable, ICargo
    {
        public Truck(string b, string m) : base(b, m) { }

        public void Drive() { Console.WriteLine(GetName() + " едет по трассе с грузом."); }
        public void Refuel() { Console.WriteLine("Грузовик " + GetName() + " заправляется дизелем."); }
        public void LoadCargo(double weight) { Console.WriteLine("В кузов загрузили " + weight + " тонн."); }

        public override void ShowInfo()
        {
            Console.WriteLine("Это тяжелый грузовик: " + GetName());
        }
    }

    public class Bus : Vehicle, IDrivable, IFuelable, IMaintainable, IPassenger
    {
        public Bus(string b, string m) : base(b, m) { }

        public void Drive() { Console.WriteLine(GetName() + " везет людей по городу."); }
        public void Refuel() { Console.WriteLine("Автобус " + GetName() + " заправляется на АГЗС."); }
        public void Service() { Console.WriteLine("Проверка салона и двигателя у " + GetName()); }
        public void BoardPassenger(int count) { Console.WriteLine("В салон зашло " + count + " человек."); }

        public override void ShowInfo()
        {
            Console.WriteLine("Это городской автобус: " + GetName());
        }
    }

    public class Plane : Vehicle, IFuelable, IMaintainable, ICargo, IPassenger
    {
        public Plane(string b, string m) : base(b, m) { }

        public void Refuel() { Console.WriteLine("Самолет " + GetName() + " заправляется керосином."); }
        public void Service() { Console.WriteLine("Проверка шасси и систем самолета " + GetName()); }
        public void LoadCargo(double weight) { Console.WriteLine("В багажный отсек погрузили " + weight + " тонн."); }
        public void BoardPassenger(int count) { Console.WriteLine("На борт поднялось " + count + " пассажиров."); }

        public override void ShowInfo()
        {
            Console.WriteLine("Это самолет: " + GetName());
        }
    }

    class Program
    {
        static void Main()
        {
            List<Vehicle> list = new List<Vehicle>();
            
            list.Add(new Truck("Камаз", "Мастер"));
            list.Add(new Bus("ПАЗ", "3205"));
            list.Add(new Plane("МС-21", "310"));

            Console.WriteLine("Отчет по транспорту:");
            Console.WriteLine();

            foreach (Vehicle v in list)
            {
                v.ShowInfo();

                if (v is IDrivable) 
                {
                    ((IDrivable)v).Drive();
                }
                
                if (v is IFuelable)
                {
                    ((IFuelable)v).Refuel();
                }

                if (v is IMaintainable)
                {
                    ((IMaintainable)v).Service();
                }

                if (v is ICargo)
                {
                    ((ICargo)v).LoadCargo(5.5);
                }

                if (v is IPassenger)
                {
                    ((IPassenger)v).BoardPassenger(15);
                }

                Console.WriteLine("--------------------------------");
            }

            Console.ReadLine();
        }
    }
}