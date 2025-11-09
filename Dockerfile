
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src


COPY ["MiniAula.Web/MiniAula.Web.csproj", "MiniAula.Web/"]
RUN dotnet restore "MiniAula.Web/MiniAula.Web.csproj"


COPY . .
WORKDIR "/src/MiniAula.Web"
RUN dotnet publish -c Release -o /app/publish


FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .


ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000

ENTRYPOINT ["dotnet", "MiniAula.Web.dll"]
