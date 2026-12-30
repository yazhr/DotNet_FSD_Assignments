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

<img width="1017" height="446" alt="Screenshot 2026-12-28 173021" src="https://github.com/user-attachments/assets/ed7e3f2e-d325-4f76-b9da-3d1e1495da58" />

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

<img width="1032" height="700" alt="Screenshot 2026-12-28 173115" src="https://github.com/user-attachments/assets/59a26cc4-d359-4435-bd1c-87d3bc93fdab" />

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

| Test ID | Scenario | Expected Result |
|---|---|---|
| TC01 | Add a valid movie show with a new ID | Document inserted |
| TC02 | Add a duplicate Show ID | Insertion rejected |
| TC03 | Search S101 | Mission Galaxy details displayed |
| TC04 | Search an unknown Show ID | Show not found |
| TC05 | Filter Tamil movies | Tamil matching shows displayed |
| TC06 | Search prices from 150 to 250 | S101, S102, S104 and S105 |
| TC07 | Book 3 tickets for S101 | Available seats change from 65 to 62 |
| TC08 | Book tickets for S104 | Booking rejected because seats are unavailable |
| TC09 | Book tickets for inactive S106 | Booking rejected |
| TC10 | Cancel 2 tickets after TC07 | Available seats return from 62 to 64 |
| TC11 | Update a ticket price | Updated price stored in MongoDB |
| TC12 | Delete a test show after confirmation | Document removed |

### MongoDB Setup

#### Database and collection

<img width="1917" height="1078" alt="Screenshot 2026-12-28 173219" src="https://github.com/user-attachments/assets/f5a561bb-cd1e-47e5-b2a9-77597a0c57d6" />

#### Initial six documents

<img width="1917" height="1078" alt="Screenshot 2026-12-28 173339" src="https://github.com/user-attachments/assets/6f2b4ebd-ec39-42c0-8030-843620277a59" />

<img width="1917" height="1078" alt="Screenshot 2026-12-28 173330" src="https://github.com/user-attachments/assets/34932eff-f2ce-49f7-8285-8fbd0badc236" />

### Application Screenshots

#### Application start and menu

<img width="930" height="733" alt="Screenshot 2026-12-28 173406" src="https://github.com/user-attachments/assets/7f1d97e5-2515-4640-a381-12bf43869252" />

#### Add movie show

<img width="680" height="515" alt="Screenshot 2026-12-28 173643" src="https://github.com/user-attachments/assets/0913ce75-90d9-4581-803d-38a1eb03bae4" />

#### Display all movie shows

<img width="612" height="767" alt="Screenshot 2026-12-28 173739" src="https://github.com/user-attachments/assets/ebe2cba7-1c4d-48cc-bb3e-6d4922c19e56" />
<img width="531" height="870" alt="Screenshot 2026-12-28 173759" src="https://github.com/user-attachments/assets/278c824a-e29a-4d6b-b399-d8e188312421" />

#### Search and filtering
### Search show by Show ID

<img width="412" height="342" alt="Screenshot 2026-12-28 173904" src="https://github.com/user-attachments/assets/568c9d90-d8e5-4eb4-bfe3-fae4e1442c4d" />

### Search movies by genre

<img width="457" height="592" alt="Screenshot 2026-12-28 173946" src="https://github.com/user-attachments/assets/532dc7d6-5c38-48ea-8a49-d5da77b9c230" />

## Search movies by language

<img width="610" height="825" alt="Screenshot 2026-12-28 174029" src="https://github.com/user-attachments/assets/2f4f7918-56da-462c-8495-800afc69265b" />

## Search movies by ticket price range

<img width="528" height="797" alt="Screenshot 2026-12-28 174119" src="https://github.com/user-attachments/assets/66bd5be0-2531-4bbd-a198-b90e7b9a9686" />
<img width="407" height="486" alt="Screenshot 2026-12-28 174134" src="https://github.com/user-attachments/assets/30a07a4a-7313-494a-b912-af6961bcc6db" />

### Display available movie shows

<img width="516" height="762" alt="Screenshot 2026-12-28 174229" src="https://github.com/user-attachments/assets/4b98a6fd-35b2-49a2-82bf-e3dc33ff6947" />
<img width="370" height="482" alt="Screenshot 2026-12-28 174239" src="https://github.com/user-attachments/assets/8148170e-e98b-4f45-a622-2e1f2a806b3a" />

#### Price update

<img width="328" height="192" alt="Screenshot 2026-12-28 174330" src="https://github.com/user-attachments/assets/4a2a51e8-8cc8-41d2-ab4f-339e581c6eba" />

#### Ticket booking

<img width="317" height="282" alt="Screenshot 2026-12-28 174407" src="https://github.com/user-attachments/assets/9ba8ecbb-8a45-4fb6-afad-1965d313a563" />

#### Ticket cancellation

<img width="372" height="206" alt="Screenshot 2026-12-28 174446" src="https://github.com/user-attachments/assets/25c08aa2-f00f-44c5-94cd-61a14ad2b637" />

#### Delete operation

<img width="300" height="188" alt="Screenshot 2026-12-28 174537" src="https://github.com/user-attachments/assets/89c6466b-cda5-453b-8429-46d370ea499c" />

### Sort movies by ticket price

<img width="470" height="722" alt="Screenshot 2026-12-28 174654" src="https://github.com/user-attachments/assets/fb094daa-0ca0-4a05-9d3f-acb6a682a520" />
<img width="368" height="612" alt="Screenshot 2026-12-28 174734" src="https://github.com/user-attachments/assets/949179a1-003a-42e9-bf83-80763c6ec27e" />
<img width="513" height="732" alt="Screenshot 2026-12-28 174748" src="https://github.com/user-attachments/assets/9ae032a3-ef44-4ca7-87d6-8651756e5d82" />
<img width="290" height="630" alt="Screenshot 2026-12-28 174804" src="https://github.com/user-attachments/assets/cfc89236-f898-4ab5-937c-e29ad6a3f433" />


### Display unique movie genres

<img width="263" height="211" alt="Screenshot 2026-12-28 174831" src="https://github.com/user-attachments/assets/f5dfade2-ae19-486b-97d1-a54fe5f06452" />

### Exit

<img width="311" height="67" alt="Screenshot 2026-12-28 175013" src="https://github.com/user-attachments/assets/6c347b57-063b-4f90-8729-69729cdced05" />

## Submission Checklist

- [ ] Complete C# source code
- [ ] MongoDB database and `showtimes` collection
- [ ] Six initial documents
- [ ] Application menu screenshot
- [ ] CRUD and search screenshots
- [ ] Booking and cancellation screenshots
- [ ] Test execution results
- [ ] README completed
