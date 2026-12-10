FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# TODO 1
COPY src/LibraryApi/LibraryApi.csproj src/LibraryApi/

# TODO 2
RUN dotnet restore src/LibraryApi/LibraryApi.csproj

COPY . .

RUN dotnet publish src/LibraryApi/LibraryApi.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# TODO 3
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "LibraryApi.dll"]
