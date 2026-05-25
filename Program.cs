using System;
using System.Collections.Generic;

namespace Lab5_Variant2
{
    // --- Базові класи (з Лаби №3) ---
    public enum Frequency { Weekly, Monthly, Yearly }

    public class Person
    {
        public string FirstName { get; init; }
        public string LastName { get; init; }
        public DateTime BirthDate { get; init; }
        public Person(string f, string l, DateTime b) => (FirstName, LastName, BirthDate) = (f, l, b);
    }

    public class Edition
    {
        public string Title { get; init; }
        public DateTime ReleaseDate { get; init; }
        public int Circulation { get; init; }
        public Edition(string t, DateTime d, int c) => (Title, ReleaseDate, Circulation) = (t, d, c);
    }

    public class Magazine : Edition
    {
        public Frequency Frequency { get; init; }
        public List<Person> Editors { get; set; } = new List<Person>();
        public double Rating { get; set; }

        public Magazine(string t, Frequency f, DateTime d, int c, double r) : base(t, d, c)
        {
            Frequency = f;
            Rating = r;
        }
        public override string ToString() => $"Журнал: {Title}, Рейтинг: {Rating}";
    }

    // --- Логіка подій (Лаба №5) ---
    public class MagazineListHandlerEventArgs : EventArgs
    {
        public string CollectionName { get; init; }
        public string ChangeType { get; init; }
        public int ChangedIndex { get; init; }
        public MagazineListHandlerEventArgs(string name, string type, int index) 
            => (CollectionName, ChangeType, ChangedIndex) = (name, type, index);
    }

    public delegate void MagazineListHandler(object source, MagazineListHandlerEventArgs args);

    public class MagazineCollection
    {
        private List<Magazine> magazines = new List<Magazine>();
        public string CollectionName { get; set; }

        public event MagazineListHandler MagazineAdded;
        public event MagazineListHandler MagazineReplaced;

        public Magazine this[int index]
        {
            get => magazines[index];
            set
            {
                magazines[index] = value;
                MagazineReplaced?.Invoke(this, new MagazineListHandlerEventArgs(CollectionName, $"Зміна через індексатор на '{value.Title}'", index));
            }
        }

        public void AddMagazines(params Magazine[] m)
        {
            foreach (var item in m)
            {
                magazines.Add(item);
                MagazineAdded?.Invoke(this, new MagazineListHandlerEventArgs(CollectionName, $"Додавання '{item.Title}'", magazines.Count - 1));
            }
        }

        public bool Remove(int j)
        {
            if (j < 0 || j >= magazines.Count) return false;
            string removedTitle = magazines[j].Title;
            magazines.RemoveAt(j);
            MagazineReplaced?.Invoke(this, new MagazineListHandlerEventArgs(CollectionName, $"Видалення '{removedTitle}'", j));
            return true;
        }

        public bool Replace(int j, Magazine m)
        {
            if (j < 0 || j >= magazines.Count) return false;
            magazines[j] = m;
            MagazineReplaced?.Invoke(this, new MagazineListHandlerEventArgs(CollectionName, $"Заміна методом Replace на '{m.Title}'", j));
            return true;
        }
    }

    public class ListEntry
    {
        public string CollectionName { get; init; }
        public string ChangeInfo { get; init; }
        public int ChangedIndex { get; init; }
        public ListEntry(string n, string i, int idx) => (CollectionName, ChangeInfo, ChangedIndex) = (n, i, idx);
        public override string ToString() => $"[{CollectionName}] {ChangeInfo} (індекс {ChangedIndex})";
    }

    public class Listener
    {
        public List<ListEntry> Changes { get; } = new List<ListEntry>();
        public void HandleEvent(object source, MagazineListHandlerEventArgs args)
            => Changes.Add(new ListEntry(args.CollectionName, args.ChangeType, args.ChangedIndex));

        public override string ToString() => Changes.Count > 0 ? string.Join("\n", Changes) : "Змін не було.";
    }

    // --- Головна програма ---
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var col1 = new MagazineCollection { CollectionName = "Наукова група" };
            var col2 = new MagazineCollection { CollectionName = "Популярна група" };

            var listener1 = new Listener();
            var listenerTotal = new Listener();

            // Підписки
            col1.MagazineAdded += listener1.HandleEvent;
            col1.MagazineReplaced += listener1.HandleEvent;

            col1.MagazineAdded += listenerTotal.HandleEvent;
            col1.MagazineReplaced += listenerTotal.HandleEvent;
            col2.MagazineAdded += listenerTotal.HandleEvent;
            col2.MagazineReplaced += listenerTotal.HandleEvent;

            // Вносимо реальні дані (не нулі)
            col1.AddMagazines(new Magazine("Physics Today", Frequency.Monthly, DateTime.Now, 15000, 9.2));
            col2.AddMagazines(new Magazine("National Geographic", Frequency.Monthly, DateTime.Now, 50000, 9.8));
            
            // Видаляємо та змінюємо
            col1.Remove(0);
            col1.AddMagazines(new Magazine("New Scientist", Frequency.Weekly, DateTime.Now, 20000, 8.5));

            col2.Replace(0, new Magazine("Geo Travel", Frequency.Monthly, DateTime.Now, 30000, 7.9));
            col2[0] = new Magazine("World Atlas", Frequency.Yearly, DateTime.Now, 10000, 8.1);

            Console.WriteLine("--- Історія подій Listener 1 (тільки 1-ша колекція) ---");
            Console.WriteLine(listener1);
            Console.WriteLine("\n--- Історія подій Listener Total (всі колекції) ---");
            Console.WriteLine(listenerTotal);
        }
    }
}