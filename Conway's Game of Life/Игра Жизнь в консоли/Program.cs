using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;

namespace ConsoleApp1
{
    class Kord
    {
        public int x;
        public int y;
        public bool kla;
        public Kord(int y, int x, bool kla)
        {
            this.y = y;
            this.x = x;
            this.kla = kla;
        }
    }
    internal class Program
    {

        public static void Podswietl(string s)
        {
            Console.ForegroundColor = ConsoleColor.Black; Console.BackgroundColor = ConsoleColor.Yellow;
            Console.Write(s);
            Console.ResetColor();
        }
        public static List<string> list1 = new List<string>(["Board Size:", "10", "20", "50", "Custom"]);
        public static List<string> list2 = new List<string>(["Spawn Cells:", "Manual", "Automatic"]);
        public static List<string> list3 = new List<string>(["Frame Rate:", "1", "5", "10", "Custom"]);
        static void Menu(int a, int b)
        {
            switch (a)
            {
                case 0:
                    Console.Clear();
                    Console.WriteLine("Settings");
                    Console.WriteLine();
                    for (int i = 0; i < list1.Count; i++)
                    {
                        if (i == b) Podswietl(list1[i]);
                        else Console.Write(list1[i]);
                        Console.Write("   ");
                    }
                    Console.WriteLine();
                    foreach (string i in list2)
                    {
                        Console.Write(i);
                        Console.Write("   ");
                    }
                    Console.WriteLine();
                    foreach (string i in list3)
                    {
                        Console.Write(i);
                        Console.Write("   ");
                    }
                    break;
                case 1:
                    Console.Clear();
                    Console.WriteLine("Settings");
                    Console.WriteLine();
                    foreach (string i in list1)
                    {
                        Console.Write(i);
                        Console.Write("   ");
                    }
                    Console.WriteLine();
                    for (int i = 0; i < list2.Count; i++)
                    {
                        if (i == b) Podswietl(list2[i]);
                        else Console.Write(list2[i]);
                        Console.Write("   ");
                    }
                    Console.WriteLine();
                    foreach (string i in list3)
                    {
                        Console.Write(i);
                        Console.Write("   ");
                    }
                    break;
                case 2:
                    Console.Clear();
                    Console.WriteLine("Settings");
                    Console.WriteLine();
                    foreach (string i in list1)
                    {
                        Console.Write(i);
                        Console.Write("   ");
                    }
                    Console.WriteLine();
                    foreach (string i in list2)
                    {
                        Console.Write(i);
                        Console.Write("   ");
                    }
                    Console.WriteLine();
                    for (int i = 0; i < list3.Count; i++)
                    {
                        if (i == b) Podswietl(list3[i]);
                        else Console.Write(list3[i]);
                        Console.Write("   ");
                    }
                    break;
            }
        }
        static void Main(string[] args)
        {
            int n = 20;
            string jak = "auto";
            int fps = 5;
            Console.WriteLine("Conway’s Game of Life!");
            Console.WriteLine();
            Podswietl("Play"); Console.Write("            "); Console.Write("Settings");

            ConsoleKeyInfo key;
            bool keyPress = true;
            while (keyPress)
            {
                keyPress = false;
                while (true)
                {
                    key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.D)
                    {
                        Console.Clear();
                        Console.WriteLine("Conway’s Game of Life!");
                        Console.WriteLine();
                        Console.Write("Play"); Console.Write("            ");
                        Podswietl("Settings");
                        keyPress = true;
                    }
                    else if (key.Key == ConsoleKey.A)
                    {
                        Console.Clear();
                        Console.WriteLine("Conway’s Game of Life!");
                        Console.WriteLine();
                        Podswietl("Play");
                        Console.Write("            "); Console.Write("Settings");
                        keyPress = false;
                    }
                    else if (key.Key == ConsoleKey.Enter)
                    {
                        break;
                    }
                }
                if (!keyPress) break;

                ConsoleKeyInfo key2;
                Menu(0, 0);
                bool KeyPress2 = true;
                while (KeyPress2)
                {
                    int klik = 0;
                    while (true)
                    {
                        key2 = Console.ReadKey(true);
                        if (key2.Key == ConsoleKey.W)
                        {
                            klik--;
                            if (klik < 0) klik = 2;
                            Menu(klik, 0);
                        }
                        else if (key2.Key == ConsoleKey.S)
                        {
                            klik++;
                            if (klik > 2) klik = 0;
                            Menu(klik, 0);
                        }
                        else if (key2.Key == ConsoleKey.Enter)
                        {
                            Menu(klik, 1);
                            break;
                        }
                        else if (key2.Key == ConsoleKey.Escape)
                        {
                            KeyPress2 = false;
                            break;
                        }
                    }
                    if (!KeyPress2)
                    {
                        Console.Clear();
                        Console.WriteLine("Conway’s Game of Life!");
                        Console.WriteLine();
                        Podswietl("Play"); Console.Write("            "); Console.Write("Settings");
                        break;
                    }
                    switch (klik)
                    {
                        case 0:
                            int klik1 = 1;
                            while (true)
                            {
                                key2 = Console.ReadKey(true);
                                if (key2.Key == ConsoleKey.D)
                                {
                                    klik1++;
                                    if (klik1 > 4) klik1 = 1;
                                    Menu(klik, klik1);
                                }
                                else if (key2.Key == ConsoleKey.A)
                                {
                                    klik1--;
                                    if (klik1 < 1) klik1 = 4;
                                    Menu(klik, klik1);
                                }
                                else if (key2.Key == ConsoleKey.Enter)
                                {
                                    Menu(klik, 0);
                                    break;
                                }
                            }
                            switch (klik1)
                            {
                                case 1: n = 10; break;
                                case 2: n = 20; break;
                                case 3: n = 50; break;
                                case 4: Console.WriteLine("Wpisz"); n = int.Parse(Console.ReadLine()); break;
                            }
                            break;
                        case 1:
                            int klik2 = 1;
                            while (true)
                            {
                                key2 = Console.ReadKey(true);
                                if (key2.Key == ConsoleKey.D)
                                {

                                    klik2++;
                                    if (klik2 > 2) klik2 = 1;
                                    Menu(klik, klik2);
                                }
                                else if (key2.Key == ConsoleKey.A)
                                {
                                    klik2--;
                                    if (klik2 < 1) klik2 = 2;
                                    Menu(klik, klik2);
                                }
                                else if (key2.Key == ConsoleKey.Enter)
                                {
                                    Menu(klik, 0);
                                    break;
                                }
                            }
                            switch (klik2)
                            {
                                case 1: jak = "re"; break;
                                case 2: jak = "auto"; break;
                            }
                            break;
                        case 2:
                            int klik3 = 1;
                            while (true)
                            {
                                key2 = Console.ReadKey(true);
                                if (key2.Key == ConsoleKey.D)
                                {

                                    klik3++;
                                    if (klik3 > 4) klik3 = 1;
                                    Menu(klik, klik3);
                                }
                                else if (key2.Key == ConsoleKey.A)
                                {
                                    klik3--;
                                    if (klik3 < 1) klik3 = 4;
                                    Menu(klik, klik3);
                                }
                                else if (key2.Key == ConsoleKey.Enter)
                                {
                                    Menu(klik, 0);
                                    break;
                                }
                            }
                            switch (klik3)
                            {
                                case 1: fps = 1; break;
                                case 2: fps = 5; break;
                                case 3: fps = 10; break;
                                case 4: Console.WriteLine("Wpisz"); n = int.Parse(Console.ReadLine()); break;
                            }
                            break;
                    }
                }
            }
            Console.ForegroundColor = ConsoleColor.White;
            bool[,] pole = new bool[n, n];
            Random rand = new Random();
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    pole[i, j] = false;
                }
            }
            bool tak = true;
            if (jak == "re")
            {
                Console.WriteLine("Podaj ile punktów chcesz dodać");
                int pod = int.Parse(Console.ReadLine());
                for (int i = 0; i < pod; i++)
                {
                    Console.WriteLine("Podaj x punkta");
                    int x = int.Parse(Console.ReadLine());
                    Console.WriteLine("Podaj y punkta");
                    int y = int.Parse(Console.ReadLine());
                    pole[y, x] = true;
                }
            }
            else if (jak == "auto")
            {
                for (int i = 0; i < 100; i++)
                {
                    int x = rand.Next(2, n - 2);
                    int y = rand.Next(2, n - 2);
                    pole[y, x] = true;
                }
            }
            while (true)
            {
                System.Threading.Thread.Sleep(1000 / fps);
                Console.Clear();
                Console.WriteLine();
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (pole[i, j] == false)
                        {
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Write("#");
                            Console.Write(" ");
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Black;
                            Console.Write("#");
                            Console.Write(" ");
                        }
                    }
                    Console.WriteLine();
                }
                List<Kord> lista = new List<Kord>();
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        int sum = 0;

                        for (int k = i - 1; k <= i + 1; k++)
                        {
                            for (int l = j - 1; l <= j + 1; l++)
                            {
                                if (k >= 0 && k < n && l >= 0 && l < n)
                                {
                                    if (pole[k, l]) sum++;
                                }
                            }
                        }

                        if (pole[i, j] == true) sum--;

                        if (pole[i, j] == true && (sum < 2 || sum > 3))
                        {
                            lista.Add(new Kord(i, j, false));
                        }
                        else if (pole[i, j] == false && sum == 3)
                        {
                            lista.Add(new Kord(i, j, true));
                        }
                    }
                }
                foreach (Kord c in lista)
                {
                    pole[c.y, c.x] = c.kla;
                }
            }
        }
    }
}
