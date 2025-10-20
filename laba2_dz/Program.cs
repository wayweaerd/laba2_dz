using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba2_dz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            //Console.Write("Число?: ");
            //int a = int.Parse(Console.ReadLine());
            //if (a % 2 == 0)
            //{
            //    Console.WriteLine("Четное");
            //}
            //else
            //{
            //    Console.WriteLine("Не четное");
            //}

            //2
            //Console.Write("пароль?: ");
            //string a = Console.ReadLine();
            //Console.Write("подтверди пароль?: ");
            //string b = Console.ReadLine();
            //if (a == b)
            //{
            //    Console.WriteLine("Пароль принят»");
            //}
            //else
            //{
            //    Console.WriteLine("Пароль не принят");
            //}

            //3
            //Console.Write("Число?: ");
            //int a = int.Parse(Console.ReadLine());
            //if (((a / 1000) + (a % 10)) == (((a / 100) % 10) - ((a / 10) % 10)))
            //{
            //    Console.WriteLine("ДА");
            //}
            //else
            //{
            //    Console.WriteLine("Нет");
            //}

            //4
            //Console.Write("Возраст?: ");
            //int a = int.Parse(Console.ReadLine());
            //if (a < 18)
            //{
            //    Console.WriteLine("Доступ запрещен");
            //}
            //else
            //{
            //    Console.WriteLine("Доступ разрешен");
            //}

            //5
            //Console.Write("1число?: ");
            //int a = int.Parse(Console.ReadLine());
            //Console.Write("2число?: ");
            //int b = int.Parse(Console.ReadLine());
            //if (a > b)
            //{
            //    Console.WriteLine(b);
            //}
            //else
            //{
            //    Console.WriteLine(a);
            //}

            //6
            //Console.Write("1число?: ");
            //double a = int.Parse(Console.ReadLine());
            //Console.Write("2число?: ");
            //int b = int.Parse(Console.ReadLine());
            //Console.Write("Операция?: ");
            //string c = Console.ReadLine();
            //if (c == "+")
            //{
            //    Console.WriteLine(a + b);
            //}
            //else if (c == "-") 
            //{ 
            //    Console.WriteLine(a - b);
            //}
            //else if (c == "*")
            //{
            //    Console.WriteLine(a * b);
            //}
            //else if (c == "/")
            //{
            //    Console.WriteLine(a / b);
            //}

            //7
            //Console.Write("день?: ");
            //int a = int.Parse(Console.ReadLine());
            //switch (a)
            //{
            //    case 1:
            //        Console.WriteLine("Понедельник");
            //        break;
            //    case 2:
            //        Console.WriteLine("Вторник");
            //        break;
            //    case 3:
            //        Console.WriteLine("Среда");
            //        break;
            //    case 4:
            //        Console.WriteLine("Четверг");
            //        break;
            //    case 5:
            //        Console.WriteLine("Пятница");
            //        break;
            //    case 6:
            //        Console.WriteLine("Суббота");
            //        break;
            //    case 7:
            //        Console.WriteLine("Воскресенье");
            //        break;
            //}

            //8
            //Console.Write("1 число?: ");
            //double a = double.Parse(Console.ReadLine());
            //Console.Write("2 число?: ");
            //double b = double.Parse(Console.ReadLine());
            //Console.Write("Операция ?: ");
            //string c = Console.ReadLine();

            //switch (c)
            //{
            //    case "+":
            //        Console.WriteLine(a + b);
            //        break;
            //    case "-":
            //        Console.WriteLine(a - b);
            //        break;
            //    case "*":
            //        Console.WriteLine(a * b);
            //        break;
            //    case "/":
            //        Console.WriteLine(a / b);
            //        break;
            //}

            //9
            //Console.Write("Выберите уровень сложности: ");
            //int a = int.Parse(Console.ReadLine());

            //switch (a)
            //{
            //    case 1:
            //        Console.WriteLine("Вы выбрали легкий уровень");
            //        break;
            //    case 2:
            //        Console.WriteLine("Вы выбрали средний уровень");
            //        break;
            //    case 3:
            //        Console.WriteLine("Вы выбрали сложный уровень");
            //        break;
            //}

            //10
            //Console.WriteLine($"Здоровье персонажа: {health}"); //выводит текущее здоровье
            //TakeDamage(30); //обращается к методу который отнимает у статической переменой значение

            //11
            //Console.Write("Класс?: ");
            //string a = Console.ReadLine().ToLower();
            //if (a == "воин" | a == "разбойник" | a == "паладин" | a == "варвар")
            //{
            //    Console.WriteLine("Ваш персонаж является бллижним бойцом");
            //}
            //else
            //{
            //    Console.WriteLine("Ваш персонаж является дальним бойцом");
            //}

            //12
            //Console.Write("1число?: ");
            //int a = int.Parse(Console.ReadLine());
            //Console.Write("2число?: ");
            //int b = int.Parse(Console.ReadLine());
            //Console.Write("3число?: ");
            //int c = int.Parse(Console.ReadLine());
            //double d = 0;
            //int[] numbers = { a, b, c };
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    if (numbers[i] > 0)
            //    {
            //        d += numbers[i];
            //    }
            //}
            //Console.WriteLine(d);

            //13
            //Console.Write("Выбери дверь (A/B)rus: ");
            //string d1 = Console.ReadLine().ToLower();
            //string d2 = "not";
            //if (d1 == "а")
            //{
            //    Console.Write("Вам нужно будет ответить на загадку дракона:\r\nДракон говорит: \"Кто не дышит, но живет; хоть не нужно — много пьет; и в\r\nжизни, и в смерти тело как лед.\": ");
            //    if (Console.ReadLine().ToLower() == "рыба")
            //    {
            //        d2 = "ok";
            //    }

            //    else
            //    {
            //        Console.WriteLine("Вас съели!");
            //        d2 = "not";
            //    }
            //}

            //if (d1 == "в" | d2 == "ok")
            //{
            //    Console.Write("Выбери дверь 2 раз (A/B)rus:");
            //    if (Console.ReadLine().ToLower() == "а")
            //    {
            //        Console.WriteLine("За ней скрыты сокровища Dungeon Master’а!!!");
            //    }
            //    else
            //    {
            //        Console.WriteLine("За ней — ловушка с ядовитыми шипами.");
            //    }
            //}






        }
    }
}
        