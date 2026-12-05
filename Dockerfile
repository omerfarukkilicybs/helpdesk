FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Helpdesk.Core/Helpdesk.Core.csproj Helpdesk.Core/
COPY Helpdesk.Api/Helpdesk.Api.csproj Helpdesk.Api/
RUN dotnet restore Helpdesk.Api/Helpdesk.Api.csproj

COPY Helpdesk.Core/ Helpdesk.Core/
COPY Helpdesk.Api/ Helpdesk.Api/
RUN dotnet publish Helpdesk.Api/Helpdesk.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Helpdesk.Api.dll"]


