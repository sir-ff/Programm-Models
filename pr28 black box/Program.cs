using System;

class Program
{
    static int passed = 0;
    static int failed = 0;

    static void Main()
    {
        Console.WriteLine("=== ПЕРВАЯ И ВТОРАЯ ПАРЫ: CalcDelivery, Grade, CheckPassword ===\n");

        Check("CalcDelivery [Класс <= 0]: (-3, false)", CalcDelivery(-3, false), -1);
        Check("CalcDelivery [Класс 1-5, обычная]: (3, false)", CalcDelivery(3, false), 250);
        Check("CalcDelivery [Класс 1-5, срочная]: (3, true)", CalcDelivery(3, true), 500);
        Check("CalcDelivery [Класс 6-20, обычная]: (12, false)", CalcDelivery(12, false), 350);
        Check("CalcDelivery [Класс 6-20, срочная]: (12, true)", CalcDelivery(12, true), 700);
        Check("CalcDelivery [Класс > 20, обычная]: (25, false)", CalcDelivery(25, false), 570);
        Check("CalcDelivery [Класс > 20, срочная]: (25, true)", CalcDelivery(25, true), 1140);

        Check("CalcDelivery [Граница 0 - 1]: (-1, false)", CalcDelivery(-1, false), -1);
        Check("CalcDelivery [Граница 0]: (0, false)", CalcDelivery(0, false), -1);
        Check("CalcDelivery [Граница 0 + 1]: (1, false)", CalcDelivery(1, false), 250);

        Check("CalcDelivery [Граница 5 - 1]: (4, false)", CalcDelivery(4, false), 250);
        Check("CalcDelivery [Граница 5]: (5, false)", CalcDelivery(5, false), 250);
        Check("CalcDelivery [Граница 5 + 1]: (6, false)", CalcDelivery(6, false), 350);

        Check("CalcDelivery [Граница 20 - 1]: (19, false)", CalcDelivery(19, false), 350);
        Check("CalcDelivery [Граница 20]: (20, false)", CalcDelivery(20, false), 350);
        Check("CalcDelivery [Граница 20 + 1]: (21, false)", CalcDelivery(21, false), 570);

        CheckStr("Grade [Класс < 0]: -10", Grade(-10), "Ошибка");
        CheckStr("Grade [Класс 0-49]: 25", Grade(25), "2");
        CheckStr("Grade [Класс 50-69]: 60", Grade(60), "3");
        CheckStr("Grade [Класс 70-84]: 77", Grade(77), "4");
        CheckStr("Grade [Класс 85-100]: 92", Grade(92), "5");
        CheckStr("Grade [Класс > 100]: 115", Grade(115), "Ошибка");

        CheckStr("Grade [Граница 0 - 1]: -1", Grade(-1), "Ошибка");
        CheckStr("Grade [Граница 0]: 0", Grade(0), "2");
        CheckStr("Grade [Граница 0 + 1]: 1", Grade(1), "2");

        CheckStr("Grade [Граница 50 - 1]: 49", Grade(49), "2");
        CheckStr("Grade [Граница 50]: 50", Grade(50), "3");
        CheckStr("Grade [Граница 50 + 1]: 51", Grade(51), "3");

        CheckStr("Grade [Граница 70 - 1]: 69", Grade(69), "3");
        CheckStr("Grade [Граница 70]: 70", Grade(70), "4");
        CheckStr("Grade [Граница 70 + 1]: 71", Grade(71), "4");

        CheckStr("Grade [Граница 85 - 1]: 84", Grade(84), "4");
        CheckStr("Grade [Граница 85]: 85", Grade(85), "5");
        CheckStr("Grade [Граница 85 + 1]: 86", Grade(86), "5");

        CheckStr("Grade [Граница 100 - 1]: 99", Grade(99), "5");
        CheckStr("Grade [Граница 100]: 100", Grade(100), "5");
        CheckStr("Grade [Граница 100 + 1]: 101", Grade(101), "Ошибка");

        CheckStr("CheckPassword [Класс < 8]: \"Abc12\"", CheckPassword("Abc12").ToString(), "False");
        CheckStr("CheckPassword [Класс без цифр]: \"Abcdefgh\"", CheckPassword("Abcdefgh").ToString(), "False");
        CheckStr("CheckPassword [Класс без заглавной]: \"abcdefg1\"", CheckPassword("abcdefg1").ToString(), "False");
        CheckStr("CheckPassword [Класс валидный]: \"Abcdefg1\"", CheckPassword("Abcdefg1").ToString(), "True");

        CheckStr("CheckPassword [Граница длины 7]: \"Abcdef1\"", CheckPassword("Abcdef1").ToString(), "False");
        CheckStr("CheckPassword [Граница длины 8]: \"Abcdef12\"", CheckPassword("Abcdef12").ToString(), "True");
        CheckStr("CheckPassword [Граница длины 9]: \"Abcdef123\"", CheckPassword("Abcdef123").ToString(), "True");

        CheckStr("CheckPassword [Заглавная первая]: \"Abcdef12\"", CheckPassword("Abcdef12").ToString(), "True");
        CheckStr("CheckPassword [Заглавная в середине]: \"abcDef12\"", CheckPassword("abcDef12").ToString(), "True");
        CheckStr("CheckPassword [Заглавная последняя]: \"abcdef1Z\"", CheckPassword("abcdef1Z").ToString(), "True");

        CheckStr("CheckPassword [Негатив пустая строка]: \"\"", CheckPassword("").ToString(), "False");

        try
        {
            CheckStr("CheckPassword [Негатив null]: null", CheckPassword(null).ToString(), "False");
        }
        catch (Exception ex)
        {
            failed++;
            Console.WriteLine($"[РАСХОЖДЕНИЕ] CheckPassword [Негатив null]: ожидалось \"False\", пришло исключение {ex.GetType().Name}");
        }

        Console.WriteLine("\n=== ТРЕТЬЯ ПАРА: EstimateDays (ЧЁРНЫЙ ЯЩИК ПРОТИВ РЕАЛИЗАЦИИ 'КАК ЕСТЬ') ===\n");

        Check("EstimateDays №1 [Класс < 0, обычная, граница -1]: (-1, false)", EstimateDays(-1, false), -1);
        Check("EstimateDays №2 [Класс < 0, срочная]: (-5, true)", EstimateDays(-5, true), -1);
        Check("EstimateDays №3 [Граница 0, обычная]: (0, false)", EstimateDays(0, false), 1);
        Check("EstimateDays №4 [Класс 0-100, обычная]: (50, false)", EstimateDays(50, false), 1);
        Check("EstimateDays №5 [Класс 0-100, срочная, 1->1]: (50, true)", EstimateDays(50, true), 1);
        Check("EstimateDays №6 [Граница 100, обычная]: (100, false)", EstimateDays(100, false), 1);
        Check("EstimateDays №7 [Граница 101, обычная]: (101, false)", EstimateDays(101, false), 2);
        Check("EstimateDays №8 [Граница 101, срочная]: (101, true)", EstimateDays(101, true), 1);
        Check("EstimateDays №9 [Класс 101-500, обычная]: (300, false)", EstimateDays(300, false), 2);
        Check("EstimateDays №10 [Граница 500, обычная]: (500, false)", EstimateDays(500, false), 2);
        Check("EstimateDays №11 [Граница 501, обычная]: (501, false)", EstimateDays(501, false), 4);
        Check("EstimateDays №12 [Класс 501-2000, срочная]: (1000, true)", EstimateDays(1000, true), 2);
        Check("EstimateDays №13 [Граница 2000, обычная]: (2000, false)", EstimateDays(2000, false), 4);
        Check("EstimateDays №14 [Граница 2001, обычная]: (2001, false)", EstimateDays(2001, false), 7);
        Check("EstimateDays №15 [Граница 2001, срочная, 7->4]: (2001, true)", EstimateDays(2001, true), 4);
        Check("EstimateDays №16 [Класс > 2000, срочная]: (3000, true)", EstimateDays(3000, true), 4);

        Console.WriteLine($"\nИТОГО ПРОВЕРОК: {passed + failed} | Пройдено: {passed} | Расхождений: {failed}");
    }

    static void Check(string name, int actual, int expected)
    {
        if (actual == expected)
        {
            passed++;
            Console.WriteLine($"[OK] {name}");
        }
        else
        {
            failed++;
            Console.WriteLine($"[РАСХОЖДЕНИЕ] {name} — ожидалось {expected}, пришло {actual}");
        }
    }

    static void CheckStr(string name, string actual, string expected)
    {
        if (actual == expected)
        {
            passed++;
            Console.WriteLine($"[OK] {name}");
        }
        else
        {
            failed++;
            Console.WriteLine($"[РАСХОЖДЕНИЕ] {name} — ожидалось \"{expected}\", пришло \"{actual}\"");
        }
    }

    static int CalcDelivery(int weight, bool express)
    {
        if (weight <= 0) return -1;
        int price = 250;
        if (weight > 20)
        {
            price += 100 + 250;
            price = (int)(price * 0.95);
        }
        else if (weight > 5)
        {
            price += 100;
        }
        if (express) price *= 2;
        return price;
    }

    static string Grade(int score)
    {
        if (score < 0 || score > 100) return "Ошибка";
        if (score >= 85) return "5";
        if (score >= 70) return "4";
        if (score >= 50) return "3";
        return "2";
    }

    static bool CheckPassword(string password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 8) return false;
        bool hasDigit = false;
        bool hasUpper = false;
        foreach (char c in password)
        {
            if (char.IsDigit(c)) hasDigit = true;
            if (char.IsUpper(c)) hasUpper = true;
        }
        return hasDigit && hasUpper;
    }

    static int EstimateDays(int distanceKm, bool express)
    {
        int days;
        if (distanceKm < 100) days = 1;
        else if (distanceKm <= 500) days = 2;
        else if (distanceKm < 2000) days = 4;
        else days = 7;

        if (express) days = days / 2;
        return days;
    }
}