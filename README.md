# exchange-rate-comparison-br

Este servicio se encarga de comparar ofertas en tasa de cambio.

## Author
* **Jomer Sanchez Sanchez**

### Tecnologías

- **.NET 8**: Plataforma de desarrollo para la creación de aplicaciones modernas con C# y el Framework de .NET.
- **Visual Studio**: Entorno integrado de desarrollo para la creación de aplicaciones en .NET.
- **Postman**: Plataforma para probar la llamada a nuestro servicio.
- **XUnit**: Tecnología para hacer pruebas unitarias en aplicaciones .NET usando C#.
- **Docker**: Es una plataforma que permite crear, ejecutar, probar e implementar aplicaciones mediante el empaquetamiento del software en contenedores.

## Requisitos para el Despliegue en Entorno de Desarrollo

Para desplegar la aplicación en un entorno de desarrollo, asegúrate de cumplir con los siguientes requisitos tecnológicos:

### Tecnologías Necesarias

- **Docker**: Docker para crear y gestionar contenedores, lo que permite la ejecucion del software mediante esos contenedores.
    - **Versión recomendada**: Docker Desktop ultima version.
    - **Nota**: Docker debe estar instalado y en ejecución en tu sistema antes de iniciar el despliegue.
- **Postman**: Necesaria para realizar el llamado a nuestro MicroServicio.

### Comandos de Ejecución

> Comando para crear la imagen del micro: `docker build -t exchange-rate-comparison:latest .`

> Comando para el contenedor: `docker-compose up`

### Instrucciones de Configuración para Windows
- **SDK .NET 8**: Se debe tener instalado SDK completo incluyendo el runtime, de .NET 8 en el sistema.
- **Descarga**: [SDK 8](https://dotnet.microsoft.com/en-us/download/dotnet/8.0).
- **Instalación**: Sigue las instrucciones de instalación del SDK 8 en tu sistema.

## 🌱 Variables de Entorno

Este microservico utiliza varias variables de entorno para su configuración. A continuación se detallan las principales variables y su propósito.

| Variable de Entorno                  | Descripción                                                    |
| -------------------------------------|----------------------------------------------------------------|
| `sampleApiURL`                       | URL del servidor de las APIs sampleadas                        |
| `api1URL`                            | URL para probar api externa real                               |
| `api2URL`                            | URL para probar api externa real                               |
| `api3URL`                            | URL para probar api externa real                               |

## Endpoints

Endpoint ...
> Método: POST
> URL corriendo con IIS Express:
```
http://localhost:44323/api/remittance/compare
```

> Request:

> BODY:
```JSON
{
  "fromCurrency": "USD",
  "toCurrency": "DOP",
  "amount": 100
}
```

>Response:
```JSON
{
    "bestProvider": "API3",
    "bestRate": 59.51,
    "totalAmount": 5951.00,
    "apiRates": [
        {
            "api": "API1",
            "rate": 59.31
        },
        {
            "api": "API2",
            "rate": 58.13
        },
        {
            "api": "API3",
            "rate": 59.51
        }
    ]
}
```

En caso de que haya algun campo nulo del body que es requerido para la operación, como por ejemplo el campo toCurrency del body, el servicio retornara el siguiente mensaje y codigo de respuesta

> Método: POST

> URL corriendo con IIS Express:
```
http://localhost:44323/api/remittance/compare
```

> Request:

> BODY:
```JSON
{
  "fromCurrency": "USD",
  "toCurrency": null,
  "amount": 100
}
```

>Response:
```JSON
{
    "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
    "title": "One or more validation errors occurred.",
    "status": 400,
    "errors": {
        "ToCurrency": [
            "The ToCurrency field is required."
        ]
    },
    "traceId": "00-5e7dd3b82ca3a0681c65070db3f49dc7-209c7813209c3c52-00"
}
```

En caso de que el campo amount no sea un numero validoel servicio retornara el siguiente mensaje y codigo de respuesta

> Método: POST
> URL corriendo con IIS Express:
```
http://localhost:44323/api/remittance/compare
```

> Request:
> BODY:
```JSON
{
  "fromCurrency": "USD",
  "toCurrency": "DOP",
  "amount": "trd"
}
```

>Response:
```JSON
{
    "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
    "title": "One or more validation errors occurred.",
    "status": 400,
    "errors": {
        "request": [
            "The request field is required."
        ],
        "$.amount": [
            "The JSON value could not be converted to System.Decimal. Path: $.amount | LineNumber: 3 | BytePositionInLine: 17."
        ]
    },
    "traceId": "00-6d18288bfd0f6ea12f411cfe5ba08c80-5e40948af03dbcbf-00"
}
```

## Endpoint Documentación

> URL Swagger
> URL corriendo con IIS Express:
```
https://localhost:44323/swagger/index.html
```

## Guías Relacionadas

### Validación
- [FluentValidation.DependencyInjectionExtensions (11.1.0)](https://www.nuget.org/packages/FluentValidation.DependencyInjectionExtensions/11.1.0)
- [Documentación: FluentValidation Official Docs](https://docs.fluentvalidation.net/en/latest/)

### Logging
- [Microsoft.Extensions.Logging (8.0.3)](https://www.nuget.org/packages/Microsoft.Extensions.Logging.Abstractions/8.0.3)
- [Documentación: Microsoft.Extensions.Logging Documentation](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.logging?view=net-8.0-pp)

### OpenAPI
- [Microsoft.AspNetCore.OpenApi (8.0.13)](https://www.nuget.org/packages/Microsoft.AspNetCore.OpenApi/8.0.13)
- [Documentación: ASP.NET Core OpenAPI Support](https://learn.microsoft.com/en-us/aspnet/core/tutorials/getting-started-with-openapi)

### Otros
- [Swashbuckle.AspNetCore (6.6.2)](https://www.nuget.org/packages/Swashbuckle.AspNetCore/6.6.2)
- [Documentación: Swashbuckle.AspNetCore GitHub](https://github.com/domaindrivendev/Swashbuckle.AspNetCore)