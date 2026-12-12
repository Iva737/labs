using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*
 * 19. Ориентированный граф задан матрицей смежности. Найдите
   полустепени захода и полустепени исхода всех вершин графа.
 * 
 * Входные данные
 * Сначала вводится число n ( 1n100) – количество вершин в графе, а
   затем n строк по n чисел, каждое из которых равно 0 или 1, – его
   матрица смежности.
 * 
 * Выходные данные
 * Выведите n пар чисел – для каждой вершины сначала выведите
   полустепень захода и затем полустепень исхода.
 * 
 */
namespace lab7_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Ввод n
            Int32 n = Int32.Parse(Console.ReadLine());
            if (n <= 0)
            {
                Console.WriteLine("[Error] Неверный ввод");
                return;
            }

            //Ввод матрицы
            Int32[,] matrix = new int[n, n];
            for (int i = 0; i < n; i++)
            {
                // Читаем всю строку и разбиваем её на куски по пробелу
                string[] row = Console.ReadLine().Split(' ');

                for (int j = 0; j < n; j++)
                {
                    // Превращаем каждый кусок текста в число и кладем в ячейку
                    matrix[i, j] = int.Parse(row[j]);
                }
            }

            //Вывод результата
            for(int i = 0; i < n; i++)
            {
                int a = 0;
                for(int y = 0; y < n; y++)
                {
                    a += matrix[y, i];
                }
                int b = 0;
                for (int x = 0; x < n; x++)
                {
                    b += matrix[i, x];
                }
                Console.WriteLine("{0}\n{1}", a, b);
            }
        }
    }
}
