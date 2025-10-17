/* using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var names = new List<string>();
            names.Add("a");
            names.Add("b");
            names.Add("c");
            names.Add("d");

            foreach (var name in names)
            {
                Console.WriteLine(name);
            }
        }
    }
}
*/

/* using System;
using System.Collections.Generic;

public class ListExample
{
    public static void Main(string[] args)
    {
        var names = new List<string>() { "s", "a", "i" };

        foreach (var name in names)
        {
            Console.WriteLine(name);
        }
    }
}
*/

/* using System;
using System.Collections.Generic;

public class Hashsetexample
{
    public static void Main(string[] args)
    {
        var names = new HashSet<string>();
        names.Add("s");
        names.Add("a");
        names.Add("b");
        names.Add("s");
        names.Add("t");

        foreach (var name in names)
        {
            Console.WriteLine(name);
        }
    }
}
*/

/* using System;
using System.Collections.Generic;

public class Hashsetexample
{
    public static void Main(string[] args)
    {
        var names=new HashSet<string>() { "s","a","i","a","s","t"};

        foreach (var boy in names)
        {
            Console.WriteLine(boy);
        }
    }
}
*/

/* using System;
using System.Collections.Generic;

public class Sortedsetexample
{
    public static void Main(string[] args)
    {
        var names = new SortedSet<string>();
        names.Add("sai");
        names.Add("surya");
        names.Add("tarak");
        names.Add("ajith");
        names.Add("sai");

        foreach (var boy in names) 
        {
            Console.WriteLine(boy);
        }


    }
}
*/

/* using System;
using System.Collections.Generic;
public class Sortedsetexample
{
    public static void Main(string[] args)
    {
        var names = new SortedSet<string>() { "rtvfe","erfd","hgffdsd","erfd","raina","dhoni"};
        foreach (var toy in names)
        {
            Console.WriteLine(toy);
        }
 
    }
}
*/

/* using System;
using System.Collections;
using System.Collections.Generic;
public class Stackexample
{
    public static void Main(string[] args)
    {
        Stack <string> names = new  Stack<string>();
        names.Push("tarak");
        names.Push("bhanu");
        names.Push("surya");
        names.Push("raina");

        foreach (string man in names)
        {
            Console.WriteLine(man);
        }
                Console.WriteLine("peek element " + names.Peek());
                Console.WriteLine("pop element " + names.Pop());
                Console.WriteLine("after pop , peek element " + names.Peek());
    
    }
}
*/

/* using System;
using System.Collections.Generic;
public class QueueExample
{
    public static void Main(string[] args)
    {
        Queue<string> names = new Queue<string>();
        names.Enqueue("Sonoo");
        names.Enqueue("Peter");
        names.Enqueue("James");
        names.Enqueue("Ratan");
        names.Enqueue("Irfan");

        foreach (string name in names)
        {
            Console.WriteLine(name);
        }
        Console.WriteLine("Peek element: " + names.Peek());
        Console.WriteLine("Dequeue: " + names.Dequeue());
        Console.WriteLine("After Dequeue, Peek element: " + names.Peek());
    }
}
*/

//////////GENERICS////////


/* using System;
namespace Csharpprogram
{
    class Genericclass<T>
    {
        public Genericclass(T msg)
        {
            Console.WriteLine(msg);                                      // generic class
        }
    }

    class program
    {
        public static void Main(string[] args)
        {
            Genericclass<string> gen = new Genericclass<string>("this is generic class");
            Genericclass<int> geni = new Genericclass<int>(33);
            Genericclass<char> gench = new Genericclass<char>('i');
        }
    }
}
*/

/* using System;
namespace Csharpprogram
{
    class GenericClass
    {
        public void show<T>(T msg)
        {
            Console.WriteLine(msg);                                  //GENERIC METHOD
        }
    }
    class program
    {
        static void Main(string[] args)
        {
            GenericClass genc = new GenericClass();
            genc.show("this is generic method");
            genc.show(101);
            genc.show('i');
        }
    }

}
*/

/* using System;
namespace CsharpProgram
{
    class Calculator
    {
        public static bool AreEqual<T>(T value1, T value2)
        {
            return value1.Equals(value2);
        }
    }
    class program
    {
        public static void Main(string[] args)
        {
            bool equal = Calculator.AreEqual<int>(4, 4);
            bool strequal = Calculator.AreEqual<string>("Happy", "interview");
            Console.WriteLine(equal + " " + strequal);
            Console.ReadLine();
        }
    }

}
*/

/* using System;
namespace CollectionProject
{
    class Math<T>
    {
        public T add(T a, T b)
        {
            dynamic d1 = a;
            dynamic d2=b;
            return d1 + d2;
        }
        public T sub(T a, T b)
        {
            dynamic d1 = a;
            dynamic d2 = b;
            return  d1 - d2;
        }
        public T mul(T a, T b)
        {
            dynamic d1 = a;
            dynamic d2 = b;
            return d1 * d2;
        }
        public T div(T a, T b)
        {
            dynamic d1 = a;
            dynamic d2 = b;
            return d1 / d2;
        }
    }
    public class TestGenericClass
    {
        static void Main(string[] args)
        {
            Math<int>mi = new Math<int>();
            Console.WriteLine(mi.add(100, 200));
            Console.WriteLine(mi.sub(200,100));
            Console.WriteLine(mi.mul(100,200));
            Console.WriteLine(mi.div(200,100));
            Console.WriteLine();
            Math<double>md=new
            Math<double>();
            Console.WriteLine(md.add(12.34, 64.55));
            Console.WriteLine(md.sub(34.65, 27.54));
            Console.WriteLine(md.mul(54.64, 58.05));
            Console.WriteLine(md.div(123.34, 24.55));
            Console.ReadLine();

        }
    }
}
*/

//DELEGATES//

/* using System;

    public delegate void Mydelegate(string Message);
class program
{
    static void ShowMessage(string msg)
    {
        Console.WriteLine("Message :" + msg);
    }
    static void Main()
    {
        Mydelegate ds = ShowMessage;
        ds("hello");

    }
}
*/

/* using System;
using System.Data;
public delegate int Mathoperation(int x, int y);
class program
{
    static int Add(int x, int y) =>x + y;
    static int Mul(int x, int y) =>x * y;

    static void Main(string[] args)
    {
        Mathoperation op1 = Add;
        Mathoperation op2 = Mul;
        Console.WriteLine("Addition :" + op1(10, 20));
        Console.WriteLine("Multiply :" + op2(10, 20));
    }
    
}
*/

/* using System;
public delegate void Mydelegate();
class program
{
    static void Method1()
    {
        Console.WriteLine("This is Method 1");
    }
    static void Method2()
    {
        Console.WriteLine("This is Method 2");
    }
    static void Main(string[] args)
    {
        Mydelegate my1 = Method1;
        Mydelegate my2 = Method2;
        Mydelegate my3 = my1 + my2;
        my3();
    }
}
*/

/* using System;
delegate void Calculator(int x, int y);
class Program
{
    public static void Add(int a, int b)
    {
        Console.WriteLine(a+b);
    }
    public static void Mult(int a, int b)
    {
        Console.WriteLine(a*b);
    }
    static void Main(string[] args)
    {
        Calculator cal= new Calculator(Add);
        cal(10, 20);
        Console.ReadLine();
        Calculator cal2= new Calculator(Mult);
        cal2(5, 10);
        Console.ReadLine();

    }
}
*/

/* using System;
public delegate void ShowMessage(string message);
class Program
{
    static void Main(string[] args)
    {
        ShowMessage asus = delegate (string message)
        {

            Console.WriteLine(message);

        };
        asus("Hello from ananynous method");
    }
}
*/

/* using System;
public delegate int Operation( int x, int y);
class Program
{
    static void Main(string[] args )
    {
        Operation add=(a,b)=> a + b;
        Operation sub=(a,b)=> a - b;
        Operation mul=(a,b)=> a * b;
        Operation div=(a,b)=> a / b;
        Console.WriteLine("Addition :" + add(5, 10));
        Console.WriteLine("Subtraction :" + sub(10, 3));
        Console.WriteLine("Multiplication :" + mul(7, 3));
        Console.WriteLine("Division :" + div(8, 3));
    }
}
*/

/* using System;
public delegate void PrintMessage(string message);
class program
{
    static void PrintUpper(string message)=>
        Console.WriteLine(message.ToUpper());
    static void PrintLower(string message)=> 
        Console.WriteLine(message.ToLower());
    static void ProcessMessage(PrintMessage print , string text)
    {
        print(text);
    }
    static void Main(string[] args)
    {
        ProcessMessage(PrintUpper, "hello world");
        ProcessMessage(PrintLower, "HELLO WORLD");
    }
}
*/

/* using System;
namespace Delegatesdemo
{
    public delegate void workperformer(int hours, WorkType worktype);
    class program
    {
        static void Main(string[] args)
        {
            workperformer del = new workperformer(Manager_Workper);
            del(10, WorkType.Golf);
            del.Invoke(50, WorkType. GotoMeetings);
            del.DynamicInvoke(10,WorkType.GenerateReports);
            del.Invoke(10,WorkType.GenerateReports);
            Console.ReadKey();
        }
        public static void Manager_Workper(int workhours, WorkType workType)
        {
            Console.WriteLine("work performed by event handeler");
            Console.WriteLine($"work hours: {workhours}, Work Type:{workType}");
        }
    }
    public enum WorkType
    {
        Golf,
        GotoMeetings,
        GenerateReports

    }
}
*/

/*using System;
namespace Delegatesdemo
{
    public delegate void Callbackmethod(string message);
    class program
    {
        static void Main(string[] args)
        {
            program obj = new program();
            Callbackmethod del = new Callbackmethod(obj.callback);
            Dosomework(del);
            Console.ReadKey();
        }
        public static void Dosomework(Callbackmethod del)
        {
            Console.WriteLine("processing some task");
            del("sai krishna");
        }
        public void callback(string message)
        {
            Console.WriteLine("callbackmethod executed");
            Console.WriteLine($"Hello:{message},Good Morning");
        }
    }

}
*/

/* using System;
namespace Multicastdelegate
{
    public class Rectangle
    {
        public void Getarea(double width, double height)
        {
            Console.WriteLine($"area is {width * height}");
        }
        public void Getparameter(double width, double height)
        {
            Console.WriteLine($"parameter is {2 * (width + height)}");
        }

        static void Main(string[] args)
        {
            while (true)
            {

                Console.WriteLine("enter width");
                string input = Console.ReadLine();
                if (input.ToLower() == "exit")
                {
                    Console.WriteLine("processing program");
                    break;

                }
                double width = Convert.ToDouble(input);
                Console.WriteLine("enter height");
                double height = Convert.ToDouble(Console.ReadLine());
                Rectangle ret = new Rectangle();
                ret.Getarea(width, height);
                ret.Getparameter(width, height);

            }
        }
    }
}
*/
/*
using System;
namespace multicastdelegate
{
    public class Rectangle
    {
        public void Getarea(double width, double height)
        {
            Console.WriteLine($"area is {width *height}");
        }
        public void Getparameter(double width , double height)
        {
            Console.WriteLine($"parameter is {2 * (width + height)}");
        }
        static void Main( string[] args )
        {
            Rectangle re= new Rectangle();
            re.Getarea(12, 23);
            re.Getparameter(12, 23);
            Console.ReadLine();
        }
    }

}
*/


using System;
namespace DelegateDemo
{
    public class AnonymousMethods
    {
        public delegate string GreetingsDelegate(string name);
        public static string Greetings(string name)
        {
            return "Hello @" + name + " Welcome to Dotnet Tutorials";
        }

        static void Main(string[] args)
        {
            GreetingsDelegate gd = new GreetingsDelegate(AnonymousMethods.Greetings);
            string GreetingsMessage = gd.Invoke("Pranaya");
            Console.WriteLine(GreetingsMessage);
            Console.ReadKey();
        }
    }
}













