using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    public class ConsoleGreeter : IGreeter
    {
        public string Greet(string name)
        {
            return $"Hello, {name}!";
        }
    }
}
