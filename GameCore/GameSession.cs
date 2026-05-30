namespace TicTac
{
    public class GameSession
    {
        private static string _username = "Player";

        public static string Username
        {
            get => _username;
            set => _username = string.IsNullOrWhiteSpace(value) ? "Player" : value.Trim();
        }
    }
}
