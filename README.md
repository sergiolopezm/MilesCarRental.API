# **ESTRUCTURA DE SOFTWARE**

# **SERVICIO MILES CAR RENTAL API**

|  |  |
| --- | --- |
| **CAPA** | BACKEND |
| **PLATAFORMA** | SERVER – WINDOWS |
| **TIPO** | .NET 8.0 |

## 1. DESCRIPCIÓN GENERAL

El servicio Miles Car Rental API proporciona una interfaz REST para el sistema de alquiler de vehículos Miles Car Rental. Permite la gestión de reservas de vehículos, búsqueda de ubicaciones geográficas, autenticación de usuarios y manejo de inventario de vehículos distribuido por localidades en Bogotá, Colombia.

La API está diseñada siguiendo principios RESTful y utiliza Entity Framework Core para la comunicación con la base de datos SQL Server. Incluye funcionalidades avanzadas como:

- **Búsqueda geográfica inteligente**: Integración con APIs externas (IDECA, Nominatim) para geocodificación y búsqueda de ubicaciones
- **Sistema de cache híbrido**: Optimización de consultas a APIs externas con cache inteligente
- **Arquitectura CQRS**: Separación de comandos y consultas usando MediatR
- **Autenticación JWT**: Sistema de tokens seguros para autenticación de usuarios
- **Logging estructurado**: Registro detallado de actividades usando Serilog
- **Background Jobs**: Procesamiento asíncrono para limpieza de cache y precarga de datos

## 2. REQUISITOS PREVIOS

### 2.1. Estructura de Base de Datos

Para el funcionamiento correcto del sistema, es necesario ejecutar el script de base de datos `MilesCarRental_DB.sql` que crea las siguientes estructuras principales:

#### 2.1.1. Esquema de Autenticación (auth)
```sql
-- Tabla de roles de usuario
CREATE TABLE auth.Roles (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL UNIQUE,
    Descripcion NVARCHAR(200) NULL,
    Activo BIT NOT NULL DEFAULT 1,
    FechaCreacion DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    FechaModificacion DATETIME2 NULL
);

-- Tabla de usuarios del sistema
CREATE TABLE auth.Usuarios (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Email NVARCHAR(200) NOT NULL UNIQUE,
    EmailConfirmado BIT NOT NULL DEFAULT 0,
    Nombre NVARCHAR(100) NULL,
    Apellido NVARCHAR(100) NULL,
    HashPassword NVARCHAR(256) NOT NULL,
    Salt NVARCHAR(128) NULL,
    RolId INT NOT NULL,
    Activo BIT NOT NULL DEFAULT 1,
    FechaCreacion DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    FechaModificacion DATETIME2 NULL,
    CONSTRAINT FK_Usuarios_Roles FOREIGN KEY (RolId) REFERENCES auth.Roles(Id)
);

-- Tabla de tokens activos
CREATE TABLE auth.Tokens (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    UsuarioId UNIQUEIDENTIFIER NOT NULL,
    Token NVARCHAR(1000) NOT NULL,
    Ip NVARCHAR(45) NULL,
    UserAgent NVARCHAR(200) NULL,
    FechaCreacion DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    FechaExpiracion DATETIME2 NOT NULL,
    Revocado BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Tokens_Usuarios FOREIGN KEY (UsuarioId) REFERENCES auth.Usuarios(Id)
);

-- Tabla de registro de actividades
CREATE TABLE auth.Logs (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    Fecha DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Nivel NVARCHAR(30) NOT NULL,
    UsuarioId UNIQUEIDENTIFIER NULL,
    Ip NVARCHAR(45) NULL,
    Accion NVARCHAR(200) NULL,
    Detalle NVARCHAR(MAX) NULL,
    CONSTRAINT FK_Logs_Usuarios FOREIGN KEY (UsuarioId) REFERENCES auth.Usuarios(Id)
);
```

#### 2.1.2. Esquema Geográfico (geo)
```sql
-- Tabla de países
CREATE TABLE geo.Pais (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CodigoIso2 CHAR(2) NOT NULL UNIQUE,
    Nombre NVARCHAR(100) NOT NULL
);

-- Tabla de ciudades
CREATE TABLE geo.Ciudad (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PaisId INT NOT NULL,
    Nombre NVARCHAR(150) NOT NULL,
    Codigo NVARCHAR(50) NULL,
    Centro geography NULL,
    CONSTRAINT FK_Ciudad_Pais FOREIGN KEY (PaisId) REFERENCES geo.Pais(Id)
);

-- Tabla de localidades (distritos de Bogotá)
CREATE TABLE geo.Localidad (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CiudadId INT NOT NULL,
    Codigo NVARCHAR(50) NULL,
    Nombre NVARCHAR(150) NOT NULL,
    Geom geography NULL,
    CacheEntityId INT NULL,
    Activo BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NULL,
    CONSTRAINT FK_Localidad_Ciudad FOREIGN KEY (CiudadId) REFERENCES geo.Ciudad(Id)
);

-- Tabla de barrios
CREATE TABLE geo.Barrio (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    LocalidadId INT NOT NULL,
    Codigo NVARCHAR(50) NULL,
    Nombre NVARCHAR(150) NOT NULL,
    Geom geography NULL,
    CacheEntityId INT NULL,
    Activo BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NULL,
    CONSTRAINT FK_Barrio_Localidad FOREIGN KEY (LocalidadId) REFERENCES geo.Localidad(Id)
);

-- Tabla de puntos de recogida/devolución
CREATE TABLE geo.Point (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CiudadId INT NOT NULL,
    LocalidadId INT NULL,
    BarrioId INT NULL,
    PointTypeId TINYINT NOT NULL,
    Nombre NVARCHAR(150) NOT NULL,
    Address NVARCHAR(200) NULL,
    Location geography NOT NULL,
    MarketCode NVARCHAR(50) NULL,
    MarketId INT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NULL
);
```

#### 2.1.3. Esquema de Alquiler (rental)
```sql
-- Tabla de categorías de vehículos
CREATE TABLE rental.VehicleCategory (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Code NVARCHAR(20) NOT NULL UNIQUE,
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(300) NULL,
    Seats TINYINT NULL,
    Doors TINYINT NULL,
    Transmission NVARCHAR(20) NULL,
    AirConditioning BIT NULL,
    ImageUrl NVARCHAR(500) NULL
);

-- Tabla de sucursales
CREATE TABLE rental.Branch (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CiudadId INT NOT NULL,
    LocalidadId INT NULL,
    Nombre NVARCHAR(150) NOT NULL,
    Location geography NULL,
    IsActive BIT NOT NULL DEFAULT 1
);

-- Tabla de inventario por sucursal
CREATE TABLE rental.FleetStock (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BranchId INT NOT NULL,
    CategoryId INT NOT NULL,
    Quantity INT NOT NULL,
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_FleetStock_Branch FOREIGN KEY (BranchId) REFERENCES rental.Branch(Id),
    CONSTRAINT FK_FleetStock_Category FOREIGN KEY (CategoryId) REFERENCES rental.VehicleCategory(Id),
    UNIQUE(BranchId, CategoryId)
);

-- Tabla de cotizaciones
CREATE TABLE rental.Quote (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    UsuarioId UNIQUEIDENTIFIER NULL,
    PickupPointId INT NOT NULL,
    DropoffPointId INT NOT NULL,
    CategoryId INT NOT NULL,
    PickupAt DATETIME2 NOT NULL,
    DropoffAt DATETIME2 NOT NULL,
    Days AS (DATEDIFF(DAY, PickupAt, DropoffAt)) PERSISTED,
    BasePrice DECIMAL(18,2) NOT NULL,
    Taxes DECIMAL(18,2) NOT NULL,
    OneWayFee DECIMAL(18,2) NOT NULL DEFAULT 0,
    Total DECIMAL(18,2) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Source NVARCHAR(30) NULL
);
```

#### 2.1.4. Esquema de Cache (cache)
```sql
-- Tabla de configuración de endpoints externos
CREATE TABLE cache.ApiEndpoint (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL UNIQUE,
    BaseUrl NVARCHAR(500) NOT NULL,
    RateLimitMs INT NOT NULL DEFAULT 1500,
    MaxRetries TINYINT NOT NULL DEFAULT 3,
    TimeoutSeconds INT NOT NULL DEFAULT 30,
    IsEnabled BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

-- Tabla de cache de geocodificación
CREATE TABLE cache.GeocodingCache (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    Query NVARCHAR(400) NOT NULL,
    Provider NVARCHAR(50) NOT NULL DEFAULT 'nominatim',
    QueryHash AS HASHBYTES('SHA2_256', CONCAT(Query, '|', Provider)) PERSISTED,
    Lat FLOAT NOT NULL,
    Lon FLOAT NOT NULL,
    DisplayName NVARCHAR(400) NULL,
    AddressComponents NVARCHAR(MAX) NULL,
    BoundingBox NVARCHAR(200) NULL,
    RawJson NVARCHAR(MAX) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    LastUsed DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    HitCount INT NOT NULL DEFAULT 1,
    ExpiresAt DATETIME2 NULL,
    UNIQUE(QueryHash)
);
```

### 2.2. Configuración del Sistema

#### 2.2.1. Archivo appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=SERVER;Initial Catalog=MilesCarRental_DB;Integrated Security=True;Trust Server Certificate=True;"
  },
  "JwtSettings": {
    "Key": "clave-secreta-de-al-menos-32-caracteres",
    "Issuer": "MilesCarRental.API",
    "Audience": "MilesCarRental.Client",
    "TiempoExpiracionMinutos": 30
  },
  "Cors": {
    "AllowedOrigins": [
      "http://localhost:4200",
      "https://localhost:4200",
      "http://localhost:5077",
      "https://localhost:5077"
    ]
  }
}
```

### 2.3. Datos Iniciales

Es necesario insertar los siguientes registros iniciales:

```sql
-- Insertar roles iniciales
INSERT INTO auth.Roles (Nombre, Descripcion) VALUES 
('Administrador', 'Control total del sistema'),
('Cliente', 'Usuario cliente para reservas'),
('Empleado', 'Empleado de sucursal');

-- Insertar país y ciudad base
INSERT INTO geo.Pais (CodigoIso2, Nombre) VALUES ('CO', 'Colombia');
DECLARE @PaisId INT = SCOPE_IDENTITY();
INSERT INTO geo.Ciudad (PaisId, Nombre, Codigo) VALUES (@PaisId, 'Bogotá', 'BOG');

-- Insertar localidades de Bogotá (se ejecuta desde el script completo)
-- Insertar categorías de vehículos básicas
INSERT INTO rental.VehicleCategory (Code, Name, Description, Seats, Doors, Transmission, AirConditioning) VALUES 
('ECON', 'Económico', 'Vehículo compacto ideal para ciudad', 5, 4, 'Manual', 0),
('COMP', 'Compacto', 'Vehículo cómodo para ciudad y carretera', 5, 4, 'Automático', 1),
('SUV', 'SUV', 'Vehículo amplio para familias y equipaje', 7, 5, 'Automático', 1);
```

## 3. MÉTODOS

### 3.1. Autenticación

#### 3.1.1. Login

Autentica un usuario en el sistema mediante email y contraseña, devolviendo un token JWT.

**Acceso:** `api/Auth/login`  
**Formato:** JSON  
**Servicio:** REST / POST  
**Autenticación:** No requerida

##### 3.1.1.1. Parámetros de Entrada

| **Nombre** | **Descripción** | **Tipo** | **Requerido** |
|------------|-----------------|----------|---------------|
| email | Correo electrónico del usuario | String | Sí |
| password | Contraseña del usuario | String | Sí |

**Ejemplo de entrada:**
```json
{
  "email": "usuario@milescarrental.com",
  "password": "MiPassword123"
}
```

##### 3.1.1.2. Parámetros de Salida

| **Nombre** | **Descripción** | **Tipo** |
|------------|-----------------|-----------|
| token | Objeto con información del token JWT | Object |
| token.value | Token JWT para autenticación | String |
| token.expires | Fecha de expiración del token | DateTime |
| usuario | Objeto con datos del usuario autenticado | Object |
| usuario.id | Identificador único del usuario | GUID |
| usuario.email | Correo electrónico del usuario | String |
| usuario.nombre | Nombre del usuario | String |
| usuario.apellido | Apellido del usuario | String |
| usuario.rol | Nombre del rol del usuario | String |
| usuario.activo | Estado de activación del usuario | Boolean |

**Ejemplo de salida:**
```json
{
  "token": {
    "value": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "expires": "2025-09-22T14:30:00Z"
  },
  "usuario": {
    "id": "12345678-1234-1234-1234-123456789012",
    "email": "usuario@milescarrental.com",
    "nombre": "Juan",
    "apellido": "Pérez",
    "rol": "Cliente",
    "activo": true
  }
}
```

### 3.2. Gestión de Áreas Geográficas

#### 3.2.1. Obtener Localidades

Obtiene la lista de localidades (distritos) de Bogotá con filtrado opcional por texto.

**Acceso:** `api/Areas/localidades`  
**Formato:** JSON  
**Servicio:** REST / GET  
**Autenticación:** No requerida

##### 3.2.1.1. Parámetros de Consulta

| **Nombre** | **Descripción** | **Tipo** | **Requerido** | **Valor Predeterminado** |
|------------|-----------------|----------|---------------|--------------------------|
| query | Texto para filtrar localidades | String | No | null |

##### 3.2.1.2. Parámetros de Salida

| **Nombre** | **Descripción** | **Tipo** |
|------------|-----------------|-----------|
| [].id | Identificador único de la localidad | Integer |
| [].codigo | Código oficial de la localidad | String |
| [].nombre | Nombre de la localidad | String |
| [].ciudadId | ID de la ciudad (Bogotá) | Integer |
| [].ciudadNombre | Nombre de la ciudad | String |

**Ejemplo de salida:**
```json
[
  {
    "id": 16,
    "codigo": "07",
    "nombre": "BOSA",
    "ciudadId": 2,
    "ciudadNombre": "Bogotá"
  },
  {
    "id": 19,
    "codigo": "10",
    "nombre": "ENGATIVA",
    "ciudadId": 2,
    "ciudadNombre": "Bogotá"
  }
]
```

#### 3.2.2. Obtener Barrios

Obtiene la lista de barrios con filtrado opcional por texto y/o localidad.

**Acceso:** `api/Areas/barrios`  
**Formato:** JSON  
**Servicio:** REST / GET  
**Autenticación:** No requerida

##### 3.2.2.1. Parámetros de Consulta

| **Nombre** | **Descripción** | **Tipo** | **Requerido** | **Valor Predeterminado** |
|------------|-----------------|----------|---------------|--------------------------|
| query | Texto para filtrar barrios | String | No | null |
| localidadId | ID de la localidad para filtrar | Integer | No | null |

##### 3.2.2.2. Parámetros de Salida

| **Nombre** | **Descripción** | **Tipo** |
|------------|-----------------|-----------|
| [].id | Identificador único del barrio | Integer |
| [].codigo | Código oficial del barrio | String |
| [].nombre | Nombre del barrio | String |
| [].localidadId | ID de la localidad padre | Integer |
| [].localidadNombre | Nombre de la localidad | String |

**Ejemplo de salida:**
```json
[
  {
    "id": 45,
    "codigo": "BOS001",
    "nombre": "PORTAL DEL TUNAL",
    "localidadId": 16,
    "localidadNombre": "BOSA"
  },
  {
    "id": 46,
    "codigo": "BOZ002",
    "nombre": "SAN BERNARDINO",
    "localidadId": 16,
    "localidadNombre": "BOSA"
  }
]
```

#### 3.2.3. Obtener Barrios por Localidad

Obtiene todos los barrios pertenecientes a una localidad específica.

**Acceso:** `api/Areas/localidades/{localidadId}/barrios`  
**Formato:** JSON  
**Servicio:** REST / GET  
**Autenticación:** No requerida

##### 3.2.3.1. Parámetros de Ruta

| **Nombre** | **Descripción** | **Tipo** | **Requerido** |
|------------|-----------------|----------|---------------|
| localidadId | ID de la localidad | Integer | Sí |

##### 3.2.3.2. Parámetros de Salida

Misma estructura que el endpoint de barrios general.

**Ejemplo de salida:**
```json
[
  {
    "id": 45,
    "codigo": "BOZ001",
    "nombre": "PORTAL DEL TUNAL",
    "localidadId": 16,
    "localidadNombre": "BOSA"
  }
]
```

#### 3.2.4. Geocodificación

Convierte texto de dirección en coordenadas geográficas usando el servicio Nominatim.

**Acceso:** `api/Areas/geocode`  
**Formato:** JSON  
**Servicio:** REST / GET  
**Autenticación:** No requerida

##### 3.2.4.1. Parámetros de Consulta

| **Nombre** | **Descripción** | **Tipo** | **Requerido** |
|------------|-----------------|----------|---------------|
| q | Texto de la dirección a geocodificar | String | Sí |

##### 3.2.4.2. Parámetros de Salida

| **Nombre** | **Descripción** | **Tipo** |
|------------|-----------------|-----------|
| [].lat | Latitud de la ubicación | Double |
| [].lon | Longitud de la ubicación | Double |
| [].displayName | Nombre completo de la ubicación | String |
| [].placeId | Identificador del lugar en Nominatim | String |
| [].importance | Relevancia del resultado (0-1) | Double |

**Ejemplo de salida:**
```json
[
  {
    "lat": 4.6097,
    "lon": -74.0817,
    "displayName": "Bogotá, Región Capital, Colombia",
    "placeId": "282742",
    "importance": 0.75
  }
]
```

#### 3.2.5. Resolver Punto Geográfico

Determina la localidad y barrio correspondientes a unas coordenadas geográficas.

**Acceso:** `api/Areas/resolve-point`  
**Formato:** JSON  
**Servicio:** REST / POST  
**Autenticación:** No requerida

##### 3.2.5.1. Parámetros de Entrada

| **Nombre** | **Descripción** | **Tipo** | **Requerido** |
|------------|-----------------|----------|---------------|
| lat | Latitud del punto | Double | Sí |
| lon | Longitud del punto | Double | Sí |

**Ejemplo de entrada:**
```json
{
  "lat": 4.6355,
  "lon": -74.1813
}
```

##### 3.2.5.2. Parámetros de Salida

| **Nombre** | **Descripción** | **Tipo** |
|------------|-----------------|-----------|
| localidadId | ID de la localidad encontrada | Integer |
| localidadNombre | Nombre de la localidad | String |
| barrioId | ID del barrio encontrado (si aplica) | Integer |
| barrioNombre | Nombre del barrio (si aplica) | String |

**Ejemplo de salida:**
```json
{
  "localidadId": 16,
  "localidadNombre": "BOSA",
  "barrioId": 45,
  "barrioNombre": "PORTAL DEL TUNAL"
}
```

### 3.3. Gestión de Alquiler

#### 3.3.1. Obtener Categorías de Vehículos

Obtiene la lista de categorías de vehículos disponibles para alquiler.

**Acceso:** `api/Rental/categories`  
**Formato:** JSON  
**Servicio:** REST / GET  
**Autenticación:** No requerida

##### 3.3.1.1. Parámetros de Salida

| **Nombre** | **Descripción** | **Tipo** |
|------------|-----------------|-----------|
| [].id | Identificador único de la categoría | Integer |
| [].code | Código de la categoría | String |
| [].name | Nombre de la categoría | String |
| [].description | Descripción de la categoría | String |
| [].seats | Número de asientos | Integer |
| [].doors | Número de puertas | Integer |
| [].transmission | Tipo de transmisión (Manual/Automático) | String |
| [].airConditioning | Indica si tiene aire acondicionado | Boolean |
| [].imageUrl | URL de la imagen representativa | String |

**Ejemplo de salida:**
```json
[
  {
    "id": 1,
    "code": "ECON",
    "name": "Económico",
    "description": "Vehículo compacto ideal para ciudad",
    "seats": 5,
    "doors": 4,
    "transmission": "Manual",
    "airConditioning": false,
    "imageUrl": "/images/categories/economico.jpg"
  },
  {
    "id": 2,
    "code": "SUV",
    "name": "SUV",
    "description": "Vehículo amplio para familias y equipaje",
    "seats": 7,
    "doors": 5,
    "transmission": "Automático",
    "airConditioning": true,
    "imageUrl": "/images/categories/suv.jpg"
  }
]
```

#### 3.3.2. Obtener Puntos de Recogida/Devolución

Busca puntos de recogida y devolución de vehículos por área geográfica o proximidad.

**Acceso:** `api/Rental/points`  
**Formato:** JSON  
**Servicio:** REST / GET  
**Autenticación:** No requerida

##### 3.3.2.1. Parámetros de Consulta

| **Nombre** | **Descripción** | **Tipo** | **Requerido** | **Valor Predeterminado** |
|------------|-----------------|----------|---------------|--------------------------|
| localidadId | ID de la localidad | Integer | No | null |
| barrioId | ID del barrio | Integer | No | null |
| nearLat | Latitud para búsqueda por proximidad | Double | No | null |
| nearLon | Longitud para búsqueda por proximidad | Double | No | null |
| radiusMeters | Radio de búsqueda en metros | Integer | No | 2000 |
| pointType | Tipo de punto (Pickup/Dropoff) | String | No | null |

##### 3.3.2.2. Parámetros de Salida

| **Nombre** | **Descripción** | **Tipo** |
|------------|-----------------|-----------|
| [].id | Identificador único del punto | Integer |
| [].nombre | Nombre del punto | String |
| [].address | Dirección del punto | String |
| [].pointType | Tipo de punto (Pickup/Dropoff) | String |
| [].localidadId | ID de la localidad | Integer |
| [].localidadNombre | Nombre de la localidad | String |
| [].barrioId | ID del barrio (si aplica) | Integer |
| [].barrioNombre | Nombre del barrio (si aplica) | String |
| [].lat | Latitud del punto | Double |
| [].lon | Longitud del punto | Double |
| [].isActive | Indica si el punto está activo | Boolean |

**Ejemplo de salida:**
```json
[
  {
    "id": 1,
    "nombre": "Miles Car Rental - Bosa San José",
    "address": "Avenida Villavicencio con Calle 65 Sur, Bosa",
    "pointType": "Pickup",
    "localidadId": 16,
    "localidadNombre": "BOSA",
    "barrioId": 45,
    "barrioNombre": "PORTAL DEL TUNAL",
    "lat": 4.6355,
    "lon": -74.1813,
    "isActive": true
  }
]
```

### 3.4. Búsqueda de Vehículos

#### 3.4.1. Obtener Disponibilidad por Localidad

Obtiene la disponibilidad de vehículos en una localidad específica.

**Acceso:** `api/VehicleSearch/disponibilidad/{localidadId}`  
**Formato:** JSON  
**Servicio:** REST / GET  
**Autenticación:** No requerida

##### 3.4.1.1. Parámetros de Ruta

| **Nombre** | **Descripción** | **Tipo** | **Requerido** |
|------------|-----------------|----------|---------------|
| localidadId | ID de la localidad | Integer | Sí |

##### 3.4.1.2. Parámetros de Salida

| **Nombre** | **Descripción** | **Tipo** |
|------------|-----------------|-----------|
| localidadNombre | Nombre de la localidad | String |
| totalVehiculos | Total de vehículos disponibles | Integer |
| sucursales | Lista de sucursales en la localidad | Array |
| sucursales[].branchNombre | Nombre de la sucursal | String |
| sucursales[].direccion | Dirección de la sucursal | String |
| sucursales[].totalVehiculos | Total de vehículos en la sucursal | Integer |
| sucursales[].inventario | Inventario por categoría | Array |
| sucursales[].inventario[].categoryName | Nombre de la categoría | String |
| sucursales[].inventario[].cantidad | Cantidad disponible | Integer |
| sucursales[].inventario[].precioPorDia | Precio por día en COP | Decimal |

**Ejemplo de salida:**
```json
{
  "localidadNombre": "BOSA",
  "totalVehiculos": 40,
  "sucursales": [
    {
      "branchNombre": "Miles Car Rental - Bosa",
      "direccion": "Avenida Villavicencio con Calle 65 Sur",
      "totalVehiculos": 40,
      "inventario": [
        {
          "categoryName": "Económico",
          "cantidad": 20,
          "precioPorDia": 85000
        },
        {
          "categoryName": "Compacto",
          "cantidad": 15,
          "precioPorDia": 120000
        },
        {
          "categoryName": "SUV",
          "cantidad": 5,
          "precioPorDia": 180000
        }
      ]
    }
  ]
}
```

#### 3.4.2. Obtener Puntos Cercanos

Busca puntos de servicio cercanos a una localidad específica, con filtrado opcional por barrio.

**Acceso:** `api/VehicleSearch/puntos-cercanos/{localidadId}`  
**Formato:** JSON  
**Servicio:** REST / GET  
**Autenticación:** No requerida

##### 3.4.2.1. Parámetros de Ruta

| **Nombre** | **Descripción** | **Tipo** | **Requerido** |
|------------|-----------------|----------|---------------|
| localidadId | ID de la localidad | Integer | Sí |

##### 3.4.2.2. Parámetros de Consulta

| **Nombre** | **Descripción** | **Tipo** | **Requerido** |
|------------|-----------------|----------|---------------|
| barrioId | ID del barrio para filtrar | Integer | No |

##### 3.4.2.3. Parámetros de Salida

| **Nombre** | **Descripción** | **Tipo** |
|------------|-----------------|-----------|
| barrioNombre | Nombre del barrio buscado | String |
| barrioHasPuntos | Indica si hay puntos en el barrio | Boolean |
| puntosEnBarrio | Puntos dentro del barrio especificado | Array |
| puntosCercanos | Puntos cercanos en la localidad | Array |
| puntosEnBarrio[].id | Identificador del punto | Integer |
| puntosEnBarrio[].nombre | Nombre del punto | String |
| puntosEnBarrio[].direccion | Dirección del punto | String |
| puntosEnBarrio[].pointType | Tipo de punto | String |
| puntosEnBarrio[].barrioNombre | Nombre del barrio | String |
| puntosEnBarrio[].localidadNombre | Nombre de la localidad | String |

**Ejemplo de salida:**
```json
{
  "barrioNombre": "PORTAL DEL TUNAL",
  "barrioHasPuntos": true,
  "puntosEnBarrio": [
    {
      "id": 1,
      "nombre": "Miles Car Rental - Bosa San José",
      "direccion": "Avenida Villavicencio con Calle 65 Sur",
      "pointType": "Pickup",
      "barrioNombre": "PORTAL DEL TUNAL",
      "localidadNombre": "BOSA"
    }
  ],
  "puntosCercanos": []
}
```

#### 3.4.3. Búsqueda Completa

Realiza una búsqueda integral que combina disponibilidad de vehículos y puntos de servicio.

**Acceso:** `api/VehicleSearch/busqueda-completa/{localidadId}`  
**Formato:** JSON  
**Servicio:** REST / GET  
**Autenticación:** No requerida

##### 3.4.3.1. Parámetros de Ruta

| **Nombre** | **Descripción** | **Tipo** | **Requerido** |
|------------|-----------------|----------|---------------|
| localidadId | ID de la localidad | Integer | Sí |

##### 3.4.3.2. Parámetros de Consulta

| **Nombre** | **Descripción** | **Tipo** | **Requerido** |
|------------|-----------------|----------|---------------|
| barrioId | ID del barrio para filtrar | Integer | No |

##### 3.4.3.3. Parámetros de Salida

| **Nombre** | **Descripción** | **Tipo** |
|------------|-----------------|-----------|
| vehiculos | Resultado de disponibilidad de vehículos | Object |
| puntos | Resultado de puntos cercanos | Object |
| resumen | Resumen de la búsqueda | Object |
| resumen.totalVehiculos | Total de vehículos encontrados | Integer |
| resumen.sucursalesDisponibles | Número de sucursales disponibles | Integer |
| resumen.barrioEspecificado | Indica si se especificó un barrio | Boolean |
| resumen.puntosEnBarrio | Número de puntos en el barrio | Integer |
| resumen.puntosCercanos | Número de puntos cercanos | Integer |
| resumen.mensaje | Mensaje descriptivo del resultado | String |

**Ejemplo de salida:**
```json
{
  "vehiculos": {
    "localidadNombre": "BOSA",
    "totalVehiculos": 40,
    "sucursales": [
      {
        "branchNombre": "Miles Car Rental - Bosa",
        "direccion": "Avenida Villavicencio con Calle 65 Sur",
        "totalVehiculos": 40,
        "inventario": [
          {
            "categoryName": "Económico",
            "cantidad": 20,
            "precioPorDia": 85000
          }
        ]
      }
    ]
  },
  "puntos": {
    "barrioNombre": "PORTAL DEL TUNAL",
    "barrioHasPuntos": true,
    "puntosEnBarrio": [
      {
        "id": 1,
        "nombre": "Miles Car Rental - Bosa San José",
        "direccion": "Avenida Villavicencio con Calle 65 Sur",
        "pointType": "Pickup",
        "barrioNombre": "PORTAL DEL TUNAL",
        "localidadNombre": "BOSA"
      }
    ],
    "puntosCercanos": []
  },
  "resumen": {
    "totalVehiculos": 40,
    "sucursalesDisponibles": 1,
    "barrioEspecificado": true,
    "puntosEnBarrio": 1,
    "puntosCercanos": 0,
    "mensaje": "¡Excelente! Tenemos 40 vehículos disponibles y 1 puntos de servicio en tu barrio."
  }
}
```

#### 3.4.4. Flujo de Búsqueda Interactivo

Proporciona un flujo paso a paso para la búsqueda de vehículos.

**Acceso:** `api/VehicleSearch/flow`  
**Formato:** JSON  
**Servicio:** REST / GET  
**Autenticación:** No requerida

##### 3.4.4.1. Parámetros de Consulta

| **Nombre** | **Descripción** | **Tipo** | **Requerido** |
|------------|-----------------|----------|---------------|
| localidad | Nombre de la localidad | String | No |
| barrio | Nombre del barrio | String | No |

##### 3.4.4.2. Parámetros de Salida

La respuesta varía según los parámetros proporcionados:

**Sin parámetros (Paso 1):**
```json
{
  "paso": 1,
  "titulo": "Selecciona tu localidad de recogida",
  "localidadesDisponibles": [
    {
      "id": 16,
      "nombre": "BOSA"
    },
    {
      "id": 19,
      "nombre": "ENGATIVA"
    }
  ]
}
```

**Con localidad (Paso 2):**
```json
{
  "paso": 2,
  "titulo": "Vehículos disponibles en BOSA",
  "vehiculos": {
    "localidadNombre": "BOSA",
    "totalVehiculos": 40
  },
  "siguientePaso": "Especifica el barrio para encontrar el punto más cercano",
  "ejemplos": ["portal", "tintal", "san bernardino"]
}
```

**Con localidad y barrio (Paso 3):**
```json
{
  "paso": 3,
  "titulo": "Resultado de búsqueda en BOSA",
  "barrioBuscado": "portal",
  "vehiculos": {
    "localidadNombre": "BOSA",
    "totalVehiculos": 40
  },
  "puntos": {
    "barrioNombre": "PORTAL DEL TUNAL",
    "barrioHasPuntos": true
  },
  "mensaje": "¡Proceso completado! Selecciona un punto y procede con tu reserva."
}
```

## 4. CÓDIGOS DE RESPUESTA HTTP

| **Código** | **Descripción** | **Cuándo se usa** |
|------------|-----------------|-------------------|
| 200 OK | Solicitud exitosa | Operaciones exitosas |
| 201 Created | Recurso creado | Creación de nuevos registros |
| 204 No Content | Sin contenido | Operaciones exitosas sin datos de respuesta |
| 400 Bad Request | Solicitud incorrecta | Parámetros inválidos o faltantes |
| 401 Unauthorized | No autorizado | Token JWT inválido o faltante |
| 403 Forbidden | Prohibido | Usuario sin permisos para la operación |
| 404 Not Found | No encontrado | Recurso solicitado no existe |
| 409 Conflict | Conflicto | Violación de restricciones (duplicados) |
| 500 Internal Server Error | Error interno | Errores no controlados del servidor |

## 5. AUTENTICACIÓN Y AUTORIZACIÓN

### 5.1. JWT (JSON Web Token)

El sistema utiliza tokens JWT para autenticación. Después del login exitoso, se debe incluir el token en el header de las solicitudes:

```
Authorization: Bearer {token}
```

### 5.2. Estructura del Token

El token JWT contiene la siguiente información:

```json
{
  "sub": "usuario-id",
  "email": "usuario@email.com",
  "role": "Cliente",
  "iat": 1695392400,
  "exp": 1695394200
}
```

### 5.3. Endpoints sin Autenticación

Los siguientes endpoints no requieren autenticación:
- `POST /api/Auth/login`
- `GET /api/Areas/*` (todos los endpoints de áreas)
- `GET /api/Rental/*` (todos los endpoints de rental)
- `GET /api/VehicleSearch/*` (todos los endpoints de búsqueda)

## 6. MANEJO DE ERRORES

### 6.1. Formato de Respuesta de Error

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Bad Request",
  "status": 400,
  "detail": "Descripción específica del error",
  "instance": "/api/controller/action",
  "errors": {
    "campo": ["Mensaje de validación específico"]
  }
}
```

### 6.2. Logging

El sistema registra automáticamente:
- Todas las solicitudes HTTP con sus respuestas
- Errores de aplicación con stack trace
- Actividades de usuarios autenticados
- Accesos a APIs externas

Los logs se almacenan en:
- **Consola**: Para desarrollo
- **Archivos**: `Logs/MilesCarRental-YYYYMMDD.txt`
- **Base de datos**: Tabla `auth.Logs`

## 7. RENDIMIENTO Y CACHE

### 7.1. Cache de Geocodificación

Las consultas a servicios externos (Nominatim, IDECA) se almacenan en cache para mejorar el rendimiento:

- **Duración**: 7 días para búsquedas de texto
- **Limpieza**: Automática cada 24 horas
- **Hit Rate**: >90% en operaciones típicas

### 7.2. Optimizaciones

- **Índices espaciales**: Para consultas geográficas rápidas
- **Paginación**: En endpoints que retornan listas grandes
- **Lazy Loading**: Carga bajo demanda de relaciones complejas
- **Connection Pooling**: Gestión eficiente de conexiones a base de datos

## 8. MONITOREO Y SALUD

### 8.1. Health Checks

El sistema incluye verificaciones de salud para:
- Conectividad a base de datos
- Estado de servicios externos
- Uso de memoria y CPU
- Espacio en disco para logs

### 8.2. Métricas

Se registran métricas para:
- Tiempo de respuesta por endpoint
- Número de solicitudes por minuto
- Errores por tipo y frecuencia
- Uso de cache (hits/misses)

## 9. VERSIONING

**Versión Actual**: 1.0  
**Compatibilidad**: .NET 8.0+  
**Base de Datos**: SQL Server 2019+

### 9.1. Política de Versioning

- **Major**: Cambios incompatibles en la API
- **Minor**: Nuevas funcionalidades compatibles
- **Patch**: Correcciones de errores

---

**Documento generado para Miles Car Rental API v1.0**  
**Fecha**: 22 de septiembre de 2025  
**Contacto**: desarrollo@milescarrental.com
