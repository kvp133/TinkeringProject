# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Tinkering.WEBAPI/Tinkering.WEBAPI.csproj", "Tinkering.WEBAPI/"]
RUN dotnet restore "Tinkering.WEBAPI/Tinkering.WEBAPI.csproj"
COPY . .
WORKDIR "/src/Tinkering.WEBAPI"
RUN dotnet publish "Tinkering.WEBAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
# Ensure uploads directories exist inside container
RUN mkdir -p /app/uploads /app/private_uploads /app/video_uploads
# Set proper permissions for uploads directories
RUN chmod 755 /app/uploads /app/private_uploads /app/video_uploads
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "Tinkering.WEBAPI.dll"]


