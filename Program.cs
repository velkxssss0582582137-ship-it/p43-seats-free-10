class Program
{
        static int FreeInRow(char[,] plan, int row)
    {
        int count = 0;
        for (int c = 0; c < plan.GetLength(1); c++)
            if (plan[row, c] == '.')
                count++;
        return count;
    }

    static int FreeTotal(char[,] plan)
    {
        int total = 0;
        for (int r = 0; r < plan.GetLength(0); r++)
            total += FreeInRow(plan, r);
        return total;
    }

    static string FindPair(char[,] plan)
    {
        for (int r = 0; r < plan.GetLength(0); r++)
            for (int c = 0; c < plan.GetLength(1) - 1; c++)
                if (plan[r, c] == '.' && plan[r, c + 1] == '.')
                    return $"ряд {r + 1}, места {c + 1} и {c + 2}";
        return "нет";
    }

    static string PlanLine(char[,] plan, int row)
    {
        string line = $"{row + 1} |";
        for (int c = 0; c < plan.GetLength(1); c++)
            line += " " + plan[row, c];
        return line;
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        char[,] plan = ClassRoom.Plan;

        Check("FreeInRow(ряд 1)", FreeInRow(plan, 0), 2);
        Check("FreeInRow(ряд 4)", FreeInRow(plan, 3), 4);
        Check("FreeInRow(\"XX#X\")", FreeInRow(ClassRoom.FromRows("XX#X"), 0), 0);

        Check("FreeTotal(класс)", FreeTotal(plan), 14);
        Check("FreeTotal(\"..\", \"X.\", \"#.\")", FreeTotal(ClassRoom.FromRows("..", "X.", "#.")), 4);

        Check("FindPair(класс)", FindPair(plan), "ряд 3, места 6 и 7");
        Check("FindPair(\"X..\")", FindPair(ClassRoom.FromRows("X..")), "ряд 1, места 2 и 3");
        Check("FindPair(\".#.\")", FindPair(ClassRoom.FromRows(".#.")), "нет");
        Check("FindPair(\"X.\", \".X\")", FindPair(ClassRoom.FromRows("X.", ".X")), "нет");
        Check("FindPair(\".X\", \".X\")", FindPair(ClassRoom.FromRows(".X", ".X")), "нет");

        Check("PlanLine(ряд 1)", PlanLine(plan, 0), "1 | X X . # X . X");
        Check("PlanLine(ряд 5)", PlanLine(plan, 4), "5 | . . X # X . .");

        Console.WriteLine();
        Console.WriteLine("Схема класса:");
        for (int r = 0; r < plan.GetLength(0); r++)
            Console.WriteLine($"{PlanLine(plan, r)}   свободно {FreeInRow(plan, r)}");
        Console.WriteLine($"Всего свободно: {FreeTotal(plan)}");
        Console.WriteLine($"Команде сесть вместе: {FindPair(plan)}");
    }

    static void Check(string what, int result, int expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено {result}, ожидалось {expected} - {status}");
    }

    static void Check(string what, string result, string expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено \"{result}\", ожидалось \"{expected}\" - {status}");
    }
}
