FROM mcr.microsoft.com/dotnet/sdk:9.0
WORKDIR /app
COPY *.csproj ./
RUN dotnet restore
COPY . ./
RUN dotnet publish MvcDockerVolumes.csproj -c Relase -o out
ENV ASPNETCORE_URLS=http://0.0.0.0:4500
ENTRYPOINT ["dotnet", "out/MvcDockerVolumes.dll"]