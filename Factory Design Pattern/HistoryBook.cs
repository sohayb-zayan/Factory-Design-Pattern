using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factory_Design_Pattern;

public interface IHistoryBook : IBook
{
   
}

public class Hbook1 : Book, IHistoryBook
{
    public Hbook1(string name, string auther) : base(name, auther)
    {
    }
    public void GetBook()
    {
       Console.WriteLine($"----------"+Show()+"---------------");
    }
}

public class Hbook2 : Book, IHistoryBook
{
    public Hbook2(string name, string auther) : base(name, auther)
    {
    }
    public void GetBook()
    {
        Console.WriteLine($"----------" + Show() + "---------------");
    }
}

public class Hbook3 : Book, IHistoryBook
{
    public Hbook3(string name, string auther) : base(name, auther)
    {
    }
    public void GetBook()
    {
        Console.WriteLine($"----------" + Show() + "---------------");
    }
}


