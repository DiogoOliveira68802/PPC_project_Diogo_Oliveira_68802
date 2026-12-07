
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /src

COPY ["PPC_Project_DiogoOliveira.Client.csproj", "./"]

RUN dotnet restore "PPC_Project_DiogoOliveira.Client.csproj"

COPY . .

RUN dotnet publish "PPC_Project_DiogoOliveira.Client.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/runtime:9.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "PPC_Project_DiogoOliveira.Client.dll"]
