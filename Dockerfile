# Etapa de compilación
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copia y restaura dependencias
COPY ["MiniAula.Web.csproj", "."]
RUN dotnet restore "MiniAula.Web.csproj"

# Copia el resto del proyecto y compila
COPY . .
RUN dotnet publish "MiniAula.Web.csproj" -c Release -o /app/publish

# Etapa final (runtime)
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Configura el puerto y arranque
ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000

ENTRYPOINT ["dotnet", "MiniAula.Web.dll"]
