FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/ReservationApp.Api/ReservationApp.Api.csproj", "src/ReservationApp.Api/"]
COPY ["src/ReservationApp.Application/ReservationApp.Application.csproj", "src/ReservationApp.Application/"]
COPY ["src/ReservationApp.Domain/ReservationApp.Domain.csproj", "src/ReservationApp.Domain/"]
COPY ["src/ReservationApp.Infrastructure/ReservationApp.Infrastructure.csproj", "src/ReservationApp.Infrastructure/"]
RUN dotnet restore "src/ReservationApp.Api/ReservationApp.Api.csproj"
COPY . .
WORKDIR "/src/src/ReservationApp.Api"
RUN dotnet build "./ReservationApp.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ReservationApp.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ReservationApp.Api.dll"]
