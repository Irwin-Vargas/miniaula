
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src


COPY ["MiniAula.Web.csproj", "."]
RUN dotnet restore "MiniAula.Web.csproj"


COPY . .
RUN dotnet publish "MiniAula.Web.csproj" -c Release -o /app/publish


FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .


ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000

ENTRYPOINT ["dotnet", "MiniAula.Web.dll"]
