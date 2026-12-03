using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System;

public class LoginUI : MonoBehaviour
{
    [Header("Campos de entrada")]
    [SerializeField] private TMP_InputField usernameInput; // Campo donde se introduce el nombre de usuario
    [SerializeField] private TMP_InputField passwordInput; // Campo donde se introduce la contraseña

    [Header("Panel de errores")]
    [SerializeField] private GameObject errorPanel; // Panel que aparece cuando hay que mostrar un mensaje
    [SerializeField] private TMP_Text errorText; // Texto que muestra el mensaje dentro del panel

    // Registra un usuario nuevo
    public void Register()
    {
        // Comprueba que los elementos de la interfaz estén asignados
        if (!CheckReferences())
            return;

        // Recupera los datos introducidos por el usuario
        string username = usernameInput.text.Trim();
        string password = passwordInput.text;

        // Comprueba que el nombre de usuario no esté vacío
        if (string.IsNullOrWhiteSpace(username))
        {
            ShowError("Introduce un nombre de usuario.");
            return;
        }

        // Comprueba que la contraseña tenga al menos 8 caracteres
        if (password.Length < 8)
        {
            ShowError("La contraseña debe tener al menos 8 caracteres.");
            return;
        }

        try
        {
            // Registra el usuario en la base de datos
            DatabaseManager.RegisterUser(username, password);

            // Informa de que el registro se ha realizado correctamente
            ShowError("Usuario registrado correctamente.");

            // Limpia el campo de contraseña
            passwordInput.text = "";
        }
        catch (InvalidOperationException exception)
        {
            ShowError(exception.Message); // Muestra el error cuando el usuario ya existe
        }
        catch (ArgumentException exception)
        {
            ShowError(exception.Message); // Muestra los errores relacionados con los datos introducidos
        }
        catch (Exception exception)
        {
            // Guarda los detalles del error en la consola
            Debug.LogException(exception);

            // Muestra un mensaje general dentro del juego
            ShowError("No se ha podido registrar el usuario.");
        }
    }

    // Comprueba las credenciales e inicia sesión
    public void Login()
    {
        // Comprueba que los elementos de la interfaz estén asignados
        if (!CheckReferences())
            return;

        // Recupera los datos introducidos por el usuario
        string username = usernameInput.text.Trim();
        string password = passwordInput.text;

        // Comprueba que se hayan introducido ambas credenciales
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
        {
            ShowError("Introduce el usuario y la contraseña.");
            return;
        }

        try
        {
            // Variables donde se guardarán los resultados de la consulta
            int userId;
            string errorMessage;

            // Comprueba las credenciales en la base de datos
            bool success = DatabaseManager.LoginUser(username, password, out userId, out errorMessage);

            // Si las credenciales no son correctas, muestra el error
            if (!success)
            {
                ShowError(errorMessage);
                return;
            }

            // Guarda los datos del usuario que ha iniciado sesión
            GameSession.UserId = userId;
            GameSession.Username = username;

            // Carga la escena principal del juego
            SceneManager.LoadScene("GameScene");
        }
        catch (Exception exception)
        {
            // Guarda los detalles del error en la consola
            Debug.LogException(exception);

            // Informa del problema al usuario
            ShowError("Se ha producido un error al iniciar sesión.");
        }
    }

    // Comprueba que todas las referencias necesarias estén asignadas
    private bool CheckReferences()
    {
        if (usernameInput == null || passwordInput == null || errorPanel == null || errorText == null)
        {
            Debug.LogError("Faltan referencias en el Inspector de LoginUI.");
            return false;
        }

        return true;
    }

    // Muestra un mensaje dentro del panel de errores
    private void ShowError(string message)
    {
        errorText.text = message;
        errorPanel.SetActive(true);
    }

    // Cierra el panel de errores
    public void CloseError()
    {
        if (errorPanel != null)
            errorPanel.SetActive(false);
    }
}