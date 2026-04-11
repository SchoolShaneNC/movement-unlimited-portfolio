namespace MovementUnlimited_Remake.Helpers
{
    public static class ViewHelpers
    {
        public static string DisplayOrDash(object value)
        {
            return value == null || string.IsNullOrWhiteSpace(value.ToString())
                ? "-"
                : value.ToString();
        }
    }
}
