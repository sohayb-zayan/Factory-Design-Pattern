

namespace Factory_Design_Pattern;
public interface IGeographyBook : IBook
{

}
public class Gbook1 : Book, IGeographyBook
{
    public Gbook1(string name, string auther) : base(name, auther)
    {
    }

    public void GetBook()
     {
            Console.WriteLine($"----------" + Show() + "---------------");
    }
    
}

public class Gbook2 : Book, IGeographyBook
{
    public Gbook2(string name, string auther) : base(name, auther)
    {
    }

        public void GetBook()
        {
            Console.WriteLine($"----------" + Show() + "---------------");
        }
    
}

public class Gbook3 : Book, IGeographyBook
{
    public Gbook3(string name, string auther) : base(name, auther)
    {
    }
    public void GetBook()
    {
        Console.WriteLine($"----------" + Show() + "---------------");
    }
}


