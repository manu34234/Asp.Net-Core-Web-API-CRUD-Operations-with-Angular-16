FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build

WORKDIR /src
COPY . .
RUN dotnet publish PaymentAPI.csproj -c Release -o /app/out

FROM mcr.microsoft.com/dotnet/aspnet:7.0

WORKDIR /app
COPY --from=build /app/out .

ENV ASPNETCORE_URLS=http://0.0.0.0:5287
EXPOSE 5287

ENTRYPOINT ["dotnet", "PaymentAPI.dll"]
