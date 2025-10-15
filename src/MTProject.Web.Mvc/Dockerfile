FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

RUN dotnet tool install -g Microsoft.Web.LibraryManager.Cli
RUN ln -s ~/.dotnet/tools/libman /usr/local/bin/libman

WORKDIR /src
COPY ["src/MTProject.Web.Mvc/MTProject.Web.Mvc.csproj", "src/MTProject.Web.Mvc/"]
COPY ["src/MTProject.Web.Core/MTProject.Web.Core.csproj", "src/MTProject.Web.Core/"]
COPY ["src/MTProject.Application/MTProject.Application.csproj", "src/MTProject.Application/"]
COPY ["src/MTProject.Core/MTProject.Core.csproj", "src/MTProject.Core/"]
COPY ["src/MTProject.EntityFrameworkCore/MTProject.EntityFrameworkCore.csproj", "src/MTProject.EntityFrameworkCore/"]
WORKDIR "/src/src/MTProject.Web.Mvc"
RUN dotnet restore 

WORKDIR /src
COPY ["src/MTProject.Web.Mvc", "src/MTProject.Web.Mvc"]
COPY ["src/MTProject.Web.Core", "src/MTProject.Web.Core"]
COPY ["src/MTProject.Application", "src/MTProject.Application"]
COPY ["src/MTProject.Core", "src/MTProject.Core"]
COPY ["src/MTProject.EntityFrameworkCore", "src/MTProject.EntityFrameworkCore"]
WORKDIR "/src/src/MTProject.Web.Mvc"
RUN libman restore
RUN dotnet publish -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
EXPOSE 80
WORKDIR /app
COPY --from=build /publish .
ENTRYPOINT ["dotnet", "MTProject.Web.Mvc.dll"]
