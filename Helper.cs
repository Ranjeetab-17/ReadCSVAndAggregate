using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingTest
{
    public static class Helper
    {
        public static string ToGetValue(this string input, int index)
        {
            return input.Split(',')[index].Replace("\"", "");
        }
    }
}
