using System.ComponentModel.Design;

namespace Factory_Design_Pattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region MyRegion
            Console.WriteLine("chose History book");
            Console.WriteLine("history books \n 1- The History of al-Tabari \n 2- The Complete History\" (al-Kamil fi al-Tarikh) \n 3- The Muqaddimah");
            (IHistoryBook Hbook, IGeographyBook Gbook) order = new();
            int choice; 
            #endregion
            if (int.TryParse(Console.ReadLine(), out choice)) 
            {
                switch(choice)
                {
                    case 1:
                        order.Hbook = HBookFactory.HBook1();
                        break;
                    case 2:
                        order.Hbook = HBookFactory.HBook2();
                        break;
                    case 3:
                        order.Hbook = HBookFactory.HBook3();
                        break;

                    default:
                        break;
                }
            }

            #region MyRegion
            Console.Clear();
            Console.WriteLine("chose Geography book");
            Console.WriteLine("geography books \n 1- Kitab al-Masalik wa al-Mamalik \n 2- Kitab Surat al-Ard \n 3- Ahsan al-Taqasim fi Maʿrifat al-Aqalim"); 
            #endregion

            if (int.TryParse(Console.ReadLine(), out choice))
            {
                switch (choice)
                {
                    case 1:
                        order.Gbook = GBookFactory.GBook1();
                        break;
                    case 2:
                        order.Gbook = GBookFactory.GBook2();
                        break;
                    case 3:
                        order.Gbook = GBookFactory.GBook3();
                        break;

                    default:
                        break;
                }
            }


            order.Hbook?.GetBook();
            order.Gbook?.GetBook();

        }
    }
}
