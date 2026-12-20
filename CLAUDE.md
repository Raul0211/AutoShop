# CLAUDE.md

Este archivo proporciona orientación a Claude Code (claude.ai/code) para trabajar con el código de este repositorio.

## Descripción general

AutoShop es una aplicación ASP.NET Core 8 MVC (vistas Razor + ASP.NET Core Identity) para una agencia de autos: catálogo e inventario de automóviles, clientes, cotizaciones, ventas, autopartes y seguros. El código, los comentarios y los textos de la interfaz están en español; sigue esa convención.

## Comandos

Ejecutar desde la raíz del repositorio (donde está `AutoShop.sln`):

```bash
dotnet build AutoShop.sln
dotnet run --project AutoShop            # http://localhost:5128 (perfil Development)
dotnet watch --project AutoShop          # recarga en caliente
```

Migraciones de EF Core: el `DbContext` está en `AutoShop.DAL` y el proyecto de inicio es `AutoShop`:

```bash
dotnet ef migrations add <Nombre> --project AutoShop.DAL --startup-project AutoShop
dotnet ef database update --project AutoShop.DAL --startup-project AutoShop
```

No hay proyecto de pruebas ni linter configurado.

## Arquitectura

Tres proyectos, con la cadena de dependencias `AutoShop` (web) → `AutoShop.DAL` → `AutoShop.Models`:

- **AutoShop.Models**: entidades POCO, una por tabla de la BD (ver "Base de datos"), con `[Key]` en `Id<Entidad>`. La carpeta vacía `ViewModels/` está reservada para los view models.
- **AutoShop.DAL**: `ApplicationDbContext` (hereda de `IdentityDbContext`, namespace `AutoShop.Data`), las migraciones de EF y la capa de repositorios.
- **AutoShop**: controladores, vistas Razor, archivos estáticos en `wwwroot` e Identity UI (Razor Pages, mapeadas con `MapRazorPages`).

### Repositorio + Unidad de Trabajo

Los controladores nunca usan `ApplicationDbContext` directamente. Inyectan `IContenedorTrabajo` (la unidad de trabajo, registrada como scoped en `Program.cs`), que expone un repositorio por entidad más el método `Save()`:

- `Repository<T>` / `IRepository<T>`: métodos genéricos `Get(id)`, `GetAll(filter, orderBy, includeProperties)`, `GetFirstOrDefault`, `Add`, `Remove`. `includeProperties` es una cadena de propiedades de navegación separadas por comas.
- Los repositorios por entidad (`AutoRepository`, `ClienteRepository`) heredan de `Repository<T>` y agregan un método `Update(entidad)` que copia los campos uno por uno sobre la entidad rastreada. **Si agregas una propiedad a un modelo, actualiza también el método `Update` correspondiente**, o las ediciones no la guardarán.
- Los métodos de los repositorios solo preparan los cambios; hay que llamar a `_contenedorTrabajo.Save()` para persistirlos.

Para agregar una entidad nueva: crea el modelo en `AutoShop.Models`, agrega un `DbSet` a `ApplicationDbContext`, crea `I<Entidad>Repository` + `<Entidad>Repository`, exponlo en `IContenedorTrabajo` e instáncialo en el constructor de `ContenedorTrabajo`.

**Peculiaridad de namespace:** `IContenedorTrabajo` está declarado en el namespace `BlogCore.AccesoDatos.Data.Repository.IRepository` (copiado de otro proyecto), aunque el archivo está junto a las demás interfaces `AutoShop.DAL...IRepository`. Quien lo use necesita `using BlogCore.AccesoDatos.Data.Repository.IRepository;`.

### Base de datos

- La clave de la cadena de conexión es `ConexionSQL` en `AutoShop/appsettings.json` (SQL Server LocalDB, base de datos `AutoShop`). El mensaje de excepción en `Program.cs` todavía menciona `DefaultConnection`.
- **Los cambios de esquema se hacen con scripts T-SQL** en `Database/Migraciones/` (`000_validacion_previa.sql` de solo lectura, `001_mejoras_esquema.sql`, …), que el usuario revisa y ejecuta él mismo. No ejecutes nada contra la BD salvo que lo pida; genera el siguiente script numerado. Convenciones de esos scripts: re-ejecutables (`IF NOT EXISTS` / `COL_LENGTH`), una transacción con TRY/CATCH y ROLLBACK, validación de datos antes de cada CHECK/FK/UNIQUE, y restricciones nombradas con la convención de EF (`PK_Tabla`, `FK_Tabla_TablaRef_Columna`, `IX_Tabla_Columna`, `DF_`, `CK_`, `UQ_`).
- 14 tablas de negocio, todas con PK `int IDENTITY` llamada `Id<Tabla>`: `Auto`, `TipoAuto` (catálogo, Id fijos 1–5), `UnidadAuto` (cada carro físico con VIN; `Auto` es el modelo de catálogo), `Cliente`, `Empleado`, `Aseguradora`, `Seguro`, `Autoparte`, `CotizacionAuto`, `DetalleCotizacion`, `VentaAuto` (1 a 1 con `UnidadAuto`), `PedidoAutoparte`, `DetallePedidoAutoparte`, `VentaSeguro`. `Auto.Tipo` es la FK a `TipoAuto` (la columna conserva el nombre `Tipo`).
- Hay un modelo por tabla en `AutoShop.Models` que replica el esquema real: `[Table]`, `[Column(TypeName = ...)]`, `string?`/`decimal?` donde la columna admite NULL, `[Range]`/`[RegularExpression]` equivalentes a los CHECK, y navegaciones anulables (`Cliente? Cliente`) para que MVC no las valide como obligatorias. Los valores de estatus válidos están como constantes en `CotizacionAuto` y `UnidadAuto`.
- `ApplicationDbContext.OnModelCreating` replica defaults, CHECKs, índices únicos (los de Email son filtrados `WHERE Email IS NOT NULL`) y pone todas las FK de negocio en `DeleteBehavior.NoAction`. **Después de cada script SQL, actualiza modelos y `OnModelCreating`** y verifica con una migración temporal (`dotnet ef migrations add Verificacion` → revisar → `dotnet ef migrations remove`, sin `database update`).
- Las columnas con DEFAULT de BD (`Fecha`, `FechaIngreso`) se omiten en el INSERT si quedan en `DateTime` por defecto y la BD pone `GETDATE()`. `Empleado.Activo` usa `ValueGeneratedNever()` para que un `false` sí se guarde.
- La única migración de EF es el esquema de Identity, que **no** se ha aplicado (no existen `AspNet*` ni `__EFMigrationsHistory`), así que login/registro fallan.
- Solo `Auto`, `Cliente` y `TipoAuto` tienen repositorio en `IContenedorTrabajo`; los demás se crean cuando se haga su controlador.

### Front end

- `_Layout.cshtml` carga un tema de Bootswatch (`lib/bootstrap/dist/css/bootstrap5.min.css`), jQuery, el bundle de Bootstrap y, desde CDN: jQuery UI, serializeJSON, toastr, SweetAlert2 y Font Awesome 6.
- Los scripts de cada página van en `wwwroot/js/` y se incluyen mediante `@section Scripts`.
- Dropdowns de catálogos: el repositorio expone un método que devuelve `IEnumerable<SelectListItem>` (p. ej. `ITipoAutoRepository.GetListaTipos()`), el controlador lo pone en `ViewBag` con un método privado (`AutoController.CargarListaTipos()`) que se llama en el GET **y** en el POST cuando falla la validación, y la vista usa `<select asp-for asp-items>` con una opción `value="0"` + `[Range(1, …)]` en el modelo para que el mensaje de error salga en español.
- `Auto` usa páginas CRUD clásicas renderizadas en el servidor (Index/Create/Edit/Details). La eliminación es un `DELETE` por AJAX a `/Auto/Delete/{id}` (`auto.js`, con confirmación de SweetAlert) que devuelve JSON `{ success, message }`.
- `Cliente` usa una interfaz basada en un modal (`Cliente_Index.js` + el modal en `Views/Cliente/Index.cshtml`). Por ahora `ClienteController` solo tiene `Index`; las acciones de crear/editar/eliminar del modal aún no están implementadas.
