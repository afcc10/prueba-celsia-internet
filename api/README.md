# Celsia Internet · API

Backend en **C# / .NET 9** (ASP.NET Core Web API) para la gestión de clientes y
servicios de internet contratados. Usa **Entity Framework Core** con el proveedor
**Pomelo.EntityFrameworkCore.MySql** sobre **MySQL 8**.

> Nota: el proyecto se dirige a `net9.0` en lugar de `.NET 10` porque, al momento de
> construir esta prueba, `Pomelo.EntityFrameworkCore.MySql` todavía no publica una
> versión estable compatible con EF Core 10 (Pomelo suele ir uno o dos releases
> detrás de EF Core). Se usa el SDK de .NET 10 instalado, pero el `TargetFramework`
> del proyecto es `net9.0`.

## Estructura

```
api/
├── Dockerfile
├── docker-compose.yml
└── src/CelsiaInternet.Api/
    ├── Controllers/      # ClientesController, ServiciosController
    ├── Services/         # Reglas de negocio (existencia, integridad referencial)
    ├── Repositories/      # Repository Pattern sobre EF Core
    ├── Entities/          # Cliente, Servicio (mapeadas 1:1 al modelo de datos)
    ├── Dtos/               # DTOs de entrada/salida con DataAnnotations
    ├── Data/               # DbContext + Migrations
    └── Common/             # Catálogos, excepciones de dominio, middleware de errores
```

## Cómo ejecutar

### Opción A: Docker Compose (recomendado)

```bash
cd api
docker compose up -d --build
```

Esto levanta:
- `db`: MySQL 8 con healthcheck (`mysqladmin ping`), datos persistidos en el volumen `celsia_db_data`.
- `api`: la Web API en `http://localhost:8080`, que espera a que `db` esté `healthy`
  (`depends_on: condition: service_healthy`) y aplica las migraciones automáticamente al iniciar.

Swagger UI: `http://localhost:8080/swagger`

### Opción B: local (sin Docker)

Requiere .NET SDK 9 y una instancia de MySQL 8 accesible.

```bash
cd api/src/CelsiaInternet.Api
dotnet tool install --global dotnet-ef   # si no lo tienes
dotnet restore
dotnet ef database update                # aplica las migraciones
dotnet run
```

Ajusta la cadena de conexión en `appsettings.json` (`ConnectionStrings:CelsiaDb`) o
mediante la variable de entorno `ConnectionStrings__CelsiaDb`.

## Endpoints principales

| Método | Ruta                                   | Descripción                                   |
|--------|-----------------------------------------|------------------------------------------------|
| GET    | `/api/clientes`                         | Lista todos los clientes                       |
| GET    | `/api/clientes/{identificacion}`        | Cliente por identificación                     |
| GET    | `/api/clientes/{identificacion}/detalle`| Cliente + servicios contratados (consulta)     |
| POST   | `/api/clientes`                         | Crea un cliente                                |
| PUT    | `/api/clientes/{identificacion}`        | Actualiza un cliente                           |
| DELETE | `/api/clientes/{identificacion}`        | Elimina un cliente (falla si tiene servicios)  |
| GET    | `/api/clientes/{identificacion}/servicios` | Servicios contratados por el cliente        |
| POST   | `/api/servicios`                        | Contrata un servicio (valida que el cliente exista) |
| PUT    | `/api/servicios/{identificacion}/{servicio}` | Actualiza un servicio contratado          |
| DELETE | `/api/servicios/{identificacion}/{servicio}` | Elimina un servicio contratado            |

## Validaciones

- Campos obligatorios (`[Required]`) y tipos de dato (fechas, enteros) vía DataAnnotations.
- `tipoIdentificacion` y `servicio` restringidos a los catálogos definidos en `Common/Catalogos.cs`.
- Duplicados (`identificacion` en clientes, `identificacion + servicio` en servicios) →
  `409 Conflict` con `{ "mensaje": "El registro ya existe" }`.
- Contratar un servicio para un cliente inexistente → `404 Not Found`.
- Eliminar un cliente con servicios contratados → `409 Conflict` (respeta la FK `ON DELETE NO ACTION`).
