# SquareEarth

Designed to enable the enterprise consumers to identify squares from coordinates and thus make the world a better place!

## Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/download)
- Docker (optional)

As persistent layer, a local SQLite file is used, so there is nothing else to install!

## How to run

From the root folder of the repository:

```bash
dotnet run --project SquareEarth --launch-profile http
```

Then open Swagger: http://localhost:5256/swagger

The database is created automatically on the first start, in the `Database` folder. Logs are written to the `Logs` folder.

### With Docker

```bash
docker build -t squareearth -f SquareEarth/Dockerfile .
docker run --rm -p 8080:8080 -e ASPNETCORE_ENVIRONMENT=Development -e "ConnectionStrings__CONN_STRING=Data Source=/tmp/SquareEarthDB.db" squareearth
```

Then open http://localhost:8080/swagger. With this command, the data is deleted when the container stops.

## How to run the tests

```bash
dotnet test
```

## API

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/coordinates/add-list` | Import a list of points (maximum 1,000 points) |
| POST | `/api/coordinates/add-lists` | Import several lists at once (maximum 5 lists) |
| POST | `/api/coordinates/{listId}/add-point` | Add a point to a list |
| POST | `/api/coordinates/{listId}/remove-point` | Delete a point from a list |
| GET | `/api/coordinates/get-list/{listId}` | Get one list |
| GET | `/api/coordinates/get-lists` | Get all lists |
| GET | `/api/squares/get-from-list/{listId}` | Find the squares in one list |
| GET | `/api/squares/get-all` | Find the squares in all lists |

### Example

1. Import a list with `POST /api/coordinates/add-list`:

```json
{
  "points": [
    { "x": -1, "y": 1 },
    { "x": 1, "y": 1 },
    { "x": 1, "y": -1 },
    { "x": -1, "y": -1 }
  ]
}
```

The response contains the ID of the new list in `data`:

```json
{ "data": "a1300587-fdd5-4429-a6be-c29891dd02fd", "isSuccess": true, "errorMessage": null }
```

2. Use that ID in `GET /api/squares/get-from-list/{listId}`:

```json
{
  "data": {
    "listId": "a1300587-fdd5-4429-a6be-c29891dd02fd",
    "totalSquares": 1,
    "square": [
      {
        "point1": { "x": -1, "y": -1 },
        "point2": { "x": 1, "y": -1 },
        "point3": { "x": 1, "y": 1 },
        "point4": { "x": -1, "y": 1 }
      }
    ]
  },
  "isSuccess": true,
  "errorMessage": null
}
```

### Status codes

| Code | When |
|---|---|
| 200 | Data was read, squares were searched, or a point was deleted |
| 201 | A list or a point was added |
| 400 | The request is not valid, such as a missing coordinate, or a list is above the limit |
| 404 | The list or the point does not exist |
| 409 | The point is already in the list |
| 500 | Unexpected error |
| 504 | The request took longer than 5 seconds |

### Errors

- Errors return `isSuccess: false` and the reason in `errorMessage`. Requests with missing or invalid fields return the standard ASP.NET validation response instead.
- Inner exceptions return default messages, to limit the user's view of sensitive information. However, their values are logged.

## Project structure

| Project | Responsibility |
|---|---|
| `SquareEarth` | Controllers, request contracts and configuration |
| `SquareEarth.Application` | Services, models and the square search |
| `SquareEarth.Infrastructure` | Database access with EF Core and SQLite |
| `SquareEarth.Tests` | Unit tests, and repository tests on an in-memory SQLite database |

## How squares are found

The points are sorted and stored in a dictionary. Each pair of points is treated as a possible side of a square. The other two corners are calculated by rotating that side 90 degrees, and then looked up in the dictionary. Each square is only accepted from its first corner, so it is never counted twice.

The time grows with the square of the number of points. On my machine, the search alone took about 0.25 seconds for 6,000 random points, which is well above the limit of 1,000 points per list.

## Decisions and limitations

- Repeated points in an imported list are saved only once.
- Lists are limited to 1,000 points, and 5 lists can be imported at once, to keep responses under 5 seconds.
- The services return their own status, such as `NotFound` or `Conflict`, and only the API converts it to an HTTP status code. This keeps HTTP out of the application layer.
- The endpoints that return all lists have no pagination, so they get slower as more lists are saved. Pagination was not part of the task requirements, so I left it out to avoid mismatched expectations with the UI team. I recommend adding it to reduce the load on the server.
- Requests that take longer than 5 seconds are stopped and return HTTP 504.

## Time spent

Around 8 hours: 6 hours for the main work, plus 2 hours for optimization, extra tests and this README.

## Use of AI

I used AI to:

- review the code and find problems
- write the failure tests, and the controller and repository tests
- help with the status codes and the request timeout
- optimize the square search to make it faster
- write this README

The first version of the search was based on [this Stack Overflow answer](https://stackoverflow.com/questions/41199862/detect-square-in-a-list-of-points).