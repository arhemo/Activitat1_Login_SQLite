using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameSceneController : MonoBehaviour
{
    [Header("Información del usuario")]
    [SerializeField] private TMP_Text usernameText; // Texto donde se muestra el nombre del usuario conectado

    // Se ejecuta al iniciar la escena
    private void Start()
    {
        // Comprueba que exista una sesión activa
        if (GameSession.UserId < 0)
        {
            // Si no hay sesión, vuelve a la pantalla de login
            SceneManager.LoadScene("LoginScene");
            return;
        }

        // Comprueba que el texto esté asignado
        if (usernameText == null)
        {
            Debug.LogError("No se ha asignado UsernameText en el Inspector.");
            return;
        }
        
        usernameText.text = "Usuario: " + GameSession.Username; // Muestra el nombre del usuario conectado
    }

    // Cierra la sesión y vuelve a la pantalla de login
    public void Logout()
    {
        GameSession.Logout(); // Elimina los datos de la sesión actual
        SceneManager.LoadScene("LoginScene"); // Regresa a la escena de inicio de sesión
    }
}