# EPS V2 - ENTREGA FINAL UNIDAD 4
## Sistema de Gestión de EPS

---

## 0. DATOS DE ENTREGA (oficial)

| Campo | Valor |
|-------|--------|
| **Fecha límite** | **11 de abril de 2026** |
| **Hora límite** | **23:59** (antes de medianoche) |
| **Repositorio GitHub** | https://github.com/kike5767/eps_v2 |
| **Solución local** | `C:\epsv3\EPS.sln` |

> Completar **nombres de estudiantes** en la portada (sección 1) antes de enviar al profesor.

---

## 1. PORTADA (0.3 puntos)

**TEMA:** Sistema de Gestión de EPS - Arquitectura por Capas con Pruebas Unitarias

**ESTUDIANTES:**
- [Escribir aquí nombre completo — integrante 1]
- [Escribir aquí nombre completo — integrante 2, si aplica]
- [Escribir aquí nombre completo — integrante 3, si aplica]

**REPOSITORIO:** 
- **URL:** https://github.com/kike5767/eps_v2
- **Estado:** ✅ Funcional y alineado con la solución local `EPS.sln`
- **Fecha de entrega declarada:** 11 de abril de 2026, antes de las **23:59**
- **Última revisión del informe:** 11 de abril de 2026

---

## 2. MODELO DE BASE DE DATOS (0.5 puntos)

### 2.1 Entidades del sistema (15 tablas en EF / script SQL)

El modelo implementado en **`lib_dominio`**, mapeado en **`EpsDbContext`** y creado con **`lib_repositorios/Script.sql`**, define **15 entidades** (tablas). Cumple el requisito de **mínimo 15 tablas** de la rúbrica.

#### Cumplimiento de requisitos (rúbrica)
- **15+ tablas:** 15 entidades mapeadas en Entity Framework Core.
- **Campos por tabla:** ninguna entidad de dominio supera 10 propiedades escalares (sin contar navegación/colecciones).
- **Consistencia:** los nombres y tipos coinciden con las clases en `lib_dominio/Entidades/` (fuente de verdad para sustentación).

#### Lista de entidades (alineada al código)

1. **Usuario** — `Id`, `Nombre`, `Email`, `Clave`, `RolId`, `FechaCreacion`, `Activo` (+ navegación `Rol`).
2. **Rol** — `Id`, `Nombre`, `Descripcion`, `Activo` (+ `Usuarios`).
3. **Departamento** — `Id`, `Nombre`, `Codigo`, `Activo` (+ `Municipios`).
4. **Municipio** — `Id`, `Nombre`, `DepartamentoId`, `Codigo`, `Activo` (+ `Departamento`, `Afiliados`).
5. **Afiliado** — `Id`, `Nombre`, `Documento`, `Email`, `FechaNacimiento`, `Telefono`, `Direccion`, `MunicipioId`, `Activo`, `FechaCreacion` (+ navegaciones y colecciones).
6. **PlanEPS** — `Id`, `Nombre`, `Cobertura`, `Descripcion`, `Precio`, `Activo`, `FechaCreacion` (+ `Contratos`).
7. **Contrato** — `Id`, `AfiliadoId`, `PlanEPSId`, `FechaInicio`, `FechaFin`, `Activo`, `FechaCreacion`.
8. **Pago** — `Id`, `ContratoId`, `Valor`, `Fecha`, `MetodoPago`, `Referencia`, `Estado`, `FechaCreacion` (+ `Facturas`).
9. **Factura** — `Id`, `PagoId`, `Numero`, `Fecha`, `Descripcion`, `Subtotal`, `Impuesto`, `Total`, `Estado`, `FechaCreacion`.
10. **Cita** — `Id`, `AfiliadoId`, `Fecha`, `Hora`, `Motivo`, `Medico`, `Estado`, `Observaciones`, `FechaCreacion`.
11. **HistoriaMedica** — `Id`, `AfiliadoId`, `Diagnostico`, `Fecha`, `Tratamiento`, `Medico`, `Observaciones`, `FechaCreacion`.
12. **AfiliadoDetalle** — `Id`, `AfiliadoId`, `TipoDetalle`, `Valor`, `FechaRegistro`, `Observaciones`, `Activo`.
13. **Indicador** — `Id`, `Nombre`, `Valor`, `Descripcion`, `Unidad`, `Categoria`, `FechaActualizacion`, `Activo`.
14. **Reporte** — `Id`, `Descripcion`, `Fecha`, `Tipo`, `Contenido`, `GeneradoPor`, `Estado`, `FechaCreacion`.
15. **Categoria** — `Id`, `Nombre`, `Descripcion`, `Codigo`, `Activo`, `FechaCreacion`.

> **Nota:** En la carpeta `Entidades` existe un archivo `Tipos.cs` sin modelo útil; **no** está en `EpsDbContext` ni en el script oficial. No debe contarse como tabla de entrega.

### 2.2 Diagrama de base de datos

- Relaciones uno a muchos entre entidades (Afiliado–Contrato–Pago–Factura, ubicación geográfica Departamento–Municipio–Afiliado, etc.).
- Claves foráneas y eliminación en restricción (`Restrict`) según `OnModelCreating` en `EpsDbContext`.
- Para el ERD impreso o en herramienta CASE, exportar desde SQL Server o diagramar a partir de `lib_repositorios/Script.sql`.

---

## 3. DATOS DE PRUEBA (0.5 puntos)

### 3.1 Registros por tabla (mínimo 5 por tabla)

Los **INSERT** oficiales y la creación de objetos están en **`lib_repositorios/Script.sql`**. La solución puede incluir también otro `.sql` en “Solution Items”; en caso de duda, **prioriza `lib_repositorios/Script.sql`** porque es el que coincide con `EpsDbContext`. Ejecútalo en SQL Server para obtener la base **`EPSDB`** con datos semilla.

Para la sustentación, verifica en SSMS que **cada tabla tenga al menos cinco filas** (o el mínimo que exija el profesor) después de ejecutar el script. No copies bloques `INSERT` de versiones antiguas del informe: las columnas deben coincidir exactamente con el script actual.

### 3.2 Ejemplo de verificación (no sustituye al script)

Abre `lib_repositorios/Script.sql` y confirma la sección de datos de prueba al final del archivo. Si el profesor pide ampliar registros, añade filas allí manteniendo integridad referencial.

---

## 4. PRUEBAS UNITARIAS (1.7 puntos)

### 4.1 Arquitectura de Librerías

#### Cumplimiento de requisitos
- **Librería de conexión a BD:** `lib_repositorios` con `EpsDbContext` y repositorios.
- **Librería de modelos:** `lib_dominio` con **15** entidades mapeadas en EF.
- **Cliente UI / comunicación:** `lib_presentaciones` y proyecto `asp_presentacion` (Razor Pages).
- **API:** `asp_servicios` (ASP.NET Core), rutas al estilo de la referencia del curso: `[controller]/[action]`.
- **Pruebas:** proyecto `Tests/EPS.Tests` con validaciones por `DataAnnotations` y una prueba de comprobación en servicios.

#### Estructura de proyectos (solución `EPS.sln`)

```
EPS.sln
├── asp_presentacion/      # Razor Pages (capa presentación)
├── asp_servicios/          # API + aplicaciones de casos de uso
├── lib_presentaciones/     # Comunicación hacia el API, DTOs
├── lib_repositorios/       # EF Core, repositorios
├── lib_dominio/            # Entidades y núcleo de dominio
└── Tests/EPS.Tests/        # xUnit
```

### 4.2 Pruebas unitarias por entidad

#### Resultado de ejecución: 21/21 pruebas correctas

Ejecutar desde la raíz del repo:

`dotnet test Tests/EPS.Tests/EPS.Tests.csproj`

Salida esperada (ejemplo): **Superado: 21**, sin errores.

#### **Lista de Pruebas Implementadas:**

1. **UsuarioTests (4 pruebas)**
   - `Nombre_IsRequired` ✅
   - `Clave_IsRequired` ✅
   - `Email_Format` ✅
   - `Usuario_Valid_NoErrors` ✅

2. **AfiliadoTests (3 pruebas)**
   - `Nombre_IsRequired` ✅
   - `Documento_MaxLength20` ✅
   - `Email_MustBeValid` ✅

3. **PagoTests (3 pruebas)**
   - `Valor_CannotBeNegative` ✅
   - `ContratoId_MustBeAtLeast1` ✅
   - `Fecha_IsRequired` ✅

4. **CitaTests (4 pruebas)**
   - `AfiliadoId_MustBeAtLeast1` ✅
   - `Fecha_IsRequired` ✅
   - `Hora_IsRequired` ✅
   - `Cita_Valid_NoErrors` ✅

5. **CategoriaTests (3 pruebas)**
   - `Nombre_IsRequired` ✅
   - `Nombre_MaxLength50` ✅
   - `Categoria_Valid_NoErrors` ✅

6. **IndicadorTests (3 pruebas)**
   - `Nombre_IsRequired` ✅
   - `Nombre_MaxLength50` ✅
   - `Valor_CannotBeNegative` ✅

7. **UsuarioServiceTests (1 prueba)** — `Tests/EPS.Tests/Services/UsuarioServiceTests.cs` (placeholder mejorable con mocks si la rúbrica lo pide explícitamente).

#### Pantallazos para la sustentación

Adjunta captura de **Test Explorer** o de la consola mostrando **21** pruebas en verde.

---

## 5. INVESTIGACIÓN — LÓGICA DE NEGOCIO Y CAPAS (1.7 puntos)

### 5.1 Arquitectura por capas (como en la referencia del curso)

La solución replica el patrón visto en las referencias tipo **panadería / tienda**:

| Capa | Proyecto / ubicación | Rol |
|------|----------------------|-----|
| Presentación web | `asp_presentacion` | Razor Pages, tema y formularios que consumen el API vía `lib_presentaciones`. |
| Servicios (API) | `asp_servicios` | Controladores con `[ApiController]`, ruta **`[controller]/[action]`** (convención del profesor), JSON con utilidades en `lib_dominio.Nucleo` (`JsonConversor`, etc.). |
| Aplicación / orquestación | Clases `*Aplicacion` en `asp_servicios` | Coordinan repositorios, reglas y respuestas hacia la UI. |
| Persistencia | `lib_repositorios` | `EpsDbContext`, interfaces e implementaciones de repositorios. |
| Dominio | `lib_dominio` | Entidades con **DataAnnotations**, clases de apoyo en `Nucleo`. |

**Seguridad ligera:** `TokenController` y `TokenAplicacion` validan el token en las operaciones del API, en línea con el estilo de los proyectos de referencia del curso.

**Ejemplo real (fragmento):** en `asp_servicios/Controllers/AfiliadosController.cs` se usa `[Route("[controller]/[action]")]`, inyección de `IAfiliadosAplicacion` y `TokenAplicacion`, y lectura del cuerpo JSON para acciones tipo `Listar`, `Guardar`, etc.

### 5.2 Pruebas y alcance

- **Validación de reglas en entidades:** 20 pruebas en `EntityValidationTests.cs` (atributos `[Required]`, `[Range]`, `[EmailAddress]`, longitudes, etc.).
- **Prueba adicional de “humo” en servicios:** 1 prueba en `UsuarioServiceTests.cs` (se puede sustituir por pruebas con **Moq** sobre aplicaciones/repositorios si el profesor exige cobertura de la capa de aplicación explícita en la rúbrica).
- **No se declara** en este informe un porcentaje de cobertura de código medido con herramienta externa; si la asignatura lo pide, generar informe con **coverlet** o el analizador que indique la guía.

---

## 6. COMMITS POR ESTUDIANTE (0.3 puntos)

### 6.1 Historial en Git

1. Publica el código en el repositorio que indique el profesor (GitHub, GitLab, etc.).
2. Incluye en la entrega una **captura del historial de commits** mostrando autores y fechas.
3. Si trabajan varios estudiantes, repartan commits por módulo (API, UI, pruebas, script SQL) para que se vea contribución equilibrada.

*(Los hashes y autores de entregas anteriores de otro repositorio se omiten aquí para no confundir con tu copia local `epsv3`.)*

---

## 7. RESUMEN DE CUMPLIMIENTO (CHECKLIST PARA EL PROFESOR)

1. **Portada (0.3):** Nombres completos en sección 1; URL https://github.com/kike5767/eps_v2; entrega **11/04/2026 hasta 23:59**.
2. **Modelo BD (0.5):** 15 tablas coherentes entre `Script.sql`, `EpsDbContext` y entidades en `lib_dominio`.
3. **Datos (0.5):** Ejecutar `lib_repositorios/Script.sql` y comprobar criterio de filas mínimas por tabla.
4. **Pruebas unitarias (1.7):** `dotnet test Tests/EPS.Tests/EPS.Tests.csproj` → **21** pruebas correctas (revisión abril 2026).
5. **Lógica / capas (1.7):** API `[controller]/[action]`, Razor + `lib_presentaciones`, repositorios y dominio separados.
6. **Commits (0.3):** Evidencia en Git con varios commits y autores si aplica.

El puntaje final lo asigna el profesor según la rúbrica oficial; este documento sirve como **guía de sustentación** alineada al código real del proyecto.

---

## 8. CONCLUSIÓN

El sistema EPS en `EPS.sln` implementa la **arquitectura en capas** pedida en el curso (presentación, servicios, dominio, repositorios, pruebas), con base de datos **EPSDB** definida en `lib_repositorios/Script.sql` y validaciones comprobables con **xUnit**. Mantén este informe y el repositorio sincronizados para evitar contradicciones en la sustentación.

**Última actualización de este informe:** 11 de abril de 2026  

**Entrega al profesor:** mismo día **11 de abril de 2026**, hora límite **23:59**. Adjuntar o enlazar: repositorio actualizado, este informe y `documentos\MEJORAS_REQUISITOS_PROFESOR.docx` (guía técnica y checklist).
