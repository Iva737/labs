using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;

namespace lab5_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Int32[] X;
            Int32[] Y;
            X = InputFromFile("C:\\Users\\Ghost\\source\\repos\\lab5_2\\lab5_2\\X.txt");
            Y = CopyWithChet(X);
            Print(X, "X");
            Print(Y, "Y");

            PrintMods(X, "X");
            PrintMods(Y, "Y");

            Console.WriteLine("Удаление элеметнов в массиве X");
            X = RemoveMaxBetweenMin(X);
            Console.WriteLine("Удаление элеметнов в массиве Y");
            Y = RemoveMaxBetweenMin(Y);

            Print(X, "X");
            Print(Y, "Y");


            PrintMods(X, "X");
            PrintMods(Y, "Y");

            Console.WriteLine("Запись результата в файл");
            OutputIntoFile(Y, "C:\\Users\\Ghost\\source\\repos\\lab5_2\\lab5_2\\Y.txt");

            Console.WriteLine("Готово.");
            Console.ReadKey();
        }
        private static Int32[] InputFromFile(String path) 
        {
            //Ввод значений из файла по строчно в массив
            string[] lines = File.ReadAllLines(path);
            Int32[] arr = new Int32[lines.Length];
            for (int i = 0; i < lines.Length; i++)
            {
                arr[i] = Convert.ToInt32(lines[i]);
            }
            return arr;
        }
        private static void OutputIntoFile(Int32[] arr, String path)
        {
            using (StreamWriter writer = new StreamWriter(path, append: false)) // поток записи
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    writer.WriteLine(arr[i].ToString());
                }
            }
        }
        private static Int32[] CopyWithChet(Int32[] arr1)
        {
            //Копируем arr1 в arr2 с дублированием четных чисел
            Int32 newLength = arr1.Length;
            for (int i = 0; i < arr1.Length; i++)
            {
                if (arr1[i] % 2 == 0)
                    newLength++;
            }
            Int32[] arr2 = new Int32[newLength];
            for (int i = 0, j = 0; i < arr1.Length; i++, j++)
            {
                arr2[j] = arr1[i];
                if (arr1[i] % 2 == 0)
                    arr2[++j] = arr1[i];
            }
            return arr2;
        }
        private static Int32[] RemoveMaxBetweenMin(Int32[] arr1)
        {
            //Удаляем элементы между Первым максимальным элементом и последним минимальным
            Int32 iMax = GetIndexMax(arr1);
            Int32 iMin = GetIndexMin(arr1);
            if (iMax < iMin) //Вырезаем из массива если это нужно делать
            {
                Int32[] arr2 = new Int32[arr1.Length - iMin + iMax + 1];
                for(int i = 0; i <= iMax; i++)
                    arr2[i] = arr1[i];
                for (int i = iMin, j = iMax + 1; i < arr1.Length; i++, j++)
                    arr2[j] = arr1[i];
                arr1 = arr2;
            }
            return arr1;
        }
        private static Int32 GetIndexMax(Int32[] arr1)
        {
            //Ищем индекс максимального элемента
            Int32 max = arr1[0]; Int32 iMax = 0;
            for (int j = arr1.Length - 1; j >= 0; j--)
            {
                if (arr1[j] >= max)
                {
                    max = arr1[j]; iMax = j;
                }
            }
            return iMax;
        }
        private static Int32 GetIndexMin(Int32[] arr1)
        {
            //Ищем индекс минимального элемента
            Int32 min = arr1[0]; Int32 iMin = 0;
            for (int i = 0; i < arr1.Length; i++)
            {
                if (arr1[i] <= min)
                {
                    min = arr1[i]; iMin = i;
                }
            }
            return iMin;
        }
        private static Int32[] getMods(Int32[] arr1)
        {
            string output = "";
            string outputCount = "";
            string[] temp;
            bool isNew;
            Int32 MaxCount = 0;
            Int32 count;
            for(int i = 0; i < arr1.Length; i++)
            {
                count = countInArray(arr1, arr1[i]);
                if (count>MaxCount)
                {
                    MaxCount = count;
                    output = arr1[i].ToString();
                } else if(count == MaxCount)
                {
                    temp = output.Split(' ');
                    isNew = true;
                    for(int j = 0; j<temp.Length; j++)
                    {
                        if (Int32.Parse(temp[j]) == arr1[i])
                        {
                            isNew = false;
                        }
                    }
                    if(isNew)
                        output += ' ' + arr1[i].ToString();
                }
            }
            temp = output.Split(' ');
            Int32[] nums = new int[temp.Length];
            for(int i = 0; i < nums.Length; i++)
            {
                nums[i] = Int32.Parse(temp[i]);
            }
            return nums;
        }
        private static void PrintMods(Int32[] arr1, string name)
        {
            Int32[] x = getMods(arr1);
            if (x.Length > 1)
                Console.WriteLine("Множество {0} мультимодально", name);
            Console.Write("Мода {0}:", name);
            for (int i = 0; i < x.Length; i++)
                Console.Write(" " + x[i]);
            Console.WriteLine();
        }
        private static int countInArray(Int32[] arr1, Int32 target)
        {
            int count = 0;
            for (int i = 0; i < arr1.Length; i++)
            {
                if (arr1[i]==target)
                {
                    count++;
                }
            }
            return count;
        }
        private static void Print(Int32[] arr, string name)
        {
            //Вывод результата
            Console.Write("Массив {0}: ", name);
            for (int i = 0; i < arr.Length; i++)
                Console.Write("{0} ", arr[i]);
            Console.Write("\n");
        }
    }
}
