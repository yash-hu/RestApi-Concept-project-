namespace RestApi.Extensions
{
    public static class StringExtensions
    {
        public static bool HasContent(this string content)
        {
            if(string.IsNullOrEmpty(content) || string.IsNullOrEmpty(content.Trim())) return false;
            return true;
        }

        public static bool EqualsIgnoreCase(this string str1,string str2)
        {
            return str1.Equals(str2,StringComparison.InvariantCultureIgnoreCase);
        }
    }
}
