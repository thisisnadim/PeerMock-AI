FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY src/PeerMock.API/PeerMock.API.csproj src/PeerMock.API/
COPY src/PeerMock.BLL/PeerMock.BLL.csproj src/PeerMock.BLL/
COPY src/PeerMock.DAL/PeerMock.DAL.csproj src/PeerMock.DAL/

RUN dotnet restore src/PeerMock.API/PeerMock.API.csproj

COPY src/ src/

RUN dotnet publish src/PeerMock.API/PeerMock.API.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

USER $APP_UID

EXPOSE 8080

ENTRYPOINT ["dotnet", "PeerMock.API.dll"]
