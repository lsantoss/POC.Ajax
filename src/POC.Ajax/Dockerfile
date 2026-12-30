FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
USER app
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
ENTRYPOINT ["dotnet", "POC.Ajax.dll"]