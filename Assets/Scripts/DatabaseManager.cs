using UnityEngine;
using System;
using System.Data;
using System.IO;
using Mono.Data.Sqlite;

public static class DatabaseManager
{
    
    private static string dbPath; // Ruta donde se almacenará el archivo de la base de datos
    private static bool isInitialized = false; // Indica si la base de datos ya se ha inicializado

    // Inicializa la base de datos y crea la tabla si no existe
    public static void InitializeDatabase()
    {
        // Evita inicializar la misma base de datos varias veces
        if (isInitialized)
            return;

        dbPath = Path.Combine(Application.persistentDataPath, "UsersDatabase.sqlite"); // Construye la ruta del archivo SQLite

        // Crea la conexión con la base de datos
        using (IDbConnection connection = CreateConnection())
        {
            // Crea un comando SQL
            using (IDbCommand command = connection.CreateCommand())
            {
                // Define la estructura de la tabla de usuarios
                command.CommandText = "CREATE TABLE IF NOT EXISTS Users (" + "UserID INTEGER PRIMARY KEY AUTOINCREMENT, " + "Username TEXT NOT NULL UNIQUE, " + "Password TEXT NOT NULL CHECK(length(Password) >= 8)" + ");";

                // Ejecuta la consulta que crea la tabla
                command.ExecuteNonQuery();
            }
        }
        
        isInitialized = true; // Indica que la inicialización ha terminado correctamente

        Debug.Log("Base de datos inicializada correctamente.");
        Debug.Log("Ruta de la base de datos: " + dbPath);
    }

    // Comprueba que la base de datos está inicializada
    private static void EnsureInitialized()
    {
        if (!isInitialized)
            InitializeDatabase();
    }

    // Crea y abre una conexión con SQLite
    private static IDbConnection CreateConnection()
    {
        string dbUri = "URI=file:" + dbPath;

        IDbConnection connection = new SqliteConnection(dbUri);

        connection.Open();

        return connection;
    }

    // Registra un usuario nuevo en la base de datos
    public static void RegisterUser(string username, string password)
    {
        EnsureInitialized();

        // Comprueba que los datos introducidos sean válidos
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("El nombre de usuario no puede estar vacío.");

        if (password == null || password.Length < 8)
            throw new ArgumentException("La contraseña debe tener al menos 8 caracteres.");

        // Comprueba si el nombre de usuario ya está registrado
        if (UsernameExists(username))
            throw new InvalidOperationException("Este nombre de usuario ya está registrado.");

        // Abre una conexión con la base de datos
        using (IDbConnection connection = CreateConnection())
        {
            using (IDbCommand command = connection.CreateCommand())
            {
                command.CommandText = "INSERT INTO Users (Username, Password) " + "VALUES (@username, @password);"; // Inserta el nuevo usuario utilizando parámetros SQL
                command.Parameters.Add(new SqliteParameter("@username", username)); // Asigna el nombre de usuario al parámetro
                command.Parameters.Add(new SqliteParameter("@password", password)); // Asigna la contraseña al parámetro
                command.ExecuteNonQuery(); // Ejecuta la inserción del nuevo registro
            }
        }

        Debug.Log("Usuario registrado correctamente.");
    }

    // Comprueba si un nombre de usuario ya existe
    public static bool UsernameExists(string username)
    {
        EnsureInitialized();

        using (IDbConnection connection = CreateConnection())
        {
            using (IDbCommand command = connection.CreateCommand())
            {
                command.CommandText = "SELECT COUNT(*) FROM Users " + "WHERE Username = @username;"; // Cuenta los registros que tienen ese nombre
                
                command.Parameters.Add(new SqliteParameter("@username", username)); // Asigna el nombre de usuario a la consulta

                long count = Convert.ToInt64(command.ExecuteScalar()); // Obtiene el número de coincidencias

                return count > 0;
            }
        }
    }

    // Comprueba las credenciales de un usuario
    public static bool LoginUser(string username, string password, out int userId, out string errorMessage)
    {
        EnsureInitialized();

        // Valores iniciales por si el acceso no es correcto
        userId = -1;
        errorMessage = "";

        // Comprueba que se hayan introducido las credenciales
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
        {
            errorMessage = "Introduce el usuario y la contraseña.";
            return false;
        }

        using (IDbConnection connection = CreateConnection())
        {
            using (IDbCommand command = connection.CreateCommand())
            {
                command.CommandText = "SELECT UserID, Password FROM Users " + "WHERE Username = @username;"; // Busca el identificador y la contraseña del usuario
                command.Parameters.Add(new SqliteParameter("@username", username)); // Asigna el nombre de usuario a la consulta

                // Ejecuta la consulta y obtiene los resultados
                using (IDataReader reader = command.ExecuteReader())
                {
                    // Comprueba si se ha encontrado algún usuario
                    if (!reader.Read())
                    {
                        errorMessage = "El usuario no existe.";
                        return false;
                    }
                    
                    string storedPassword = reader.GetString(1); // Recupera la contraseña almacenada

                    // Comprueba si las contraseñas coinciden
                    if (storedPassword != password)
                    {
                        errorMessage = "La contraseña es incorrecta.";
                        return false;
                    }
                    
                    userId = reader.GetInt32(0); // Recupera el identificador del usuario

                    return true;
                }
            }
        }
    }
}