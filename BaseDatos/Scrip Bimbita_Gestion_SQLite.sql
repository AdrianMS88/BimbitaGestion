-- =============================================================
-- BIMBITA GESTION
-- Esquema inicial de base de datos SQLite
-- Aplicacion de escritorio C# / .NET 10 Windows Forms
-- =============================================================

-- Activar comprobacion de claves foraneas
PRAGMA foreign_keys = ON;


-- =============================================================
-- 1. EMPRESA (Datos generales de la empresa)
-- =============================================================

CREATE TABLE IF NOT EXISTS EMPRESA (
    empresa_id INTEGER PRIMARY KEY CHECK (empresa_id = 1),
    nombre TEXT NOT NULL,
    cif TEXT,
    direccion TEXT,
    telefono TEXT,
    email TEXT,
    web TEXT,
    logo_path TEXT,
    moneda TEXT NOT NULL DEFAULT 'EUR',
    fecha_actualizacion TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);


-- =============================================================
-- 2. ROLES Y USUARIOS
-- =============================================================

-- 2.1. Roles del sistema

CREATE TABLE IF NOT EXISTS ROLES (
    rol_id INTEGER PRIMARY KEY AUTOINCREMENT,
    nombre TEXT NOT NULL UNIQUE,
    descripcion TEXT
);


-- 2.2. Usuarios de la aplicacion

CREATE TABLE IF NOT EXISTS USUARIOS (
    usuario_id INTEGER PRIMARY KEY AUTOINCREMENT,
    rol_id INTEGER NOT NULL,
    nombre_usuario TEXT NOT NULL UNIQUE,
    nombre_completo TEXT NOT NULL,
    hash_contrasena TEXT NOT NULL,
    activo INTEGER NOT NULL DEFAULT 1
        CHECK (activo IN (0,1)),
    fecha_creacion TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,

    FOREIGN KEY (rol_id)
        REFERENCES ROLES(rol_id)
);


-- =============================================================
-- 3. CLIENTES Y PROVEEDORES
-- =============================================================

-- 3.1. Clientes

CREATE TABLE IF NOT EXISTS CLIENTES (
    cliente_id INTEGER PRIMARY KEY AUTOINCREMENT,
    nombre TEXT NOT NULL,
    tipo TEXT NOT NULL DEFAULT 'PARTICULAR'
        CHECK (tipo IN ('PARTICULAR','EMPRESA')),
    cif_nif TEXT,
    telefono TEXT,
    email TEXT,
    direccion TEXT,
    codigo_postal TEXT,
    localidad TEXT,
    provincia TEXT,
    notas TEXT,
    activo INTEGER NOT NULL DEFAULT 1
        CHECK (activo IN (0,1)),
    fecha_alta TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);


-- 3.2. Proveedores

CREATE TABLE IF NOT EXISTS PROVEEDORES (
    proveedor_id INTEGER PRIMARY KEY AUTOINCREMENT,
    nombre TEXT NOT NULL,
    cif TEXT,
    telefono TEXT,
    email TEXT,
    direccion TEXT,
    localidad TEXT,
    provincia TEXT,
    notas TEXT,
    activo INTEGER NOT NULL DEFAULT 1
        CHECK (activo IN (0,1)),
    fecha_alta TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);


-- =============================================================
-- 4. CATALOGO DE PRODUCTOS
-- =============================================================

-- 4.1. Categorias de productos

CREATE TABLE IF NOT EXISTS CATEGORIAS_PRODUCTO (
    categoria_id INTEGER PRIMARY KEY AUTOINCREMENT,
    nombre TEXT NOT NULL UNIQUE,
    descripcion TEXT,
    activo INTEGER NOT NULL DEFAULT 1
        CHECK (activo IN (0,1))
);


-- 4.2. Productos

CREATE TABLE IF NOT EXISTS PRODUCTOS (
    producto_id INTEGER PRIMARY KEY AUTOINCREMENT,
    categoria_id INTEGER,
    codigo TEXT UNIQUE,
    nombre TEXT NOT NULL,
    descripcion TEXT,
    precio_venta REAL NOT NULL DEFAULT 0
        CHECK (precio_venta >= 0),
    controlar_stock INTEGER NOT NULL DEFAULT 0
        CHECK (controlar_stock IN (0,1)),
    stock_actual REAL NOT NULL DEFAULT 0
        CHECK (stock_actual >= 0),
    stock_minimo REAL NOT NULL DEFAULT 0
        CHECK (stock_minimo >= 0),
    activo INTEGER NOT NULL DEFAULT 1
        CHECK (activo IN (0,1)),
    fecha_creacion TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,

    FOREIGN KEY (categoria_id)
        REFERENCES CATEGORIAS_PRODUCTO(categoria_id)
);


-- =============================================================
-- 5. MATERIALES E INVENTARIO
-- =============================================================

-- 5.1. Materiales

CREATE TABLE IF NOT EXISTS MATERIALES (
    material_id INTEGER PRIMARY KEY AUTOINCREMENT,
    proveedor_id INTEGER,
    codigo TEXT UNIQUE,
    nombre TEXT NOT NULL,
    descripcion TEXT,
    unidad TEXT NOT NULL DEFAULT 'unidad',
    coste_unitario REAL NOT NULL DEFAULT 0
        CHECK (coste_unitario >= 0),
    stock_actual REAL NOT NULL DEFAULT 0
        CHECK (stock_actual >= 0),
    stock_minimo REAL NOT NULL DEFAULT 0
        CHECK (stock_minimo >= 0),
    activo INTEGER NOT NULL DEFAULT 1
        CHECK (activo IN (0,1)),
    fecha_creacion TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,

    FOREIGN KEY (proveedor_id)
        REFERENCES PROVEEDORES(proveedor_id)
);


-- 5.2. Materiales necesarios para cada producto (BOM)

CREATE TABLE IF NOT EXISTS PRODUCTO_MATERIALES (
    producto_id INTEGER NOT NULL,
    material_id INTEGER NOT NULL,
    cantidad_material REAL NOT NULL
        CHECK (cantidad_material > 0),

    PRIMARY KEY (producto_id, material_id),

    FOREIGN KEY (producto_id)
        REFERENCES PRODUCTOS(producto_id)
        ON DELETE CASCADE,

    FOREIGN KEY (material_id)
        REFERENCES MATERIALES(material_id)
);


-- =============================================================
-- 6. PEDIDOS Y DETALLE DE PEDIDOS
-- =============================================================

-- 6.1. Pedidos

CREATE TABLE IF NOT EXISTS PEDIDOS (
    pedido_id INTEGER PRIMARY KEY AUTOINCREMENT,
    numero_pedido TEXT NOT NULL UNIQUE,
    cliente_id INTEGER NOT NULL,
    usuario_id INTEGER,
    fecha_pedido TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    fecha_entrega_prevista TEXT,
    estado TEXT NOT NULL DEFAULT 'PENDIENTE'
        CHECK (estado IN (
            'PENDIENTE',
            'CONFIRMADO',
            'EN_PRODUCCION',
            'LISTO',
            'ENTREGADO',
            'CANCELADO'
        )),
    observaciones TEXT,
    subtotal REAL NOT NULL DEFAULT 0
        CHECK (subtotal >= 0),
    descuento REAL NOT NULL DEFAULT 0
        CHECK (descuento >= 0),
    total REAL NOT NULL DEFAULT 0
        CHECK (total >= 0),

    FOREIGN KEY (cliente_id)
        REFERENCES CLIENTES(cliente_id),

    FOREIGN KEY (usuario_id)
        REFERENCES USUARIOS(usuario_id)
);


-- 6.2. Detalle de pedidos

CREATE TABLE IF NOT EXISTS PEDIDO_DETALLE (
    detalle_id INTEGER PRIMARY KEY AUTOINCREMENT,
    pedido_id INTEGER NOT NULL,
    producto_id INTEGER NOT NULL,
    cantidad REAL NOT NULL
        CHECK (cantidad > 0),
    precio_unitario REAL NOT NULL
        CHECK (precio_unitario >= 0),
    descuento_linea REAL NOT NULL DEFAULT 0
        CHECK (descuento_linea >= 0),
    personalizacion TEXT,
    subtotal_linea REAL NOT NULL DEFAULT 0
        CHECK (subtotal_linea >= 0),

    FOREIGN KEY (pedido_id)
        REFERENCES PEDIDOS(pedido_id)
        ON DELETE CASCADE,

    FOREIGN KEY (producto_id)
        REFERENCES PRODUCTOS(producto_id)
);


-- =============================================================
-- 7. MOVIMIENTOS DE STOCK
-- Control de entradas y salidas de materiales y productos
-- =============================================================

CREATE TABLE IF NOT EXISTS MOVIMIENTOS_STOCK (
    movimiento_id INTEGER PRIMARY KEY AUTOINCREMENT,
    fecha TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,

    tipo_entidad TEXT NOT NULL
        CHECK (tipo_entidad IN ('MATERIAL','PRODUCTO')),

    material_id INTEGER,
    producto_id INTEGER,

    tipo_movimiento TEXT NOT NULL
        CHECK (tipo_movimiento IN ('ENTRADA','SALIDA','AJUSTE')),

    cantidad REAL NOT NULL
        CHECK (cantidad > 0),

    motivo TEXT NOT NULL,
    pedido_id INTEGER,
    usuario_id INTEGER,
    observaciones TEXT,

    CHECK (
        (tipo_entidad = 'MATERIAL'
            AND material_id IS NOT NULL
            AND producto_id IS NULL)

        OR

        (tipo_entidad = 'PRODUCTO'
            AND producto_id IS NOT NULL
            AND material_id IS NULL)
    ),

    FOREIGN KEY (material_id)
        REFERENCES MATERIALES(material_id),

    FOREIGN KEY (producto_id)
        REFERENCES PRODUCTOS(producto_id),

    FOREIGN KEY (pedido_id)
        REFERENCES PEDIDOS(pedido_id),

    FOREIGN KEY (usuario_id)
        REFERENCES USUARIOS(usuario_id)
);


-- =============================================================
-- 8. AUDITORIA
-- Registro de actividad y operaciones del sistema
-- =============================================================

CREATE TABLE IF NOT EXISTS AUDITORIA (
    auditoria_id INTEGER PRIMARY KEY AUTOINCREMENT,

    -- Usuario que realiza la operacion
    usuario_id INTEGER,

    -- Tipo de operacion realizada
    accion TEXT NOT NULL
        CHECK (accion IN (
            'INSERTAR',
            'MODIFICAR',
            'ELIMINAR',
            'CONSULTAR',
            'INICIAR_SESION',
            'CERRAR_SESION'
        )),

    -- Tabla o entidad sobre la que se realiza la operacion
    entidad TEXT NOT NULL,

    -- Identificador del registro afectado
    entidad_id INTEGER,

    -- Fecha y hora de la operacion
    fecha TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,

    -- Descripcion detallada de la operacion
    descripcion TEXT,

    -- Equipo desde el que se realiza la operacion
    equipo TEXT,

    FOREIGN KEY (usuario_id)
        REFERENCES USUARIOS(usuario_id)
        ON DELETE SET NULL
);


-- =============================================================
-- 9. INDICES
-- Optimizacion de consultas frecuentes
-- =============================================================

-- Indices de auditoria

CREATE INDEX IF NOT EXISTS idx_auditoria_usuario
ON AUDITORIA(usuario_id);

CREATE INDEX IF NOT EXISTS idx_auditoria_fecha
ON AUDITORIA(fecha);

CREATE INDEX IF NOT EXISTS idx_auditoria_entidad
ON AUDITORIA(entidad);


-- Indices de pedidos

CREATE INDEX IF NOT EXISTS idx_pedidos_cliente
ON PEDIDOS(cliente_id);

CREATE INDEX IF NOT EXISTS idx_pedidos_estado
ON PEDIDOS(estado);

CREATE INDEX IF NOT EXISTS idx_pedidos_fecha
ON PEDIDOS(fecha_pedido);


-- Indices de movimientos de stock

CREATE INDEX IF NOT EXISTS idx_movimientos_fecha
ON MOVIMIENTOS_STOCK(fecha);


-- Indice de productos

CREATE INDEX IF NOT EXISTS idx_productos_nombre
ON PRODUCTOS(nombre);


-- =============================================================
-- 10. DATOS INICIALES
-- Roles predeterminados del sistema
-- =============================================================

INSERT OR IGNORE INTO ROLES (nombre, descripcion)
VALUES
(
    'ADMINISTRADOR',
    'Acceso completo a la aplicacion'
),
(
    'EMPLEADO',
    'Gestion operativa de clientes, productos y pedidos'
);


-- =============================================================
-- FIN DEL ESQUEMA INICIAL
-- BIMBITA GESTION
-- =============================================================