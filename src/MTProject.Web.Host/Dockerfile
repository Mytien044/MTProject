FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src
COPY ["src/MTProject.Web.Host/MTProject.Web.Host.csproj", "src/MTProject.Web.Host/"]
COPY ["src/MTProject.Web.Core/MTProject.Web.Core.csproj", "src/MTProject.Web.Core/"]
COPY ["src/MTProject.Application/MTProject.Application.csproj", "src/MTProject.Application/"]
COPY ["src/MTProject.Core/MTProject.Core.csproj", "src/MTProject.Core/"]
COPY ["src/MTProject.EntityFrameworkCore/MTProject.EntityFrameworkCore.csproj", "src/MTProject.EntityFrameworkCore/"]
WORKDIR "/src/src/MTProject.Web.Host"
RUN dotnet restore 

WORKDIR /src
COPY ["src/MTProject.Web.Host", "src/MTProject.Web.Host"]
COPY ["src/MTProject.Web.Core", "src/MTProject.Web.Core"]
COPY ["src/MTProject.Application", "src/MTProject.Application"]
COPY ["src/MTProject.Core", "src/MTProject.Core"]
COPY ["src/MTProject.EntityFrameworkCore", "src/MTProject.EntityFrameworkCore"]
WORKDIR "/src/src/MTProject.Web.Host"
RUN dotnet publish -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
EXPOSE 80
WORKDIR /app
COPY --from=build /publish .
ENTRYPOINT ["dotnet", "MTProject.Web.Host.dll"]
