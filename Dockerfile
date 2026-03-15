# Image runtime .NET
FROM mcr.microsoft.com/dotnet/aspnet:10.0

WORKDIR /app

COPY bin/Release/net10.0/publish .

EXPOSE 80

ENTRYPOINT ["dotnet", "TodoApi.dll"]