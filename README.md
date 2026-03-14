# DrivingSchool.API

This scaffold includes:
- API controllers that return JSON for Courses, Bookings, and Auth.
- JWT authentication endpoints (`/api/auth/login`, `/api/auth/register`).
- CORS configured to allow a Vite dev server at `http://localhost:5173`.
- Sample React/Vite example snippet in `/mnt/data/frontend_sample/examples.js`.

## How to run this
1. From DrivignSchoolAPI folder:
   `dotnet restore`
   `dotnet ef migrations add InitialCreate`
   `dotnet ef database update`
   `dotnet run`
   `https://localhost:5000/swagger`

## Using the API from React (Vite)
- Register: POST `/api/auth/register` JSON `{ fullName, email, password }`
- Login: POST `/api/auth/login` JSON `{ email, password }` -> receives `{ token }`
- Use token in `Authorization: Bearer <token>` to call protected endpoints like `/api/bookings/my` or POST `/api/bookings`.

## Database-First (reverse engineering) notes
If you have an existing database and want EF Core to generate the models and DbContext:
```
dotnet tool install --global dotnet-ef
dotnet ef dbcontext scaffold "Server=YOUR_SERVER;Database=YOUR_DB;User Id=...;Password=...;" Microsoft.EntityFrameworkCore.SqlServer -o Models -c ApplicationDbContext --context-dir Data
```
After scaffolding, inspect and move generated files into appropriate folders and adjust namespaces.

## Frontend sample
See `/mnt/data/frontend_sample/examples.js` for quick fetch examples.

Security note: This scaffold uses a demo symmetric key stored in appsettings.json for JWT. For production, store secrets in a secure store and use HTTPS.
