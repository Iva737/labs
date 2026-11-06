using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Policy; //работа с прикольными файлаим
using System.Text;
using System.Threading.Tasks;





namespace lab6_1
{
    internal class Program
    {
        private static string path_file = "text.txt";
        private static string word = "";
        static void Main(string[] args)
        {
            char[] separators = " \n\r\0\t\\\'\".,:!?+-=*^&~()[]{}/0123456789".ToCharArray(); // символы разделители
            string content = File.ReadAllText(path_file); // читаем текст
            string[] words = content.Split(separators); // делим текст по символам разделителям

            transformWords(words); // преобразуем слова по условию
            words = Array.FindAll(words, IsNotNull); // удаляем пустые слова
            printAnswer(words); //Выводим слова

            Console.ReadKey();
        }
        
        private static bool IsNotNull(string x) { return !string.IsNullOrWhiteSpace(x); } //возвращает true если строка не пустая
        private static void transformWords(string[] text) // преобразуем строку по условию задачи
        {
            int len = 0; // длина текущего словa
            for (int i = 0; i < text.Length; i++)
            {
                len = text[i].Length; // запишем длину слова в переменую для удобства
                if (len % 2 == 1) // если нечетная то удаляем середину
                {
                    text[i] = text[i].Remove(len / 2, 1);
                }
            }
        }
        private static void printAnswer(string[] text) // выводим слова в консоль
        {
            for (int i = 0; i < text.Length; i++)
            {
                Console.WriteLine(text[i]);
            }
        }
    }
}

// Запись с помощью StreamWriter
/*
using (StreamWriter writer = new StreamWriter(path_file, append: false))
{
    writer.WriteLine("Первая строка");
    writer.WriteLine("Вторая строка");
}
*/

// Чтение с помощью StreamReader
/*
using (StreamReader reader = new StreamReader(path_file))
{
    string? line;
    while ((line = reader.ReadLine()) != null)
    {
        Console.WriteLine(line);
    }
}
*/