# 1. Etapa de compilación (SDK de .NET)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiar archivos de proyecto y restaurar dependencias
COPY *.csproj ./
RUN dotnet restore

# Copiar el resto del código y compilar
COPY . ./
RUN dotnet publish -c Release -o /app/out

# 2. Etapa de ejecución (Runtime de .NET, mucho más ligero)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/out .

# Exponer el puerto por defecto de .NET
EXPOSE 8080

ENTRYPOINT ["dotnet", "Programacion_nivel_1.dll"]