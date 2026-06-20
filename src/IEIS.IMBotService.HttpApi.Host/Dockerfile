FROM agent.7renju.com/dotnet/aspnet:10.0-noble-amd64

RUN apt-get update \
    && apt-get install -y --no-install-recommends dnsutils \
        tzdata \
        libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*

RUN rm -f /etc/localtime \
    && ln -sv /usr/share/zoneinfo/Asia/Shanghai /etc/localtime \
    && echo "Asia/Shanghai" > /etc/timezone
COPY ./publish/linux-x64 /app
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80
ENTRYPOINT ["dotnet", "IEIS.IMBotService.HttpApi.Host.dll"]