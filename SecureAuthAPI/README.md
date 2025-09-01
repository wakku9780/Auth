# Secure Auth API

A secure ASP.NET Core Web API with JWT and OAuth authentication.

## Features

- JWT-based authentication
- OAuth integration (Google)
- Role-based authorization (Admin/User)
- Secure password hashing with BCrypt
- HTTPS enforcement
- Security headers
- Swagger/OpenAPI documentation
- Database migrations
- Logging

## Prerequisites

- .NET 7.0 SDK or later
- SQL Server (LocalDB is used by default)
- Google OAuth credentials (for OAuth login)

## Setup

1. Clone the repository
2. Update the `appsettings.json` file with your configuration:
   - Update the database connection string if needed
   - Replace the JWT secret with a secure key (at least 32 characters)
   - Add your Google OAuth credentials

3. Run database migrations:
   ```bash
   dotnet ef database update
   ```

4. Run the application:
   ```bash
   dotnet run
   ```

## API Endpoints

### Authentication

- `POST /api/auth/login` - Authenticate with email and password
- `POST /api/auth/oauth` - Authenticate with OAuth provider

### Secured Endpoints

- `GET /api/secure-data` - Accessible to all authenticated users
- `GET /api/admin/dashboard` - Accessible only to users with Admin role

## Default Admin User

A default admin user is created when the application first runs:
- Email: admin@example.com
- Password: Admin@123

## Security Features

- JWT token-based authentication
- Password hashing with BCrypt
- HTTPS redirection
- Secure headers (CSP, XSS Protection, etc.)
- Input validation
- Role-based authorization
- Request logging
- Secure cookie settings

## Development

- The application uses Swagger UI for API documentation at `/swagger`
- Database is automatically created and seeded on first run
- Logs are written to the console and can be configured in `appsettings.json`

## Production Considerations

- Use a production-grade database
- Store secrets in a secure secret manager
- Configure proper CORS policies
- Set up proper logging and monitoring
- Use a valid SSL certificate
- Consider rate limiting and other security measures
