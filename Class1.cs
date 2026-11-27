using System;
using System.Collections.Generic;

namespace MyLibrary // ВАЖНО: Это имя должно совпадать с именем проекта библиотеки!
{
    public class LibraryFunctions
    {
        private string libraryName = "Городская библиотека г. Чита";
        private string chiefLibrarian = "Иванова Мария Петровна";
        private List<string> staffList = new List<string>
        {
            "Петров П.С.",
            "Сидорова А.В.",
            "Козлов И.Д.",
            "Иванова М.П."
        };

        public string GetChiefLibrarian()
        {
            return chiefLibrarian;
        }

        public string GetLibraryName()
        {
            return libraryName;
        }

        public void SetChiefLibrarian(string fullname)
        {
            if (staffList.Contains(fullname))
            {
                chiefLibrarian = fullname;
                Console.WriteLine($"Главный библиотекарь успешно изменен на: {fullname}");
            }
            else
            {
                Console.WriteLine($"Ошибка: Сотрудника '{fullname}' нет в списке.");
            }
        }

        public string GenerateBookCode(string category, int number)
        {
            return $"{category}_{number}";
        }

        public List<string> GetStaff()
        {
            return staffList;
        }

        public void AddStaff(string fullname)
        {
            staffList.Add(fullname);
            Console.WriteLine($"Сотрудник '{fullname}' успешно добавлен.");
        }
    }
}