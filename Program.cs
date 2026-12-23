class Program
{
    static int FreeInRow(char[,] plan, int row) // c - column - столбец
    {
        int count = 0;
        for (int c = 0; c < plan.GetLength(1); c++) //в одном ряду идем ко столбцам слева направо 
            if (plan[row, c] == '.')
                count++;
        return count;
    }

    static int FreeTotal(char[,] plan) // r - row - строка
    {
        int total = 0;
        for (int r = 0; r < plan.GetLength(0); r++) // используем первый метод FreeInRow чтобы посчитать количество свободных мест в каждом ряду и суммируем их
            total += FreeInRow(plan, r);
        return total;
    }

    static string FindPair(char[,] plan)
    {
        for (int r = 0; r < plan.GetLength(0); r++) // перебирает ряды сверху вниз
            for (int c = 0; c < plan.GetLength(1) - 1; c++) // внутри текущего ряда перебираем места слева направо, кроме последнего чтобы не выйти за границы массива
                if (plan[r, c] == '.' && plan[r, c + 1] == '.') // метод проверяет, есть ли два соседних свободных места в ряду
                    return $"ряд {r + 1}, места {c + 1} и {c + 2}"; // если такие места найдены, возвращаем строку с номером ряда и номерами мест, индексы + 1, так как в массиве начинается с 0
        return "нет";
    }

    static string PlanLine(char[,] plan, int row)
    {
        string line = $"{row + 1} |"; // интерполируем строку с номером ряда индекс + 1 и символом |
        for (int c = 0; c < plan.GetLength(1); c++) // перебираем все места в ряду слева направо
            line += " " + plan[row, c]; // добавляем к строке символ места с пробелом перед ним
        return line; // возвращаем переменную строки которая накопила в себе все символы ряда с пробелами между ними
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
