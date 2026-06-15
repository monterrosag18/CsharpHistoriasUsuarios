# Firmeza

Firmeza es un sistema web para administrar y vender materiales de construccion. El proyecto integra un panel administrativo en Razor Pages, una API REST con autenticacion JWT, una SPA React para clientes, PostgreSQL con migraciones EF Core, importacion/exportacion Excel, recibos PDF y un entorno Docker listo para pruebas.

## Que incluye

- Panel Admin Razor para productos, clientes, ventas, importacion Excel, exportacion y recibos PDF.
- API REST ASP.NET Core para productos, clientes, ventas, autenticacion, perfil e historial.
- Cliente SPA React para registro, login, catalogo, carrito, compras, perfil e historial.
- Identity con roles `Administrador` y `Cliente`.
- JWT para el cliente web.
- PostgreSQL construido mediante migraciones EF Core.
- EPPlus para Excel y QuestPDF para PDF.
- Swagger para probar la API.
- Pruebas xUnit.
- Docker Compose con tests, base de datos, API, Admin y Cliente.

## Estructura

```text
Firmeza.sln
src/
  Firmeza.Domain          Entidades y reglas de negocio
  Firmeza.Infrastructure  EF Core, Identity, migraciones, Excel, PDF y SMTP
  Firmeza.Admin           Panel administrativo Razor Pages
  Firmeza.Api             API REST con JWT, DTOs, AutoMapper y Swagger
  Firmeza.Client          SPA React para clientes
tests/
  Firmeza.Tests           Pruebas unitarias xUnit
docs/
  api-consumo.md          Guia rapida de consumo de API
```

## Credenciales de prueba

Admin Razor:

- URL: `http://localhost:5081`
- Correo: `admin@firmeza.local`
- Password: `Admin123*`

Cliente SPA:

- URL: `http://localhost:5082`
- Correo: `cliente@firmeza.local`
- Password: `Cliente123*`

Tambien puedes crear clientes nuevos desde la pantalla de registro del cliente SPA.

## Arranque recomendado con Docker

Requisitos:

- Docker Desktop

Ejecutar desde la raiz del proyecto:

```bash
docker compose up --build
```

El compose ejecuta primero las pruebas. Si las pruebas fallan, no levanta los servicios principales.

Servicios:

- API Swagger: `http://localhost:5080/swagger/index.html`
- Admin Razor: `http://localhost:5081`
- Cliente React: `http://localhost:5082`
- PostgreSQL: servicio interno `db`

Para detener:

```bash
docker compose down
```

Para reiniciar desde cero y borrar la base local de Docker:

```bash
docker compose down -v
docker compose up --build
```

## Arranque local sin Docker

Requisitos:

- .NET SDK 8
- Node.js 20 o superior
- PostgreSQL 16

Crear una base de datos PostgreSQL disponible con estos datos:

```text
Host=localhost;Port=5432;Database=firmeza;Username=firmeza;Password=firmeza123
```

Restaurar paquetes y compilar:

```bash
dotnet restore
dotnet build
```

Ejecutar API en una terminal:

```powershell
$env:ASPNETCORE_URLS="http://localhost:5080"
dotnet run --project src/Firmeza.Api
```

Ejecutar Admin en otra terminal:

```powershell
$env:ASPNETCORE_URLS="http://localhost:5081"
dotnet run --project src/Firmeza.Admin
```

Ejecutar Cliente React en otra terminal:

```powershell
cd src/Firmeza.Client
$env:VITE_API_URL="http://localhost:5080"
npm install
npm run dev
```

Al iniciar Admin o API, el sistema aplica migraciones EF Core automaticamente y crea roles, usuarios demo y datos iniciales.

## Pruebas

Ejecutar pruebas unitarias:

```bash
dotnet test
```

La prueba incluida valida el calculo de subtotal, IVA y total de una venta.

## Funcionalidades principales

- Dashboard administrativo con metricas de productos, clientes, ventas e ingresos.
- CRUD de productos con validaciones, busqueda y filtros.
- CRUD de clientes con validaciones de correo, documento, telefono y edad.
- Manejo amigable de errores en conversion de edad.
- Registro de ventas con calculo automatico de subtotal, IVA y total.
- Generacion de recibos PDF descargables.
- Exportacion de productos/clientes a Excel y ventas a PDF.
- Importacion masiva desde Excel desnormalizado con log de inconsistencias.
- API REST con DTOs, AutoMapper, Swagger y JWT.
- Cliente SPA con catalogo, carrito, compras, historial y perfil editable.
- Restriccion de acceso: solo administradores pueden entrar al panel Razor.

## Endpoints importantes

| Metodo | Endpoint | Uso |
| --- | --- | --- |
| POST | `/api/auth/register` | Registrar cliente |
| POST | `/api/auth/login` | Login cliente y token JWT |
| GET | `/api/products` | Listar productos |
| GET | `/api/profile` | Consultar perfil del cliente autenticado |
| PUT | `/api/profile` | Actualizar perfil del cliente |
| POST | `/api/sales` | Crear compra y generar recibo |
| GET | `/api/sales/my` | Historial del cliente |
| GET | `/api/sales/{id}/receipt` | Descargar recibo PDF |

## Correo SMTP

El envio de correos esta encapsulado en `IEmailSender`, por lo que se puede cambiar Gmail por un SMTP empresarial sin modificar controladores.

Para Gmail en Docker, definir variables de entorno antes de levantar:

```bash
GMAIL_USER=tu-correo@gmail.com
GMAIL_APP_PASSWORD=tu-app-password
```

Usar una password de aplicacion de Google, no la password personal.

## Diagramas

### Modelo entidad-relacion

```mermaid
erDiagram
    CUSTOMER ||--o{ SALE : realiza
    SALE ||--|{ SALE_DETAIL : contiene
    PRODUCT ||--o{ SALE_DETAIL : vendido_en
    CUSTOMER {
        int Id
        string FullName
        string Document
        string Email
        string Phone
        string Address
        int Age
    }
    PRODUCT {
        int Id
        string Name
        string Category
        string Unit
        decimal Price
        int Stock
        bool IsActive
    }
    SALE {
        int Id
        string Number
        datetime Date
        decimal Subtotal
        decimal Tax
        decimal Total
        string ReceiptPath
    }
    SALE_DETAIL {
        int Id
        int Quantity
        decimal UnitPrice
        decimal LineTotal
    }
```

### Diagrama de clases

```mermaid
classDiagram
    class Product
    class Customer
    class Sale
    class SaleDetail
    class ApplicationDbContext
    class SaleCalculator

    Customer "1" --> "*" Sale
    Sale "1" --> "*" SaleDetail
    Product "1" --> "*" SaleDetail
    SaleCalculator ..> Sale
    ApplicationDbContext ..> Product
    ApplicationDbContext ..> Customer
    ApplicationDbContext ..> Sale
```

## Notas tecnicas

- No se usan scripts SQL manuales para crear la estructura: las migraciones EF Core son la fuente de verdad.
- Los recibos se guardan en `wwwroot/recibos`.
- En Docker, los recibos se comparten entre API y Admin mediante el volumen `firmeza_receipts`.
- En produccion se debe cambiar la clave JWT, usar secretos seguros y configurar HTTPS real.
