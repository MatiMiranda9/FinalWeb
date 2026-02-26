#  FinalWeb - Tienda Online

Aplicación web desarrollada en **ASP.NET Core MVC** como proyecto final.

Permite gestionar artículos, categorías y proveedores, realizar ventas mediante carrito de compras y generar un ticket en PDF.

---

##  Tecnologías utilizadas

- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- ASP.NET Identity
- Bootstrap
- QuestPDF (generación de PDF)

---

##  Funcionalidades principales

- CRUD de Artículos
- CRUD de Categorías
- CRUD de Proveedores
- Registro e inicio de sesión de usuarios
- Roles (Administrador / Cliente)
- Carrito de compras
- Registro de ventas
- Control de stock automático
- Generación de ticket en PDF
- Stored Procedure para listado
- Dropdowns anidados (Categoría → Artículos)

---

# ⚙️ Cómo ejecutar el proyecto en local

## 1️ Clonar el repositorio

```bash
git clone https://github.com/MatiMiranda9/FinalWeb.git
```

Abrir la solución (`.sln`) con Visual Studio.

---

## 2️ Restaurar la base de datos

### Opción recomendada: restaurar desde archivo `.bak`

1. Abrir **SQL Server Management Studio**
2. Click derecho en "Databases"
3. Seleccionar **Restore Database**
4. Elegir el archivo `.bak`
5. Restaurar

---

## 3️ Configurar el Connection String

Abrir el archivo:

`appsettings.json`

Modificar la sección:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=TU_SERVIDOR;Database=TU_BASE;Trusted_Connection=True;MultipleActiveResultSets=true;",
  "AppPruebaWeb1ContextConnection": "Server=TU_SERVIDOR;Database=TU_BASE;Trusted_Connection=True;MultipleActiveResultSets=true;"
}
```

Ejemplo usando LocalDB:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=FinalWebDB;Trusted_Connection=True;MultipleActiveResultSets=true;",
  "AppPruebaWeb1ContextConnection": "Server=(localdb)\\MSSQLLocalDB;Database=FinalWebDB;Trusted_Connection=True;MultipleActiveResultSets=true;"
}
```

Guardar los cambios.

---

## 4️ Ejecutar el proyecto

En Visual Studio:

- Seleccionar perfil **https**
- Presionar **F5** o botón Run

La aplicación se ejecutará en:

```
https://localhost:xxxx
```

---

#  Deploy

La aplicación se encuentra publicada en:

http://tiendaites.monsterasp.net

---

#  Roles del sistema

### Administrador
- Gestiona artículos, categorías y proveedores
- Registra ventas manualmente

### Cliente
- Puede registrarse
- Agregar productos al carrito
- Finalizar compra
- Descargar ticket PDF

---

#  Generación de Ticket

El sistema genera un ticket en formato PDF utilizando **QuestPDF** al finalizar una compra.

---

#  Autor

Matías Miranda  
Proyecto Final - Programación III - Aplicaciones Web
