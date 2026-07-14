using System.Text.RegularExpressions;

namespace Cartora.Helpers
{
    public class GenerateSlug
    {
        public static string Generate(string name)
        {
            return Regex.Replace(name.Trim().ToLower(), @"\s+", "-");
        }
    }
}
