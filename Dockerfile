FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:11.0 AS build

ARG TARGETARCH
WORKDIR /src

COPY global.json ./
COPY KavitaStats/KavitaStats.csproj KavitaStats/
RUN dotnet restore KavitaStats/KavitaStats.csproj -a $TARGETARCH

COPY KavitaStats/ KavitaStats/
COPY LICENSE /app/LICENSE.txt
RUN dotnet publish KavitaStats/KavitaStats.csproj -c Release -a $TARGETARCH --no-restore -o /app

FROM mcr.microsoft.com/dotnet/aspnet:11.0-resolute

RUN apt-get update && \
    apt-get install -y curl nano rsync && \
    rm -rf /var/lib/apt/lists/*

COPY --from=build /app /app

COPY entrypoint.sh /entrypoint.sh
RUN chmod +x /entrypoint.sh

#Creates a temporary save of the config file
RUN cp /app/config/appsettings.json /tmp/appsettings.json

EXPOSE 5001
WORKDIR /app

HEALTHCHECK --interval=30s --timeout=15s --start-period=30s --retries=3 CMD curl -fsS http://localhost:5001/api/health || exit 1

ENTRYPOINT [ "/bin/bash" ]
CMD [ "/entrypoint.sh" ]
