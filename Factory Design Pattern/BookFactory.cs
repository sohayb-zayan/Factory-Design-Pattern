using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factory_Design_Pattern;



public class HBookFactory
{
    public static IHistoryBook HBook1()
    {
        return new Hbook1("HBook1 Name", "HBook1 auther");
    }
    public static IHistoryBook HBook2()
    {
        return new Hbook1("HBook2 Name", "HBook2 auther");
    }
    public static IHistoryBook HBook3()
    {
        return new Hbook1("HBook2 Name", "HBook2 auther");
    }
}

public class GBookFactory
{
    public static IGeographyBook GBook1()
    {
        return new Gbook1("GBook1 Name", "GBook1 auther");
    }
    public static IGeographyBook GBook2()
    {
        return new Gbook1("GBook2 Name", "GBook2 auther");
    }
    public static IGeographyBook GBook3()
    {
        return new Gbook1("GBook3 Name", "GBook3 auther");
    }
}

