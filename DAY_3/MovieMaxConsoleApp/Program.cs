
using MongoDB.Bson;
using MongoDB.Driver;
using System.Text.RegularExpressions;

namespace MovieMaxConsoleApp;

class Program
{
    private static IMongoCollection<MovieShow> collection = null!;
    
    static void Main(string[] args)
    {
        try
        {
            MongoClient client = new MongoClient(
                "mongodb://localhost:27017");

            IMongoDatabase database =
                client.GetDatabase("moviemax_db");

            collection = database.GetCollection<MovieShow>(
                "showtimes");

            // Create unique index for Show ID
            var indexKeys = Builders<MovieShow>.IndexKeys
                .Ascending(x => x.ShowId);

            var indexOptions = new CreateIndexOptions
            {
                Unique = true
            };

            collection.Indexes.CreateOne(
                new CreateIndexModel<MovieShow>(
                    indexKeys, indexOptions));

            Console.WriteLine("\nMongoDB Connected Successfully!");
            Console.WriteLine("Database: moviemax_db");
            Console.WriteLine("Collection: showtimes");

            RunMenu();
        }
        catch (Exception ex)
        {
            Console.WriteLine("\nApplication Error: " + ex.Message);
        }
    }

    // MAIN MENU
    static void RunMenu()
    {
        int choice;

        do
        {
            Console.WriteLine("\n===========================================");
            Console.WriteLine("   MOVIEMAX - CINEMA MANAGEMENT SYSTEM");
            Console.WriteLine("===========================================");
            Console.WriteLine(" 1. Add a new movie show");
            Console.WriteLine(" 2. Display all movie shows");
            Console.WriteLine(" 3. Search show by Show ID");
            Console.WriteLine(" 4. Search movies by genre");
            Console.WriteLine(" 5. Search movies by language");
            Console.WriteLine(" 6. Search movies by ticket price range");
            Console.WriteLine(" 7. Display available movie shows");
            Console.WriteLine(" 8. Update ticket price");
            Console.WriteLine(" 9. Book movie tickets");
            Console.WriteLine("10. Cancel booked tickets");
            Console.WriteLine("11. Delete a movie show");
            Console.WriteLine("12. Sort movies by ticket price");
            Console.WriteLine("13. Display unique movie genres");
            Console.WriteLine(" 0. Exit");
            Console.WriteLine("===========================================");

            choice = ReadInt("Enter your choice: ", 0);

            try
            {
                switch (choice)
                {
                    case 1:
                        AddMovieShow();
                        break;

                    case 2:
                        DisplayAllShows();
                        break;

                    case 3:
                        SearchByShowId();
                        break;

                    case 4:
                        SearchByGenre();
                        break;

                    case 5:
                        SearchByLanguage();
                        break;

                    case 6:
                        SearchByPriceRange();
                        break;

                    case 7:
                        DisplayAvailableShows();
                        break;

                    case 8:
                        UpdateTicketPrice();
                        break;

                    case 9:
                        BookTickets();
                        break;

                    case 10:
                        CancelTickets();
                        break;

                    case 11:
                        DeleteMovieShow();
                        break;

                    case 12:
                        SortMoviesByPrice();
                        break;

                    case 13:
                        DisplayUniqueGenres();
                        break;

                    case 0:
                        Console.WriteLine(
                            "\nThank you for using MovieMax!");
                        Console.WriteLine(
                            "Application closed successfully.");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "\nOperation failed: " + ex.Message);
            }

            if (choice != 0)
            {
                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
            }

        } while (choice != 0);
    }

    // TASK 1 - ADD NEW MOVIE SHOW
    static void AddMovieShow()
    {
        Console.WriteLine("\n========== ADD NEW MOVIE SHOW ==========");

        string showId = ReadRequiredString("Enter Show ID: ");

        var existingShow = collection.Find(
            x => x.ShowId == showId).FirstOrDefault();

        if (existingShow != null)
        {
            Console.WriteLine("Show ID already exists.");
            return;
        }

        string movieName = ReadRequiredString("Enter Movie Name: ");
        string genre = ReadRequiredString("Enter Genre: ");
        string language = ReadRequiredString("Enter Language: ");

        double ticketPrice =
            ReadPositiveDouble("Enter Ticket Price: ");

        int totalSeats = ReadInt("Enter Total Seats: ", 1);

        int availableSeats = ReadInt(
            "Enter Available Seats: ", 0, totalSeats);

        string showTime = ReadRequiredString("Enter Show Time: ");

        string theatreName =
            ReadRequiredString("Enter Theatre Name: ");

        int screenNumber = ReadInt("Enter Screen Number: ", 1);

        string facilitiesInput = ReadRequiredString(
            "Enter Facilities (comma separated): ");

        List<string> facilities = facilitiesInput
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim())
            .Where(x => x.Length > 0)
            .ToList();

        if (facilities.Count == 0)
        {
            Console.WriteLine("At least one facility is required.");
            return;
        }

        MovieShow show = new MovieShow
        {
            ShowId = showId,
            MovieName = movieName,
            Genre = genre,
            Language = language,
            TicketPrice = ticketPrice,
            TotalSeats = totalSeats,
            AvailableSeats = availableSeats,
            ShowTime = showTime,
            Active = true,

            Theatre = new Theatre
            {
                Name = theatreName,
                ScreenNumber = screenNumber
            },

            Facilities = facilities
        };

        collection.InsertOne(show);

        Console.WriteLine("\nMovie show added successfully!");
    }

    // TASK 2 - DISPLAY ALL MOVIE SHOWS
    static void DisplayAllShows()
    {
        Console.WriteLine("\n========== ALL MOVIE SHOWS ==========");

        var shows = collection.Find(
            Builders<MovieShow>.Filter.Empty).ToList();

        DisplayResults(shows);
    }

    // TASK 3 - SEARCH BY SHOW ID
    static void SearchByShowId()
    {
        Console.WriteLine("\n========== SEARCH BY SHOW ID ==========");

        string showId = ReadRequiredString("Enter Show ID: ");

        var show = collection.Find(
            x => x.ShowId == showId).FirstOrDefault();

        if (show == null)
        {
            Console.WriteLine("Movie show not found.");
            return;
        }

        DisplayShow(show);
    }

    // TASK 4 - SEARCH BY GENRE
    static void SearchByGenre()
    {
        Console.WriteLine("\n========== SEARCH BY GENRE ==========");

        string genre = ReadRequiredString("Enter Genre: ");

        var filter = Builders<MovieShow>.Filter.Regex(
            x => x.Genre,
            new BsonRegularExpression(
                "^" + Regex.Escape(genre) + "$", "i"));

        var shows = collection.Find(filter).ToList();

        DisplayResults(shows);
    }

    // TASK 5 - SEARCH BY LANGUAGE
    static void SearchByLanguage()
    {
        Console.WriteLine("\n========== SEARCH BY LANGUAGE ==========");

        string language =
            ReadRequiredString("Enter Language: ");

        var filter = Builders<MovieShow>.Filter.Regex(
            x => x.Language,
            new BsonRegularExpression(
                "^" + Regex.Escape(language) + "$", "i"));

        var shows = collection.Find(filter).ToList();

        DisplayResults(shows);
    }

    // TASK 6 - SEARCH BY PRICE RANGE
    static void SearchByPriceRange()
    {
        Console.WriteLine("\n========== SEARCH BY PRICE RANGE ==========");

        double minPrice =
            ReadNonNegativeDouble("Enter Minimum Price: ");

        double maxPrice =
            ReadNonNegativeDouble("Enter Maximum Price: ");

        if (minPrice > maxPrice)
        {
            Console.WriteLine(
                "Minimum price cannot exceed maximum price.");
            return;
        }

        var filter = Builders<MovieShow>.Filter.And(
            Builders<MovieShow>.Filter.Gte(
                x => x.TicketPrice, minPrice),

            Builders<MovieShow>.Filter.Lte(
                x => x.TicketPrice, maxPrice)
        );

        var shows = collection.Find(filter).ToList();

        DisplayResults(shows);
    }

    // TASK 7 - DISPLAY AVAILABLE SHOWS
    static void DisplayAvailableShows()
    {
        Console.WriteLine(
            "\n========== AVAILABLE MOVIE SHOWS ==========");

        var filter = Builders<MovieShow>.Filter.And(
            Builders<MovieShow>.Filter.Eq(
                x => x.Active, true),

            Builders<MovieShow>.Filter.Gt(
                x => x.AvailableSeats, 0)
        );

        var shows = collection.Find(filter).ToList();

        DisplayResults(shows);
    }

    // TASK 8 - UPDATE TICKET PRICE
    static void UpdateTicketPrice()
    {
        Console.WriteLine(
            "\n========== UPDATE TICKET PRICE ==========");

        string showId = ReadRequiredString("Enter Show ID: ");

        var show = collection.Find(
            x => x.ShowId == showId).FirstOrDefault();

        if (show == null)
        {
            Console.WriteLine("Movie show not found.");
            return;
        }

        Console.WriteLine("Movie: " + show.MovieName);

        Console.WriteLine(
            "Current Price: Rs. " +
            show.TicketPrice.ToString("F2"));

        double newPrice =
            ReadPositiveDouble("Enter New Ticket Price: ");

        var filter = Builders<MovieShow>.Filter.Eq(
            x => x.ShowId, showId);

        var update = Builders<MovieShow>.Update.Set(
            x => x.TicketPrice, newPrice);

        var result = collection.UpdateOne(filter, update);

        if (result.ModifiedCount > 0)
        {
            Console.WriteLine(
                "Ticket price updated successfully!");

            Console.WriteLine(
                "New Price: Rs. " + newPrice.ToString("F2"));
        }
        else
        {
            Console.WriteLine(
                "Ticket price remains unchanged.");
        }
    }

    // TASK 9 - BOOK MOVIE TICKETS
    static void BookTickets()
    {
        Console.WriteLine(
            "\n========== BOOK MOVIE TICKETS ==========");

        string showId = ReadRequiredString("Enter Show ID: ");

        int quantity = ReadInt(
            "Enter Number of Tickets: ", 1);

        var show = collection.Find(
            x => x.ShowId == showId).FirstOrDefault();

        if (show == null)
        {
            Console.WriteLine("Movie show not found.");
            return;
        }

        if (!show.Active)
        {
            Console.WriteLine(
                "Booking rejected: Show is inactive.");
            return;
        }

        if (show.AvailableSeats < quantity)
        {
            Console.WriteLine(
                "Booking rejected: Insufficient seats.");

            Console.WriteLine(
                "Available Seats: " + show.AvailableSeats);

            return;
        }

        var filter = Builders<MovieShow>.Filter.And(
            Builders<MovieShow>.Filter.Eq(
                x => x.ShowId, showId),

            Builders<MovieShow>.Filter.Eq(
                x => x.Active, true),

            Builders<MovieShow>.Filter.Gte(
                x => x.AvailableSeats, quantity)
        );

        var update = Builders<MovieShow>.Update.Inc(
            x => x.AvailableSeats, -quantity);

        var options =
            new FindOneAndUpdateOptions<MovieShow>
            {
                ReturnDocument = ReturnDocument.After
            };

        var updatedShow = collection.FindOneAndUpdate(
            filter, update, options);

        if (updatedShow == null)
        {
            Console.WriteLine(
                "Booking failed. Please try again.");
            return;
        }

        int seatsBefore =
            updatedShow.AvailableSeats + quantity;

        double totalAmount =
            updatedShow.TicketPrice * quantity;

        Console.WriteLine("\n========== BOOKING DETAILS ==========");
        Console.WriteLine("Movie: " + updatedShow.MovieName);

        Console.WriteLine(
            "Ticket Price: Rs. " +
            updatedShow.TicketPrice.ToString("F2"));

        Console.WriteLine(
            "Available Seats Before Booking: " + seatsBefore);

        Console.WriteLine("Tickets Booked: " + quantity);

        Console.WriteLine(
            "Total Booking Amount: Rs. " +
            totalAmount.ToString("F2"));

        Console.WriteLine(
            "Remaining Seats: " + updatedShow.AvailableSeats);

        Console.WriteLine("\nBooking successful!");
    }

    // TASK 10 - CANCEL BOOKED TICKETS
    static void CancelTickets()
    {
        Console.WriteLine(
            "\n========== CANCEL BOOKED TICKETS ==========");

        string showId = ReadRequiredString("Enter Show ID: ");

        int quantity = ReadInt(
            "Enter Number of Tickets to Cancel: ", 1);

        var show = collection.Find(
            x => x.ShowId == showId).FirstOrDefault();

        if (show == null)
        {
            Console.WriteLine("Movie show not found.");
            return;
        }

        if (quantity > show.TotalSeats)
        {
            Console.WriteLine(
                "Cancellation exceeds total seating capacity.");
            return;
        }

        var filter = Builders<MovieShow>.Filter.And(
            Builders<MovieShow>.Filter.Eq(
                x => x.ShowId, showId),

            Builders<MovieShow>.Filter.Lte(
                x => x.AvailableSeats,
                show.TotalSeats - quantity)
        );

        var update = Builders<MovieShow>.Update.Inc(
            x => x.AvailableSeats, quantity);

        var options =
            new FindOneAndUpdateOptions<MovieShow>
            {
                ReturnDocument = ReturnDocument.After
            };

        var updatedShow = collection.FindOneAndUpdate(
            filter, update, options);

        if (updatedShow == null)
        {
            Console.WriteLine(
                "Cancellation rejected: Total capacity exceeded.");

            Console.WriteLine(
                "Current Available Seats: " +
                show.AvailableSeats);

            return;
        }

        Console.WriteLine("\nCancellation successful!");
        Console.WriteLine("Movie: " + updatedShow.MovieName);
        Console.WriteLine("Tickets Cancelled: " + quantity);

        Console.WriteLine(
            "Available Seats: " + updatedShow.AvailableSeats);
    }

    // TASK 11 - DELETE MOVIE SHOW
    static void DeleteMovieShow()
    {
        Console.WriteLine(
            "\n========== DELETE MOVIE SHOW ==========");

        string showId = ReadRequiredString("Enter Show ID: ");

        var show = collection.Find(
            x => x.ShowId == showId).FirstOrDefault();

        if (show == null)
        {
            Console.WriteLine("Movie show not found.");
            return;
        }

        Console.WriteLine("Movie: " + show.MovieName);
        Console.WriteLine("Show ID: " + show.ShowId);

        Console.Write(
            "Are you sure you want to delete? (Y/N): ");

        string confirmation = Console.ReadLine() ?? "";

        if (!confirmation.Equals(
            "Y", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Deletion cancelled.");
            return;
        }

        var result = collection.DeleteOne(
            x => x.ShowId == showId);

        if (result.DeletedCount > 0)
        {
            Console.WriteLine(
                "Movie show deleted successfully!");
        }
        else
        {
            Console.WriteLine(
                "Movie show could not be deleted.");
        }
    }

    // TASK 12 - SORT MOVIES BY PRICE
    static void SortMoviesByPrice()
    {
        Console.WriteLine(
            "\n========== SORT MOVIES BY PRICE ==========");

        Console.WriteLine("1. Ascending Order");
        Console.WriteLine("2. Descending Order");

        int choice = ReadInt("Enter your choice: ", 1, 2);

        List<MovieShow> shows;

        if (choice == 1)
        {
            shows = collection.Find(
                Builders<MovieShow>.Filter.Empty)
                .SortBy(x => x.TicketPrice)
                .ToList();

            Console.WriteLine(
                "\nMovies Sorted by Price - Ascending");
        }
        else
        {
            shows = collection.Find(
                Builders<MovieShow>.Filter.Empty)
                .SortByDescending(x => x.TicketPrice)
                .ToList();

            Console.WriteLine(
                "\nMovies Sorted by Price - Descending");
        }

        DisplayResults(shows);
    }

    // TASK 13 - DISPLAY UNIQUE GENRES
    static void DisplayUniqueGenres()
    {
        Console.WriteLine(
            "\n========== UNIQUE MOVIE GENRES ==========");

        // Corrected MongoDB Distinct implementation
        var genres = collection.Distinct<string>(
            "genre",
            Builders<MovieShow>.Filter.Empty
        ).ToList();

        if (genres.Count == 0)
        {
            Console.WriteLine("No genres found.");
            return;
        }

        Console.WriteLine("\nAvailable Movie Genres:");

        foreach (string genre in genres.OrderBy(x => x))
        {
            Console.WriteLine("- " + genre);
        }

        Console.WriteLine(
            "\nTotal Unique Genres: " + genres.Count);
    }

    // DISPLAY ONE MOVIE SHOW
    static void DisplayShow(MovieShow show)
    {
        Console.WriteLine("\n-------------------------------------------");

        Console.WriteLine("Show ID         : " + show.ShowId);
        Console.WriteLine("Movie Name      : " + show.MovieName);
        Console.WriteLine("Genre           : " + show.Genre);
        Console.WriteLine("Language        : " + show.Language);

        Console.WriteLine(
            "Ticket Price    : Rs. " +
            show.TicketPrice.ToString("F2"));

        Console.WriteLine("Total Seats     : " + show.TotalSeats);

        Console.WriteLine(
            "Available Seats : " + show.AvailableSeats);

        Console.WriteLine("Show Time       : " + show.ShowTime);
        Console.WriteLine("Active          : " + show.Active);
        Console.WriteLine("Theatre         : " + show.Theatre.Name);

        Console.WriteLine(
            "Screen Number   : " +
            show.Theatre.ScreenNumber);

        Console.WriteLine(
            "Facilities      : " +
            string.Join(", ", show.Facilities));

        Console.WriteLine("-------------------------------------------");
    }

    // DISPLAY MULTIPLE MOVIE SHOWS
    static void DisplayResults(List<MovieShow> shows)
    {
        if (shows.Count == 0)
        {
            Console.WriteLine(
                "No matching movie shows found.");
            return;
        }

        Console.WriteLine(
            "\nTotal Shows Found: " + shows.Count);

        foreach (var show in shows)
        {
            DisplayShow(show);
        }
    }

    // READ REQUIRED STRING
    static string ReadRequiredString(string message)
    {
        while (true)
        {
            Console.Write(message);

            string value = Console.ReadLine()?.Trim() ?? "";

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            Console.WriteLine(
                "Input cannot be empty. Try again.");
        }
    }

    // READ INTEGER
    static int ReadInt(
        string message,
        int minimum,
        int maximum = int.MaxValue)
    {
        while (true)
        {
            Console.Write(message);

            if (int.TryParse(
                    Console.ReadLine(), out int value)
                && value >= minimum
                && value <= maximum)
            {
                return value;
            }

            Console.WriteLine(
                $"Enter a valid number between {minimum} and {maximum}.");
        }
    }

    // READ POSITIVE DOUBLE
    static double ReadPositiveDouble(string message)
    {
        while (true)
        {
            Console.Write(message);

            if (double.TryParse(
                    Console.ReadLine(), out double value)
                && double.IsFinite(value)
                && value > 0)
            {
                return value;
            }

            Console.WriteLine(
                "Enter a valid price greater than zero.");
        }
    }

    // READ NON-NEGATIVE DOUBLE
    static double ReadNonNegativeDouble(string message)
    {
        while (true)
        {
            Console.Write(message);

            if (double.TryParse(
                    Console.ReadLine(), out double value)
                && double.IsFinite(value)
                && value >= 0)
            {
                return value;
            }

            Console.WriteLine(
                "Enter a valid non-negative price.");
        }
    }
}
