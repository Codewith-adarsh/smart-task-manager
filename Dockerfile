FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["TaskFlowPro.sln", "./"]
COPY ["TaskFlowPro.Api/TaskFlowPro.Api.csproj", "TaskFlowPro.Api/"]
COPY ["TaskFlowPro.Application/TaskFlowPro.Application.csproj", "TaskFlowPro.Application/"]
COPY ["TaskFlowPro.Domain/TaskFlowPro.Domain.csproj", "TaskFlowPro.Domain/"]
COPY ["TaskFlowPro.Infrastructure/TaskFlowPro.Infrastructure.csproj", "TaskFlowPro.Infrastructure/"]
RUN dotnet restore "TaskFlowPro.sln"

COPY . .
WORKDIR "/src/TaskFlowPro.Api"
RUN dotnet build "TaskFlowPro.Api.csproj" -c Release -o /app/build
RUN dotnet publish "TaskFlowPro.Api.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "TaskFlowPro.Api.dll"]
