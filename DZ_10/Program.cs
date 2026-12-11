using System;
using DZ_10.Classes;
using DZ_10.Interfaces;
using DZ_10.Model;

namespace DZ_10
{
    internal class Program
    {
        static int CompareByTitle(Book a, Book b)
        {
            return string.Compare(a.Title, b.Title);
        }

        static int CompareByAuthor(Book a, Book b)
        {
            return string.Compare(a.Author, b.Author);
        }

        static int CompareByPublisher(Book a, Book b)
        {
            return string.Compare(a.Publisher, b.Publisher);
        }

        // Для проекта

        static HashSet<string> GetRecentParticipants(string eventsFile)
        {
            var recent = new HashSet<string>();
            if (!File.Exists(eventsFile)) return recent;

            var events = new List<List<(string Name, string Group)>>();
            foreach (string line in File.ReadAllLines(eventsFile))
            {
                if (line.Trim() == "") continue;
                if (char.IsDigit(line.Trim()[0]))
                {
                    events.Add(new List<(string, string)>()); // началось новое мероприятие
                }
                else
                {
                    string[] parts = line.Split(';');
                    events[events.Count - 1].Add((parts[0].Trim(), parts[1].Trim()));
                }
            }

            // Собираем имена участников последних трёх мероприятий
            int start = Math.Max(0, events.Count - 3);
            for (int i = start; i < events.Count; i++)
            {
                foreach (var p in events[i])
                {
                    recent.Add(p.Name);
                }
            }
            return recent;
        }

        // Розыгрыш с весами: не участвовавший в последних трёх — шанс втрое выше
        static List<(string Name, string Group)> DrawLots(
            List<(string Name, string Group)> candidates,
            int howMany,
            HashSet<string> recent)
        {
            var rnd = new Random();
            var pool = new List<(string Name, string Group)>(candidates);
            var chosen = new List<(string, string)>();

            while (chosen.Count < howMany && pool.Count > 0)
            {
                // вес 1 — участвовал недавно, вес 3 — давно не участвовал
                int[] weights = new int[pool.Count];
                int total = 0;
                for (int i = 0; i < pool.Count; i++)
                {
                    weights[i] = recent.Contains(pool[i].Name) ? 1 : 3;
                    total += weights[i];
                }

                int roll = rnd.Next(total); // случайное число от 0 до total-1
                int index = 0;
                for (; index < pool.Count; index++)
                {
                    roll -= weights[index];
                    if (roll < 0) break;
                }

                chosen.Add(pool[index]);
                pool.RemoveAt(index); // выбранного убираем, чтобы не вытянули дважды
            }
            return chosen;
        }


        static void Main(string[] args)
        {
            AccountFactory factory = new AccountFactory();

            string number1 = factory.CreateAccount(1000m, AccountType.Savings);
            string number2 = factory.CreateAccount(500m);

            IAccount acc1 = factory.GetAccount(number1);
            IAccount acc2 = factory.GetAccount(number2);

            acc1.PrintInfo();

            Console.WriteLine("\n--- Совершаем операции ---");
            acc1.Deposit(500m);
            acc1.Withdraw(200m);
            acc1.Transfer(acc2, 300m);

            acc1.PrintInfo();
            acc2.PrintInfo();

            acc1.PrintHistory();

            Console.WriteLine("\n--- Закрываем счет ---");
            factory.CloseAccount(number1);

            // Счета больше нет в фабрике — вернется null
            IAccount closed = factory.GetAccount(number1);
            if (closed == null)
            {
                Console.WriteLine("Счет закрыт, объекта больше нет в хранилище.");
            }

            Console.WriteLine("\n Домашнее задание 12.1: комплексные числа");

            Complex c1 = new Complex(3, 4);
            Complex c2 = new Complex(1, -2);
            Complex c3 = new Complex(3, 4);

            Console.WriteLine($"c1 = {c1}");
            Console.WriteLine($"c2 = {c2}");
            Console.WriteLine($"c1 + c2 = {c1 + c2}");            // 4 + 2i
            Console.WriteLine($"c1 - c2 = {c1 - c2}");            // 2 + 6i
            Console.WriteLine($"c1 * c2 = {c1 * c2}");            // 11 - 2i
            Console.WriteLine($"c1 == c3: {c1 == c3}");           // True
            Console.WriteLine($"c1 == c2: {c1 == c2}");           // False
            Console.WriteLine($"c1.Equals(c3): {c1.Equals(c3)}"); // True


            Console.WriteLine("\n--- Домашнее задание 12.2: делегаты и сортировка книг ---");

            BookContainer container = new BookContainer(5);
            container.Add(new Book("Война и мир", "Толстой", "Просвещение"));
            container.Add(new Book("Преступление и наказание", "Достоевский", "АСТ"));
            container.Add(new Book("Мастер и Маргарита", "Булгаков", "Эксмо"));
            container.Add(new Book("Евгений Онегин", "Пушкин", "Наука"));

            container.Print("Исходный порядок");

            BookComparison byTitle = new BookComparison(CompareByTitle);
            BookComparison byAuthor = new BookComparison(CompareByAuthor);
            BookComparison byPublisher = new BookComparison(CompareByPublisher);

            container.Sort(byTitle);
            container.Print("Сортировка по названию");

            container.Sort(byAuthor);
            container.Print("Сортировка по автору");

            container.Sort(byPublisher);
            container.Print("Сортировка по издательству");




            // ПРОЕКТ 1

            Console.WriteLine("\n--- Проект: розыгрыш участников мероприятия ---");

            string studentsFile = "students.txt"; // кто есть и в какой группе
            string eventsFile = "events.txt";     // история всех мероприятий

            if (!File.Exists(studentsFile))
            {
                Console.WriteLine($"Файл {studentsFile} не найден!");
                return;
            }

            // 1. Читаем студентов из файла
            List<(string Name, string Group)> students = new List<(string, string)>();
            foreach (string line in File.ReadAllLines(studentsFile))
            {
                if (line.Trim() == "") continue; // пустые строки пропускаем
                string[] parts = line.Split(';');
                students.Add((parts[0].Trim(), parts[1].Trim()));
            }
            Console.WriteLine($"Загружено студентов: {students.Count}");

            // 2. Группы: их должно быть минимум две
            var groupNames = students.Select(s => s.Group).Distinct().ToList();
            Console.WriteLine("Группы: " + string.Join(", ", groupNames));
            if (groupNames.Count < 2)
            {
                Console.WriteLine("В файле меньше двух групп — розыгрыш невозможен!");
                return;
            }

            // 3. Пользователь создаёт мероприятие
            Console.Write("Название мероприятия: ");
            string eventName = Console.ReadLine();
            Console.Write("Дата розыгрыша (дд.мм.гггг): ");
            string date = Console.ReadLine();
            Console.Write("Сколько человек нужно от каждой группы: ");
            int perGroup = int.Parse(Console.ReadLine());

            // 4. Кто участвовал в последних трёх мероприятиях
            HashSet<string> recent = GetRecentParticipants(eventsFile);

            // 5. Розыгрыш: по каждой группе отдельно
            List<(string Name, string Group)> winners = new List<(string, string)>();
            foreach (string g in groupNames)
            {
                var candidates = students.Where(s => s.Group == g).ToList();
                if (candidates.Count < perGroup)
                {
                    Console.WriteLine($"В группе {g} всего {candidates.Count} человек — берём всех.");
                }
                winners.AddRange(DrawLots(candidates, perGroup, recent));
            }

            Console.WriteLine("\nВыбраны участники:");
            foreach (var w in winners)
            {
                Console.WriteLine($"{w.Name} ({w.Group})");
            }

            // 6. Дописываем мероприятие и участников в файл (при первом запуске он создаётся)
            List<string> output = new List<string> { $"{date}; {eventName}" };
            foreach (var w in winners)
            {
                output.Add($"{w.Name}; {w.Group}");
            }
            File.AppendAllLines(eventsFile, output);
            Console.WriteLine($"\nМероприятие записано в файл {eventsFile}");



            // ПРОЕКТ 2

            Console.WriteLine("\n--- Задача 2: слежение за событиями по увлечениям ---");

            List<Person> people = new List<Person>
            {
                new Person("Анна", "сериал", "Ура! Новой серии не дождусь — устраиваю вечер с пледом и чаем!"),
                new Person("Борис", "концерт", "Есть! Срываюсь за билетами, пока не раскупили!"),
                new Person("Вера", "премьера фильма", "Иду в кинотеатр в первый же день, и точка!"),
                new Person("Глеб", "матч", "Сегодня только финал, всё остальное — до ночи!")
            };

            Console.WriteLine("Наши персонажи:");
            foreach (Person p in people)
            {
                Console.WriteLine(p);
            }

            Console.WriteLine("\nВведите событие (или нажмите Enter, чтобы выйти):");
            string @event = Console.ReadLine().Trim().ToLower(); 

            if (@event == "")
            {
                Console.WriteLine("Выход из слежения.");
                return;
            }

            bool found = false;
            foreach (Person p in people)
            {
                if (@event.Contains(p.Hobby.ToLower()))
                {
                    found = true;
                    Console.WriteLine($"\nСобытие совпало с увлечением {p.Name}!");
                    Console.WriteLine($"{p.Name}: \"{p.Reaction}\"");
                }
            }

            if (!found)
            {
                Console.WriteLine("Никто не заинтересовался этим событием. Обычный день.");
            }
        }
    }
}