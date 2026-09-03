using MvcApp.Models;

namespace MvcApp.Data;

public static class DbInitializer
{
    public static void Seed(LibraryContext context)
    {
        if (context.Books.Any())
        {
            return;
        }

        context.Books.AddRange(
            new Book
            {
                Title = "Pride and Prejudice",
                Author = "Jane Austen",
                Genre = "Romance",
                Year = 1813,
                Isbn = "9780141439518",
                Copies = 3,
                Summary = "Elizabeth Bennet navigates manners, marriage, and misunderstanding in Georgian England."
            },
            new Book
            {
                Title = "The Hobbit",
                Author = "J.R.R. Tolkien",
                Genre = "Fantasy",
                Year = 1937,
                Isbn = "9780547928227",
                Copies = 2,
                Summary = "Bilbo Baggins leaves the Shire for an unexpected adventure with dwarves and a dragon."
            },
            new Book
            {
                Title = "To Kill a Mockingbird",
                Author = "Harper Lee",
                Genre = "Fiction",
                Year = 1960,
                Isbn = "9780061120084",
                Copies = 4,
                Summary = "Scout Finch watches her father defend a Black man in a racially charged Southern town."
            },
            new Book
            {
                Title = "The Name of the Wind",
                Author = "Patrick Rothfuss",
                Genre = "Fantasy",
                Year = 2007,
                Isbn = "9780756404741",
                Copies = 1,
                Summary = "Kvothe recounts how he became a legendary musician, magician, and outlaw."
            },
            new Book
            {
                Title = "Sapiens",
                Author = "Yuval Noah Harari",
                Genre = "History",
                Year = 2011,
                Isbn = "9780062316097",
                Copies = 0,
                Summary = "A sweeping history of humankind from foragers to the scientific revolution."
            },
            new Book
            {
                Title = "The Left Hand of Darkness",
                Author = "Ursula K. Le Guin",
                Genre = "Science Fiction",
                Year = 1969,
                Isbn = "9780441478125",
                Copies = 2,
                Summary = "An envoy from Earth struggles to understand a world without fixed gender."
            });

        context.SaveChanges();
    }
}
