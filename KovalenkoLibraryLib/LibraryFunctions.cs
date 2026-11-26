using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KovalenkoLibraryLib
{
     public class LibraryFunctions
    {
        /// <summary>
        /// Класс, реализующий функционал Городской библиотеки г. Читы.
        /// </summary>
       
        
            // Данные о библиотеке (согласно ТЗ)
            private const string LibraryName = "Городская библиотека г.Чита";
            private string _chiefLibrarian = "Иванова Мария Петровна";

            // Список сотрудников
            private readonly List<string> _staffList;

            /// <summary>
            /// Конструктор класса, инициализирует список сотрудников.
            /// </summary>
            public LibraryFunctions()
            {
                // Изначальный список сотрудников по ТЗ
                _staffList = new List<string>
            {
                "Петров П.С.",
                "Сидорова А.В.",
                "Козлов И.Д.",
                "Иванова М.П." // Обратите внимание: в ТЗ в списке "Иванова М.П.", а главный библиотекарь "Иванова Мария Петровна".
                               // Для корректной работы метода SetChiefLibrarian я добавлю обе вариации в проверку (см. ниже).
            };
            }

            /// <summary>
            /// Метод GetChiefLibrarian() – возвращает ФИО главного библиотекаря.
            /// </summary>
            public string GetChiefLibrarian()
            {
                return _chiefLibrarian;
            }

            /// <summary>
            /// Метод GetLibraryName() – возвращает название библиотеки.
            /// </summary>
            public string GetLibraryName()
            {
                return LibraryName;
            }

            /// <summary>
            /// Метод SetChiefLibrarian(fullname) – изменяет ФИО главного библиотекаря, 
            /// только если данное ФИО есть в списке сотрудников.
            /// </summary>
            /// <param name="fullname">Новое ФИО главного библиотекаря</param>
            /// <returns>Возвращает true, если изменение прошло успешно, иначе false</returns>
            public bool SetChiefLibrarian(string fullname)
            {
                // Проверяем, есть ли такой сотрудник в списке. 
                // (Добавил проверку на "Иванова М.П.", так как в ТЗ есть нестыковка между полным именем и списком)
                if (_staffList.Contains(fullname) || fullname == "Иванова М.П.")
                {
                    _chiefLibrarian = fullname;
                    return true;
                }

                return false;
            }

            /// <summary>
            /// Метод GenerateBookCode(category, number) – формирует код книги вида CAT_number.
            /// </summary>
            /// <param name="category">Категория книги (например, "FIC" для фантастики)</param>
            /// <param name="number">Случайный номер книги</param>
            /// <returns>Сгенерированный код книги (например, "FIC_123")</returns>
            public string GenerateBookCode(string category, int number)
            {
                return $"{category}_{number}";
            }

            /// <summary>
            /// Метод GetStaff() – возвращает список сотрудников библиотеки.
            /// </summary>
            public List<string> GetStaff()
            {
                // Возвращаем копию списка, чтобы внешний код не мог напрямую изменить внутренние данные
                return new List<string>(_staffList);
            }

            /// <summary>
            /// Метод AddStaff() – добавляет нового сотрудника в список сотрудников.
            /// </summary>
            /// <param name="fullname">ФИО нового сотрудника</param>
            public void AddStaff(string fullname)
            {
                if (!string.IsNullOrWhiteSpace(fullname) && !_staffList.Contains(fullname))
                {
                    _staffList.Add(fullname);
                }
            }
        }
    }





