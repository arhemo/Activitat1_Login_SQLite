public static class GameSession
{
    // Identificador del usuario que ha iniciado sesión, el valor -1 indica que no hay ninguna sesión activa
    public static int UserId = -1;

    // Nombre del usuario que ha iniciado sesión
    public static string Username = "";

    // Cierra la sesión y elimina los datos del usuario actual
    public static void Logout()
    {
        UserId = -1;
        Username = "";
    }
}