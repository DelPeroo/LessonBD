using System;
using Microsoft.Data.Sqlite;


string connectionString = "Data source=Mystudents.db";



//создание бд

using (var  connection = new SqliteConnection(connectionString))
{
    connection.Open();
    string sql = "CREATE TABLE IF NOT EXISTS Students (ID INTEGER PRIMARY KEY AUTOINCREMENT, FullName TEXT NOT NULL, STudentGroup TEXT NOT NULL)";
    var command = new SqliteCommand(sql, connection);
    command.ExecuteNonQuery();
    Console.WriteLine("База создана");


    //заполнение бд

    string insertSql = "INSERT INTO Students (FullName, STudentGroup) VALUES (@name, @group)";

    using (var insertCommand = new SqliteCommand(insertSql, connection))
    {
        insertCommand.Parameters.AddWithValue("@name", "Ефремов В.С.");
        insertCommand.Parameters.AddWithValue("@group", "УПИТ 09.03.03");
        insertCommand.ExecuteNonQuery();
        Console.WriteLine("Студент добавлен в базу!");
    }


}

//вытягивание данных из бд

using (var connection = new SqliteConnection(connectionString))
{
    connection.Open();

    // 2. SQL запрос на выборку всех данных
    string sql = "SELECT FullName, StudentGroup FROM Students";

    using (var command = new SqliteCommand(sql, connection))
    {
        // 3. Используем ExecuteReader вместо ExecuteNonQuery
        // Это создает "читателя", который стоит в начале таблицы
        using (var reader = command.ExecuteReader())
        {
            Console.WriteLine("--- Список студентов из базы ---");

            // 4. Цикл работает, пока в таблице есть следующая строка
            while (reader.Read())
            {
                // Достаем данные по именам колонок
                string name = reader.GetString(0);  // Или reader["FullName"]
                string group = reader.GetString(1); // Или reader["StudentGroup"]

                Console.WriteLine($"Студент: {name} | Группа: {group}");
            }
        }
    }
}
// поиск в бд
using (var connection = new SqliteConnection(connectionString))
{
    connection.Open();

    // 1. SQL запрос с условием WHERE и заглушкой @searchName
    string sql = "SELECT FullName, StudentGroup FROM Students WHERE FullName = @searchName";

    using (var command = new SqliteCommand(sql, connection))
    {
        // 2. Подставляем реальное значение в заглушку
        // Допустим, мы ищем именно тебя
        command.Parameters.AddWithValue("@searchName", "Ефремов В.С.");

        using (var reader = command.ExecuteReader())
        {
            // 3. Проверяем, нашлось ли что-то
            if (reader.Read())
            {
                string name = reader.GetString(0);
                string group = reader.GetString(1);

                Console.WriteLine($"Найдено: {name} из группы {group}");
            }
            else
            {
                Console.WriteLine("Студент с таким именем не найден.");
            }
        }
    }
}

//поиск и изменение данных
// лучше обновлять по id вот так, что бы избежать sql инъекции  UPDATE Students SET StudentGroup = @group WHERE Id = @id
using (var connection = new SqliteConnection(connectionString))
{
    connection.Open();

    // 1. SQL запрос: Обнови (UPDATE) таблицу Students, 
    // установи (SET) новую группу ТАМ, ГДЕ (WHERE) имя совпадает.
    string sql = "UPDATE Students SET StudentGroup = @newGroup WHERE FullName = @targetName";

    using (var command = new SqliteCommand(sql, connection))
    {
        // 2. Подставляем параметры
        command.Parameters.AddWithValue("@newGroup", "УПИТ 09.03.04"); // Новая группа
        command.Parameters.AddWithValue("@targetName", "Ефремов В.С."); // Кого ищем

        // 3. Выполняем команду
        // ExecuteNonQuery возвращает количество измененных строк.
        int rowsAffected = command.ExecuteNonQuery();

        if (rowsAffected > 0)
        {
            Console.WriteLine($"Успех! Данные обновлены для {rowsAffected} записей.");
        }
        else
        {
            Console.WriteLine("Студент не найден, ничего не изменилось.");
        }
    }
}
// удаление из бд, если хочу удалить по имени то - DELETE FROM Students WHERE FullName = @name
using (var connection = new SqliteConnection(connectionString))
{
    connection.Open();

    // Удаляем студента, у которого ID равен 1
    string sql = "DELETE FROM Students WHERE Id = @id";

    using (var command = new SqliteCommand(sql, connection))
    {
        command.Parameters.AddWithValue("@id", 1);

        int rowsAffected = command.ExecuteNonQuery();
        Console.WriteLine($"Удалено строк: {rowsAffected}");
    }
}