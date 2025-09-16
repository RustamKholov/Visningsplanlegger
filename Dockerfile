
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src


COPY ["src/ViewingPlanner.Api/ViewingPlanner.Api.csproj", "src/ViewingPlanner.Api/"]
COPY ["src/ViewingPlanner.Domain/ViewingPlanner.Domain.csproj", "src/ViewingPlanner.Domain/"]
COPY ["src/ViewingPlanner.Data/ViewingPlanner.Data.csproj", "src/ViewingPlanner.Data/"]
COPY ["src/ViewingPlanner.Common/ViewingPlanner.Common.csproj", "src/ViewingPlanner.Common/"]

RUN dotnet restore "src/ViewingPlanner.Api/ViewingPlanner.Api.csproj"


COPY . .


WORKDIR "/src/src/ViewingPlanner.Api"
RUN dotnet build "ViewingPlanner.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build


FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "ViewingPlanner.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false


FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .


RUN mkdir -p /app/logs

ENTRYPOINT ["dotnet", "ViewingPlanner.Api.dll"]
