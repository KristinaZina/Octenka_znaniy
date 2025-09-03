using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr16_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите строку используя / ");
            string vvod = Console.ReadLine();
            string[] mas = vvod.Split(' ');
            int count = vvod.Count(char.IsDigit); //подсчитывает количество элементов коллекции, которые удовлетворяют определенному условию
            Console.WriteLine("Количество цифр " + count);
            Console.WriteLine("Строки до символа / ");
            foreach (var str in mas)
            {
                if (str == "/")
                    break;
                Console.WriteLine(str);
            }
            using (StreamWriter wr = new StreamWriter("text.txt"))//файл для сохранения
            {
                foreach (var str in mas.SkipWhile(s => s != "/").Skip(1))//пропускает элементы в последовательности, пока они удовлетворяют заданному условию, и затем возвращает оставшиеся элементы
                {
                    string itog;//проверка на регистры
                    if (str.All(char.IsUpper))
                    {
                        itog = str.ToLower();
                    }
                    else
                    {
                        itog = str.ToUpper();
                    }
                    wr.WriteLine(itog);
                }
            }
            Console.WriteLine("Элементы после символа / записаны в файл");
            Console.ReadLine();
        }
    }
}
