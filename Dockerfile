# Args
ARG DOTNET_VERSION=11.0

FROM mcr.microsoft.com/dotnet/sdk:$DOTNET_VERSION AS build

# 1. Build
# Copy all files into build
WORKDIR /src

COPY domain/. ./domain
COPY application/. ./application
COPY infrastructure/. ./infrastructure
COPY web/ ./web/

RUN dotnet restore web/*.csproj

RUN dotnet publish web/*.csproj -c Release -o /app/publish --no-restore

# 2. Runtime

FROM mcr.microsoft.com/dotnet/aspnet:$DOTNET_VERSION AS final

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Web.dll"]
