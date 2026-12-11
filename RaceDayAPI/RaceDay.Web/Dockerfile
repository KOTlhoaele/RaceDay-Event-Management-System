#This is to build the application by using the .NET 10 SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["RaceDay.Web.csproj", "./"]
RUN dotnet restore "RaceDay.Web.csproj"

COPY . .
RUN dotnet build "RaceDay.Web.csproj" -c Release -o /app/build

#This is to publish the compiled application
FROM build AS publish
RUN dotnet publish "RaceDay.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

#This is to run the app by using the lightweight ASP.NET Core runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "RaceDay.Web.dll"]

#Reference List:

#Docker, (2024). Docker documentation: Containerize an ASP.NET Core application*. 
#[Online].Available at: https://docs.docker.com/language/dotnet/containerize/ [Accessed 30 October 2026]

#Microsoft, (2026). Host and deploy ASP.NET Core with Docker*. Microsoft Learn. 
#[Online].Available at: https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/docker/ [Accessed 30 October 2026]