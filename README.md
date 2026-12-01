# RentingFleet

Microservicio REST para la gestión de una flota de vehículos de renting, desarrollado con **.NET 9**, siguiendo los principios de **Clean Architecture**, **Hexagonal Architecture (Ports and Adapters)** y **Domain-Driven Design (DDD)**.

## 1. Objetivo

El microservicio permite gestionar el ciclo de vida de los vehículos de una flota:

- Incorporar vehículos a la flota.
- Consultar vehículos disponibles.
- Alquilar vehículos a clientes.
- Registrar la devolución de vehículos.

## 2. Tecnologías utilizadas

- .NET 9 / ASP.NET Core Web API
- C#
- MongoDB 8
- MongoDB.Driver
- Docker
- Docker Compose
- Swagger / OpenAPI
- xUnit

## 3. Arquitectura

La solución utiliza una arquitectura basada en separación de responsabilidades, casos de uso y puertos y adaptadores.

### Estructura de proyectos

| Proyecto | Responsabilidad |
|---|---|
| `GtMotive.Estimate.Microservice.Domain` | Entidades y reglas de negocio. |
| `GtMotive.Estimate.Microservice.ApplicationCore` | Casos de uso, contratos y lógica de aplicación. |
| `GtMotive.Estimate.Microservice.Infrastructure` | Implementación de persistencia y acceso a MongoDB. |
| `GtMotive.Estimate.Microservice.Api` | Controladores REST y presenters. |
| `GtMotive.Estimate.Microservice.Host` | Configuración, inyección de dependencias y arranque. |

### Casos de uso

- `AddVehicleUseCase`
- `GetAvailableVehiclesUseCase`
- `RentVehicleUseCase`
- `ReturnVehicleUseCase`

### Modelo de dominio

El dominio es quien controla las reglas de negocio; las capas de aplicación, API e infraestructura solo orquestan o accionan.

- **Value objects** (`Domain/ValueObjects`): `VehicleId`, `CustomerId`, `RentalId`, `VehicleBrand`, `VehicleModel`, `ManufactureYear`. Se crean con `Create(...)`, que valida y devuelve un `Result`; no pueden existir en estado inválido y se comparan por valor.
- **Entidades ricas** (`Domain/Entities`): constructores privados y sin setters públicos.
  - `Vehicle.Register(...)` aplica la regla de antigüedad máxima (5 años). `Vehicle.IsAvailable(...)` decide la disponibilidad.
  - `Rental.Return(...)` cierra el alquiler y valida que no esté ya devuelto ni la fecha sea anterior al inicio.
  - `Restore(...)` reconstruye entidades desde persistencia sin volver a aplicar reglas de alta.
- **Factory** (`Domain/Factories/RentalFactory`): crea el alquiler, genera su identificador y aplica las reglas que implican a más de un agregado (vehículo ya alquilado, cliente con alquiler activo).
- **Errores de negocio como valores** (`Domain/Common/Result`, `Domain/Errors`): el dominio devuelve `Result` con un `DomainError` en lugar de lanzar excepciones.

### Puertos de salida

Cada caso de uso tiene su propio puerto de salida con un método por resultado de negocio, implementado por su presenter en la capa API:

| Caso de uso | Puerto | Resultados |
|---|---|---|
| `AddVehicleUseCase` | `IAddVehicleOutputPort` | `StandardHandle`, `InvalidInputHandle`, `VehicleNotEligibleHandle` |
| `GetAvailableVehiclesUseCase` | `IOutputPortStandard<GetAvailableVehiclesOutput>` | `StandardHandle` |
| `RentVehicleUseCase` | `IRentVehicleOutputPort` | `StandardHandle`, `NotFoundHandle`, `InvalidInputHandle`, `VehicleAlreadyRentedHandle`, `CustomerHasActiveRentalHandle` |
| `ReturnVehicleUseCase` | `IReturnVehicleOutputPort` | `StandardHandle`, `InvalidInputHandle`, `VehicleNotRentedHandle` |

La fecha actual se obtiene de `TimeProvider` (inyectado), lo que hace los casos de uso deterministas en los tests.

### Persistencia

MongoDB utiliza las siguientes colecciones:

- `Vehicles`: información de los vehículos.
- `Rentals`: información de los alquileres y devoluciones.

Los identificadores de las entidades se almacenan como GUID.

Infraestructura usa sus propios modelos de persistencia (`VehicleDocument`, `RentalDocument`) y un mapper (`PersistenceMapper`) para traducir de/a las entidades de dominio, de modo que el dominio no depende de MongoDB. La forma de los documentos no cambia, así que los datos existentes y el script de seed siguen siendo válidos.

## 4. Reglas de negocio

1. Un cliente no puede tener más de un alquiler activo simultáneamente.
2. Un vehículo no puede tener más de un alquiler activo simultáneamente.
3. La flota no puede incorporar vehículos con más de cinco años de antigüedad.
4. Un vehículo deja de estar disponible cuando tiene un alquiler activo.
5. Al devolver un vehículo se registra la fecha de devolución y vuelve a estar disponible.

## 5. API REST

La API expone los siguientes endpoints:

| Método | Endpoint | Descripción | Respuesta |
|---|---|---|---|
| POST | `/api/Vehicles` | Incorporar vehículo | 201 Created · 400 · 422 |
| GET | `/api/Vehicles/available` | Consultar vehículos disponibles | 200 OK |
| POST | `/api/Rentals` | Alquilar vehículo | 201 Created · 400 · 404 · 409 |
| POST | `/api/Rentals/return/{vehicleId}` | Devolver vehículo | 200 OK · 400 · 409 |

Los endpoints se agrupan por dominio en dos controladores: `VehiclesController` (flota) y `RentalsController` (alquileres). Cada acción recibe por `[FromServices]` solo el caso de uso y el presenter que necesita.

Los errores de negocio se devuelven como `ProblemDetails` (RFC 7807):

| Situación | Código |
|---|---|
| Datos de entrada inválidos (marca vacía, identificador vacío…) | 400 Bad Request |
| Vehículo no encontrado | 404 Not Found |
| Vehículo ya alquilado / cliente con alquiler activo / vehículo sin alquiler activo al devolver | 409 Conflict |
| Vehículo con más de cinco años | 422 Unprocessable Entity |

### 5.1. Incorporar vehículo

`POST /api/Vehicles`

Request:

```json
{
  "brand": "Toyota",
  "model": "Corolla",
  "year": 2024
}
```

Response: `201 Created`

```json
{
  "vehicleId": "a1111111-1111-4111-8111-111111111111"
}
```

### 5.2. Consultar vehículos disponibles

`GET /api/Vehicles/available`

Response:

```json
{
  "vehicles": [
    {
      "id": "a1111111-1111-4111-8111-111111111111",
      "brand": "Toyota",
      "model": "Corolla",
      "year": 2024
    }
  ]
}
```

### 5.3. Alquilar vehículo

`POST /api/Rentals`

Request:

```json
{
  "vehicleId": "a1111111-1111-4111-8111-111111111111",
  "customerId": "b1111111-1111-4111-8111-111111111111"
}
```

Response: `201 Created`

```json
{
  "rentalId": "c1111111-1111-4111-8111-111111111111"
}
```

### 5.4. Devolver vehículo

`POST /api/Rentals/return/{vehicleId}`

Ejemplo:

`POST /api/Rentals/return/a1111111-1111-4111-8111-111111111111`

Response:

```json
{
  "rentalId": "c1111111-1111-4111-8111-111111111111"
}
```

## 6. Ejecución local

### Requisitos

- .NET SDK 9.
- MongoDB 8.

Configurar la conexión en:

`src/GtMotive.Estimate.Microservice.Host/appsettings.Development.json`

```json
{
  "MongoDb": {
    "ConnectionString": "mongodb://localhost:27018",
    "MongoDbDatabaseName": "rentingfleet"
  }
}
```

Iniciar la aplicación desde la raíz de la solución:

```powershell
dotnet run --project .\src\GtMotive.Estimate.Microservice.Host
```

URL de la API:

`http://localhost:56860`

Swagger:

`http://localhost:56860/swagger`

## 7. Ejecución con Docker Compose

La solución incluye Docker Compose para ejecutar la API y MongoDB sin necesidad de instalar estas dependencias localmente.

Desde la raíz del repositorio:

```powershell
docker compose up --build -d
```

Servicios:

| Servicio | Dirección |
|---|---|
| API | http://localhost:56860 |
| Swagger | http://localhost:56860/swagger |
| MongoDB | localhost:27018 |

La base de datos utiliza un volumen persistente denominado `rentingfleet-mongo-data`.

El directorio `docker/mongo-init` contiene el script de inicialización automática de la base de datos, que inserta cinco vehículos de ejemplo cuando MongoDB inicia por primera vez con un volumen vacío.

Para detener los servicios:

```powershell
docker compose down
```

Los datos persisten porque el volumen no se elimina al detener los contenedores.

## 8. Pruebas automatizadas

La solución incluye tres proyectos de pruebas:

| Proyecto | Tipo |
|---|---|
| `GtMotive.Estimate.Microservice.UnitTests` | Pruebas unitarias |
| `GtMotive.Estimate.Microservice.FunctionalTests` | Pruebas funcionales |
| `GtMotive.Estimate.Microservice.InfrastructureTests` | Pruebas de infraestructura |

| Tipo | Qué prueba | Dependencias |
|---|---|---|
| Unitarias | Dominio (value objects, entidades, `RentalFactory`) y casos de uso con sus dependencias simuladas (Moq). | Ninguna |
| Funcionales | Prueba de integración sin el host: ciclo completo alta → alquiler → alquiler duplicado rechazado → devolución, resolviendo casos de uso, presenters y repositorios desde el contenedor real (`CompositionRootTestFixture`) y persistiendo en MongoDB. | MongoDB (Docker) |
| Infraestructura | Solo a nivel de host: recepción de `POST /api/Vehicles` y validación del modelo (400 Bad Request). | Ninguna |

Las pruebas funcionales necesitan MongoDB. Levántalo con Docker antes de ejecutarlas (usan una base de datos propia, `rentingfleet-functionaltests`, para no mezclar datos con la aplicación):

```powershell
docker compose up -d mongodb
```

La conexión se configura en `test/functional/GtMotive.Estimate.Microservice.FunctionalTests/appsettings.json` y puede sobrescribirse con las variables de entorno `MongoDb__ConnectionString` y `MongoDb__MongoDbDatabaseName`.

Ejecutar todas las pruebas desde la raíz:

```powershell
dotnet test .\src\microservice.sln
```

## 9. Configuración y ejecución

La configuración de MongoDB se realiza mediante `appsettings.Development.json` para ejecución local y variables de entorno para Docker Compose.

La API utiliza Swagger para explorar y probar los endpoints REST.

