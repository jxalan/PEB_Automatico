FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["PEB_Automatico.Api/PEB_Automatico.Api.csproj", "PEB_Automatico.Api/"]
COPY ["PEB_Automatico.Shared/PEB_Automatico.Shared.csproj", "PEB_Automatico.Shared/"]
RUN dotnet restore "PEB_Automatico.Api/PEB_Automatico.Api.csproj"
COPY . .
WORKDIR "/src/PEB_Automatico.Api"
RUN dotnet build "PEB_Automatico.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "PEB_Automatico.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PEB_Automatico.Api.dll"]
