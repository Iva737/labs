using System;
using System.Collections.Generic;
using System.IO; //работа с прикольными файлаим
using System.Linq;
using System.Security.Policy; 
using System.Text;
using System.Threading.Tasks;

/*
Шифр Атбаш.  Правило шифрования состоит в замене i-й буквы алфавита буквой с 
номером n-i+1, где n — число букв в алфавите. Ваша программа должны работать с 
русским алфавитом.
*/

namespace lab6_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string pathText = "C:\\Users\\Ghost\\source\\repos\\lab6_2\\lab6_2\\text.txt";
            string pathCode = "C:\\Users\\Ghost\\source\\repos\\lab6_2\\lab6_2\\code.txt";

            Console.WriteLine("Выберите действие (стрелочки вверх/вниз)\n");
            int i = 0;
            int mode = 0; //0 encode, 1 decode
            string[] text = { "Кодирование   ", "Декодирование " };
            Console.Write("\r > {0}", text[mode]);
            while (i != 13)
            {
                i = (int)Console.ReadKey().Key;
                if (i==38 || i==40)
                {
                    mode = (mode + 1) % 2;
                }
                Console.Write("\r > {0}", text[mode]);
            }
            Console.WriteLine("\n\nВыбрано: {0}\n", text[mode]);

            if (mode == 0)
            {
                codeFile(pathText, pathCode);
            } else
            {
                codeFile(pathCode, pathText);
            }

            Console.ReadKey();
        }
        private static void codeFile(string pathInput, string pathOutput) //кодируем файл в потоке
        {
            using (StreamReader reader = new StreamReader(pathInput)) // поток чтения
            {
                using (StreamWriter writer = new StreamWriter(pathOutput, append: false)) // поток записи
                {
                    int? let; // ссылка на текущий символ
                    while ((let = reader.Read()) != -1) // вообщем если символа нет то ссылка пустая и завершается работа
                        writer.Write(code((int)let)); // кодируем символ и записываем символ
                }
            }
            Console.WriteLine("Сохранено {0}", pathOutput);
        }
        private static char code(int x)
        {
            if((int)'А'<=x && x<=(int)'Я') // Для больших букв
            {
                return (char)((int)'Я' - x + (int)'А');
            } else if((int)'а' <= x && x <= (int)'я') // Для маленьких букв
            {
                return (char)((int)'я' - x + (int)'а');
            }
            return (char)(x);
        }
    }
}