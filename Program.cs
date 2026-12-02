
using Microsoft.Data.Sqlite;

class Program
{
    
    private static string connectionString =
        "Data Source=books.db";

    static void Main(string[] args)
    {
        CreateDatabase();

        while (true)
        {
            Console.WriteLine("\n===== БИБЛИОТЕКА КНИГ =====");
            Console.WriteLine("1. Добавить книгу");
            Console.WriteLine("2. Показать все книги");
            Console.WriteLine("3. Найти книгу по автору");
            Console.WriteLine("4. Изменить цену книги");
            Console.WriteLine("5. Удалить книгу");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddBook();
                    break;

                case "2":
                    ShowAllBooks();
                    break;

                case "3":
                    Console.Write("Введите автора: ");
                    string author = Console.ReadLine();
                    FindByAuthor(author);
                    break;

                case "4":
                    Console.Write("Введите ID книги: ");
                    if (int.TryParse(Console.ReadLine(), out int id))
                    {
                        Console.Write("Введите новую цену: ");
                        if (double.TryParse(
                            Console.ReadLine(),
                            out double price))
                        {
                            UpdatePrice(id, price);
                        }
                        else
                        {
                            Console.WriteLine("Некорректная цена!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Некорректный ID!");
                    }
                    break;

                case "5":
                    Console.Write("Введите ID книги для удаления: ");
                    if (int.TryParse(Console.ReadLine(), out int deleteId))
                    {
                        DeleteBook(deleteId);
                    }
                    else
                    {
                        Console.WriteLine("Некорректный ID!");
                    }
                    break;

                case "0":
                    Console.WriteLine("Программа завершена.");
                    return;

                default:
                    Console.WriteLine("Неверный пункт меню!");
                    break;
            }
        }
    }

    
    static void CreateDatabase()
    {
        SqliteConnection connection = null;

        try
        {
            connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = @"
                CREATE TABLE IF NOT EXISTS Books (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    Author TEXT,
                    Year INTEGER,
                    Price REAL
                );";

            using (SqliteCommand command =
                   new SqliteCommand(sql, connection))
            {
                command.ExecuteNonQuery();
            }

            Console.WriteLine("База данных успешно создана!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка создания БД: " + ex.Message);
        }
        finally
        {
            if (connection != null)
                connection.Close();
        }
    }

    
    static void AddBook()
    {
        SqliteConnection connection = null;

        try
        {
            Console.Write("Название книги: ");
            string title = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Название не может быть пустым!");
                return;
            }

            Console.Write("Автор: ");
            string author = Console.ReadLine();

            Console.Write("Год издания: ");
            if (!int.TryParse(Console.ReadLine(), out int year))
            {
                Console.WriteLine("Некорректный год!");
                return;
            }

            Console.Write("Цена: ");
            if (!double.TryParse(Console.ReadLine(), out double price))
            {
                Console.WriteLine("Некорректная цена!");
                return;
            }

            connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = @"
                INSERT INTO Books (Title, Author, Year, Price)
                VALUES (@title, @author, @year, @price);";

            using (SqliteCommand command =
                   new SqliteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@title", title);
                command.Parameters.AddWithValue("@author", author);
                command.Parameters.AddWithValue("@year", year);
                command.Parameters.AddWithValue("@price", price);

                command.ExecuteNonQuery();
            }

            Console.WriteLine("Книга успешно добавлена!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка добавления: " + ex.Message);
        }
        finally
        {
            if (connection != null)
                connection.Close();
        }
    }

    
    static void ShowAllBooks()
    {
        SqliteConnection connection = null;

        try
        {
            connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = "SELECT * FROM Books;";

            using (SqliteCommand command =
                   new SqliteCommand(sql, connection))
            using (SqliteDataReader reader = command.ExecuteReader())
            {
                Console.WriteLine("\n========== СПИСОК КНИГ ==========");

                Console.WriteLine(
                    "{0,-5} {1,-25} {2,-20} {3,-10} {4,-10}",
                    "ID", "Название", "Автор", "Год", "Цена");

                Console.WriteLine(
                    "--------------------------------------------------------------------------");

                bool hasBooks = false;

                while (reader.Read())
                {
                    hasBooks = true;

                    Console.WriteLine(
                        "{0,-5} {1,-25} {2,-20} {3,-10} {4,-10}",
                        reader["Id"],
                        reader["Title"],
                        reader["Author"],
                        reader["Year"],
                        reader["Price"]);
                }

                if (!hasBooks)
                {
                    Console.WriteLine("Библиотека пока пуста.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка вывода: " + ex.Message);
        }
        finally
        {
            if (connection != null)
                connection.Close();
        }
    }

    
    static void FindByAuthor(string author)
    {
        SqliteConnection connection = null;

        try
        {
            connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = @"
                SELECT * FROM Books
                WHERE Author LIKE @author;";

            using (SqliteCommand command =
                   new SqliteCommand(sql, connection))
            {
                command.Parameters.AddWithValue(
                    "@author", "%" + author + "%");

                using (SqliteDataReader reader =
                       command.ExecuteReader())
                {
                    Console.WriteLine("\nРезультаты поиска:");

                    bool found = false;

                    while (reader.Read())
                    {
                        found = true;

                        Console.WriteLine(
                            $"ID: {reader["Id"]} | " +
                            $"Название: {reader["Title"]} | " +
                            $"Автор: {reader["Author"]} | " +
                            $"Год: {reader["Year"]} | " +
                            $"Цена: {reader["Price"]}");
                    }

                    if (!found)
                    {
                        Console.WriteLine("Книги не найдены.");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка поиска: " + ex.Message);
        }
        finally
        {
            if (connection != null)
                connection.Close();
        }
    }

    
    static void UpdatePrice(int id, double newPrice)
    {
        SqliteConnection connection = null;

        try
        {
            connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = @"
                UPDATE Books
                SET Price = @price
                WHERE Id = @id;";

            using (SqliteCommand command =
                   new SqliteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@price", newPrice);
                command.Parameters.AddWithValue("@id", id);

                int rows = command.ExecuteNonQuery();

                if (rows > 0)
                    Console.WriteLine("Цена успешно изменена!");
                else
                    Console.WriteLine("Книга с таким ID не найдена.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка изменения цены: " + ex.Message);
        }
        finally
        {
            if (connection != null)
                connection.Close();
        }
    }

    
    static void DeleteBook(int id)
    {
        SqliteConnection connection = null;

        try
        {
            connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = @"
                DELETE FROM Books
                WHERE Id = @id;";

            using (SqliteCommand command =
                   new SqliteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);

                int rows = command.ExecuteNonQuery();

                if (rows > 0)
                    Console.WriteLine("Книга успешно удалена!");
                else
                    Console.WriteLine("Книга с таким ID не найдена.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка удаления: " + ex.Message);
        }
        finally
        {
            if (connection != null)
                connection.Close();
        }
    }
}
