# Hotel Booking API

A simple ASP.NET Core Web API for managing rooms and bookings. This project demonstrates clean architecture tprinciples using a service layer, DTOs, and an in memory database. 

---
## Application Execution
### Prerequisites
- .NET 10 SDK or higher version installed

### Steps to run
##### Step 1: Clone the Repository
```bash
git clone https://github.com/huishan0102/Hotel_Booking_API
```

##### Step 2: Navigate to the project folder
```bash
cd HotelBookingApi
```

##### Step 3: Restore dependencies
```bash
dotnet restore
```

##### Step 4: Run the application
```bash
dotnet run
```

##### Step 5: Open the API in browser
- Root URL (friendly redirect to Swagger)
```bash
http://localhost:5275
```

- Direct Swagger UI
```bash
http://localhost:5275/swagger
```

---
## Application Setup
Configures the ASP.NET Core Application by registering services, setting up an in-memory database, enabling controllers, and configuring Swagger for API documentation.

Swagger UI provides an interactive interface to explore and test API endpoints.

The application also seeds initial room data and runs on 'http://0.0.0.0:5275'.

---
## API Endpoints
### Rooms
- **GET /rooms**
  - Retrieve a list of all available rooms.

### Bookings
- **GET /bookings**
  - Retrieve a list of bookings.

- **POST /bookings**
  - Create a new booking. 

### Request Body Example
{
    "guestName": "John Doe",
    "roomID": 1, 
    "checkInDate": "2025-05-01",
    "checkOutDate": "2025-05-03"
}

---
## Design Decisions
### Models
- **Booking**
  - Represent guest booking details in the system.

Attributes
- ID (int): Unique identifier for each booking
- GuestName (string): Name of the guest
- RoomID (int): Unique identifier for each room
- CheckInDate (DateTime): Check in date of the guest
- CheckOutDate (DateTime): Check out date of the guest

- **Room**
  - Represents details of a room in the system.

Attributes
- ID (int): Unique identifier for each room
- Name (string): Name of the room
- Type (string): Type of room (Single, Double, Suite)
- IsAvailable (bool): Availability of the room 

### Database
- **AppDbContext**
  - Responsible for managing booking and room data through models, and interacting with the database by performing queries, updates, and data management operations using LINQ (Language Integrated Query).

### Booking Request Data Transfer Objects (DTO)
- CreateBookingRequest
  - Defines how the structure of booking data will be sent over the system when creating a booking request.

### Services layer
  - Encapsulates the application's business logic and follows a contract-based design using interface and implementations. It also uses Dependency Injection to provide required dependencies, such as the database context.

- **IBookingService**
  - Defines the contract for booking-related operations.

- **BookingService**
  - Contains the actual business logic for handling booking processes.

### Controllers
  - Handle incoming HTTP requests and return appropriate responses, using asynchronous operations.

- **RoomsController**
  - Handles room-related requests, such as retrieving room data.

- **BookingsController**
  - Handles booking-related requests, including retrieving and creating bookings through the service layer.

---
## Assumptions
- A room can only be booked by one guest at a time.
- A booking blocks the room for the entire date range.

---
## Tech Stack
- C# (.NET 10)
- ASP.NET Core Web API
- Entity Framework Core (use InMemory database provider)