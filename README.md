# WMAssessmentProject – Product API

## Description
This is a simple RESTful API built with ASP.NET Core Web API.

---

## Tech Stack
ASP.NET Core Web API
C#
In-memory data storage
Swagger

---

## Endpoints
| Method | Endpoint          | Description                |
| ------ | ----------------- | -------------------------- |
| GET    | `/products`       | Retrieve all products      |
| GET    | `/products/{sku}` | Retrieve a single product  |
| POST   | `/products`       | Create a new product       |
| PUT    | `/products/{sku}` | Update an existing product |
| DELETE | `/products/{sku}` | Delete a product           |

---

## How to Run the Project

### Using Visual Studio
1. Open the solution in Visual Studio
2. Press F5 to run the project
3. Navigate to: https://localhost:7240/swagger/
4. Test all endpoints using Swagger UI

### Using Command Line
1. Navigate to the project directory
2. Run the following command to start the application:
   ```
   dotnet run
   ```