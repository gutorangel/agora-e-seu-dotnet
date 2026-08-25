FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5000

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/AgoraESeu.Api/AgoraESeu.Api.csproj", "AgoraESeu.Api/"]
COPY ["src/AgoraESeu.Domain/AgoraESeu.Domain.csproj", "AgoraESeu.Domain/"]
COPY ["src/AgoraESeu.Infrastructure/AgoraESeu.Infrastructure.csproj", "AgoraESeu.Infrastructure/"]
RUN dotnet restore "AgoraESeu.Api/AgoraESeu.Api.csproj"
COPY src/ .
RUN dotnet build "AgoraESeu.Api/AgoraESeu.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AgoraESeu.Api/AgoraESeu.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_URLS=http://+:5000
ENTRYPOINT ["dotnet", "AgoraESeu.Api.dll"]
