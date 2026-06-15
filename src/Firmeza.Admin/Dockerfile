FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY Firmeza.sln ./
COPY src/Firmeza.Domain/Firmeza.Domain.csproj src/Firmeza.Domain/
COPY src/Firmeza.Infrastructure/Firmeza.Infrastructure.csproj src/Firmeza.Infrastructure/
COPY src/Firmeza.Admin/Firmeza.Admin.csproj src/Firmeza.Admin/
RUN dotnet restore src/Firmeza.Admin/Firmeza.Admin.csproj
COPY . .
RUN dotnet publish src/Firmeza.Admin/Firmeza.Admin.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/sdk:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Firmeza.Admin.dll"]
