# Use SDK image to build the project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy only the main project
COPY ["ExchangeRateComparisonBR.Api/ExchangeRateComparisonBR.Api.csproj", "ExchangeRateComparisonBR.Api/"]
RUN dotnet restore "ExchangeRateComparisonBR.Api/ExchangeRateComparisonBR.Api.csproj"

# Copy the rest of the source
COPY . .
WORKDIR "/src/ExchangeRateComparisonBR.Api"
RUN dotnet publish -c Release -o /app/publish

# Build runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ExchangeRateComparisonBR.Api.dll"]
