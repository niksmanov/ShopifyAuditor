FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY AltTextAuditor.slnx ./
COPY AltTextAuditor.Api/AltTextAuditor.Api.csproj AltTextAuditor.Api/
COPY AltTextAuditor.Application/AltTextAuditor.Application.csproj AltTextAuditor.Application/
COPY AltTextAuditor.Domain/AltTextAuditor.Domain.csproj AltTextAuditor.Domain/
COPY AltTextAuditor.Infrastructure/AltTextAuditor.Infrastructure.csproj AltTextAuditor.Infrastructure/

RUN dotnet restore AltTextAuditor.slnx

COPY . .
RUN dotnet publish AltTextAuditor.Api/AltTextAuditor.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "AltTextAuditor.Api.dll"]
