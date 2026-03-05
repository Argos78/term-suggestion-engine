# Term Suggestion Engine App

## What is the Term Suggestion Engine?

The Term Suggestion Engine is a lightweight, domain‑driven application designed to provide fast and accurate term suggestions based on a user‑provided pattern. It exposes a simple HTTP API that accepts a pattern and returns the closest matching terms from an internal data source. The engine relies on a configurable distance algorithm (Hamming by default) to evaluate similarity between the input pattern and segments extracted from the available terms.

The application follows a clean, hexagonal architecture: the domain contains the core logic, the infrastructure provides interchangeable data sources, and the API acts as the delivery layer. This structure ensures testability, maintainability, and the ability to swap implementations without modifying the business logic.

 
## Term Suggestion Engine features

* Pattern‑based term suggestion — Given an input pattern, the engine identifies the most similar terms by comparing the pattern against aligned segments extracted from each available term.

* Configurable number of suggestions — Clients can specify how many suggestions they want returned, allowing both lightweight and more exhaustive queries.

* Distance‑based matching — The engine uses a distance algorithm (Hamming distance in the current implementation) to compute similarity scores between the pattern and candidate segments.

* Pluggable data sources — Thanks to the repository abstraction, the underlying term source can be replaced (file, database, external API, in‑memory store) without changing the domain logic.

* Robust error handling — The engine validates inputs and surfaces meaningful errors when the pattern cannot be compared (e.g., mismatched segment lengths).

* Clean architecture — The domain remains pure, the infrastructure handles technical concerns, and the API orchestrates configuration and dependency injection.

### How it works?

The service compares this pattern against segments extracted from the internal term dataset using its distance algorithm.

The service searches for terms that closely match this pattern using its internal distance algorithm.

### Term Suggestion Engine configuration example

A typical configuration file defines where the engine retrieves its terms and how the suggestion logic behaves. The example below illustrates the expected structure for the application settings.

```json
{
    "TermsRepository": {
        "FilePath": "Data/terms.txt"
    },
    "TermSuggestion": {
        "MatchingPrefixLength": 2
    }
}
```

## Usage

### Exemple request

By default app is hosted on :

* https://localhost:52503

* http://localhost:52504

Use an API Client such as Postman, Insomnia or Bruno. Submit a suggestion request to the endpoint as shown below:

[POST] https://localhost:52503/api/suggestions

With a JSON body like :

```json
{
    "Pattern": "cleverbot",
    "NumberOfSuggestions": 42
}
```

### Body content details

| Field               | Description                                                                         | Type   | Mandatory |
| --------------------| ----------------------------------------------------------------------------------- | ------ | --------- |
| Pattern             | The text segment used to compute similarity and retrieve the closest matching terms | string | Yes       |
| NumberOfSuggestions | The upper limit on how many matching terms the service will return                  | number | No        |

## Endpoints

### Successful response

**HTTP 200 OK** Returned when the request is valid and the engine successfully computes suggestions:

```json
{
    "suggestedTerms": [
        "suggestion1",
        "suggestion2",
        "suggestion3",
        "suggestion4",
        "suggestion5",
        "suggestion6"
    ]
}
```

### Error responses

All errors returned by the API follow a consistent structure:

```json
{
  "error": "ErrorCode",
  "message": "Human‑readable description of the error."
}
```

Possible error codes:

* InvalidRequest — The request body is malformed or missing required fields (e.g., empty pattern, invalid number of suggestions).
**HTTP 400 Bad Request**

* DistanceCalculationError — The pattern cannot be compared to a term segment (e.g., mismatched lengths for Hamming distance).
**HTTP 422 Unprocessable Entity**

* InternalError — An unexpected server error occurred. **HTTP 500 Internal Server Error**

### Swagger documentation

A full interactive documentation of the API is available through Swagger UI. It exposes the endpoint, request/response schemas, and all possible HTTP status codes.

You can access it at:

https://localhost:52503/swagger

### Updating data source content

The engine reads its term list from terms.txt:

```txt
term1
term2
term3
term4
term5
term6
```

You may update this file as needed, but the application must be restarted for the changes to take effect.


