using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLibrary
{
    public class Book
    {
        // Поля класса с модификатором public и значениями по умолчанию
        public string title = "Неизвестно";
        public string author = "Неизвестен";
        public int year;

        // Метод для вывода информации о книге
        public string GetInfo()
        {
            return $"«{title}», {author} ({year})";
        }
    }
}