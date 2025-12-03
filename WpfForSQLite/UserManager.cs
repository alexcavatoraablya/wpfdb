using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfForSQLite;

public class UserManager
{
    //SQLite connection string
    //створює параметри
    string connectionDB = @"Data Source=mydb.db";
    string sql = "CREATE TABLE IF NOT EXISTS users (" +
        "Id INTEGER PRIMARY KEY AUTOINCREMENT, " +
        "Email TEXT NOT NULL UNIQUE, " +
        "FirstName TEXT NOT NULL, " +
        "LastName TEXT NOT NULL, " +
        "Phone TEXT, " +
        "Password TEXT NOT NULL);";
    public UserManager()
    {
        InitializeFileDB();
    }
    //Ініціалізація файлової БД
    private void InitializeFileDB()
    {
        //З'єднання з файлом БД
        var connection = new SqliteConnection(connectionDB);
        //відкриваємо з'єднання
        connection.Open();
        //Створення команди
        var command = connection.CreateCommand();
        command.CommandText = sql; //текст команди на виконання
        command.ExecuteNonQuery(); // виконання команди
        connection.Close(); //закриття з'єднання
    }

    public void CreateUser(MyUser user)
    {
        //використовуємо з'єднання
        using var connection = new SqliteConnection(connectionDB);
        //відкриваємо з'єднання
        connection.Open();
        //створює базу даних користувача
        var command = connection.CreateCommand();
        //вписує параметри в такому порядку у таблицю
        command.CommandText =
        @"
        INSERT INTO users (Email, FirstName, LastName, Phone, Password)
        VALUES ($email, $firstName, $lastName, $phone, $password);";
        //створює параметри користувача
        command.Parameters.AddWithValue("$email", user.Email);
        command.Parameters.AddWithValue("$firstName", user.FirstName);
        command.Parameters.AddWithValue("$lastName", user.LastName);
        command.Parameters.AddWithValue("$phone", user.Phone);
        command.Parameters.AddWithValue("$password", user.Password);
        //виконує команду що відрображає базу даних
        command.ExecuteNonQuery();
    }
}
