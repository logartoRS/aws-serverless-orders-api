# AWS Serverless Orders API

[![AWS Lambda](https://img.shields.io/badge/AWS-Lambda-orange)](#)
[![API Gateway](https://img.shields.io/badge/AWS-API_Gateway-blue)](#)
[![DynamoDB](https://img.shields.io/badge/AWS-DynamoDB-4053D6)](#)
[![.NET 8](https://img.shields.io/badge/.NET-8.0-purple)](#)
[![Architecture](https://img.shields.io/badge/Architecture-Serverless-success)](#)

API serverless construida con **API Gateway + AWS Lambda + DynamoDB**, diseñada con una estructura básica por capas para simular un backend real listo para evolucionar.

---

## 1. Objetivo

Este proyecto expone una API REST para gestionar órdenes usando servicios administrados de AWS, con foco en:

- arquitectura serverless
- separación de responsabilidades
- validaciones de entrada
- observabilidad con logs
- diseño entendible para portafolio técnico

---

## 2. Arquitectura

![Arquitectura](docs/architecture.drawio)

### Flujo principal

1. El cliente invoca la API vía **HTTP API Gateway**.
2. API Gateway redirige la solicitud a **OrdersApiLambda**.
3. La Lambda enruta según método y path.
4. El `OrderService` aplica validaciones.
5. El `OrderRepository` persiste o consulta datos en **DynamoDB**.
6. Los logs quedan registrados en **CloudWatch Logs**.

### Diagrama lógico

```text
Cliente / Postman / Frontend
            |
            v
      API Gateway
       (HTTP API)
            |
            v
    OrdersApiLambda
            |
     +------+------+
     |             |
     v             v
OrderService   CloudWatch Logs
     |
     v
OrderRepository
     |
     v
   DynamoDB
  (OrdersTable)
```

Diagrama editable: `docs/architecture.drawio`

---

## 3. Stack tecnológico

- **.NET 8**
- **AWS Lambda**
- **Amazon API Gateway (HTTP API)**
- **Amazon DynamoDB**
- **Amazon CloudWatch Logs**

---

## 4. Endpoints

| Método | Ruta | Descripción |
|---|---|---|
| POST | `/orders` | Crea una orden |
| GET | `/orders` | Lista todas las órdenes |
| GET | `/orders/{id}` | Obtiene una orden por ID |
| DELETE | `/orders/{id}` | Elimina una orden por ID |

---

## 5. Estructura del proyecto

```text
aws-serverless-orders-api/
├── src/
│   └── OrdersApiLambda/
│       ├── DTOs/
│       │   └── CreateOrderRequest.cs
│       ├── Entities/
│       │   └── Order.cs
│       ├── Repositories/
│       │   └── OrderRepository.cs
│       ├── Services/
│       │   └── OrderService.cs
│       ├── Function.cs
│       ├── OrdersApiLambda.csproj
│       └── aws-lambda-tools-defaults.json
├── docs/
│   ├── architecture.drawio
│   ├── architecture.png
│   └── screenshots/
├── postman/
│   └── OrdersApi.postman_collection.json
├── README.md
└── .gitignore
```

---

## 6. Diseño por capas

### Function
Capa de entrada. Recibe el evento HTTP, resuelve el método y delega al servicio.

### DTOs
Modelos de entrada y salida para la API. Evitan mezclar directamente el request con la entidad de persistencia.

### Entities
Modelos de dominio/persistencia.

### Services
Contienen validaciones y reglas de negocio.

### Repositories
Encapsulan el acceso a DynamoDB.

---

## 7. Configuración en AWS

### 7.1 DynamoDB

Crear una tabla con:

- **Table name:** `OrdersTable`
- **Partition key:** `Id` (String)

### 7.2 Lambda

Crear o desplegar la función:

- **Function name:** `OrdersApiLambda`
- **Runtime:** `.NET 8`

### 7.3 Variable de entorno

Agregar en Lambda:

```text
TABLE_NAME=OrdersTable
```

### 7.4 Permisos IAM

El role de la Lambda debe tener permisos para:

- `dynamodb:PutItem`
- `dynamodb:GetItem`
- `dynamodb:Scan`
- `dynamodb:DeleteItem`

Idealmente solo sobre la tabla `OrdersTable`.

### 7.5 API Gateway

Configurar un **HTTP API** y asociar las rutas a la Lambda:

- `POST /orders`
- `GET /orders`
- `GET /orders/{id}`
- `DELETE /orders/{id}`

---

## 8. Requisitos locales

- .NET 8 SDK
- AWS CLI configurado
- Amazon Lambda Tools
- Cuenta AWS con permisos para Lambda, API Gateway, IAM y DynamoDB

---

## 9. Comandos de instalación y despliegue

### 9.1 Instalar herramientas

```bash
dotnet tool install -g Amazon.Lambda.Tools
aws configure
aws sts get-caller-identity
```

### 9.2 Restaurar y compilar

```bash
cd src/OrdersApiLambda
dotnet clean
dotnet restore
dotnet build -c Release
```

### 9.3 Desplegar Lambda

```bash
dotnet lambda deploy-function OrdersApiLambda --function-runtime dotnet8
```

---

## 10. Ejemplos de uso

### Crear orden

**POST** `/orders`

```json
{
  "cliente": "Brayan",
  "monto": 100.5
}
```

Respuesta esperada:

```json
{
  "id": "GUID",
  "cliente": "Brayan",
  "monto": 100.5,
  "fecha": "2026-03-29T03:38:20.4928543Z"
}
```

### Listar órdenes

**GET** `/orders`

### Obtener por ID

**GET** `/orders/{id}`

### Eliminar

**DELETE** `/orders/{id}`

---

## 11. Logs y observabilidad

La Lambda registra:

- `RequestId`
- método HTTP
- path solicitado
- creación de orden
- cantidad de registros leídos
- errores de ejecución

Esto facilita:
- troubleshooting
- trazabilidad
- validación del flujo en CloudWatch

---

## 12. Decisiones de arquitectura

### ¿Por qué API Gateway?
Permite exponer una API HTTP administrada sin gestionar servidores.

### ¿Por qué Lambda?
Es ideal para cargas intermitentes, bajo costo inicial y arquitectura orientada a eventos.

### ¿Por qué DynamoDB?
Permite almacenamiento NoSQL administrado, escalable y bien integrado con Lambda.

### ¿Por qué separar en capas?
Para que la Lambda no concentre toda la responsabilidad y sea más fácil de mantener y evolucionar.

---

## 13. Limitaciones actuales

- `GET /orders` usa `Scan`, lo cual no es óptimo en producción.
- No hay autenticación.
- No hay CORS configurado.
- No hay tests automatizados.
- No hay infraestructura como código todavía.

---

## 14. Mejoras futuras

- reemplazar `Scan` por patrones de acceso más eficientes
- agregar CORS
- agregar autenticación con Cognito o JWT authorizer
- agregar OpenAPI / Swagger
- migrar despliegue a AWS SAM o Terraform
- agregar métricas y alarmas en CloudWatch
- agregar tests unitarios y de integración
- agregar validación más robusta y manejo consistente de errores

---

## 15. Capturas sugeridas para el repositorio

Guardar en `docs/screenshots/`:

- Lambda configurada
- API Gateway con rutas
- tabla DynamoDB
- llamada exitosa en Postman
- logs en CloudWatch

Y luego referenciarlas aquí:

```md
## Evidencias

### POST exitoso
![POST Orders](docs/screenshots/post-orders.png)

### GET by Id
![GET Order](docs/screenshots/get-order-by-id.png)

### CloudWatch Logs
![CloudWatch Logs](docs/screenshots/cloudwatch-logs.png)
```

---

## 16. Resumen profesional para CV

> Diseñé e implementé una API serverless para gestión de órdenes usando AWS API Gateway, AWS Lambda y Amazon DynamoDB. La solución incluyó estructura por capas, validaciones, logging para trazabilidad y despliegue en AWS con integración HTTP real.
