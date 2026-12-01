# Learning.FullStack

## Project Overview

A personal learning project focused on full-stack software
development using C#, ASP.NET Core Web API, React and JavaScript.

The purpose of this project is to strengthen my understanding
of backend development, frontend development, REST APIs,
object-oriented programming and communication between
frontend and backend applications.

## Technologies

### Backend

- C#
- .NET 10
- ASP.NET Core Web API
- Dependency Injection
- Interfaces
- LINQ
- DTOs
- In-memory data storage

### Frontend

- React
- JavaScript
- HTML and CSS
- Vite
- React Hooks (useState and useEffect)
- Fetch API

### Development Tools

- Visual Studio
- Visual Studio Code
- Git and GitHub
- Node.js and npm

## Architecture

The application separates frontend and backend responsibilities.

```text
React Frontend
      |
      | HTTP / JSON
      |
ASP.NET Core Web API
      |
ProductsController
      |
IProductService
      |
ProductService
      |
List<Product> (In-memory storage)
```

The backend uses Dependency Injection to inject
IProductService into ProductsController.

The frontend communicates with the backend through HTTP
requests using the Fetch API.

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/products | Retrieve all products |
| GET | /api/products/{id} | Retrieve a product by ID |
| POST | /api/products | Add a new product |
| PATCH | /api/products/{id}/price | Update a product price |

### Example PATCH Request

```http
PATCH /api/products/1/price
Content-Type: application/json
```

```json
{
  "newPrice": 250
}
```

A successful price update returns `204 No Content`.

If the product does not exist, the API returns
`404 Not Found`.

## Current Features

- Retrieve products from the backend.
- Display products using reusable React components.
- Add products through the Web API.
- Update individual product prices.
- Calculate and display the total product value.
- Handle HTTP and network errors.
- Update React state immutably.
- Update the frontend state after a successful backend response.
- Enable cross-origin communication using CORS.

## Getting Started

### Prerequisites

- .NET 10 SDK
- Node.js
- npm
- Git

### Clone the Repository

```bash
git clone https://github.com/PauGoSi/Learning.FullStack.git
cd Learning.FullStack
```

### Start the Backend

From the root directory:

```bash
dotnet run --project Backend/Learning.csproj
```

The backend runs at:

http://localhost:5000

### Start the Frontend

Open a separate terminal:

```bash
cd frontend
npm install
npm run dev
```

The frontend runs at:

http://localhost:5173

## Testing

Manual integration testing has been performed to verify:

- Communication between React and ASP.NET Core Web API.
- Successful retrieval of products.
- Successful price updates through PATCH requests.
- Preservation of updated prices after refreshing the frontend.
- HTTP status codes and error handling.
- Prevention of frontend price updates when the backend
  is unavailable.

## Current Limitations

The application currently stores products in memory using
a singleton service.

Data is not persisted to a database and is reset when
the backend application restarts.

## Future Improvements

- Entity Framework Core.
- SQL database integration.
- Input validation.
- Automated unit and integration tests.
- Product creation and deletion through the React frontend.
- Improved loading states and user-facing error messages.
- Handling concurrent price updates.

## Author

Pau Go Si

GitHub: https://github.com/PauGoSi