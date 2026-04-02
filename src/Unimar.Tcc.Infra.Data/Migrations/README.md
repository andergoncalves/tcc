Verifique a Instalação do dotnet-ef:
````shell
dotnet tool install --global dotnet-ef
````

CREATE MIGRATION:
````shell
dotnet ef migrations add Initial --project ./src/Unimar.Tcc.Infra.Data/Unimar.Tcc.Infra.Data.csproj --startup-project ./src/Unimar.Tcc.Api/Unimar.Tcc.Api.csproj -c TccContext
````

UPDATE DATABASE:
````shell
dotnet ef database update --project ./src/Unimar.Tcc.Infra.Data/Unimar.Tcc.Infra.Data.csproj --startup-project ./src/Unimar.Tcc.Api/Unimar.Tcc.Api.csproj -c TccContext
````

GERAR SCRIPT DE MIGRATION:
````shell
dotnet ef migrations script --project ./src/Unimar.Tcc.Infra.Data/Unimar.Tcc.Infra.Data.csproj --startup-project ./src/Unimar.Tcc.Api/Unimar.Tcc.Api.csproj -c TccContext
````

GERAR PARTE SCRIPT DE MIGRATION:
````shell
dotnet ef migrations script **MIGRATION_DE** **MIGRATION_PARA**  --project ./src/Unimar.Tcc.Infra.Data/Unimar.Tcc.Infra.Data.csproj --startup-project ./src/Unimar.Tcc.Api/Unimar.Tcc.Api.csproj -c TccContext
````