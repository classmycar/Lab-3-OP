using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Dynamic;
using System.Net;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.X86;
using System.Runtime.Serialization;
using System.Security.Cryptography;

class Program
{
    static void Ugadaika(double num)
    {
        double guess;
        int guessesLeft = 5;
        Console.WriteLine("Попробуйте отгадать ответ (с точностью до сотой). У вас " + guessesLeft + " попытки");
        while (guessesLeft > 0)
        {
            while (!double.TryParse(Console.ReadLine(), out guess))
            {
                Console.WriteLine("Неправильный ввод!");
            }
            if (num == guess)
            {
                Console.WriteLine("Вы выиграли!");
                guessesLeft = -1;
            }
            else
            {
                guessesLeft -= 1;
                Console.WriteLine("Неправильно! Осталось попыток: " + guessesLeft);
                if (guessesLeft == 0)
                {
                    Console.WriteLine("Правильным ответом было: " + num);
                }
            }
        }
    }

    static double Function5(double a, double b)
    {
        double delimoe;
        double delitel;
        double f;
        const int l = 5;
        const int p = 2;
        delimoe = Math.Log(b, l);
        a = a * 2;
        delitel = Math.Cos(a);
        delitel = Math.Sqrt(delitel);
        f = Math.Sin(delimoe / delitel);
        f = Math.Pow(f, p);
        double fRound = Math.Round(f, 2);
        return fRound;
    }

    static void NumberGuess()
    {
        Console.WriteLine("Введите значения a и b для функции f=sin^2(log5(b)/sqrt(cos(2a)))");
        double a;
        double b;
        Console.Write("Введите значение a: ");
        Console.Beep();
        while (!double.TryParse(Console.ReadLine(), out a))
        {
            Console.Write("Введено не число, попробуйте ещё раз: ");
        }
        Console.Write("Введите значение b: ");
        while (!double.TryParse(Console.ReadLine(), out b))
        {
            Console.Write("Введено не целое число: ");
        }
        while (Math.Cos(2 * a) <= 0)
        {
            Console.WriteLine("В результате вычислений получается корень отрицательного числа или деление на ноль, выберите другое a:");
            while (!double.TryParse(Console.ReadLine(), out a))
            {
                Console.Write("Введено не целое число, попробуйте ещё раз: ");
            }
        }
        while (b <= 0)
        {
            Console.WriteLine("В результате вычислений получается логаритм нуля или отрицательного числа, выберите другое b:");
            while (!double.TryParse(Console.ReadLine(), out b))
            {
                Console.Write("Введено не целое число, попробуйте ещё раз: ");
            }
        }
        double rs = Program.Function5(a, b);
        Program.Ugadaika(rs);

    }

    static void Authors()
    {
        Console.WriteLine("Сделал Ткачёв Макар Евгеньевич 2106-090301D");
        Console.WriteLine("  ######  ");
        Console.WriteLine(" #      # ");
        Console.WriteLine(" # #  # # ");
        Console.WriteLine(" #      # ");
        Console.WriteLine(" # #  # # ");
        Console.WriteLine(" #  ##  # ");
        Console.WriteLine(" #      # ");
        Console.WriteLine("  ######  ");
    }

    static int ArrayCheck()
    {
        int nArraySize = -1;
        Console.Write("Введите длину массива: ");
        while (nArraySize < 1)
        {
            while (!int.TryParse(Console.ReadLine(), out nArraySize))
            {
                Console.Write("Введено не целое число, попробуйте ещё раз: ");
            }
            if (nArraySize < 1)
            {
                Console.Write("Введено не положительное число, попробуйте ещё раз: ");
            }
        }
        return nArraySize;
    }

    static int[] MakeRandomArray(int n)
    {
        int[] defaultArray = new int[n];
        Random rn = new Random();
        for (int i = 0; i < n; i++)
        {
            defaultArray[i] = rn.Next(0, 100);
        }
        return defaultArray;
    }

    static int[] CopyArray(int[] A)
    {
        int[] B = (int[])A.Clone();
        return B;
    }

    static void PrintArray(int[] A)
    {
        if (A.Length > 10)
        {
            Console.WriteLine("Массив слишком длинный для отображения");
        }
        else
        {
            foreach (int i in A)
            {
                Console.Write($"{i} ");
            }
        }
    }

    static int[] GnomeSort(int[] A)
    {
        for (int i = 1; i < A.Length; i++)
        {
            if (i > 0)
            {
                if (A[i] < A[i - 1])
                {
                    int stored = A[i - 1];
                    A[i - 1] = A[i];
                    A[i] = stored;
                    i -= 2;
                }
            }
        }
        return A;
    }

    static int[] InsertionSort(int[] A)
    {
        for (int i = 0; i < A.Length - 1; i++)
        {
            for (int j = i + 1; j > 0; j--)
            {
                if (A[j - 1] > A[j])
                {
                    int stored = A[j - 1];
                    A[j - 1] = A[j];
                    A[j] = stored;
                }
            }
        }
        return A;
    }
    static void ArraySorting()
    {
        int nArraySize = Program.ArrayCheck();
        int[] defaultArray = Program.MakeRandomArray(nArraySize);
        int[] insertionArray = Program.CopyArray(defaultArray);
        int[] gnomeArray = Program.CopyArray(defaultArray);
        Stopwatch insertionTime = Stopwatch.StartNew();
        insertionArray = Program.InsertionSort(insertionArray);
        insertionTime.Stop();
        Stopwatch gnomeTime = Stopwatch.StartNew();
        gnomeArray = Program.GnomeSort(gnomeArray);
        gnomeTime.Stop();
        Console.Write("Массив до: ");
        Program.PrintArray(defaultArray);
        Console.Write("\nМассив после (в.): ");
        Program.PrintArray(insertionArray);
        Console.Write("\nМассив после (г.): ");
        Program.PrintArray(gnomeArray);
        Console.WriteLine($"\nВремя сортировки вставками: {insertionTime.ElapsedTicks} тиков");
        Console.WriteLine($"Время сортировки гномами: {gnomeTime.ElapsedTicks} тиков");
    }

    static void XOoutput(int[,] f)
    {
        Console.WriteLine("# A B C D E F G H I J");
        for (int i = 0; i < 10; i++)
        {
            Console.Write(i + " ");
            for (int j = 0; j < 10; j++)
            {
                switch (f[j, i])
                {
                    case 0: Console.Write("~ "); continue;
                    case 1: Console.Write("X "); continue;
                    case 2: Console.Write("O "); continue;
                }
            }
            Console.Write("\n");
        }
    }

    static int[,] XOinput(string s, int[,] f, int turn)
    {
        int[,] newF = (int[,])f.Clone();
        if (s.Length != 2)
        {
            Console.WriteLine("Ошибка ввода: неправильный формат");
            return newF;
        }
        string[] letters = ["A", "B", "C", "D", "E", "F", "G", "H", "I", "J"];
        string xS = s[0].ToString();
        string yS = s[1].ToString();
        int x; int y;
        if (!int.TryParse(yS, out y))
        {
            Console.WriteLine("Ошибка ввода: нет цифры");
            return newF;
        }
        else
        {
            if (y < 0 || y > 9)
            {
                Console.WriteLine("Ошибка ввода: цифра не в диапазоне 1-10");
                return newF;
            }
        }
        if (!letters.Contains(xS))
        {
            Console.WriteLine("Ошибка: нет буквы в диапазоне A-J");
            return newF;
        }
        else
        {
            x = letters.IndexOf(xS);
        }

        if (newF[x, y] != 0)
        {
            Console.WriteLine("Ошибка: клетка уже занята");
            return newF;
        }
        else
        {
            newF[x, y] = turn;
            return newF;
        }
    }

    static bool LineEqualityCheck(int[,] f, int x, int y, int xd, int yd)
    {
        return f[x,y] == f[x + xd,y + yd] && f[x + xd,y + yd] == f[x + xd*2,y + yd*2] && f[x + xd*2,y + yd*2] == f[x + xd*3,y + yd*3] && f[x + xd*3,y + yd*3] == f[x + xd*4,y + yd*4] && f[x,y] != 0;
    }

    static bool XOWinCondition(int[,] f)
    {
        // вертикали: ну тогда короче 0-4,1-5,2-6,3-7,4-8,5-9. сделовательно чек [0,5]
        for (int i = 0; i < 6; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                if (LineEqualityCheck(f, j, i, 0, 1))
                {
                    return true;
                }
            }

        }
        // горизонталь:
        for (int j = 0; j < 6; j++)
        {
            for (int i = 0; i < 10; i++)
            {
                if (LineEqualityCheck(f, j, i, 1, 0))
                {
                    return true;
                }
            }

        }
        // фууух а щас диагональ (-> v)
        for (int j = 0; j < 6; j++)
        {
            for (int i = 0; i < 6; i++)
            {
                if (LineEqualityCheck(f, j, i, 1, 1))
                {
                    return true;
                }
            }

        }
        // (-> ^)
        for (int j = 5; j < 10; j++)
        {
            for (int i = 0; i < 6; i++)
            {
                if (LineEqualityCheck(f, j, i, -1, 1))
                {
                    return true;
                }
            }

        }
        return false;
    }

    static bool XOMatrixCompare(int[,] a, int[,] b)
    {
        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                if (a[i, j] != b[i, j])
                {
                    return false;
                }
            }
        }
        return true;
    }

    static void XOgame()
    {
        Console.Clear();
        int[,] field = new int[10, 10];
        int player = 1;
        XOoutput(field);
        int turns = 0;
        int[,] fieldSaved = new int[10, 10];
        while (true)
        {
            if (!XOMatrixCompare(field, fieldSaved))
            {
                Console.Clear();
                XOoutput(field);
            }
            fieldSaved = (int[,])field.Clone();
            if (player == 1)
            {
                Console.WriteLine("Ход Крестиков (Пример: \"A0\")");
                field = XOinput(Console.ReadLine(), field, player);
                if (!XOMatrixCompare(field, fieldSaved))
                {
                    turns += 1;
                    if (turns >= 9)
                    {
                        if (XOWinCondition(field))
                        {
                            Console.Clear();
                            XOoutput(field);
                            Console.WriteLine("Победа за крестами!");
                            break;
                        }
                    }
                    player = 2;
                }
            }
            else
            {
                Console.WriteLine("Ход Ноликов (Пример: \"A0\")");
                field = XOinput(Console.ReadLine(), field, player);
                if (!XOMatrixCompare(field, fieldSaved))
                {
                    turns += 1;
                    if (turns >= 9)
                    {
                        if (XOWinCondition(field))
                        {
                            Console.Clear();
                            XOoutput(field);
                            Console.WriteLine("Победа за нулями!");
                            break;
                        }
                    }
                    player = 1;
                }
            }
            if (turns == 100)
            {
                Console.WriteLine("Победила дружба!");
                break;
            }
        }
    }

    static int MenuSelect()
    {
        int startInput = 1;
        ConsoleKeyInfo keyPressed = Console.ReadKey(intercept: true);
        while (keyPressed.Key != ConsoleKey.Enter)
        {
            if (startInput == 0)
            {
                startInput = 1;
            }
            if (keyPressed.Key == ConsoleKey.DownArrow)
            {
                startInput += 1;
                if (startInput > 5)
                {
                    startInput = 1;
                }
            }
            if (keyPressed.Key == ConsoleKey.UpArrow)
            {
                startInput -= 1;
                if (startInput < 1)
                {
                    startInput = 5;
                }
            }
            Console.Clear();
            Console.WriteLine("=======ВЫБЕРИ ДЕЙСТВИЕ=======");
            switch (startInput)
            {
                case 1: Console.WriteLine("> 1. ОТГАДАЙ ОТВЕТ\n  2. ОБ АВТОРЕ\n  3. СОРТИРОВКА МАССИВА\n  4. ИГРА\n  5. ВЫХОД"); break;
                case 2: Console.WriteLine("  1. ОТГАДАЙ ОТВЕТ\n> 2. ОБ АВТОРЕ\n  3. СОРТИРОВКА МАССИВА\n  4. ИГРА\n  5. ВЫХОД"); break;
                case 3: Console.WriteLine("  1. ОТГАДАЙ ОТВЕТ\n  2. ОБ АВТОРЕ\n> 3. СОРТИРОВКА МАССИВА\n  4. ИГРА\n  5. ВЫХОД"); break;
                case 4: Console.WriteLine("  1. ОТГАДАЙ ОТВЕТ\n  2. ОБ АВТОРЕ\n  3. СОРТИРОВКА МАССИВА\n> 4. ИГРА\n  5. ВЫХОД"); break;
                case 5: Console.WriteLine("  1. ОТГАДАЙ ОТВЕТ\n  2. ОБ АВТОРЕ\n  3. СОРТИРОВКА МАССИВА\n  4. ИГРА\n> 5. ВЫХОД"); break;
            }
            keyPressed = Console.ReadKey(intercept: true);
        }
        return startInput;
    }
    static bool Exit()
    {
        string exitInput = "н";
        Console.WriteLine("Вы уверены, что хотите выйти?\n> НЕТ\n  ДА");
        ConsoleKeyInfo exitKeyPressed = Console.ReadKey(intercept: true);
        while (exitKeyPressed.Key != ConsoleKey.Enter)
        {
            if (exitKeyPressed.Key == ConsoleKey.UpArrow || exitKeyPressed.Key == ConsoleKey.DownArrow && exitInput == "д")
            {
                exitInput = "н";
            }
            else if (exitKeyPressed.Key == ConsoleKey.UpArrow || exitKeyPressed.Key == ConsoleKey.DownArrow && exitInput == "н")
            {
                exitInput = "д";
            }
            Console.Clear();
            switch (exitInput)
            {
                case "д": Console.WriteLine("Вы уверены, что хотите выйти?\n  НЕТ\n> ДА"); break;
                case "н": Console.WriteLine("Вы уверены, что хотите выйти?\n> НЕТ\n  ДА"); break;
            }
            exitKeyPressed = Console.ReadKey(intercept: true);
        }
        if (exitInput == "н")
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    static bool XOExit()
    {
        int xe = 0;
        ConsoleKeyInfo exitKeyPressed = Console.ReadKey(intercept: true);
        while (exitKeyPressed.Key != ConsoleKey.Enter)
        {
            if ((exitKeyPressed.Key == ConsoleKey.UpArrow || exitKeyPressed.Key == ConsoleKey.DownArrow) && xe == 1)
            {
                xe = 0;
            }
            else if ((exitKeyPressed.Key == ConsoleKey.UpArrow || exitKeyPressed.Key == ConsoleKey.DownArrow) && xe == 0)
            {
                xe = 1;
            }
            Console.Clear();
            switch (xe)
            {
                case 0: Console.WriteLine("Играть ещё?\n  НЕТ\n> ДА"); break;
                case 1: Console.WriteLine("Играть ещё?\n> НЕТ\n  ДА"); break;
            }
            exitKeyPressed = Console.ReadKey(intercept: true);
        }
        return xe == 0;
    }

    public static void Main(string[] args)
    {
        int startInput = 0;
        while (startInput < 1 || startInput > 5)
        {
            Console.Clear();
            Console.WriteLine("=======ВЫБЕРИ ДЕЙСТВИЕ=======");
            Console.WriteLine("> 1. ОТГАДАЙ ОТВЕТ\n  2. ОБ АВТОРЕ\n  3. СОРТИРОВКА МАССИВА\n  4. ИГРА\n  5. ВЫХОД");
            startInput = Program.MenuSelect();
            if (startInput == 5)
            {
                if (Program.Exit())
                {
                    startInput = 0;
                }
            }
            else if (startInput == 3)
            {
                Program.ArraySorting();
                Console.WriteLine("Нажмите любую кнопку, чтобы вернуться в меню.");
                Console.ReadKey(intercept: true);
                startInput = 0;
            }
            else if (startInput == 1)
            {
                NumberGuess();
                Console.WriteLine("Нажмите любую кнопку, чтобы вернуться в меню.");
                Console.ReadKey(intercept: true);
                startInput = 0;
            }
            else if (startInput == 2)
            {
                Authors();
                Console.WriteLine("Нажмите любую кнопку, чтобы вернуться в меню.");
                Console.ReadKey(intercept: true);
                startInput = 0;
            }
            else if (startInput == 4)
            {
                XOgame();
                Console.WriteLine("Играть ещё?\n  НЕТ\n> ДА");
                while (XOExit())
                {
                    XOgame();
                    Console.WriteLine("Играть ещё?\n  НЕТ\n> ДА");
                }
                startInput = 0;
            }
            else
            {
                Console.WriteLine("Неправильный ввод, попробуйте ещё раз");
            }
        }
    }
}