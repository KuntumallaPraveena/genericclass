using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace genericclass
{
    class myclass<T>
    {
        T a;
        internal myclass(T a)    //generic constructor
        {
            this.a = a;
        }
        internal void Display()
        {
            Console.WriteLine("Value of a is:" + a);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass<int> m = new myclass<int>(100);
            m.Display();
            myclass<string> s = new myclass<string>("Welcome");
            s.Display();
        }
    }
}
