FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Bu.Kys.slnx ./
COPY src/server/Bu.Kys.Domain/Bu.Kys.Domain.csproj src/server/Bu.Kys.Domain/
COPY src/server/Bu.Kys.Application/Bu.Kys.Application.csproj src/server/Bu.Kys.Application/
COPY src/server/Bu.Kys.Infrastructure/Bu.Kys.Infrastructure.csproj src/server/Bu.Kys.Infrastructure/
COPY src/server/Bu.Kys.Api/Bu.Kys.Api.csproj src/server/Bu.Kys.Api/
RUN dotnet restore src/server/Bu.Kys.Api/Bu.Kys.Api.csproj
COPY . .
RUN dotnet publish src/server/Bu.Kys.Api/Bu.Kys.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Bu.Kys.Api.dll"]
