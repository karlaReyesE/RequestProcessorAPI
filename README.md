# RequestProcessor API

API REST para gestiÃ³n de solicitudes con procesamiento asÃ­ncrono usando Azure Queue Storage.

## DescripciÃ³n

Permite crear y consultar solicitudes que se almacenan en SQL Server y se envÃ­an automÃ¡ticamente a Azure Queue Storage para procesamiento posterior.

## Requisitos

- .NET 8 SDK
- SQL Server
- Azure Storage Account con Queue Storage

## ConfiguraciÃ³n

### 1. Base de Datos

Ejecuta el script SQL que se encuentra en la carpeta `Database` para crear las tablas y los stored procedures necesarios.

### 2. Azure Queue Storage

Crea una Storage Account en Azure Portal y obtÃ©n la Connection String desde "Access keys".

### 3. Variables de ConfiguraciÃ³n

Crea `appsettings.Development.json` en la carpeta RequestProcessor:

```json
{
  "APISettings": {
    "ConnectionString": "Server=(localdb)\\mssqllocaldb;Database=RequestProcessorDB;Trusted_Connection=True;",
    "AzureConnectionString": "DefaultEndpointsProtocol=https;AccountName=tu-cuenta;AccountKey=tu-key;",
    "AzureQueueName": "request-created-queue"
  }
}
```

## Ejecutar Localmente

```bash
cd RequestProcessor
dotnet run
```

Swagger disponible en: `https://localhost:5001/swagger`

## Endpoints

- **POST** `/api/v1/requests` - Crear solicitud
- **GET** `/api/v1/requests/{id}` - Consultar por ID
- **GET** `/api/v1/requests` - Listar todas

## Modelo Request

- `Id` (Guid): Identificador Ãºnico
- `Name` (string): Nombre de la solicitud
- `Payload` (string): Datos en formato string
- `Status` (int): 0=Pending, 1=Processed, 2=Failed
- `CreatedAt` (DateTime): Fecha de creaciÃ³n UTC

## Validaciones

- Name y Payload obligatorios
- No duplicados (misma combinaciÃ³n de Name y Payload)

## Arquitectura

```
Cliente â†’ Controller â†’ Service â†’ Data â†’ SQL Server + Azure Queue
```


## Servicios de Azure

- **Azure Queue Storage**: Encolamiento automÃ¡tico de solicitudes para procesamiento asÃ­ncrono

## Logging

Ver `LOGGING_GUIDE.md` para detalles del sistema de logs.


## Documentación

En la carpeta docs encontrarás el diagrama de flujo del sistema.
