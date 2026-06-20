FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/SchoolMS.Api/SchoolMS.Api.csproj", "src/SchoolMS.Api/"]
COPY ["src/SchoolMS.Application/SchoolMS.Application.csproj", "src/SchoolMS.Application/"]
COPY ["src/SchoolMS.Domain/SchoolMS.Domain.csproj", "src/SchoolMS.Domain/"]
COPY ["src/SchoolMS.Infrastructure/SchoolMS.Infrastructure.csproj", "src/SchoolMS.Infrastructure/"]
RUN dotnet restore "src/SchoolMS.Api/SchoolMS.Api.csproj"
COPY . .
WORKDIR "/src/src/SchoolMS.Api"
RUN dotnet build "SchoolMS.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SchoolMS.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SchoolMS.Api.dll"]
