namespace DZ_5
{
    internal class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }

        public Book(string t, string a, int y)
        {
            Title = t;
            Author = a;
            Year = y;
        }

        public static bool operator ==(Book b1, Book b2)
        {
            if (object.Equals(b1, b2))
                return true;

            if (b1 is null || b2 is null)
                return false;

            return b1.Title == b2.Title &&
                   b1.Author == b2.Author &&
                   b1.Year == b2.Year;
        }


        public static bool operator !=(Book b1, Book b2)
        {
            return !(b1 == b2);
        }

        public override string ToString()
        {
            return "Book: " + Title + " " + Author + " " + Year;
        }

    }
}
