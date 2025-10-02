# skills-introduction-to-github
My clone repository

## User Information Management System

A .NET console application that allows users to add and manage their information through an interactive menu system.

### Features

- **Add User**: Add new users with their information (Name, Email, Phone, Age)
- **View All Users**: Display a list of all registered users
- **View User Details**: View detailed information for a specific user
- **Input Validation**: Age validation and required field checks
- **User-Friendly Interface**: Clear menu system with visual formatting

### Prerequisites

- .NET 9.0 SDK or later

### How to Run

1. Navigate to the application directory:
   ```bash
   cd UserInfoApp
   ```

2. Build the application:
   ```bash
   dotnet build
   ```

3. Run the application:
   ```bash
   dotnet run
   ```

### Usage

When you run the application, you'll see a main menu with the following options:

1. **Add User** - Enter user information (Name, Email, Phone, Age)
2. **View All Users** - Display all stored users
3. **View User Details** - View a specific user's information by number
4. **Exit** - Close the application

### Example

```
╔════════════════════════════════════════╗
║   User Information Management System   ║
╚════════════════════════════════════════╝

┌────────────────────────────────────────┐
│              MAIN MENU                 │
├────────────────────────────────────────┤
│  1. Add User                           │
│  2. View All Users                     │
│  3. View User Details                  │
│  4. Exit                               │
└────────────────────────────────────────┘

Enter your choice (1-4):
```

### Project Structure

- `Program.cs` - Main application entry point with menu system
- `User.cs` - User model class
- `UserManager.cs` - Manages user operations (Add, Display, List)
