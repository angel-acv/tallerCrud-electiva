-- ============================================================
-- Script de Base de Datos: Taller CRUD Relacional
-- Motor: SQLite (compatible con SQL Server / PostgreSQL con
--        ajustes menores en tipos de datos)
-- ============================================================

-- Tabla principal: Categorias (lado "Uno" de la relación 1:N)
CREATE TABLE IF NOT EXISTS "Categorias" (
    "Id"          INTEGER NOT NULL CONSTRAINT "PK_Categorias" PRIMARY KEY AUTOINCREMENT,
    "Nombre"      TEXT    NOT NULL,
    "Descripcion" TEXT    NULL
);

-- Tabla dependiente: Productos (lado "Muchos" de la relación 1:N)
CREATE TABLE IF NOT EXISTS "Productos" (
    "Id"          INTEGER NOT NULL CONSTRAINT "PK_Productos" PRIMARY KEY AUTOINCREMENT,
    "Nombre"      TEXT    NOT NULL,
    "Descripcion" TEXT    NULL,
    "Precio"      TEXT    NOT NULL,   -- SQLite almacena decimales como TEXT/REAL
    "Stock"       INTEGER NOT NULL,
    "CategoriaId" INTEGER NOT NULL,
    CONSTRAINT "FK_Productos_Categorias_CategoriaId"
        FOREIGN KEY ("CategoriaId")
        REFERENCES "Categorias" ("Id")
        ON DELETE RESTRICT
);

-- Índice para acelerar búsquedas por categoría
CREATE INDEX IF NOT EXISTS "IX_Productos_CategoriaId"
    ON "Productos" ("CategoriaId");

-- ─── Datos de ejemplo ────────────────────────────────────────
INSERT INTO "Categorias" ("Nombre", "Descripcion") VALUES
    ('Electrónica',   'Dispositivos y accesorios electrónicos'),
    ('Ropa',          'Prendas de vestir para todas las edades'),
    ('Alimentos',     'Productos alimenticios y bebidas');

INSERT INTO "Productos" ("Nombre", "Descripcion", "Precio", "Stock", "CategoriaId") VALUES
    ('Laptop Lenovo',    'Procesador i5, 8GB RAM, 256GB SSD', '2500000', 10, 1),
    ('Mouse Inalámbrico','Compatible con Windows y Mac',       '45000',   50, 1),
    ('Camiseta Polo',    'Algodón 100%, talla M',              '35000',   30, 2),
    ('Arroz 1kg',        'Arroz blanco de grano largo',        '4500',   200, 3);
