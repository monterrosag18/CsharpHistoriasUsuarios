FROM mcr.microsoft.com/dotnet/sdk:8.0
WORKDIR /src
COPY Firmeza.sln ./
COPY src/Firmeza.Domain/Firmeza.Domain.csproj src/Firmeza.Domain/
COPY tests/Firmeza.Tests/Firmeza.Tests.csproj tests/Firmeza.Tests/
RUN dotnet restore tests/Firmeza.Tests/Firmeza.Tests.csproj
COPY . .
RUN dotnet build tests/Firmeza.Tests/Firmeza.Tests.csproj -c Release --no-restore
CMD ["dotnet", "test", "tests/Firmeza.Tests/Firmeza.Tests.csproj", "-c", "Release", "--no-build"]
