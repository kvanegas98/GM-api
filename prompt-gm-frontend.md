# Prompt: Módulo Traslados entre Empresas — Frontend Vue.js Gema Moda

## Objetivo

Implementar el módulo **Traslados entre Empresas** en el frontend existente ubicado en
`C:\Sistemas\Firebase deploy Gema Moda\PuntoDeVentaVue-GM`.

El módulo ya tiene sus **rutas registradas** en `src/router.js` y sus **componentes importados**:
- `/trasladosempresa` → `src/components/TrasladosEmpresa.vue`
- `/trasladosempresa/detalle/:id` → `src/components/TrasladoEmpresaDetalle.vue`
- `/trasladosempresa/excepciones` → `src/components/TrasladoEmpresaExcepciones.vue`

Solo hay que **crear/reescribir esos tres archivos**. No tocar router.js ni store.js.

---

## Stack y convenciones (NO cambiar)

- **Vue 2**, Options API, SFCs (`.vue`)
- **Vuetify v1** — Grid con `v-layout`/`v-flex`. Tablas con `slot="items" slot-scope="props"`.
  Nunca `v-slot:item.xxx` ni `#item.xxx` (eso es Vuetify 2).
- **Vuex** — store sin módulos. Token: `this.$store.state.token`. Usuario: `this.$store.state.usuario`
- **Axios** sin wrapper — cada llamada lleva header manual:
  ```js
  const cfg = { headers: { Authorization: 'Bearer ' + this.$store.state.token } }
  axios.get('api/TrasladosEmpresa/Listar', cfg).then(...)
  ```
- **SweetAlert** para alertas: `swal({ title, text, icon, timer })`
- Propiedades de la API en **snake_case** (`transfer_id`, `numero_traslado`, etc.)
- Estilos en `<style scoped>` al final del SFC
- **No usar optional chaining (`?.`)** — usar `(err.response && err.response.data)` en su lugar
- **Moment.js** ya está instalado y registrado como filtro global. Usar: `{{ item.creado_en | moment("DD/MM/YYYY HH:mm") }}`

---

## Endpoints de la API

### Traslados empresa

| Método | Endpoint | Body | Respuesta |
|--------|----------|------|-----------|
| GET | `api/TrasladosEmpresa/Listar` | — | Array de traslados con detalles |
| GET | `api/TrasladosEmpresa/Detalle/{guid}` | — | Traslado + detalles + logs + excepciones |
| POST | `api/TrasladosEmpresa/Saliente` | `{ sucursalOrigenId, descripcion, articulos: [{ idarticulo, cantidad }] }` | `{ transferId, numeroTraslado, estado }` |
| POST | `api/TrasladosEmpresa/Entrante` | `{ sucursalDestinoId, productos: [{ idProductoZona, cantidad }] }` | `{ transferId, numeroTraslado, estado }` |
| POST | `api/TrasladosEmpresa/Anular/{guid}` | `{}` | `{ transferId, estado }` |
| GET | `api/TrasladosEmpresa/ProductosZona` | — | `[{ id, nombre, categoria, stock, precio, precioCompra, sku }]` |
| GET | `api/TrasladosEmpresa/Excepciones` | — | `[{ id, transfer_id, nombre_producto, motivo, estado, creado_en }]` |
| POST | `api/TrasladosEmpresa/Excepciones/{id}/Resolver` | `{ idarticulo: int }` | `{ transferId, estado, excepcionId }` |

### Endpoints existentes a reutilizar

| Método | Endpoint | Respuesta |
|--------|----------|-----------|
| GET | `api/Articulos/Sucursal` | `[{ id, name }]` — sucursales de Gema |
| GET | `api/Articulos/ListarTrasladoSucursal/{texto}/{idSucursal}` | `[{ idarticulo, nombre, stock }]` — artículos con stock |
| GET | `api/Articulos/BuscarCodigoIngresoSucursal/{codigo}/{idSucursal}` | `{ idarticulo, nombre, stocks:[{stock}] }` |
| GET | `api/Articulos/Select` | `[{ idarticulo, nombre }]` — para resolver excepciones |

---

## Shapes de respuesta

### TrasladoEmpresaViewModel (GET Listar)

```js
{
  transfer_id: "guid",
  numero_traslado: "GZ-000001",  // puede ser null
  rol: "saliente" | "entrante",
  sistema_contraparte: "ZONA",
  sucursal_id: int | null,
  sucursal_nombre: "Sucursal Central",
  descripcion: "...",
  estado: "EnProceso" | "Completado" | "Error" | "Excepcion" | "Cancelado",
  intentos: 0,
  ultimo_error: null | "...",
  proximo_intento: null | "2026-...",
  creado_en: "2026-07-09T17:32:00",
  actualizado_en: "2026-07-09T17:32:00",
  detalles: [{
    id: 1,
    idarticulo: 123,          // null en entrante antes de resolver
    id_producto_zona: 456,    // null en saliente antes de completar
    nombre_producto: "Camisa azul M",
    cantidad: 5,
    precio_venta: 350.00,
    estado_linea: "Ok" | "Pendiente" | "Error"
  }]
}
```

### TrasladoDetalleViewModel (GET Detalle) — extiende el anterior con:

```js
{
  logs: [{ id, evento, detalle, creado_en }],
  excepciones: [{ id, transfer_id, nombre_producto, motivo, estado, creado_en, resuelto_en }]
}
```

---

## Diseño Visual — Guía de Interfaz

> **IMPORTANTE**: La interfaz debe verse profesional, moderna y responsive. Seguir exactamente el patrón visual de los componentes existentes del proyecto (ver `Ingreso.vue` como referencia): toolbar blanco con título + divider + buscador + botones, tablas con `elevation-1`, dialogs con `v-card`, etc. Pero mejorar la experiencia con chips coloreados, iconos claros y buena organización del espacio.

### Colores de chips por estado del traslado

```js
const ESTADO_COLOR = {
  Completado: 'green',
  EnProceso:  'blue',
  Error:      'orange',
  Excepcion:  'deep-orange',
  Cancelado:  'grey'
}
```

### Colores de chips por estado de línea

- `Ok` → green
- `Pendiente` → blue
- `Error` → red

---

## Componente 1: `TrasladosEmpresa.vue` — Vista principal

### Layout general

```
┌─────────────────────────────────────────────────────────────────────┐
│ TOOLBAR: "Traslados entre Empresas" | [búsqueda] | [EXCEPCIONES] [NUEVO] │
├─────────────────────────────────────────────────────────────────────┤
│ v-data-table — Lista de traslados                                   │
│ Columnas: Opciones | N° Traslado | Tipo | Sucursal | Estado | Fecha │
│                                                                     │
│ • Opciones: icono 👁 ver detalle + icono ✕ anular (si no Cancelado) │
│ • Tipo: v-chip azul "↑ Saliente" / verde "↓ Entrante"              │
│ • Estado: v-chip coloreado según ESTADO_COLOR                       │
│ • Fecha: formateada con moment("DD/MM/YYYY HH:mm")                 │
│ • numero_traslado puede ser null → mostrar "—"                      │
│ • template slot="no-data" → botón "Recargar"                       │
└─────────────────────────────────────────────────────────────────────┘
```

### Dialog "Nuevo Traslado" (v-dialog max-width="900px" persistent)

Usar `v-tabs` de Vuetify 1 con dos pestañas:

```
┌─────────────────────────────────────────────────────────────┐
│ Nuevo Traslado                                          [✕] │
│─────────────────────────────────────────────────────────────│
│ [↑ Saliente] [↓ Entrante]  ← v-tabs                        │
│─────────────────────────────────────────────────────────────│
│                                                             │
│ ═══════ TAB SALIENTE (Gema → Zona) ═══════                 │
│                                                             │
│ ┌──────────────────────┐  ┌────────────────────────────┐    │
│ │ v-select             │  │ v-text-field               │    │
│ │ Sucursal Origen      │  │ Descripción (opcional)     │    │
│ │ (api/Articulos/      │  └────────────────────────────┘    │
│ │  Sucursal)           │                                    │
│ └──────────────────────┘                                    │
│                                                             │
│ ┌──────────────────────────────┐  ┌────────────────────┐    │
│ │ v-text-field                 │  │ v-btn              │    │
│ │ Código de barras             │  │ BUSCAR POR NOMBRE  │    │
│ │ (@keyup.enter → buscar)      │  │ (abre sub-dialog)  │    │
│ └──────────────────────────────┘  └────────────────────┘    │
│                                                             │
│ ┌─────────────────────────────────────────────────────────┐ │
│ │ v-data-table — detallesSaliente (hide-actions)          │ │
│ │ Quitar | Artículo | Stock | Cantidad (editable number)  │ │
│ │                                                         │ │
│ │ • Quitar: v-icon delete rojo                            │ │
│ │ • Cantidad: v-text-field type="number" min="1"          │ │
│ └─────────────────────────────────────────────────────────┘ │
│                                                             │
│                          [ENVIAR A ZONA JEANS] ← v-btn     │
│                           color="success"                   │
│                           :loading="cargando"               │
│                           :disabled si lista vacía          │
│                            o sin sucursal                   │
└─────────────────────────────────────────────────────────────┘

═══════ TAB ENTRANTE (Zona → Gema) ═══════

│ ┌──────────────────────┐                                    │
│ │ v-select             │                                    │
│ │ Sucursal Destino     │                                    │
│ │ (Gema Moda)          │                                    │
│ └──────────────────────┘                                    │
│                                                             │
│ ┌─────────────────────────────────────────────────────────┐ │
│ │ v-autocomplete                                          │ │
│ │ Buscar producto de Zona Jeans                           │ │
│ │ items: productosZona (cargados al abrir tab)            │ │
│ │ item-text="nombre" item-value="id" return-object        │ │
│ │                                                         │ │
│ │ template slot="item": muestra nombre, SKU, stock, $     │ │
│ │ Al seleccionar → push a detallesEntrante si no existe   │ │
│ └─────────────────────────────────────────────────────────┘ │
│                                                             │
│ ┌─────────────────────────────────────────────────────────┐ │
│ │ v-data-table — detallesEntrante (hide-actions)          │ │
│ │ Quitar | Producto | Categoría | Stock Zona | Cantidad   │ │
│ └─────────────────────────────────────────────────────────┘ │
│                                                             │
│                       [RECIBIR EN GEMA MODA] ← v-btn       │
│                        color="success"                      │
│                        :loading="cargando"                  │
└─────────────────────────────────────────────────────────────┘
```

### Sub-dialog "Buscar Artículo en Sucursal" (max-width="800px")

Se abre al presionar "Buscar por nombre". Requiere sucursal seleccionada previamente.

```
┌───────────────────────────────────────────────┐
│ Buscar Artículo en Sucursal                   │
│───────────────────────────────────────────────│
│ v-text-field: Nombre del artículo             │
│ (@keyup.enter → GET ListarTrasladoSucursal)   │
│                                               │
│ v-data-table: Nombre | Stock | Acción         │
│   • Acción: v-btn small "Agregar"             │
│───────────────────────────────────────────────│
│                                    [Cerrar]   │
└───────────────────────────────────────────────┘
```

### Dialog Anular (max-width="500px")

```
┌───────────────────────────────────────────────┐
│ Confirmar anulación                           │
│───────────────────────────────────────────────│
│ ¿Está seguro que desea anular el traslado     │
│ **GZ-000001**?                                │
│───────────────────────────────────────────────│
│                     [Cancelar]  [Anular]      │
│                      grey flat   red flat     │
│                                :loading       │
└───────────────────────────────────────────────┘
```

### Lógica de datos y métodos

```js
data() {
  return {
    traslados: [], search: '', dialog: false, tabActiva: 0, cargando: false,
    // Saliente
    sucursalOrigenId: null, descripcionSaliente: '',
    codigoSaliente: '', // código de barras
    detallesSaliente: [],     // [{ idarticulo, nombre, cantidad, stock }]
    busquedaArticulo: '', articulosBusqueda: [], dialogArticulos: false,
    // Entrante
    sucursalDestinoId: null,
    detallesEntrante: [],     // [{ id, nombre, categoria, stock, precio, cantidad }]
    productosZona: [], productoSeleccionado: null,
    // Comunes
    sucursales: [],           // [{ text, value }]
    // Anulación
    anularModal: false, anularItem: null,
    // Headers de tablas...
  }
},
watch: {
  tabActiva(val) {
    if (val === 1 && this.productosZona.length === 0) this.cargarProductosZona()
  }
},
created() { this.listar(); this.cargarSucursales() },
methods: {
  getConfig()              // { headers: { Authorization: 'Bearer ' + token } }
  listar()                 // GET Listar → this.traslados
  cargarSucursales()       // GET api/Articulos/Sucursal → map a { value: x.id, text: x.name }
  cargarProductosZona()    // GET ProductosZona → this.productosZona
  abrirDialog()            // dialog=true, limpiar
  cerrarDialog()           // dialog=false, limpiar
  limpiar()                // resetear todos los campos

  // Saliente
  buscarCodigoSaliente()   // validar sucursal → GET BuscarCodigoIngresoSucursal → agregarArticulo
                           // El stock viene en: response.data.stocks[0].stock
  buscarArticulosPorNombre() // validar sucursal → GET ListarTrasladoSucursal → articulosBusqueda
  agregarArticulo(art)     // push a detallesSaliente si no existe por idarticulo
  quitarArticulo(index)    // splice

  enviarSaliente()         // Validar: sucursal, lista>0, cantidades>0
                           // POST Saliente con body:
                           // { sucursalOrigenId, descripcion, articulos: [{ idarticulo, cantidad }] }
                           // Respuesta: estado==='Completado' → swal success
                           //            estado==='Error' → swal warning (worker reintentará)

  // Entrante
  agregarProductoZona()    // @change del autocomplete → push a detallesEntrante si no existe por id
  quitarProducto(index)    // splice

  enviarEntrante()         // Validar: sucursal, lista>0, cantidades>0
                           // POST Entrante con body:
                           // { sucursalDestinoId, productos: [{ idProductoZona: d.id, cantidad }] }
                           // Respuesta: estado==='Completado' → swal success
                           //            estado==='Excepcion' → swal warning (bandeja excepciones)

  // Anulación
  confirmarAnular(item)    // anularModal=true, anularItem=item
  anular()                 // POST Anular/{transfer_id} → swal success → listar()

  // Navegación
  verDetalle(item)         // this.$router.push({ name: 'trasladoempresadetalle', params: { id: item.transfer_id } })
  irExcepciones()          // this.$router.push({ name: 'trasladoempresaexcepciones' })

  estadoColor(estado)      // devuelve color del chip
}
```

### Manejo de errores en catch

```js
.catch(err => {
  const msg = (err.response && err.response.data) || 'Error desconocido'
  swal({ title: 'Error', text: msg, icon: 'error' })
})
```

---

## Componente 2: `TrasladoEmpresaDetalle.vue` — Vista de solo lectura

Se navega aquí al hacer click en el ícono 👁 de la lista.

```js
created() {
  const id = this.$route.params.id
  axios.get('api/TrasladosEmpresa/Detalle/' + id, cfg).then(r => { this.traslado = r.data })
}
```

### Layout

```
┌─────────────────────────────────────────────────────────────────┐
│ TOOLBAR: "Traslado GZ-000001"                       [← Volver] │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│ ┌─── v-flex xs12 md6 ───┐  ┌─── v-flex xs12 md6 ───────────┐  │
│ │ v-card "Información"  │  │ v-card "Líneas de detalle"     │  │
│ │                       │  │                                │  │
│ │ • N° Traslado         │  │ v-data-table:                  │  │
│ │ • Tipo: chip saliente │  │ Producto | Cantidad | Precio | │  │
│ │   o entrante          │  │ Estado (chip coloreado)        │  │
│ │ • Estado: chip color  │  │                                │  │
│ │ • Sucursal            │  │                                │  │
│ │ • Sistema contraparte │  │                                │  │
│ │ • Descripción         │  │                                │  │
│ │ • Fecha creación      │  │                                │  │
│ │ • Última actualización│  │                                │  │
│ │ • Intentos            │  │                                │  │
│ │ • Último error (si hay│  │                                │  │
│ │   — texto rojo)       │  │                                │  │
│ │ • Próximo reintento   │  │                                │  │
│ └───────────────────────┘  └────────────────────────────────┘  │
│                                                                 │
│ ┌─── v-flex xs12 ──────────────────────────────────────────────┐│
│ │ v-card "Registro de actividad" (Timeline de logs)            ││
│ │                                                              ││
│ │ v-data-table o v-list:                                       ││
│ │ Evento | Detalle | Fecha                                     ││
│ │ (ej: "iniciado", "completado", "zona_error", "anulado")      ││
│ └──────────────────────────────────────────────────────────────┘│
│                                                                 │
│ ┌─── v-flex xs12 (solo si hay excepciones) ────────────────────┐│
│ │ v-card "Excepciones"                                         ││
│ │                                                              ││
│ │ v-data-table:                                                ││
│ │ Producto | Motivo | Estado | Fecha | Resuelto en             ││
│ └──────────────────────────────────────────────────────────────┘│
└─────────────────────────────────────────────────────────────────┘
```

---

## Componente 3: `TrasladoEmpresaExcepciones.vue` — Bandeja de excepciones

```js
created() {
  axios.get('api/TrasladosEmpresa/Excepciones', cfg).then(r => { this.excepciones = r.data })
}
```

### Layout

```
┌─────────────────────────────────────────────────────────────────┐
│ TOOLBAR: "Bandeja de Excepciones"                   [← Volver] │
├─────────────────────────────────────────────────────────────────┤
│ v-data-table:                                                   │
│ N° Traslado | Producto Zona Jeans | Motivo | Fecha | Acciones   │
│                                                                 │
│ • N° Traslado: link clickeable → navegar a detalle              │
│   (Nota: el endpoint solo devuelve transfer_id, no              │
│    numero_traslado. Mostrar transfer_id cortado o usar link)    │
│ • Motivo: traducir a texto legible:                             │
│   'nombre_excede_100_chars' → 'Nombre demasiado largo (>100)'  │
│   'max_reintentos_alcanzado' → 'Máximo de reintentos alcanzado' │
│ • Acciones: v-btn "Resolver" → abre dialog                     │
│                                                                 │
│ template slot="no-data" → "No hay excepciones pendientes"       │
└─────────────────────────────────────────────────────────────────┘
```

### Dialog Resolver (max-width="600px")

```
┌───────────────────────────────────────────────────────┐
│ Resolver excepción                                    │
│───────────────────────────────────────────────────────│
│                                                       │
│ Producto de Zona Jeans:                               │
│ [nombre_producto]  ← solo lectura                     │
│                                                       │
│ Motivo:                                               │
│ [motivo traducido]  ← solo lectura                    │
│                                                       │
│ Asignar artículo de Gema Moda:                        │
│ ┌───────────────────────────────────────────────────┐ │
│ │ v-autocomplete                                    │ │
│ │ Buscar artículo en Gema (api/Articulos/Select)    │ │
│ │ item-text="nombre" item-value="idarticulo"        │ │
│ └───────────────────────────────────────────────────┘ │
│                                                       │
│───────────────────────────────────────────────────────│
│                       [Cancelar]  [Resolver]          │
│                        grey flat   success            │
│                                   :loading            │
└───────────────────────────────────────────────────────┘
```

**Al confirmar:** `POST api/TrasladosEmpresa/Excepciones/{id}/Resolver` con body `{ idarticulo: int }`
→ Éxito: swal success + recargar lista.

---

## Navegación entre componentes

```js
// Ir al detalle desde la lista:
this.$router.push({ name: 'trasladoempresadetalle', params: { id: item.transfer_id } })

// Ir a excepciones:
this.$router.push({ name: 'trasladoempresaexcepciones' })

// Volver desde detalle o excepciones:
this.$router.back()
```

---

## Notas de implementación

1. **No inventar endpoints.** Usar exactamente los listados aquí.
2. **Sucursales:** `api/Articulos/Sucursal` → `[{ id, name }]` → mapear a `{ value: x.id, text: x.name }`.
3. **Artículos para saliente:** usar `api/Articulos/ListarTrasladoSucursal/{texto}/{idSucursal}`. Requiere sucursal seleccionada. Si no, mostrar swal warning.
4. **Código de barras:** `api/Articulos/BuscarCodigoIngresoSucursal/{codigo}/{idSucursal}` → el stock viene en `data.stocks[0].stock`.
5. **Evitar duplicados:** verificar por `idarticulo` (saliente) o `id` (entrante) antes de push.
6. **Cantidad mínima 1:** validar en el método enviar, no solo en el campo.
7. **`numero_traslado` puede ser null** → mostrar `—`.
8. **No usar optional chaining (`?.`)** → usar `&&` siempre.
9. **Vuetify 1 `v-autocomplete`:** el prop para filtrar es `:search-input.sync="busqueda"`.
