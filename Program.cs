using System.Threading.Channels;

namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library();

        }
    }


    public static class Tools
    {
        // Validation Methods
        public static string ValidateString(string str)
        {
            if (!string.IsNullOrEmpty(str))
                return str;
            return null;
        }
        public static int ValidateInt(string str)
        {
            if (int.TryParse(str, out int result))
                return result;
            return 0;
        }


        // Menu Method
        public static void MenuItems()
        {
            Console.WriteLine("\n===> Library Menu <===\n");
            Console.WriteLine("\tA <- Add Book.");
            Console.WriteLine("\tS <- Search Book.");
            Console.WriteLine("\tB <- Borrow Book.");
            Console.WriteLine("\tR <- Return Book.");
            Console.WriteLine("\tQ <- Quit.");
        }
    }

    public class Book
    {
        public string title;
        public string author;
        public int isbn;
        public bool isAvilable;

        public Book(string title, string author, string isbn, bool isAvilable)
        {
            this.title = Tools.ValidateString(title);
            this.author = Tools.ValidateString(author);
            this.isbn = Tools.ValidateInt(isbn);
            this.isAvilable = isAvilable;
        }
    }

    public class Library
    {
        private List<Book> _books = new List<Book>();

        private char _choise;

        public Library()
        {
            Console.WriteLine(" \n  Welcome (-_-)!\n ");
            Start();
        }



        public void Start()
        {

            do
            {
                do
                {

                    Tools.MenuItems();
                    Console.Write("Enter Your Choise => ");
                    this._choise = Console.ReadKey().KeyChar;
                    this._choise = char.ToUpper(this._choise);

                    Console.WriteLine("---------------------------------------------------");


                    if (!(_choise == 'A' || _choise == 'B' || _choise == 'S' || _choise == 'R' || _choise == 'Q'))
                    {
                        Console.Clear();
                        Console.WriteLine("\n===> Unknown selection (X) , please try again. <====\n");
                        continue;
                    }

                    switch (this._choise)
                    {
                        case 'A':
                            Console.Clear();
                            AddBook();
                            break;
                        case 'S':
                            Console.Clear();
                            SearchBook();
                            break;
                        case 'B':
                            Console.Clear();
                            BorrowBook();
                            break;
                        case 'R':
                            Console.Clear();
                            ReturnBook();
                            break;
                        case 'Q':
                            Console.Clear();
                            goto Quit;

                    }

                }
                while (!(_choise == 'A' || _choise == 'B' || _choise == 'S' || _choise == 'R' || _choise == 'Q'));
            }
            while (_choise == 'A' || _choise == 'B' || _choise == 'S' || _choise == 'R' || _choise == 'Q');

        Quit:
            Console.WriteLine("\n===> Goodbye (-_-)!<===\n");
        }








        // Add Method 
        private void AddBook()
        {
            Console.WriteLine("\n===> Add Book Method () <===\n");
            Console.Write("Enter Title => ");
            string title = Tools.ValidateString(Console.ReadLine().ToLower()).Trim();

            Console.Write("Enter Author => ");
            string author = Tools.ValidateString(Console.ReadLine().ToLower()).Trim();

            Console.Write("Enter ISBN => ");
            string isbn = Tools.ValidateString(Console.ReadLine().ToLower()).Trim();

            _books.Add(new Book(title, author, isbn, true));
            Console.WriteLine("\n===> Book added successfully! <===\n");
            Console.WriteLine("---------------------------------------------------");

        }


        // Show Book
        private void ShowBook(int index)
        {
            Console.WriteLine($"Book Number {index + 1} in library.");
            Console.WriteLine($"Title  : {this._books[index].title}");
            Console.WriteLine($"Author : {this._books[index].author}");
            Console.WriteLine($"ISBN   : {this._books[index].isbn}");
            //Console.WriteLine($"Avalilabilty : {this._books[index].isAvilable}");
        }





        // Search Method
        private void SearchBook()
        {
            Console.WriteLine("\n===> Search Book Method () <===\n");


            if (!(this._books.Count == 0))
            {
                Console.Write("Enter Title For Serach => ");
                string titleSearch = Tools.ValidateString(Console.ReadLine().ToLower()).Trim();
                for (int i = 0; i < this._books.Count; i++)
                {
                    if (titleSearch == this._books[i].title)
                    {
                        Console.WriteLine("\n===> Search Result <===\n");
                        ShowBook(i);
                    }
                    else
                    {
                        Console.WriteLine("\n===> No books found with that title. <===\n");
                    }
                }
            }
            else
            {
                Console.WriteLine("\n===> Library is Empty <===\n");
            }
            Console.WriteLine("---------------------------------------------------");
        }


        // Borrow Method
        private void BorrowBook()
        {
            Console.WriteLine("\n===> Borrow Book Method () <===\n");
            if (!(this._books.Count == 0))
            {
                Console.Write("Enter Book Title => ");
                string borrowBook = Tools.ValidateString(Console.ReadLine());
                int indexOfBook = GetIndex(borrowBook);
                if (this._books[indexOfBook].isAvilable == true)
                {
                    this._books[indexOfBook].isAvilable = false;
                    Console.Clear();
                    Console.WriteLine("\n===> You borrowed the book. <===\n");
                    ShowBook(indexOfBook);
                    Console.WriteLine("---------------------------------------------------");
                    return;
                }
                else
                {
                    Console.WriteLine($"\n===> Book '{this._books[indexOfBook].title}' Not Avalible . <===\n");
                }
            }
            else
            {
                Console.WriteLine("\n===> Library is Empty <===\n");
            }
            Console.WriteLine("---------------------------------------------------");
        }



        // Get index by Title
        private int GetIndex(string title)
        {
            for (int i = 0; i < this._books.Count; i++)
            {
                if (this._books[i].title == title.ToLower().Trim())
                {
                    return i;
                }
            }
            return -1;
        }




        // Return Method
        private void ReturnBook()
        {
            Console.WriteLine("\n===> Return Book Method () <===\n");
            if (!(this._books.Count == 0))
            {
                Console.Write("Enter Book Title => ");
                string returnedBook = Tools.ValidateString(Console.ReadLine());
                int indexOfBook = GetIndex(returnedBook);
                this._books[indexOfBook].isAvilable = true;
                Console.WriteLine($"\n===> You returned: '{this._books[indexOfBook].title}' successfully! <===\n");
            }
            else
            {
                Console.WriteLine("\n===> Library is Empty <===\n");
            }
            Console.WriteLine("---------------------------------------------------");

        }


    }
}

