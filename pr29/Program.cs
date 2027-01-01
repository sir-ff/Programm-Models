using System;

class Program
{
    static int passed = 0;
    static int total = 0;

    static void Main()
    {
        Console.WriteLine("ОСНОВНОЙ НАБОР ТЕСТОВ (17 проверок)");

        TestInt("3 кг, обычная", CalcDelivery(3, false), 250);
        TestInt("3 кг, срочная", CalcDelivery(3, true), 500);
        TestInt("7 кг, обычная", CalcDelivery(7, false), 350);
        TestInt("7 кг, срочная", CalcDelivery(7, true), 700);
        TestInt("25 кг, обычная", CalcDelivery(25, false), 570);
        TestInt("25 кг, срочная", CalcDelivery(25, true), 1140);
        TestInt("Отрицательный вес (-3 кг)", CalcDelivery(-3, false), -1);

        TestStr("Пароль короче 8 символов", CheckPassword("a1b2c"), "Короткий пароль");
        TestStr("Пароль без цифр", CheckPassword("abcdefgh"), "Нет цифры");
        TestStr("Пароль без заглавной буквы", CheckPassword("a1b2c3d4"), "Нет заглавной буквы");
        TestStr("Валидный пароль с заглавной в середине", CheckPassword("a1b2cD3f"), "OK");

        TestStr("Балл меньше нуля (-5)", Grade(-5), "Ошибка");
        TestStr("Оценка 2 (30 баллов)", Grade(30), "2");
        TestStr("Оценка 3 (60 баллов)", Grade(60), "3");
        TestStr("Оценка 4 (75 баллов)", Grade(75), "4");
        TestStr("Оценка 5 (90 баллов)", Grade(90), "5");
        TestStr("Граничное значение 85 баллов (оценка 5)", Grade(85), "5");

        Console.WriteLine("ИТОГО: " + passed + " из " + total + " тестов пройдено\n");

        RunBoundaryTests();
    }

    static int CalcDelivery(int weight, bool urgent)
    {
        if (weight <= 0) return -1;

        int price;
        if (weight <= 5) price = 250;
        else if (weight <= 20) price = 350;
        else price = 600 * 95 / 100;

        return urgent ? price * 2 : price;
    }

    static string CheckPassword(string password)
    {
        if (password.Length < 8)
            return "Короткий пароль";

        bool hasDigit = false;
        for (int i = 0; i < password.Length; i++)
        {
            if (char.IsDigit(password[i])) { hasDigit = true; break; }
        }
        if (!hasDigit) return "Нет цифры";

        bool hasUpper = false;
        for (int i = 0; i < password.Length; i++)
        {
            if (char.IsUpper(password[i])) { hasUpper = true; break; }
        }
        if (!hasUpper) return "Нет заглавной буквы";

        return "OK";
    }

    static string Grade(int score)
    {
        if (score < 0 || score > 100) return "Ошибка";
        if (score >= 85) return "5";
        if (score >= 70) return "4";
        if (score >= 50) return "3";
        return "2";
    }

    static void TestInt(string name, int got, int expected)
    {
        total++;
        if (got == expected)
        {
            passed++;
            Console.WriteLine("OK     " + name);
        }
        else
            Console.WriteLine("ПРОВАЛ " + name + ": ожидалось " + expected + ", получено " + got);
    }

    static void TestStr(string name, string got, string expected)
    {
        total++;
        if (got == expected)
        {
            passed++;
            Console.WriteLine("OK     " + name);
        }
        else
            Console.WriteLine("ПРОВАЛ " + name + ": ожидалось \"" + expected + "\", получено \"" + got + "\"");
    }

    static void RunBoundaryTests()
    {
        passed = 0;
        total = 0;

        Console.WriteLine("ДОПОЛНИТЕЛЬНЫЕ ТЕСТЫ НА ГРАНИЦАХ (Задание 3*)");

        TestInt("Граница веса: 0 кг", CalcDelivery(0, false), -1);
        TestInt("Граница веса: 5 кг (первый тариф)", CalcDelivery(5, false), 250);
        TestInt("Граница веса: 6 кг (второй тариф)", CalcDelivery(6, false), 350);
        TestInt("Граница веса: 20 кг (второй тариф)", CalcDelivery(20, false), 350);
        TestInt("Граница веса: 21 кг (третий тариф со скидкой)", CalcDelivery(21, false), 570);

        TestStr("Граница балла: 49 (оценка 2)", Grade(49), "2");
        TestStr("Граница балла: 50 (оценка 3)", Grade(50), "3");
        TestStr("Граница балла: 69 (оценка 3)", Grade(69), "3");
        TestStr("Граница балла: 70 (оценка 4)", Grade(70), "4");
        TestStr("Граница балла: 84 (оценка 4)", Grade(84), "4");
        TestStr("Граница балла: 85 (оценка 5)", Grade(85), "5");
        TestStr("Граница балла: 100 (оценка 5)", Grade(100), "5");
        TestStr("Граница балла: 101 (ошибка)", Grade(101), "Ошибка");

        TestStr("Граница пароля: 7 символов", CheckPassword("a1b2c3d"), "Короткий пароль");
        TestStr("Граница пароля: 8 символов без заглавной", CheckPassword("a1b2c3d4"), "Нет заглавной буквы");

        Console.WriteLine("ИТОГО ПО ГРАНИЦАМ: " + passed + " из " + total + " тестов пройдено");
    }
}
