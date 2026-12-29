# MovieMax - Cinema Booking and Showtime Management System

MovieMax is a menu-driven C# .NET console application that manages cinema movie shows and ticket availability using MongoDB.

## Technology Stack

- C# and .NET 10
- .NET Console Application
- MongoDB Community Server
- MongoDB Compass or mongosh
- MongoDB.Driver NuGet package

## Project Structure

```text
MovieMaxConsoleApp/
|-- MovieShow.cs
|-- Theatre.cs
|-- Program.cs
|-- MovieMaxConsoleApp.csproj
|-- README.md
|-- screenshots/
```

## Prerequisites

Install and start:

1. .NET SDK
2. Visual Studio 2026 or Visual Studio Code
3. MongoDB Community Server
4. MongoDB Compass or mongosh

## Database Setup

Create the following database and collection:

| Item | Value |
|---|---|
| Database | `moviemax_db` |
| Collection | `showtimes` |
| Connection string | `mongodb://localhost:27017` |

Using mongosh:

```javascript
use moviemax_db
db.createCollection("showtimes")
```

The application also creates a unique index on `showId`.

## Initial Sample Data

Insert the six initial documents into the `showtimes` collection.

```javascript
db.showtimes.insertMany([
  {
    showId: "S101",
    movieName: "Mission Galaxy",
    genre: "Action",
    language: "English",
    ticketPrice: 250,
    totalSeats: 100,
    availableSeats: 65,
    showTime: "10:00 AM",
    active: true,
    theatre: { name: "MovieMax Central", screenNumber: 1 },
    facilities: ["Dolby Atmos", "AC"]
  },
  {
    showId: "S102",
    movieName: "Village Festival",
    genre: "Comedy",
    language: "Tamil",
    ticketPrice: 180,
    totalSeats: 120,
    availableSeats: 40,
    showTime: "01:30 PM",
    active: true,
    theatre: { name: "MovieMax Central", screenNumber: 2 },
    facilities: ["AC", "Recliner"]
  },
  {
    showId: "S103",
    movieName: "Beyond Earth",
    genre: "Science Fiction",
    language: "English",
    ticketPrice: 350,
    totalSeats: 80,
    availableSeats: 25,
    showTime: "04:00 PM",
    active: true,
    theatre: { name: "MovieMax Elite", screenNumber: 1 },
    facilities: ["3D", "Dolby Atmos", "AC"]
  },
  {
    showId: "S104",
    movieName: "The Hidden Journey",
    genre: "Thriller",
    language: "Tamil",
    ticketPrice: 200,
    totalSeats: 100,
    availableSeats: 0,
    showTime: "06:30 PM",
    active: true,
    theatre: { name: "MovieMax Elite", screenNumber: 2 },
    facilities: ["AC"]
  },
  {
    showId: "S105",
    movieName: "Family Reunion",
    genre: "Drama",
    language: "Hindi",
    ticketPrice: 150,
    totalSeats: 100,
    availableSeats: 75,
    showTime: "09:00 AM",
    active: true,
    theatre: { name: "MovieMax Central", screenNumber: 3 },
    facilities: ["AC"]
  },
  {
    showId: "S106",
    movieName: "Ocean Adventure",
    genre: "Adventure",
    language: "English",
    ticketPrice: 300,
    totalSeats: 80,
    availableSeats: 50,
    showTime: "09:00 PM",
    active: false,
    theatre: { name: "MovieMax Elite", screenNumber: 3 },
    facilities: ["3D", "AC"]
  }
])
```

Verify the data:

```javascript
db.showtimes.countDocuments()
db.showtimes.find().pretty()
db.showtimes.distinct("showId")
```

## Build and Run

### Visual Studio

1. Open `MovieMaxConsoleApp.slnx`.
2. Restore the `MongoDB.Driver` NuGet package if required.
3. Start MongoDB.
4. Build and run the project.

### Command Prompt

```powershell
cd "D:\3RD PHASE\ASSIGNMENTS\DAY_2\MovieMaxConsoleApp"
dotnet restore
dotnet build
dotnet run
```

On successful connection, the application displays:

```text
MongoDB Connected Successfully!
Database: moviemax_db
Collection: showtimes
```

## Application Menu

```text
 1. Add a new movie show
 2. Display all movie shows
 3. Search show by Show ID
 4. Search movies by genre
 5. Search movies by language
 6. Search movies by ticket price range
 7. Display available movie shows
 8. Update ticket price
 9. Book movie tickets
10. Cancel booked tickets
11. Delete a movie show
12. Sort movies by ticket price
13. Display unique movie genres
 0. Exit
```

## Implemented Features

- MongoDB database and collection connectivity
- Movie-show CRUD operations
- Unique show ID validation
- Genre, language, Show ID and price-range searches
- Active and seat-available show filtering
- Ticket booking and cancellation
- Ticket-price updates
- Ascending and descending price sorting
- Unique genre retrieval
- Input and seating capacity validation
- Delete confirmation

## Test Cases

| Test ID | Scenario | Expected Result | Status |
|---|---|---|---|
| TC01 | Add a valid movie show with a new ID | Document inserted | PASS |
| TC02 | Add a duplicate Show ID | Insertion rejected | PASS |
| TC03 | Search S101 | Mission Galaxy details displayed | PASS |
| TC04 | Search an unknown Show ID | Show not found | PASS |
| TC05 | Filter Tamil movies | Tamil matching shows displayed | PASS |
| TC06 | Search prices from 150 to 250 | S101, S102, S104 and S105 | PASS |
| TC07 | Book 3 tickets for S101 | Available seats change from 65 to 62 | PASS |
| TC08 | Book tickets for S104 | Booking rejected because seats are unavailable | PASS |
| TC09 | Book tickets for inactive S106 | Booking rejected | PASS |
| TC10 | Cancel 2 tickets after TC07 | Available seats return from 62 to 64 | PASS |
| TC11 | Update a ticket price | Updated price stored in MongoDB | PASS |
| TC12 | Delete a test show after confirmation | Document removed | PASS |

The project builds with no warnings or errors. All 12 test scenarios passed against the local MongoDB database.

## Screenshots

Save screenshots in the `screenshots` folder. Use the suggested file names below.

### MongoDB Setup

#### Database and collection

![MongoDB Database and Collection](screenshots/mongodb-database.png)

#### Initial six documents

![MongoDB Initial Documents](screenshots/mongodb-documents.png)

### Application Screenshots

#### Application start and menu

![Application Menu](screenshots/application-menu.png)

#### Add movie show

![Add Movie Show](screenshots/add-movie-show.png)

#### Display all movie shows

![Display All Shows](screenshots/display-all-shows.png)

#### Search and filtering

![Search and Filtering](screenshots/search-and-filter.png)

#### Ticket booking

![Ticket Booking](screenshots/ticket-booking.png)

#### Ticket cancellation

![Ticket Cancellation](screenshots/ticket-cancellation.png)

#### Price update

![Update Ticket Price](screenshots/update-ticket-price.png)

#### Sorting and unique genres

![Sorting and Unique Genres](screenshots/sorting-and-genres.png)

#### Delete operation

![Delete Movie Show](screenshots/delete-movie-show.png)

## Submission Checklist

- [ ] Complete C# source code
- [ ] MongoDB database and `showtimes` collection
- [ ] Six initial documents
- [ ] Application menu screenshot
- [ ] CRUD and search screenshots
- [ ] Booking and cancellation screenshots
- [ ] Test execution results
- [ ] README completed
