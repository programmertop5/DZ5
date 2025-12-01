namespace DZ_5
{
    internal class ManagerBooks
    {
        private Book[] books = new Book[0];

        
        public static ManagerBooks operator +(ManagerBooks manager, Book book)
        {
            Book[] temp = new Book[manager.books.Length + 1];

            for (int i = 0; i < manager.books.Length; i++)
                temp[i] = manager.books[i];

            temp[temp.Length - 1] = book;

            manager.books = temp;
            return manager;
        }

        
        public static ManagerBooks operator -(ManagerBooks manager, Book book)
        {
            int index = -1;

            for (int i = 0; i < manager.books.Length; i++)
            {
                if (manager.books[i] == book)
                {
                    index = i;
                    break;
                }
            }

            if (index == -1)
                throw new BookIsNotExist();

            Book[] temp = new Book[manager.books.Length - 1];

            for (int i = 0, j = 0; i < manager.books.Length; i++)
                if (i != index)
                    temp[j++] = manager.books[i];

            manager.books = temp;
            return manager;
        }

       
        public static ManagerBooks operator --(ManagerBooks manager)
        {
            if (manager.books.Length == 0)
                throw new BookIsNotExist();

            Book[] temp = new Book[manager.books.Length - 1];

            for (int i = 0; i < temp.Length; i++)
                temp[i] = manager.books[i];

            manager.books = temp;
            return manager;
        }

        
        public Book this[int index]
        {
            get
            {
                if (index < 0 || index >= books.Length)
                    throw new IndexOutOfRangeException();
                return books[index];
            }
            set
            {
                if (index < 0 || index >= books.Length)
                    throw new IndexOutOfRangeException();
                books[index] = value;
            }
        }

       
        public void PrintAll()
        {
            if (books.Length == 0)
            {
                Console.WriteLine("No books yet");
                return;
            }

            for (int i = 0; i < books.Length; i++)
                Console.WriteLine($"{i}. {books[i]}");
        }
    }
}
