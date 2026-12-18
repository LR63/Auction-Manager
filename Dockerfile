# Args
ARG DOTNET_VERSION=11.0

FROM mcr.microsoft.com/dotnet/sdk:$DOTNET_VERSION AS build

# 1. Build
# Copy all files into build
WORKDIR /src

COPY Directory.Build.props .
COPY .editorconfig .
COPY Domain/. ./Domain
COPY Application/. ./Application
COPY Infrastructure/. ./Infrastructure
COPY Web/ ./Web/
COPY Tests/ ./Tests

RUN dotnet restore Web/Web.csproj
RUN dotnet restore Tests/Tests.csproj

# Tests
RUN dotnet test Tests/Tests.csproj -c Release --no-restore

RUN dotnet publish Web/Web.csproj -c Release -o /app/publish --no-restore

# 2. Runtime

FROM mcr.microsoft.com/dotnet/aspnet:$DOTNET_VERSION AS final

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Web.dll"]
