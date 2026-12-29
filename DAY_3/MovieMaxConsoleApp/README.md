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

<img width="1017" height="446" alt="image" src="https://github.com/user-attachments/assets/ca58d7b1-9019-4bed-bedc-98065469eb6e" />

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

<img width="1032" height="700" alt="image" src="https://github.com/user-attachments/assets/7c816701-f53c-4b78-b23e-972b45ddf904" />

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

<img width="1917" height="1078" alt="image" src="https://github.com/user-attachments/assets/ffb4e268-d122-4456-a173-cb49839e57dd" />

#### Initial six documents

<img width="1917" height="1078" alt="image" src="https://github.com/user-attachments/assets/75e99623-22d6-4864-96ff-67cf04532e8c" />
<img width="1917" height="1078" alt="image" src="https://github.com/user-attachments/assets/2b34e7cb-7c85-4d84-a42b-1c80e6f54359" />

### Application Screenshots

#### Application start and menu

<img width="930" height="733" alt="image" src="https://github.com/user-attachments/assets/9efd3ba1-c2ba-4083-b90c-d9fd618f9c27" />

#### Add movie show

<img width="680" height="515" alt="image" src="https://github.com/user-attachments/assets/4a3e7b78-5a50-4b5e-9586-8c88b3a3f295" />

#### Display all movie shows

<img width="612" height="767" alt="image" src="https://github.com/user-attachments/assets/0a428f22-3b4d-46cc-b03d-b6f436e0aa38" />
<img width="531" height="870" alt="image" src="https://github.com/user-attachments/assets/62418c27-6345-4d15-a8d7-4c70167d5d8e" />

#### Search and filtering
### Search show by Show ID
<img width="412" height="342" alt="image" src="https://github.com/user-attachments/assets/c46ce7fc-7356-4312-8972-d78a9150242c" />

### Search movies by genre

<img width="457" height="592" alt="image" src="https://github.com/user-attachments/assets/a9fcd5ca-3aed-4b46-804e-9c8c5a0ea82c" />

## Search movies by language

<img width="610" height="825" alt="image" src="https://github.com/user-attachments/assets/20c4d84f-4cc8-4ffe-8342-4e2201a040bd" />

## Search movies by ticket price range

<img width="528" height="797" alt="image" src="https://github.com/user-attachments/assets/4a9d0bc1-6a43-4da9-8c9c-c5abd1a804dd" />
<img width="407" height="486" alt="image" src="https://github.com/user-attachments/assets/2f0fd263-d5ba-40e9-b840-38c959f117a0" />

### Display available movie shows

<img width="516" height="762" alt="image" src="https://github.com/user-attachments/assets/9edd1bb7-b5a8-4ecb-b092-5cfe058386e8" />
<img width="370" height="482" alt="image" src="https://github.com/user-attachments/assets/1e0ea4e8-6b6c-4b79-96d2-7c968230d03f" />

#### Price update

<img width="328" height="192" alt="image" src="https://github.com/user-attachments/assets/513e07fc-e009-4d45-8aad-ba1e4d95c391" />

#### Ticket booking

<img width="317" height="282" alt="image" src="https://github.com/user-attachments/assets/028820e2-7610-45dc-9575-85c869d744b2" />

#### Ticket cancellation

<img width="372" height="206" alt="image" src="https://github.com/user-attachments/assets/e54c1a54-c8d3-4f2e-86a7-e0ec38ec4c49" />

#### Delete operation

<img width="300" height="188" alt="image" src="https://github.com/user-attachments/assets/81fc4258-d550-462b-b67e-152678849bae" />

### Sort movies by ticket price

<img width="470" height="722" alt="image" src="https://github.com/user-attachments/assets/5d03c94e-6d8b-4157-8b83-6223a52c345d" />
<img width="368" height="612" alt="image" src="https://github.com/user-attachments/assets/8f1bd380-0cfb-454f-adf3-fb187092155a" />
<img width="513" height="732" alt="image" src="https://github.com/user-attachments/assets/eaeb28a2-e21d-415e-af98-13f57471acdf" />
<img width="290" height="630" alt="image" src="https://github.com/user-attachments/assets/7cc4a2ae-bda5-4909-af8e-e71d675cc0ab" />

### Display unique movie genres

<img width="263" height="211" alt="image" src="https://github.com/user-attachments/assets/21270332-d445-46fc-b83c-93e27132be0c" />

### Exit
<img width="311" height="67" alt="image" src="https://github.com/user-attachments/assets/78a23da7-ae74-464d-b044-caf412ab759a" />

## Submission Checklist

- [ ] Complete C# source code
- [ ] MongoDB database and `showtimes` collection
- [ ] Six initial documents
- [ ] Application menu screenshot
- [ ] CRUD and search screenshots
- [ ] Booking and cancellation screenshots
- [ ] Test execution results
- [ ] README completed
