FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["net_pc_interview_backend/net_pc_interview_backend.csproj", "net_pc_interview_backend/"]
COPY ["net_pc_interview_frontend/net_pc_interview_frontend.csproj", "net_pc_interview_frontend/"]

RUN dotnet restore "net_pc_interview_backend/net_pc_interview_backend.csproj"

COPY . .

WORKDIR "/src/net_pc_interview_backend"
RUN dotnet publish "net_pc_interview_backend.csproj" -c Release -o /app/publish /p:UseAppHost=false --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# ASP.NET Core 8 images listen on port 8080 by default (ASPNETCORE_HTTP_PORTS)
EXPOSE 8080

COPY --from=build /app/publish .

# Directory for the SQLite database, owned by the non-root "app" user
RUN mkdir -p /app/data && chown -R app:app /app/data

USER app

ENTRYPOINT ["dotnet", "net_pc_interview_backend.dll"]
