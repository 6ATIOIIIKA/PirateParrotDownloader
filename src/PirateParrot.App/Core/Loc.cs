namespace PirateParrot.App
{
    /// <summary>Локализация интерфейса: русский (по умолчанию) и английский.</summary>
    public static class Loc
    {
        public static bool English;

        public static string S(string ru, string en)
        {
            return English ? en : ru;
        }
    }
}
