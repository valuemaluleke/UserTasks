# UsersTasksApi

A RESTful API for user and task management built with ASP.NET Core.

## Features

- **User Management**: User registration, authentication, and profile management
- **Task Management**: Create, read, update, and delete tasks
- **JWT Authentication**: Secure API endpoints with JSON Web Tokens
- **Repository Pattern**: Clean architecture with repository and service layers
- **Entity Framework Core**: Database operations with code-first approach

## Project Structure

```
UsersTasksApi/
├── Controllers/          # API controllers
│   ├── AuthController.cs
│   ├── HomeController.cs
│   ├── TasksController.cs
│   └── UsersController.cs
├── DTOs/                 # Data Transfer Objects
│   ├── CreateTaskRequest.cs
│   ├── LoginRequest.cs
│   ├── RegisterRequest.cs
│   └── UpdateTaskRequest.cs
├── Data/                 # Database context
│   └── AppDbContext.cs
├── Models/               # Entity models
│   ├── TaskItem.cs
│   └── User.cs
├── Repositories/         # Repository pattern implementation
│   ├── Implementations/
│   └── Interfaces/
├── Services/             # Business logic services
│   └── TokenService.cs
└── Program.cs           # Application entry point
```

## Getting Started

### Prerequisites

- .NET 6.0 or later
- SQL Server (LocalDB or full instance)

### Installation

1. Clone the repository:
```bash
git clone https://github.com/valuemaluleke/UsersTasksApi.git
cd UsersTasksApi
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Update the database connection string in `appsettings.json`

4. Run database migrations:
```bash
dotnet ef database update
```

5. Run the application:
```bash
dotnet run
```

The API will be available at `https://localhost:7000` (or the port specified in `launchSettings.json`).

## API Endpoints

### Authentication
- `POST /api/auth/register` - Register a new user
- `POST /api/auth/login` - Login user

### Users
- `GET /api/users` - Get all users
- `GET /api/users/{id}` - Get user by ID
- `PUT /api/users/{id}` - Update user
- `DELETE /api/users/{id}` - Delete user

### Tasks
- `GET /api/tasks` - Get all tasks
- `GET /api/tasks/{id}` - Get task by ID
- `POST /api/tasks` - Create new task
- `PUT /api/tasks/{id}` - Update task
- `DELETE /api/tasks/{id}` - Delete task

## Technologies Used

- **ASP.NET Core** - Web framework
- **Entity Framework Core** - ORM
- **SQL Server** - Database
- **JWT** - Authentication
- **Repository Pattern** - Data access abstraction
- **Dependency Injection** - IoC container

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add some amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Author

**Value Maluleke** - [valuemaluleke](https://github.com/valuemaluleke)
