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
- xUnit, Moq y FluentAssertions

## 3. Arquitectura

La solución utiliza una arquitectura basada en separación de responsabilidades, casos de uso y puertos y adaptadores. El principio central es que **el dominio controla las reglas de negocio**: la API y el Application Core orquestan, e Infraestructura acciona.

### Estructura de proyectos

| Proyecto | Responsabilidad |
|---|---|
| `GtMotive.Estimate.Microservice.Domain` | Entidades, value objects, factories y reglas de negocio. |
| `GtMotive.Estimate.Microservice.ApplicationCore` | Casos de uso y puertos de salida. Orquesta, no decide reglas de negocio. |
| `GtMotive.Estimate.Microservice.Infrastructure` | Persistencia en MongoDB: documentos, mappers y repositorios. |
| `GtMotive.Estimate.Microservice.Api` | Controladores REST y presenters (implementan los puertos de salida). |
| `GtMotive.Estimate.Microservice.Host` | Configuración, inyección de dependencias y arranque. |

### Flujo de una petición

```
Controller ──► Caso de uso ──► Dominio (entidades / value objects / factory)
                   │                      │
                   │                      └─► Result (éxito o DomainError)
                   ▼
            Puerto de salida ──► Presenter ──► Respuesta HTTP
                   │
            Repositorio (puerto) ──► Implementación MongoDB
```

### Casos de uso

- `AddVehicleUseCase`
- `GetAvailableVehiclesUseCase`
- `RentVehicleUseCase`
- `ReturnVehicleUseCase`

### Modelo de dominio

- **Value objects** (`Domain/ValueObjects`): `VehicleId`, `CustomerId`, `RentalId`, `VehicleBrand`, `VehicleModel` y `ManufactureYear`. Se crean con `Create(...)`, que valida y devuelve un `Result`. No pueden existir en estado inválido y se comparan por valor.
- **Entidades ricas** (`Domain/Entities`): constructores privados y sin setters públicos. El comportamiento vive en la entidad:
  - `Vehicle.Register(...)` aplica la regla de antigüedad máxima (5 años) y rechaza años futuros.
  - `Vehicle.IsAvailable(...)` decide si el vehículo está libre.
  - `Rental.Return(...)` cierra el alquiler y valida que no esté ya devuelto ni que la fecha sea anterior al inicio.
  - `Restore(...)` reconstruye entidades desde persistencia sin volver a aplicar las reglas de alta.
- **Factory** (`Domain/Factories/RentalFactory`): crea el alquiler, genera su identificador y aplica las reglas que implican a más de un agregado (vehículo ya alquilado, cliente con alquiler activo).
- **Errores de negocio como valores** (`Domain/Common/Result`, `Domain/Errors`): el dominio devuelve un `Result` con un `DomainError` en lugar de lanzar excepciones.

### Puertos de salida

Cada caso de uso tiene su propio puerto de salida, con un método por cada resultado de negocio. Lo implementa su presenter en la capa API:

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

Infraestructura usa sus propios modelos de persistencia (`VehicleDocument`, `RentalDocument`) y un mapper (`PersistenceMapper`) para traducir de/a las entidades de dominio, de modo que **el dominio no depende de MongoDB**. La forma de los documentos se mantiene, así que los datos existentes y el script de seed siguen siendo válidos.

## 4. Reglas de negocio

1. Un cliente no puede tener más de un alquiler activo simultáneamente.
2. Un vehículo no puede tener más de un alquiler activo simultáneamente.
3. La flota no puede incorporar vehículos con más de cinco años de antigüedad.
4. Un vehículo deja de estar disponible cuando tiene un alquiler activo.
5. Al devolver un vehículo se registra la fecha de devolución y vuelve a estar disponible.

Todas estas reglas se aplican en la capa de dominio.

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

Response: `200 OK`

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

Ejemplo de error (vehículo ya alquilado): `409 Conflict`

```json
{
  "title": "Conflict",
  "status": 409,
  "detail": "The vehicle is already rented."
}
```

### 5.4. Devolver vehículo

`POST /api/Rentals/return/{vehicleId}`

Ejemplo:

`POST /api/Rentals/return/a1111111-1111-4111-8111-111111111111`

Response: `200 OK`

```json
{
  "rentalId": "c1111111-1111-4111-8111-111111111111"
}
```

## 6. Ejecución local

### Requisitos

- .NET SDK 9.
- MongoDB 8 (puede levantarse con Docker: `docker compose up -d mongodb`).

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

La solución incluye tres proyectos de pruebas, uno por cada tipo pedido:

| Proyecto | Tipo | Qué prueba | Dependencias |
|---|---|---|---|
| `GtMotive.Estimate.Microservice.UnitTests` | Unitarias | Dominio (value objects, entidades, `RentalFactory`) y casos de uso con sus dependencias simuladas (Moq). Se verifica que cada resultado de negocio llega a su puerto de salida. | Ninguna |
| `GtMotive.Estimate.Microservice.FunctionalTests` | Funcionales | Prueba de integración sin el host: ciclo completo alta → alquiler → alquiler duplicado rechazado → devolución. Resuelve casos de uso, presenters y repositorios desde el contenedor real (`CompositionRootTestFixture`) y persiste en MongoDB. | MongoDB (Docker) |
| `GtMotive.Estimate.Microservice.InfrastructureTests` | Infraestructura | Solo a nivel de host: recepción de `POST /api/Vehicles` y validación del modelo (400 Bad Request). | Ninguna |

Las pruebas funcionales necesitan MongoDB. Levántalo con Docker antes de ejecutarlas. Usan una base de datos propia, `rentingfleet-functionaltests`, para no mezclar datos con la aplicación:

```powershell
docker compose up -d mongodb
```

La conexión se configura en `test/functional/GtMotive.Estimate.Microservice.FunctionalTests/appsettings.json` y puede sobrescribirse con las variables de entorno `MongoDb__ConnectionString` y `MongoDb__MongoDbDatabaseName`.

Ejecutar todas las pruebas desde la raíz:

```powershell
dotnet test .\src\microservice.sln
```

Última ejecución de validación:

- Total: 34 pruebas.
- Correctas: 34.
- Fallidas: 0.
- Omitidas: 0.

## 9. Configuración y ejecución

La configuración de MongoDB se realiza mediante `appsettings.Development.json` para ejecución local y variables de entorno para Docker Compose.

La API utiliza Swagger para explorar y probar los endpoints REST.

## 10. Cambios tras la revisión técnica

Resumen de las correcciones aplicadas a partir de la revisión del código:

| # | Observación | Cambio aplicado |
|---|---|---|
| 1 | Había 4 controladores, uno por caso de uso. | Agrupados por dominio en `VehiclesController` y `RentalsController`. Se eliminan `AvailableVehiclesController` y `ReturnsController`. |
| 2.1 | Solo se implementaba `StandardHandle`; los casos de negocio se resolvían lanzando excepciones. | Un puerto de salida por caso de uso, con un método por resultado de negocio (`VehicleAlreadyRentedHandle`, `CustomerHasActiveRentalHandle`, `VehicleNotEligibleHandle`, etc.). El dominio devuelve `Result` y los presenters traducen cada resultado a HTTP. |
| 2.2 | El identificador del alquiler se generaba en Application Core. | `RentalFactory` en el dominio crea el alquiler y genera su identificador. |
| 3.1 | Entidades anémicas que actuaban como DTO de infraestructura. | Entidades ricas sin setters públicos y con comportamiento propio. Infraestructura usa documentos y un mapper propios. Se elimina `RentalPolicy`. |
| 3.2 | Falta de value objects. | Nuevos value objects que validan al crearse: `VehicleId`, `CustomerId`, `RentalId`, `VehicleBrand`, `VehicleModel`, `ManufactureYear`. |

Otros cambios:

- **Prueba funcional**: ahora es una integración real sin el host, usando `CompositionRootTestFixture` y MongoDB, en lugar de repositorios en memoria.
- **Nuevos tests de dominio**: value objects, `Vehicle`, `Rental` y `RentalFactory`.
- **Correcciones de comportamiento**:
  - Alquilar un vehículo inexistente ahora devuelve 404; antes se aceptaba.
  - Devolver un vehículo sin alquiler activo ahora devuelve 409; antes producía un error 500.
- **Cambios en el contrato de la API**:

| Antes | Ahora |
|---|---|
| `GET /api/AvailableVehicles` | `GET /api/Vehicles/available` |
| `POST /api/Returns/{vehicleId}` | `POST /api/Rentals/return/{vehicleId}` |
| `POST /api/Vehicles` → 204 No Content | `POST /api/Vehicles` → 201 Created con `vehicleId` |
| `POST /api/Rentals` → 200 OK | `POST /api/Rentals` → 201 Created |
