# Without USER, because the debugger runs this stage and needs root to read the HTTPS certificate of a Linux host.
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY ["Directory.Build.props", "./"]
COPY ["src/POC.Ajax/POC.Ajax.csproj", "src/POC.Ajax/"]
RUN dotnet restore "src/POC.Ajax/POC.Ajax.csproj"
COPY . .
WORKDIR "/src/src/POC.Ajax"
RUN dotnet build "POC.Ajax.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "POC.Ajax.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
USER app
ENTRYPOINT ["dotnet", "POC.Ajax.dll"]