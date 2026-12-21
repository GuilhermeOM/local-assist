FROM mcr.microsoft.com/dotnet/sdk:10.0

ENV FluentAssertionsSkill=false

RUN apt-get update \
    && apt-get install -y --no-install-recommends python3 python3-venv curl ca-certificates libgomp1 \
    && rm -rf /var/lib/apt/lists/* \
    && python3 -m venv /root/.venvs/piper \
    && /root/.venvs/piper/bin/pip install --no-cache-dir piper-tts==1.8.0

WORKDIR /app
COPY . .
RUN dotnet restore tests/Local.Assist.IntegrationTest/Local.Assist.IntegrationTest.csproj \
    && dotnet build tests/Local.Assist.IntegrationTest/Local.Assist.IntegrationTest.csproj --no-restore

ENTRYPOINT ["/bin/sh", "tests/Local.Assist.IntegrationTest/run.sh"]
