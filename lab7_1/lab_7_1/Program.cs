using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/* [Характеристика] Индексы минимального элемента в заштрихованной области четны (рис. 1, г).
 *  ......#
 *  .....##
 *  ....###
 *  ...####
 *  ....###
 *  .....##
 *  ......#
 * (рис.1, г)
 * 
 * [Преобразование]
 * --/ /-/ /|
 *  / / / / |
 * | / / / /
 * |/ / / / |
 *   / / / /|
 *  / / / / /
 * | / / / /
 * |/ /-/ /--
 * 
 */




namespace lab_7_1
{
    internal class Program
    {
        static string text;
        static Int32[,] matrix;
        static Int32 width, height = 0;
        static bool isInput = false; // Была введена матрица
        static char mode = ' ';
        static string path = "C:\\Users\\Ghost\\source\\repos\\lab_7_1\\lab_7_1\\matrix.txt";
        static void Main(string[] args)
        {
            text = " -=====-=====- MENU -=====-=====- \n";
            text += " 1.Ввод матрицы с клавиатуцры\n";
            text += " 2.Ввод матрицы из файла\n";
            text += " 3.Вычисление характеристики\n";
            text += " 4.Преобразование матрицы\n";
            text += " 5.Печать матрицы\n";
            text += " 6.Выход\n\n > ";

            
            bool isExit = false;
            while (!isExit)
            {
                Console.WriteLine();
                Console.Write(text);
                mode = Console.ReadKey().KeyChar;
                Console.Clear(); //удаляем меню (чтоб не мешалосъ
                switch (mode)
                {
                    case '1':
                        inputKeyboard();
                        break;
                    case '2':
                        inputFile();
                        break;
                    case '3':
                        getChapter();
                        break;
                    case '4':
                        transform();
                        break;
                    case '5':
                        printMatrix();
                        break;
                    case '6':
                        isExit = true;
                        break;
                }
            }
        }
        
        static void inputKeyboard() // Ввод с клавиатуры
        {
            Console.WriteLine(" -=====- Ввод матрицы -=====-");
            Console.Write("Введите количество строк: ");
            Int32 rows = Int32.Parse(Console.ReadLine());
            if(rows <= 0)
            {
                Console.WriteLine("[Error] Неверный ввод");
                return;
            }
            Console.Write("Введите количество столбцов: ");
            Int32 cols = Int32.Parse(Console.ReadLine());
            if (cols <= 0)
            {
                Console.WriteLine("[Error] Неверный ввод");
                return;
            }
            Console.WriteLine("\nВведите матрицу (элементы строк через пробел)\n");
            width = cols;
            height = rows;

            matrix = new int[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                Console.Write("[{0}]   ", i+1);
                // Читаем всю строку и разбиваем её на куски по пробелу
                string[] row = Console.ReadLine().Split(' ');

                for (int j = 0; j < cols; j++)
                {
                    // Превращаем каждый кусок текста в число и кладем в ячейку
                    matrix[i, j] = int.Parse(row[j]);
                }
            }
            Console.WriteLine();
            isInput = true;
        }
        static void inputFile() // Ввод из файла
        {
            using (StreamReader reader = new StreamReader(path)) // поток чтения
            {
                
                Console.Clear();
                Console.WriteLine(" -=====- Ввод матрицы (из файла) -=====-");
                Int32 rows = Int32.Parse(reader.ReadLine());
                if (rows <= 0)
                {
                    Console.WriteLine("[Error] Неверный ввод");
                    return;
                }
                Int32 cols = Int32.Parse(reader.ReadLine());
                if (cols <= 0)
                {
                    Console.WriteLine("[Error] Неверный ввод");
                    return;
                }
                width = cols;
                height = rows;

                Console.WriteLine("Матрица вида [{0}, {1}]", rows, cols);
                matrix = new int[rows, cols];
                for (int i = 0; i < rows; i++)
                {
                    // Читаем всю строку и разбиваем её на куски по пробелу
                    string[] row = reader.ReadLine().Split(' ');

                    for (int j = 0; j < cols; j++)
                    {
                        // Превращаем каждый кусок текста в число и кладем в ячейку
                        matrix[i, j] = int.Parse(row[j]);
                        Console.Write("{0} ", matrix[i, j]);
                    }
                    Console.WriteLine();
                }
                Console.WriteLine();
                isInput = true;
            }
        }
        static void getChapter() // Характеристика
        {
            if (!isInput)
            {
                Console.WriteLine("[Error] Нет подходящей матрицы (попробуйте задать матрицу)");
                return;
            }
            Int32 min = 0;
            bool isFirst = true;
            bool isChet = false;
            for(int y = 0; y<height; y++)
            {
                for(int x = width / 2; x<width; x++)
                {
                    if(y<=x && (height-y-1)<=x)//отбираем только заштрихованную область
                    {
                        if(isFirst || (min > matrix[y,x]) || (min == matrix[y, x] && !isChet))
                        {
                            isFirst = false;
                            isChet = (x % 2 == 0 && y % 2 == 0);
                            min = matrix[y,x];
                        }
                    }
                }
                Console.Write('\n');
            }
            if(isChet)
            {
                Console.WriteLine("Индексы минимального элемента в области четны");
            } else
            {
                Console.WriteLine("Индексы минимального элемента в области не четны");
            }
        }
        static void transform()
        {
            if (!isInput)
            {
                Console.WriteLine("[Error] Нет подходящей матрицы (попробуйте задать матрицу)");
                return;
            }

            string output = "";
            int x = 0, y = 0;
            int mx = width - 1, my = height - 1; //максимальные индексы

            output += matrix[y,x].ToString() + ' ';
            while (x != mx || y != my)
            {
                if ((x+y)%2==0)
                {
                    if(y != 0 && x != mx)
                        y--;
                    if (x < mx)
                    {
                        x++;
                    }else
                    {
                        y++;
                    }
                    
                } else
                {
                    if (x != 0 && y != my)
                        x--;
                    if (y < my)
                    {
                        y++;
                    }
                    else
                    {
                        x++;
                    }
                }
                output += matrix[y, x].ToString() + ' ';
            }
            Console.WriteLine(output);
        }
        static void printMatrix()
        {
            Console.WriteLine(" -=====- Текущая матрица -=====-\n");

            Console.WriteLine("Матрица вида [{0}, {1}]\n", height, width);
            for (int y = 0; y < height; y++)
            {
                Console.Write("[{0}] ", y + 1);
                for (int x = 0; x < width; x++)
                {
                    Console.Write("{0} ", matrix[y, x]);
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
    }
}
