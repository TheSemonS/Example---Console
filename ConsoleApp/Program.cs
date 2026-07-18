//var index = 0;
//for (index = 0; index < 10; index++)
//{
//    if (index % 2 == 0)
//    {
//        Console.WriteLine(index);
//    }
//}

//// --------------------------------------------------
//Console.WriteLine("Menu");
//Console.WriteLine("1. Сложение");
//Console.WriteLine("2. Вычитание");
//Console.WriteLine("Exit");
//Console.Write("Введите число: ");
//var input = Console.ReadLine();
//Console.Write("Введите число: ");
//int.TryParse(Console.ReadLine(), out var number1);
//Console.Write("Введите число: ");
//int.TryParse(Console.ReadLine(), out var number2);
//var result = 0;
//if (input == "1")
//{
//    result = number1 + number2;
//}
//if (input == "2")
//{
//    result = number1 - number2;
//}

//Console.WriteLine($"Вы получили - {result}");

//int number = 0;
//string text = "qwerty";
//var variant = new object();

using System;
using Microsoft.Data.SqlClient;

var connectionString = "Server=localhost,1433;Initial Catalog=gamesdb;MultipleActiveResultSets=True;TrustServerCertificate=true;User Id=sa;Password=Qwerty2009";

SqlConnection? connection = null;
bool isRunning = true;

while (isRunning)
{
    Console.Clear();
    PrintStatus(connection);
    Console.WriteLine("1. Подключиться к БД");
    Console.WriteLine("2. Отключиться от БД");
    Console.WriteLine("3. Добавить игру (указать Name)");
    Console.WriteLine("4. Удалить игру (указать ID)");
    Console.WriteLine("5. Показать список всех игр"); // Добавлен новый пункт
    Console.WriteLine("0. Выйти из программы");
    Console.Write("\nВыберите действие: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1": Connect(ref connection, connectionString); break;
        case "2": Disconnect(ref connection); break;
        case "3": AddGame(connection); break;
        case "4": DeleteGame(connection); break;
        case "5": ShowAllGames(connection); break; // Вызов нового метода
        case "0": Disconnect(ref connection); isRunning = false; break;
        default: ShowMessage("Неверный ввод. Нажмите любую клавишу..."); break;
    }
}

static void PrintStatus(SqlConnection? connection)
{
    string status = (connection != null && connection.State == System.Data.ConnectionState.Open)
        ? "ПОДКЛЮЧЕНО"
        : "ОТКЛЮЧЕНО";
    Console.WriteLine($"[Статус БД: {status}]\n");
}

static void Connect(ref SqlConnection? connection, string connectionString)
{
    if (connection != null && connection.State == System.Data.ConnectionState.Open)
    {
        ShowMessage("Вы уже подключены к базе данных!");
        return;
    }

    try
    {
        connection = new SqlConnection(connectionString);
        connection.Open();
        ShowMessage("Успешное подключение к БД!");
    }
    catch (Exception ex)
    {
        connection = null;
        ShowMessage($"Ошибка подключения: {ex.Message}");
    }
    //finally { connection?.Close(); }
}

static void Disconnect(ref SqlConnection? connection)
{
    if (connection == null || connection.State == System.Data.ConnectionState.Closed)
    {
        ShowMessage("Соединение уже закрыто или не было создано.");
        return;
    }

    connection.Close();
    connection.Dispose();
    connection = null;
    ShowMessage("Соединение с БД успешно закрыто.");
}

static void AddGame(SqlConnection? connection)
{
    if (!IsConnected(connection)) return;

    Console.Write("Введите название игры: ");
    string? name = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(name))
    {
        ShowMessage("Название игры не может быть пустым!");
        return;
    }

    string query = "INSERT INTO Games (Name) VALUES (@Name)"; // Таблица исправлена на Games

    try
    {
        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.AddWithValue("@Name", name);
            int rowsAffected = command.ExecuteNonQuery();
            ShowMessage($"Игра '{name}' успешно добавлена (строк изменено: {rowsAffected}).");
        }
    }
    catch (Exception ex)
    {
        ShowMessage($"Ошибка при добавлении: {ex.Message}");
    }
}

static void DeleteGame(SqlConnection? connection)
{
    if (!IsConnected(connection)) return;

    Console.Write("Введите ID игры для удаления: ");
    string? inputId = Console.ReadLine();

    if (!int.TryParse(inputId, out int id))
    {
        ShowMessage("Ошибка! ID должен быть числом.");
        return;
    }

    string query = "DELETE FROM Games WHERE Id = @Id"; // Таблица исправлена на Games

    try
    {
        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.AddWithValue("@Id", id);
            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected > 0)
                ShowMessage($"Игра с ID {id} успешно удалена.");
            else
                ShowMessage($"Игра с ID {id} не найдена в таблице.");
        }
    }
    catch (Exception ex)
    {
        ShowMessage($"Ошибка при удалении: {ex.Message}");
    }
}

// Новый метод для чтения и вывода списка всех записей
static void ShowAllGames(SqlConnection? connection)
{
    if (!IsConnected(connection)) return;

    string query = "SELECT Id, Name FROM Games ORDER BY Id ASC"; // Сортировка по возрастанию ID

    try
    {
        using (SqlCommand command = new SqlCommand(query, connection))
        using (SqlDataReader reader = command.ExecuteReader())
        {
            Console.WriteLine("\n--- Список игр в базе данных ---");

            if (!reader.HasRows)
            {
                Console.WriteLine("В таблице пока нет ни одной игры.");
            }
            else
            {
                // Выводим заголовки столбцов красивой таблицей
                Console.WriteLine($"{"ID",-6} | {"Название игры"}");
                Console.WriteLine(new string('-', 35));

                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    string name = reader.GetString(1);
                    Console.WriteLine($"{id,-6} | {name}");
                }
            }
            Console.WriteLine("--------------------------------");
        }

        Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
        Console.ReadKey();
    }
    catch (Exception ex)
    {
        ShowMessage($"Ошибка при чтении данных: {ex.Message}");
    }
}

static bool IsConnected(SqlConnection? connection)
{
    if (connection == null || connection.State != System.Data.ConnectionState.Open)
    {
        ShowMessage("Ошибка! Сначала необходимо подключиться к БД (Пункт 1).");
        return false;
    }
    return true;
}

static void ShowMessage(string message)
{
    Console.WriteLine($"\n{message}");
    Console.WriteLine("Нажмите любую клавишу для продолжения...");
    Console.ReadKey();
}

