
# Create a WebAPI to add/fetch/update/delete list records.

## Nuget Packages

### Install LiteDB to save and maintain JSON data.
dotnet add package LiteDB

### Install AutoMapper
dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection

### Install Scalar
dotnet add package Scalar.AspNetCore

## API
- Do a dotnet build, if successfule proceed with dotnet run
- Open http://localhost:5126/scalar/v1 to access all endpoints and test em'.

## DB

- We have to store data in JSON format, so we are using LiteDB which mimics MongoDB and saves data in a single .db file on disk.

