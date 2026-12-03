using UnityEngine;

public class DatabaseInitializer : MonoBehaviour
{
    // Inicializa la base de datos antes de empezar a utilizarla
    private void Awake()
    {
        try
        {
            DatabaseManager.InitializeDatabase();
        }
        catch (System.Exception exception)
        {
            Debug.LogError("Error al inicializar la base de datos: " + exception.Message);
        }
    }
}