# Prompt: Integración Zona Jeans ↔ Gema Moda (S2S)

## Contexto

El backend de **Gema Moda** (`GM-backend`, ASP.NET Core 2.1) es el orquestador maestro de los
traslados de inventario entre ambas empresas. Se conecta directamente a ambas BDs y ejecuta
toda la lógica transaccional.

El backend de **Zona Jeans** (Clean Architecture, .NET Core) actúa como **proxy S2S**: recibe
peticiones del frontend de Zona, las valida, y las reenvía a la API de Gema con la API Key
correspondiente. No debe tocar directamente las tablas `traslado_empresa*` ni los SPs de stock.

---

## Autenticación S2S

Todas las llamadas de Zona Jeans a Gema usan el header:

```
X-Api-Key: {clave-acordada}
```

Guardar en `appsettings.json` (producción: variable de entorno):

```json
"GemaModaApi": {
  "BaseUrl": "https://gema-moda-url/",
  "ApiKey": "REEMPLAZAR_CON_VARIABLE_DE_ENTORNO"
}
```

---

## Endpoints de Gema que consume Zona Jeans

### 1. Enviar stock a Gema

```
POST {BaseUrl}/api/TrasladosEmpresa/Entrante
X-Api-Key: {ApiKey}
Content-Type: application/json

{
  "sucursalDestinoId": 1,
  "productos": [
    { "idProductoZona": 10, "cantidad": 5 },
    { "idProductoZona": 22, "cantidad": 3 }
  ]
}
```

**Respuestas:**
- `200 { transferId, numeroTraslado, estado: "Completado" }` → éxito total
- `200 { transferId, estado: "Excepcion", mensaje }` → parcial (hay productos con nombre >100 chars en bandeja de excepciones de Gema)
- `400 string` → validación fallida (stock insuficiente, producto inactivo, etc.)
- `401` → API Key inválida

> ⚠️ **NO ejecutar** `sp_zona_restar_stock` ni hacer `TrasladosEmpresa.Add()` manualmente.
> Gema ya hace todo eso internamente. Si lo duplicas, el stock quedará en negativo.

---

### 2. Consultar historial de traslados (paginado)

```
GET {BaseUrl}/api/TrasladosEmpresa/TrasladosZona
X-Api-Key: {ApiKey}

Query params (todos opcionales):
  rol       = "saliente" | "entrante"   ← perspectiva de Gema
  estado    = "Completado" | "Error" | "EnProceso" | "Excepcion" | "Cancelado"
  numero    = "GZ-000"                  ← búsqueda parcial por número de traslado
  pagina    = 1                         ← default 1
  porPagina = 10                        ← default 10, máx 100
```

**Respuesta `200`:**

```json
{
  "total": 45,
  "pagina": 1,
  "porPagina": 10,
  "traslados": [
    {
      "transfer_id": "guid",
      "numero_traslado": "GZ-000001",
      "rol_gema": "saliente",
      "rol_zona": "entrante",
      "sucursal_nombre": "Sucursal Central",
      "descripcion": "...",
      "estado": "Completado",
      "intentos": 0,
      "ultimo_error": null,
      "proximo_intento": null,
      "creado_en": "2026-07-09T17:32:00",
      "actualizado_en": "2026-07-09T17:32:00",
      "detalles": [
        {
          "id": 1,
          "nombre_producto": "Camisa azul M",
          "cantidad": 5,
          "precio_venta": 350.00,
          "idarticulo": 123,
          "id_producto_zona": 456,
          "estado_linea": "Ok"
        }
      ]
    }
  ]
}
```

**Interpretación del campo `rol` desde la perspectiva de Zona Jeans:**

| `rol` en Gema | Significado para Zona |
|---|---|
| `saliente` | Gema envió stock → Zona **recibió** |
| `entrante` | Zona envió stock → Gema **recibió** |

---

### 3. Anular un traslado

```
POST {BaseUrl}/api/TrasladosEmpresa/Anular/{transfer_id}
X-Api-Key: {ApiKey}
Content-Type: application/json

{}
```

**Respuestas:**
- `200 { transferId, estado: "Cancelado" }` → anulación exitosa, stock restaurado en ambas BDs
- `400 string` → no se puede anular (stock ya vendido, ya estaba cancelado, tiene excepciones pendientes)

---

## Implementación en Clean Architecture

### DTOs — `ZonaJeans.POS.Application/DTOs/Traslados/`

```csharp
// Request al crear un traslado saliente desde Zona hacia Gema
public class TrasladoSalienteRequest
{
    public int SucursalDestinoId { get; set; }
    public List<DetalleProductoDto> Productos { get; set; }
}

public class DetalleProductoDto
{
    public int IdProductoZona { get; set; }
    public int Cantidad { get; set; }
}

// Query para listar traslados
public class TrasladosZonaQuery
{
    public string Rol { get; set; }
    public string Estado { get; set; }
    public string Numero { get; set; }
    public int Pagina { get; set; } = 1;
    public int PorPagina { get; set; } = 10;
}

// Respuesta paginada de Gema
public class TrasladosPagedResponse
{
    public int Total { get; set; }
    public int Pagina { get; set; }
    public int PorPagina { get; set; }
    public List<TrasladoDto> Traslados { get; set; }
}

public class TrasladoDto
{
    public Guid TransferId { get; set; }
    public string NumeroTraslado { get; set; }
    public string RolGema { get; set; }   // perspectiva de Gema: "saliente" | "entrante"
    public string RolZona { get; set; }   // perspectiva de Zona (invertido): "entrante" | "saliente"
    public string SucursalNombre { get; set; }
    public string Descripcion { get; set; }
    public string Estado { get; set; }
    public string UltimoError { get; set; }
    public DateTime CreadoEn { get; set; }
    public DateTime ActualizadoEn { get; set; }
    public List<DetalleLineaDto> Detalles { get; set; }
}

public class DetalleLineaDto
{
    public long Id { get; set; }
    public string NombreProducto { get; set; }
    public int Cantidad { get; set; }
    public decimal? PrecioVenta { get; set; }
    public int? IdProductoZona { get; set; }
    public string EstadoLinea { get; set; }
}

public class TrasladoResultado
{
    public Guid TransferId { get; set; }
    public string NumeroTraslado { get; set; }
    public string Estado { get; set; }
    public string Mensaje { get; set; }
}
```

---

### Interfaz — `ZonaJeans.POS.Application/Interfaces/`

```csharp
public interface IGemaModaIntegrationService
{
    Task<TrasladoResultado> EnviarTrasladoAGemaAsync(TrasladoSalienteRequest request);
    Task<TrasladosPagedResponse> ObtenerTrasladosAsync(TrasladosZonaQuery query);
    Task<TrasladoResultado> AnularTrasladoAsync(Guid transferId);
}
```

---

### Implementación HTTP — `ZonaJeans.POS.Infrastructure/Services/GemaModaIntegrationService.cs`

```csharp
public class GemaModaIntegrationService : IGemaModaIntegrationService
{
    private readonly HttpClient _http;

    public GemaModaIntegrationService(IHttpClientFactory factory)
    {
        _http = factory.CreateClient("GemaModa");
    }

    public async Task<TrasladoResultado> EnviarTrasladoAGemaAsync(TrasladoSalienteRequest request)
    {
        var body = new
        {
            sucursalDestinoId = request.SucursalDestinoId,
            productos = request.Productos.Select(p => new
            {
                idProductoZona = p.IdProductoZona,
                cantidad       = p.Cantidad
            })
        };

        var response = await _http.PostAsJsonAsync("api/TrasladosEmpresa/Entrante", body);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException(error);
        }

        return await response.Content.ReadAsAsync<TrasladoResultado>();
    }

    public async Task<TrasladosPagedResponse> ObtenerTrasladosAsync(TrasladosZonaQuery query)
    {
        var url = $"api/TrasladosEmpresa/TrasladosZona?pagina={query.Pagina}&porPagina={query.PorPagina}";
        if (!string.IsNullOrEmpty(query.Rol))    url += $"&rol={query.Rol}";
        if (!string.IsNullOrEmpty(query.Estado)) url += $"&estado={query.Estado}";
        if (!string.IsNullOrEmpty(query.Numero)) url += $"&numero={Uri.EscapeDataString(query.Numero)}";

        var response = await _http.GetAsync(url);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsAsync<TrasladosPagedResponse>();
    }

    public async Task<TrasladoResultado> AnularTrasladoAsync(Guid transferId)
    {
        var response = await _http.PostAsJsonAsync($"api/TrasladosEmpresa/Anular/{transferId}", new { });

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException(error);
        }

        return await response.Content.ReadAsAsync<TrasladoResultado>();
    }
}
```

---

### Registro en DI — `Startup.cs` o `Program.cs`

```csharp
services.AddHttpClient("GemaModa", client =>
{
    client.BaseAddress = new Uri(Configuration["GemaModaApi:BaseUrl"]);
    client.DefaultRequestHeaders.Add("X-Api-Key", Configuration["GemaModaApi:ApiKey"]);
    client.Timeout = TimeSpan.FromSeconds(30);
});

services.AddScoped<IGemaModaIntegrationService, GemaModaIntegrationService>();
```

---

### Controller — `ZonaJeans.POS.WebAPI/Controllers/TrasladosEmpresaController.cs`

```csharp
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TrasladosEmpresaController : ControllerBase
{
    private readonly IGemaModaIntegrationService _gema;

    public TrasladosEmpresaController(IGemaModaIntegrationService gema)
    {
        _gema = gema;
    }

    // Zona envía stock a Gema
    [HttpPost("saliente")]
    public async Task<IActionResult> Saliente([FromBody] TrasladoSalienteRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            var resultado = await _gema.EnviarTrasladoAGemaAsync(request);
            return Ok(resultado);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // Historial paginado con búsqueda por número
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] TrasladosZonaQuery query)
    {
        try
        {
            var resultado = await _gema.ObtenerTrasladosAsync(query);
            return Ok(resultado);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // Anular traslado
    [HttpPost("{transferId}/anular")]
    public async Task<IActionResult> Anular([FromRoute] Guid transferId)
    {
        try
        {
            var resultado = await _gema.AnularTrasladoAsync(transferId);
            return Ok(resultado);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
```

---

## Reglas que NO romper

1. **Nunca** llamar a `sp_zona_restar_stock` / `sp_zona_sumar_stock` en este flujo — Gema los ejecuta.
2. **Nunca** insertar en `traslado_empresa` / `traslado_empresa_detalle` de Zona manualmente — Gema escribe directo a la BD de Zona.
3. La validación de stock disponible antes de enviar es **opcional** (Gema la hace de todas formas y devuelve `400` si falla). Si la quieres como UX para el usuario de Zona, hazla como una consulta de lectura previa, no como una operación de escritura.
4. El `transfer_id` que devuelve Gema es el identificador compartido entre ambos sistemas — guardarlo si Zona necesita hacer seguimiento propio.
