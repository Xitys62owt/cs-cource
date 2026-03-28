using System;

namespace CarsFactoryApp
{
    public enum CarType
    {
        Lada,
        Volga,
        Zaporozhec,
        T34,
        EMoskvich
    }

    public interface ICar
    {
        string Brand { get; }
        int Seats { get; }
        string GetDescription();
    }

    public interface IElectric
    {
        int BatteryCapacity { get; }
    }

    public interface IGas
    {
        string FuelType { get; }
    }

    public interface IAutomatical
    {
        int GearCount { get; }
    }

    public interface IManual
    {
        int GearCount { get; }
    }

    public abstract class ACar : ICar
    {
        public string Brand { get; protected set; }
        public int Seats { get; protected set; }
        public bool HasGlonass { get; protected set; }
        public int PatriotismLevel { get; protected set; }
        public bool WorksWithWhiteLists { get; protected set; }

        protected ACar(
            string brand,
            int seats,
            bool hasGlonass,
            int patriotismLevel,
            bool worksWithWhiteLists)
        {
            Brand = brand;
            Seats = seats;
            HasGlonass = hasGlonass;
            PatriotismLevel = patriotismLevel;
            WorksWithWhiteLists = worksWithWhiteLists;
        }

        protected string GetGlonassDescription()
        {
            return HasGlonass ? "с ГЛОНАСС" : "без ГЛОНАСС";
        }

        protected string GetPatriotismDescription()
        {
            return $"уровень патриотизма: {PatriotismLevel}/10";
        }

        protected string GetWhiteListDescription()
        {
            return WorksWithWhiteLists
                ? "работает с белыми списками"
                : "не работает с белыми списками";
        }

        public abstract string GetDescription();
    }

    public abstract class ElectricAutomaticCar : ACar, IElectric, IAutomatical
    {
        public int BatteryCapacity { get; protected set; }
        public int GearCount { get; protected set; }

        protected ElectricAutomaticCar(
            string brand,
            int seats,
            bool hasGlonass,
            int patriotismLevel,
            bool worksWithWhiteLists,
            int batteryCapacity,
            int gearCount)
            : base(brand, seats, hasGlonass, patriotismLevel, worksWithWhiteLists)
        {
            BatteryCapacity = batteryCapacity;
            GearCount = gearCount;
        }

        public override string GetDescription()
        {
            return $"{Brand}: электромобиль с автоматической коробкой передач, " +
                   $"{Seats} местами, {GetGlonassDescription()}, {GetPatriotismDescription()}, " +
                   $"{GetWhiteListDescription()}, емкость батареи — {BatteryCapacity} квт/ч";
        }
    }

    public abstract class GasCar : ACar, IGas
    {
        public string FuelType { get; protected set; }

        protected GasCar(
            string brand,
            int seats,
            bool hasGlonass,
            int patriotismLevel,
            bool worksWithWhiteLists,
            string fuelType)
            : base(brand, seats, hasGlonass, patriotismLevel, worksWithWhiteLists)
        {
            FuelType = fuelType;
        }
    }

    public abstract class GasAutomaticCar : GasCar, IAutomatical
    {
        public int GearCount { get; protected set; }

        protected GasAutomaticCar(
            string brand,
            int seats,
            bool hasGlonass,
            int patriotismLevel,
            bool worksWithWhiteLists,
            string fuelType,
            int gearCount)
            : base(brand, seats, hasGlonass, patriotismLevel, worksWithWhiteLists, fuelType)
        {
            GearCount = gearCount;
        }

        public override string GetDescription()
        {
            return $"{Brand}: автомобиль с двигателем на {FuelType}, автоматической коробкой передач, " +
                   $"{Seats} местами, {GetGlonassDescription()}, {GetPatriotismDescription()}, " +
                   $"{GetWhiteListDescription()}";
        }
    }

    public abstract class GasManualCar : GasCar, IManual
    {
        public int GearCount { get; protected set; }

        protected GasManualCar(
            string brand,
            int seats,
            bool hasGlonass,
            int patriotismLevel,
            bool worksWithWhiteLists,
            string fuelType,
            int gearCount)
            : base(brand, seats, hasGlonass, patriotismLevel, worksWithWhiteLists, fuelType)
        {
            GearCount = gearCount;
        }

        public override string GetDescription()
        {
            return $"{Brand}: автомобиль с двигателем на {FuelType}, механической коробкой передач, " +
                   $"{Seats} местами, {GetGlonassDescription()}, {GetPatriotismDescription()}, " +
                   $"{GetWhiteListDescription()}";
        }
    }

    public class Lada : GasManualCar
    {
        public Lada() : base(
            brand: "Лада",
            seats: 5,
            hasGlonass: true,
            patriotismLevel: 8,
            worksWithWhiteLists: true,
            fuelType: "бензине",
            gearCount: 5)
        {
        }
    }

    public class Volga : GasAutomaticCar
    {
        public Volga() : base(
            brand: "Волга",
            seats: 5,
            hasGlonass: false,
            patriotismLevel: 9,
            worksWithWhiteLists: true,
            fuelType: "бензине",
            gearCount: 4)
        {
        }
    }

    public class Zaporozhec : GasManualCar
    {
        public Zaporozhec() : base(
            brand: "Запорожец",
            seats: 4,
            hasGlonass: false,
            patriotismLevel: 7,
            worksWithWhiteLists: false,
            fuelType: "бензине",
            gearCount: 4)
        {
        }
    }

    public class T34 : GasManualCar
    {
        public T34() : base(
            brand: "Т-34",
            seats: 4,
            hasGlonass: false,
            patriotismLevel: 10,
            worksWithWhiteLists: true,
            fuelType: "дизеле",
            gearCount: 5)
        {
        }
    }

    public class EMoskvich : ElectricAutomaticCar
    {
        public EMoskvich() : base(
            brand: "Е-Москвич",
            seats: 5,
            hasGlonass: true,
            patriotismLevel: 6,
            worksWithWhiteLists: true,
            batteryCapacity: 65,
            gearCount: 1)
        {
        }
    }

    public static class CarFactory
    {
        public static ICar CreateCar(CarType carType)
        {
            return carType switch
            {
                CarType.Lada => new Lada(),
                CarType.Volga => new Volga(),
                CarType.Zaporozhec => new Zaporozhec(),
                CarType.T34 => new T34(),
                CarType.EMoskvich => new EMoskvich(),
                _ => throw new ArgumentException("Неизвестный тип автомобиля")
            };
        }
    }

    internal class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.Write("Введите марку автомобиля или 'готово' для остановки ввода: ");
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Пустой ввод, попробуйте снова");
                    Console.WriteLine();
                    continue;
                }

                if (input.Equals("готово", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Завершение программы");
                    break;
                }

                if (TryParseCarType(input, out CarType carType))
                {
                    ICar car = CarFactory.CreateCar(carType);
                    Console.WriteLine(car.GetDescription());
                }
                else
                {
                    Console.WriteLine("Такая марка не поддерживается");
                    Console.WriteLine("Доступны: Лада, Волга, Запорожец, Т-34, Е-Москвич");
                }

                Console.WriteLine();
            }
        }

        static bool TryParseCarType(string input, out CarType carType)
        {
            string normalized = input.Trim().ToLower();

            switch (normalized)
            {
                case "лада":
                    carType = CarType.Lada;
                    return true;

                case "волга":
                    carType = CarType.Volga;
                    return true;

                case "запорожец":
                    carType = CarType.Zaporozhec;
                    return true;

                case "т34":
                case "т-34":
                    carType = CarType.T34;
                    return true;

                case "е-москвич":
                case "емосквич":
                    carType = CarType.EMoskvich;
                    return true;

                default:
                    carType = default;
                    return false;
            }
        }
    }
}