using System.Text.RegularExpressions;

public class PasswordValidator
{
    public static bool IsStrongPassword(string password, out string message)
    {
        message = "";

        if (password.Length < 8)
        {
            message = "Лозинката мора да има најмалку 8 карактери.";
            return false;
        }

        if (!Regex.IsMatch(password, "[A-Z]"))
        {
            message = "Лозинката мора да содржи голема буква.";
            return false;
        }

        if (!Regex.IsMatch(password, "[a-z]"))
        {
            message = "Лозинката мора да содржи мала буква.";
            return false;
        }

        if (!Regex.IsMatch(password, "[0-9]"))
        {
            message = "Лозинката мора да содржи број.";
            return false;
        }

        if (!Regex.IsMatch(password, "[^a-zA-Z0-9]"))
        {
            message = "Лозинката мора да содржи специјален знак.";
            return false;
        }

        return true;
    }
}
