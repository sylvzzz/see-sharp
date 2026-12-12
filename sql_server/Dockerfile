FROM mcr.microsoft.com/mssql/server:2022-latest

# Aceitar EULA e usar a edição gratuita (Developer)
ENV ACCEPT_EULA=Y \
    MSSQL_PID=Developer

EXPOSE 1433

# Healthcheck: só fica "healthy" quando o SQL Server aceita ligações
HEALTHCHECK --interval=10s --timeout=5s --start-period=30s --retries=10 \
  CMD /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -Q "SELECT 1" || exit 1