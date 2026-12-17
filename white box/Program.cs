using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("CalcDelivery");
        string[] dNames   = {
            "вес -3, обычная", "вес 0, обычная", "вес 1, обычная",
            "вес 5, обычная", "вес 6, обычная", "вес 20, обычная",
            "вес 21, обычная", "вес 3, срочная"
        };
        int[]    dWeights = { -3, 0, 1, 5, 6, 20, 21, 3 };
        bool[]   dExpress = { false, false, false, false, false, false, false, true };
        int[]    dExpect  = { -1, -1, 200, 200, 300, 300, 550, 400 };

        for (int i = 0; i < dNames.Length; i++)
            Check(dNames[i], CalcDelivery(dWeights[i], dExpress[i]), dExpect[i]);

        Console.WriteLine("\nCheckPassword");
        string[] pNames  = {
            "длина 7", "длина 8, нет заглавной", "длина 8, нет цифры",
            "заглавная в начале", "заглавная в середине"
        };
        string[] pInputs = { "Abc1234", "abcdefg1", "Abcdefgh", "Abcdefg1", "abcdefG1" };
        string[] pExpect = { "Короткий пароль", "Нет заглавной буквы", "Нет цифры", "OK", "OK" };

        for (int i = 0; i < pNames.Length; i++)
            CheckStr(pNames[i], CheckPassword(pInputs[i]), pExpect[i]);

        Console.WriteLine("\nGrade");
        string[] gNames  = {
            "балл -1", "балл 0", "балл 49", "балл 50", "балл 69",
            "балл 70", "балл 84", "балл 85 (граница)", "балл 86",
            "балл 100", "балл 101"
        };
        int[]    gScores = { -1, 0, 49, 50, 69, 70, 84, 85, 86, 100, 101 };
        string[] gExpect = { "Ошибка", "2", "2", "3", "3", "4", "4", "5", "5", "5", "Ошибка" };

        for (int i = 0; i < gNames.Length; i++)
            CheckStr(gNames[i], Grade(gScores[i]), gExpect[i]);
    }

    static void Check(string name, int got, int expected)
    {
        if (got == expected)
            Console.WriteLine(name + ": OK");
        else
            Console.WriteLine(name + ": РАСХОЖДЕНИЕ, ожидалось " + expected + ", получено " + got);
    }

    static void CheckStr(string name, string got, string expected)
    {
        if (got == expected)
            Console.WriteLine(name + ": OK");
        else
            Console.WriteLine(name + ": РАСХОЖДЕНИЕ, ожидалось \"" + expected + "\", получено \"" + got + "\"");
    }

    static int CalcDelivery(int weightKg, bool express)
    {
        int price = 200;
        if (weightKg > 5) price = price + 100;
        if (weightKg > 20) price = price + 250;
        if (express) price = price * 2;
        return price;
    }

    static string CheckPassword(string password)
    {
        if (password.Length < 8) return "Короткий пароль";
        bool hasDigit = false;
        for (int i = 0; i < password.Length; i++)
            if (char.IsDigit(password[i])) hasDigit = true;
        if (!hasDigit) return "Нет цифры";

        if (char.IsUpper(password[0])) return "OK";
        return "Нет заглавной буквы";
    }

    static string Grade(int score)
    {
        if (score < 0 || score > 100) return "Ошибка";

        if (score > 85) return "5";
        if (score >= 70) return "4";
        if (score >= 50) return "3";
        return "2";
    }
}
