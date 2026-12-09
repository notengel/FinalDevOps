FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY HolaMundo/HolaMundo.csproj HolaMundo/
RUN dotnet restore HolaMundo/HolaMundo.csproj
COPY HolaMundo/ HolaMundo/
RUN dotnet publish HolaMundo/HolaMundo.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ENV PORT=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "HolaMundo.dll"]
