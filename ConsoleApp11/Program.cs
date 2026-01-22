using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class Book
{
    private string _name;
    private string _author;
    private int _pages;
    private string _genre;
    private int _year;
    private bool _isAvailable;

    public Book(string name, string author, int pages, string genre, int year, bool isAvailable = true)
    {
        Name = name;
        Author = author;
        Pages = pages;
        Genre = genre;
        Year = year;
        _isAvailable = isAvailable;
    }

    public string Name
    {
        get { return _name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Ошибка: Название книги не может быть пустым. Установлено значение по умолчанию 'Неизвестная книга'.");
                _name = "Неизвестная книга";
            }
            else
            {
                _name = value;
            }
        }
    }

    public string Author
    {
        get { return _author; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Ошибка: Автор не может быть пустым. Установлено значение по умолчанию 'Неизвестный автор'.");
                _author = "Неизвестный автор";
            }
            else
            {
                _author = value;
            }
        }
    }

    public int Pages
    {
        get { return _pages; }
        set
        {
            if (value <= 0)
            {
                Console.WriteLine("Ошибка: Количество страниц должно быть положительным числом. Установлено значение по умолчанию 1.");
                _pages = 1;
            }
            else
            {
                _pages = value;
            }
        }
    }

    public string Genre
    {
        get { return _genre; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Ошибка: Жанр не может быть пустым. Установлено значение по умолчанию 'Неизвестный жанр'.");
                _genre = "Неизвестный жанр";
            }
            else
            {
                _genre = value;
            }
        }
    }

    public int Year
    {
        get { return _year; }
        set
        {
            if (value <= 1000 || value > DateTime.Now.Year + 1)
            {
                Console.WriteLine($"Ошибка: Год выпуска должен быть разумным (после 1000 и не позднее {DateTime.Now.Year + 1}). Установлено значение по умолчанию {DateTime.Now.Year}.");
                _year = DateTime.Now.Year;
            }
            else
            {
                _year = value;
            }
        }
    }

    public bool IsAvailable
    {
        get { return _isAvailable; }
        internal set { _isAvailable = value; }
    }

    public void Knh()
    {
        Console.WriteLine($"Название: {Name}");
        Console.WriteLine($"Автор: {Author}");
        Console.WriteLine($"Страниц: {Pages}");
        Console.WriteLine($"жанр: {Genre}");
        Console.WriteLine($"год выпуска: {Year}");
        Console.WriteLine($"Доступна: {IsAvailable}");
    }


    public override string ToString()
    {
        return $"Название: \"{Name}\", Автор: {Author}, Год: {Year}, Страниц: {Pages}, Жанр: {Genre}, Доступна: {(IsAvailable ? "Да" : "Нет")}";
    }

    public override bool Equals(object obj)
    {
        if (obj == null || GetType() != obj.GetType())
            return false;

        Book other = (Book)obj;
        return Name.Equals(other.Name, StringComparison.OrdinalIgnoreCase) &&
               Author.Equals(other.Author, StringComparison.OrdinalIgnoreCase);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Name.ToLowerInvariant(), Author.ToLowerInvariant());
    }
}

public static class CaesarCipher
{
    private static readonly int Shift = 3;

    public static int GetShift() => Shift;

    public static string Encrypt(string plainText)
    {
        if (string.IsNullOrEmpty(plainText)) return plainText;

        char[] buffer = plainText.ToCharArray();

        for (int i = 0; i < buffer.Length; i++)
        {
            char letter = buffer[i];

            if (char.IsLetter(letter))
            {
                char offset = char.IsUpper(letter) ? 'A' : 'a';
                letter = (char)((letter + Shift - offset) % 26 + offset);
            }

            buffer[i] = letter;
        }

        return new string(buffer);
    }

    public static string Decrypt(string cipherText)
    {
        if (string.IsNullOrEmpty(cipherText)) return cipherText;

        char[] buffer = cipherText.ToCharArray();

        for (int i = 0; i < buffer.Length; i++)
        {
            char letter = buffer[i];

            if (char.IsLetter(letter))
            {
                char offset = char.IsUpper(letter) ? 'A' : 'a';
                letter = (char)((letter - Shift - offset + 26) % 26 + offset);
            }

            buffer[i] = letter;
        }

        return new string(buffer);
    }
}

public class User
{
    public string Username { get; private set; }
    public string EncryptedPassword { get; private set; }

    public User(string username, string password)
    {
        Username = username;
        EncryptedPassword = CaesarCipher.Encrypt(password);
    }

}

public class Library
{
    private List<Book> _catalog = new List<Book>();
    private List<User> _registeredUsers = new List<User>();
    private List<Book> _borrowedByUser = new List<Book>();
    private HashSet<Book> _readBooksHistory = new HashSet<Book>();

    public Library()
    {
        BooksInLibr();
    }

    private void BooksInLibr()
    {
        _catalog.Add(new Book("Война и мир", "Лев Толстой", 1225, "Роман-эпопея", 1869));
        _catalog.Add(new Book("Маленький принц", "Антуан де Сент-Экзюпери", 96, "Сказка", 1943));
        _catalog.Add(new Book("1984", "Джордж Оруэлл", 328, "Антиутопия", 1949));
        _catalog.Add(new Book("О дивный новый мир", "Олдос Хаксли", 311, "Антиутопия", 1932));
        _catalog.Add(new Book("Преступление и наказание", "Фёдор Достоевский", 528, "Роман", 1866));
        _catalog.Add(new Book("Гарри Поттер и Философский камень", "Джоан Роулинг", 223, "Фэнтези", 1997));
    }

    public bool RegisterUser(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            Console.WriteLine("Ошибка: Имя пользователя не может быть пустым.");
            return false;
        }

        if (password.Length < 3)
        {
            Console.WriteLine("Ошибка: Пароль должен содержать минимум 3 символа.");
            return false;
        }


        User newUser = new User(username, password);
        _registeredUsers.Add(newUser);

        Console.WriteLine($"\n Пользователь '{username}' успешно зарегистрирован!");
        Console.WriteLine($"Всего зарегистрировано пользователей: {_registeredUsers.Count}");

        return true;
    }

    public void AddBook(Book book)
    {
        if (_catalog.Any(b => b.Name.Equals(book.Name, StringComparison.OrdinalIgnoreCase) &&
                              b.Author.Equals(book.Author, StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine($"\nКнига '{book.Name}' автора '{book.Author}' уже есть в каталоге.");
        }
        else
        {
            _catalog.Add(book);
            Console.WriteLine($"\nКнига '{book.Name}' добавлена в каталог.");
        }
    }

    public void AvailableBooks()
    {
        Console.WriteLine("\n--- Доступные книги в библиотеке ---");
        var availableBooks = _catalog.Where(b => b.IsAvailable).ToList();

        if (availableBooks.Any())
        {
            foreach (var book in availableBooks)
            {
                Console.WriteLine($"- {book.Name} (Автор: {book.Author})");
            }
        }
        else
        {
            Console.WriteLine("Нет доступных книг в библиотеке.");
        }
    }

    public void BorrowBook(string bookName)
    {
        Book book = _catalog.FirstOrDefault(b => b.Name.Equals(bookName, StringComparison.OrdinalIgnoreCase));
        if (book == null) Console.WriteLine("Книга не найдена.");
        else if (!book.IsAvailable) Console.WriteLine("Книга уже кем-то взята.");
        else
        {
            book.IsAvailable = false;
            _borrowedByUser.Add(book);
            Console.WriteLine($"Вы успешно взяли книгу: {book.Name}");
        }
    }

    public void ReturnBook(string bookName)
    {
        Book book = _borrowedByUser.FirstOrDefault(b => b.Name.Equals(bookName, StringComparison.OrdinalIgnoreCase));
        if (book != null)
        {
            book.IsAvailable = true;
            _borrowedByUser.Remove(book);
            _readBooksHistory.Add(book);
            Console.WriteLine($"Вы вернули книгу: {book.Name}");
        }
        else Console.WriteLine("У вас нет такой книги.");
    }

    public void ReadBooks()
    {
        Console.WriteLine("\n--- Список прочитанных книг ---");
        if (!_readBooksHistory.Any()) Console.WriteLine("Список пуст.");
        else foreach (var b in _readBooksHistory) Console.WriteLine($"- {b.Name}");
    }

    public void BooksOnHand()
    {
        Console.WriteLine("\n--- Книги у вас на руках ---");
        if (!_borrowedByUser.Any()) Console.WriteLine("На руках нет книг.");
        else foreach (var b in _borrowedByUser) Console.WriteLine($"- {b.Name}");
    }
}

public class Program
{
    static void Main(string[] args)
    {
        Library myLibrary = new Library();
        bool running = true;

        Console.WriteLine("=== БИБЛИОТЕЧНАЯ СИСТЕМА С РЕГИСТРАЦИЕЙ ===");
        Console.WriteLine($"Пароли шифруются с использованием шифра Цезаря (сдвиг на {CaesarCipher.GetShift()} символа)\n");

        while (running)
        {
            Console.WriteLine("\n--- Меню библиотеки ---");
            Console.WriteLine("1. Зарегистрировать нового пользователя");
            Console.WriteLine("2. Посмотреть список доступных книг");
            Console.WriteLine("3. Взять книгу");
            Console.WriteLine("4. Вернуть книгу");
            Console.WriteLine("5. Посмотреть список прочитанных книг");
            Console.WriteLine("6. Посмотреть список книг на руках");
            Console.WriteLine("7. Выход");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("\nВведите имя пользователя: ");
                    string username = Console.ReadLine();
                    Console.Write("Введите пароль: ");
                    string password = ReadPassword();
                    myLibrary.RegisterUser(username, password);
                    break;

                case "2":
                    myLibrary.AvailableBooks();
                    break;

                case "3":
                    Console.Write("Введите название книги, которую хотите взять: ");
                    myLibrary.BorrowBook(Console.ReadLine());
                    break;

                case "4":
                    Console.Write("Введите название книги, которую хотите вернуть: ");
                    myLibrary.ReturnBook(Console.ReadLine());
                    break;

                case "5":
                    myLibrary.ReadBooks();
                    break;

                case "6":
                    myLibrary.BooksOnHand();
                    break;

                case "7":
                    running = false;
                    Console.WriteLine("\nСпасибо за посещение библиотеки! До свидания!");
                    break;

                default:
                    Console.WriteLine("\nНеверный ввод. Пожалуйста, выберите действие от 1 до 7.");
                    break;
            }
        }
    }

    static string ReadPassword()
    {
        return Console.ReadLine();
    }
}
