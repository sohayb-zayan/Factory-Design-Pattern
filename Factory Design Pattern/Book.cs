

namespace Factory_Design_Pattern;

    public interface IBook
     {   
        void GetBook();
    }

    public abstract class Book
    {
        public string name { get; set; }
        public string author { get; set; }


        public Book(string name , string auther)
        {
            this.name = name;

            this.author = auther;
          
        }
        protected string Show()
        {
            return $"|- Name: {name} / author: {author} ";
        }
    }

