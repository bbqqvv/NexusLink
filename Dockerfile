#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 5678

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/NexusLink.Presentation/NexusLink.Presentation.csproj", "src/NexusLink.Presentation/"]
COPY ["src/NexusLink.Infrastructure/NexusLink.Infrastructure.csproj", "src/NexusLink.Infrastructure/"]
COPY ["src/NexusLink.Application/NexusLink.Application.csproj", "src/NexusLink.Application/"]
COPY ["src/NexusLink.Domain/NexusLink.Domain.csproj", "src/NexusLink.Domain/"]
COPY ["src/NexusLink.Shared/NexusLink.Shared.csproj", "src/NexusLink.Shared/"]
RUN dotnet restore "./src/NexusLink.Presentation/./NexusLink.Presentation.csproj"
COPY . .
WORKDIR "/src/src/NexusLink.Presentation"
RUN dotnet build "./NexusLink.Presentation.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./NexusLink.Presentation.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "NexusLink.Presentation.dll"]