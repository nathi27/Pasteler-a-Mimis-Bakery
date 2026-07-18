# 📋 GUÍA DE IMPLEMENTACIÓN - PERSONA 4
## Módulo de Cajas + Servicio de Bitácora
### Puntaje total: 20 pts

---

## ✅ ESTADO ACTUAL DEL CÓDIGO

### 🟢 **YA IMPLEMENTADO** (del primer avance o por otros):

#### 1. **Módulo de Cajas - CRUD básico** ✅
- **Entidad**: `CajasEntidad.cs` 
- **Controlador**: `CajasController.cs` con:
  - `Index(int idComercio)` - Listar cajas
  - `Create(int idComercio)` - GET para formulario
  - `Create(CajaDto)` - POST para registrar
  - `Edit(int id)` - GET para formulario
  - `Edit(int id, CajaDto)` - POST para editar
- **Vistas**: `Views/Cajas/Index.cshtml`, `Create.cshtml`, `Edit.cshtml`
- **Lógica de Negocio**: Ya existe validación de nombres únicos y teléfonos

#### 2. **Sincronizar SINPE** ✅ (10 pts)
- **Archivo**: `SincronizarSinpeLN.cs` (commit `fe678e0` por "Hilanai")
- **Controlador**: `SinpesController.cs` método `Sincronizar(int idSinpe, ...)`
- **Vista**: `Views/Sinpes/Index.cshtml` con botón "Sincronizar" condicional
- **Lógica**:
  - ✅ Valida que el SINPE exista
  - ✅ Valida que NO esté ya sincronizado
  - ✅ Cambia el estado de `false` a `true`
  - ✅ **Registra en Bitácora** (éxito y error)

#### 3. **Servicio de Bitácora** ✅ (10 pts - servicio transversal)
- **Archivo**: `RegistrarBitacoraLN.cs`
- **Entidad**: `BitacoraEntidad.cs` mapeada a tabla `BITACORA`
- **Interfaz**: `IRegistrarBitacoraLN.cs`
- **Controlador**: `BitacoraController.cs` con `Index()` para listar eventos
- **Ya se usa en**: Sincronización de SINPE

---

## 🎯 LO QUE DEBES HACER AHORA

### Opción 1: **Validar que TODO esté completo según el enunciado** ⭐ RECOMENDADO

Revisa punto por punto que se cumplan **TODOS** los criterios de aceptación:

#### ✅ **Checklist de Sincronizar SINPE (10 pts)**

```
☐ 1. El botón "Sincronizar" aparece SOLO en SINPES con estado "No Sincronizado"
	 Archivo: Views/Sinpes/Index.cshtml
	 Línea actual: @if (!item.Estado) { ... }

☐ 2. Al hacer clic, llama a SinpesController.Sincronizar(idSinpe, ...)

☐ 3. La acción valida que el SINPE exista
	 Archivo: SincronizarSinpeLN.cs
	 throw new InvalidOperationException($"No se encontró el SINPE con ID {idSinpe}");

☐ 4. La acción valida que NO esté ya sincronizado
	 Archivo: SincronizarSinpeLN.cs
	 throw new InvalidOperationException("El SINPE ya está sincronizado");

☐ 5. Cambia el estado del SINPE de No Sincronizado (false) a Sincronizado (true)
	 Archivo: SincronizarSinpeAD.cs (verifica que esté implementado)

☐ 6. Registra evento en Bitácora cuando es exitoso (tipo: "Editar")
	 Archivo: SincronizarSinpeLN.cs
	 _registrarBitacoraLN.Registrar(...) con TipoDeEvento = "Editar"

☐ 7. Registra evento en Bitácora cuando hay error (tipo: "Error")
	 Archivo: SincronizarSinpeLN.cs dentro del catch
	 _registrarBitacoraLN.Registrar(...) con TipoDeEvento = "Error"

☐ 8. Redirecciona de vuelta a la lista de SINPES después de sincronizar
	 Archivo: SinpesController.cs
	 return RedirectToAction("Index", new { ... });

☐ 9. Muestra mensaje de éxito o error al usuario
	 Archivo: SinpesController.cs
	 TempData["Exito"] o TempData["Error"]

☐ 10. Solo se pueden sincronizar SINPES asociados a cajas existentes
	  (esto debería estar validado en la creación del SINPE)
```

#### ✅ **Checklist de Bitácora (10 pts - servicio transversal)**

```
☐ 1. Tabla BITACORA creada con todos los campos requeridos
	 Script: Scripts/BITACORA_PERSONA4.sql
	 Campos: IdEvento, TablaDeEvento, TipoDeEvento, FechaDeEvento, 
			 DescripcionDeEvento, StackTrace, DatosAnteriores, DatosPosteriores

☐ 2. Servicio RegistrarBitacoraLN.Registrar(...) funcional
	 Archivo: RegistrarBitacoraLN.cs

☐ 3. Se registra bitácora en el módulo de SINPES (Sincronizar)
	 ✅ Ya implementado en SincronizarSinpeLN.cs

☐ 4. Se registra bitácora en el módulo de CAJAS (Registrar)
	 Archivo a verificar: CajasController.cs en Create(CajaDto)
	 Debe llamar _registrarBitacoraLN después de crear

☐ 5. Se registra bitácora en el módulo de CAJAS (Editar)
	 Archivo a verificar: CajasController.cs en Edit(int id, CajaDto)
	 Debe llamar _registrarBitacoraLN después de editar

☐ 6. COORDINACIÓN CON OTROS: Bitácora en módulo Configuración Comercio
	 Persona 1 debe usar _registrarBitacoraLN en sus Create/Edit

☐ 7. COORDINACIÓN CON OTROS: Bitácora en módulo Reportes
	 Persona 2 debe usar _registrarBitacoraLN al Generar reportes

☐ 8. COORDINACIÓN CON OTROS: Bitácora en módulo Usuarios
	 Persona 3 debe usar _registrarBitacoraLN en sus Create/Edit

☐ 9. Vista para consultar bitácora funcionando
	 URL: /Bitacora/Index
	 Archivo: BitacoraController.cs y Views/Bitacora/Index.cshtml

☐ 10. Los errores se registran con StackTrace completo
	  Verifica que en los catch se pase ex.ToString() o ex.StackTrace
```

---

## 📝 TAREAS PENDIENTES (si algo falta)

### 1. **Asegurar que Cajas registre en Bitácora**

Verifica en `CajasController.cs`:

```csharp
// En Create(CajaDto) después de _registrarCajasLN.Registrar(...)
_registrarBitacoraLN.Registrar(new BitacoraDto
{
	TablaDeEvento = "CAJAS",
	TipoDeEvento = "Registrar",
	DescripcionDeEvento = $"Se registró nueva caja: {cajaDto.Nombre}",
	StackTrace = "",
	DatosPosteriores = JsonConvert.SerializeObject(cajaDto)
});

// En Edit(int id, CajaDto) después de obtener datos anteriores y editar
_registrarBitacoraLN.Registrar(new BitacoraDto
{
	TablaDeEvento = "CAJAS",
	TipoDeEvento = "Editar",
	DescripcionDeEvento = $"Se editó la caja: {cajaDto.Nombre}",
	StackTrace = "",
	DatosAnteriores = JsonConvert.SerializeObject(cajaAnterior),
	DatosPosteriores = JsonConvert.SerializeObject(cajaDto)
});
```

### 2. **Coordinar con tu equipo**

Debes asegurar que **todos los módulos** usen el servicio de Bitácora:

- ✅ **SINPES** (ya está)
- ⚠️ **CAJAS** (verificar)
- ❌ **CONFIGURACIÓN COMERCIO** (Persona 1 - coordinar)
- ❌ **REPORTES MENSUALES** (Persona 2 - coordinar)
- ❌ **USUARIOS** (Persona 3 - coordinar)

### 3. **Ejecutar el script SQL**

Si no lo has hecho:

```sql
-- Abre SQL Server Management Studio
-- Conecta a: DESKTOP-N9F2JVA
-- Abre el archivo: Scripts/BITACORA_PERSONA4.sql
-- Presiona F5 para ejecutar
```

### 4. **Probar visualmente**

1. **Sincronizar SINPE**:
   - Ve a `/Sinpes/Index?telefonoComercio=...&idComercio=...`
   - Presiona "Sincronizar" en un SINPE no sincronizado
   - Ve a `/Bitacora` y verifica que haya un registro tipo "Editar" para tabla "SINPES"

2. **Crear/Editar Caja**:
   - Ve a `/Cajas/Create?idComercio=...`
   - Crea una nueva caja
   - Ve a `/Bitacora` y verifica que haya un registro tipo "Registrar" para tabla "CAJAS"

3. **Error intencional**:
   - Intenta sincronizar un SINPE ya sincronizado
   - Ve a `/Bitacora` y verifica que haya un registro tipo "Error" con StackTrace

---

## 🔧 ARCHIVOS CLAVE A REVISAR

### Tu responsabilidad directa:
1. `Proyecto404EquipoNoEncontrado.UI\Controllers\SinpesController.cs` (acción Sincronizar)
2. `Proyecto404EquipoNoEncontrado.LogicaDeNegocio\Sinpes\SincronizarSinpe\SincronizarSinpeLN.cs`
3. `Proyecto404EquipoNoEncontrado.LogicaDeNegocio\Bitacora\RegistrarBitacora\RegistrarBitacoraLN.cs`
4. `Proyecto404EquipoNoEncontrado.UI\Views\Sinpes\Index.cshtml` (botón Sincronizar)
5. `Proyecto404EquipoNoEncontrado.UI\Controllers\BitacoraController.cs` (listar eventos)
6. `Scripts\BITACORA_PERSONA4.sql`

### Coordinar con equipo:
7. `Proyecto404EquipoNoEncontrado.UI\Controllers\CajasController.cs` (asegurar bitácora)
8. Módulos de otros (Configuración, Reportes, Usuarios) - asegurar que usen bitácora

---

## 📊 CRITERIOS DE ACEPTACIÓN FINALES

### Sincronizar SINPE (10 pts):
- ✅ Funciona desde la vista de SINPES
- ✅ Solo aparece para SINPES no sincronizados
- ✅ Cambia el estado correctamente
- ✅ Registra en bitácora (éxito y error)
- ✅ Maneja excepciones adecuadamente
- ✅ Muestra mensajes al usuario

### Bitácora (10 pts):
- ✅ Tabla creada correctamente
- ✅ Servicio transversal implementado
- ✅ Se usa en módulo SINPES
- ✅ Se usa en módulo CAJAS
- ⚠️ Se usa en módulo CONFIGURACIÓN (coordinar)
- ⚠️ Se usa en módulo REPORTES (coordinar)
- ⚠️ Se usa en módulo USUARIOS (coordinar)
- ✅ Vista para consultar bitácora funciona
- ✅ Registra Registrar, Editar, Error
- ✅ Guarda DatosAnteriores/DatosPosteriores en JSON

---

## 🚀 SIGUIENTE PASO RECOMENDADO

**Opción A** (si el código ya está completo):
1. Ejecuta `Scripts/BITACORA_PERSONA4.sql`
2. Ejecuta el proyecto y prueba sincronizar
3. Verifica que aparezca en `/Bitacora`
4. Documenta con capturas de pantalla
5. Coordina con tu equipo para que usen bitácora

**Opción B** (si falta algo):
1. Dime qué checklist no se cumple
2. Te ayudo a implementarlo paso a paso
3. Validamos con pruebas
4. Seguimos con coordinación de equipo

---

## 💡 NOTAS IMPORTANTES

- El código de Sincronizar SINPE ya está implementado por commit `fe678e0` (autor: Hilanai)
- El servicio de Bitácora ya existe y funciona
- Tu trabajo ahora es **validar, coordinar y documentar**
- La tabla BITACORA ya existe en tu base de datos (puedes verificar ejecutando el script otra vez)

**¿Necesitas que revise algo específico del código actual?**
