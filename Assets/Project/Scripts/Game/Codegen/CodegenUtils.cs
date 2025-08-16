using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace Project.Codegen
{
    public static class CodegenUtils
    {
        public static string GetNamespaceForPath(string path)
        {
            if (Regex.IsMatch(path, @"\.\w+$"))
                path = Path.GetDirectoryName(path);
            var components = path.Split('/').SkipWhile(s => s != "Scripts").Skip(1);
            var result = string.Join(".", components);
            result  = "Project." + result;
            return result;
        }
    
        public static string FirstCharToLowerCase(string str)
        {
            if (string.IsNullOrEmpty(str) || char.IsLower(str[0]))
                return str;

            return char.ToLower(str[0]) + str.Substring(1);
        }
    
        public static string FirstCharToUpperCase(string str)
        {
            if (string.IsNullOrEmpty(str) || char.IsUpper(str[0]))
                return str;

            return char.ToUpper(str[0]) + str.Substring(1);
        }
    }
}
