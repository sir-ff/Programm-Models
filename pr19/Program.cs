using System;

namespace RentalRates
{
    public delegate int Fare(Trip t);

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1. Две версии одной поездки");
            Trip trip = new Trip(25, 4);

            Trip draft = trip;
            draft.Minutes = 40;

            Console.WriteLine($"Исходная: {trip.Minutes} {trip.Km}");
            Console.WriteLine($"Черновик: {draft.Minutes} {draft.Km}\n");

            Console.WriteLine("2. Передача по значению");
            Trip extendedTrip = Extend(trip, 15);
            Console.WriteLine($"После Extend(+15): {extendedTrip.Minutes} {extendedTrip.Km}");
            Console.WriteLine($"Исходная осталась: {trip.Minutes} {trip.Km}\n");

            Console.WriteLine("3. Два тарифа");
            Fare fareCalc = ByTime;
            Console.WriteLine($"Первая поездка (по времени): {fareCalc(trip)} руб.");
            fareCalc = ByDistance;
            Console.WriteLine($"Первая поездка (по пути): {fareCalc(trip)} руб.\n");

            Trip[] trips = new Trip[]
            {
                new Trip(25, 4),
                new Trip(10, 8),
                new Trip(20, 3),
                new Trip(30, 0)
            };

            Console.WriteLine("Минуты\tКилометры\tПо времени\tПо пути\t\tПримечание");
            foreach (Trip item in trips)
            {
                int timeCost = ByTime(item);
                int distCost = ByDistance(item);
                string note = (timeCost == distCost) ? "Одинаково" : "";

                Console.WriteLine($"{item.Minutes}\t{item.Km}\t\t{timeCost}\t\t{distCost}\t\t{note}");
            }
            Console.WriteLine();

            Console.WriteLine("4. Выбор предложения");
            int sum1 = 0;
            int sum2 = 0;
            int sumFixedCompare = 0;

            foreach (Trip item in trips)
            {
                sum1 += Best(item, ByTime, ByDistance);
                sum2 += Best(item, ByDistance, ByTime);
                sumFixedCompare += Best(item, ByTime, Fixed);
            }

            Console.WriteLine($"Сумма лучших цен (ByTime, ByDistance): {sum1}");
            Console.WriteLine($"Сумма лучших цен (ByDistance, ByTime): {sum2}");
            Console.WriteLine($"Сумма лучших цен (ByTime, Fixed): {sumFixedCompare}\n");

            Console.WriteLine("5. Два получателя");
            Trip currentTrip = new Trip(25, 4);
            int bestPrice = Best(currentTrip, ByTime, ByDistance);

            Action<string>? notify = Manager;
            notify += Log;

            notify?.Invoke($"К оплате {bestPrice}");

            notify -= Log;
            notify?.Invoke("Оплачено");
        }

        static Trip Extend(Trip t, int minutes)
        {
            t.Minutes += minutes;
            return t;
        }

        static int ByTime(Trip t) => t.Minutes * 4;

        static int ByDistance(Trip t) => 50 + t.Km * 10;

        static int Fixed(Trip t) => 75;

        static int Best(Trip t, Fare first, Fare second)
        {
            int price1 = first(t);
            int price2 = second(t);
            return price1 < price2 ? price1 : price2;
        }

        static void Manager(string message) => Console.WriteLine($"Менеджер | {message}");

        static void Log(string message) => Console.WriteLine($"Журнал | {message}");
    }
}
