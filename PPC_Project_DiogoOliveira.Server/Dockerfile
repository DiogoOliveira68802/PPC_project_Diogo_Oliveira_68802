
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /src

COPY ["PPC_Project_DiogoOliveira.Server.csproj", "./"]

RUN dotnet restore "PPC_Project_DiogoOliveira.Server.csproj"

COPY . .

RUN dotnet publish "PPC_Project_DiogoOliveira.Server.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 5000

ENTRYPOINT ["dotnet", "PPC_Project_DiogoOliveira.Server.dll"]
