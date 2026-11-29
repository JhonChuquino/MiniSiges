# Tarjetas de tareas del microexperimento

Cada integrante hace **2 tareas en la tanda A y 2 en la tanda B**. Las tareas vienen en pares comparables
(mismo tipo y tamaño); en cada par, una tarea se sorteó a la tanda A y la otra a la B (semilla 20261129).

| Código | Integrante |
|---|---|
| P1 | Aldana Medina Ortiz |
| P2 | Victor Adrian Orihuela Asplicueta |
| P3 | Jhon Jairo Chuquino Sifuentes |
| P4 | Axel Fernando Acharte Bernales |
| P5 | Jheyson Jhordy Huarauya Riquelme |

## Asignación

| Tarea | Título | Par | Tanda | Responsable | Revisor (solo B) | Archivo |
|---|---|---|---|---|---|---|
| T02 | Validar DNI | 1 | A | P1 | — | `src/MiniSiges/Tareas/T02_ValidadorDni.cs` |
| T03 | Calcular IGV | 2 | A | P1 | — | `src/MiniSiges/Tareas/T03_CalculadoraIgv.cs` |
| T06 | Registrar devolución | 3 | A | P2 | — | `src/MiniSiges/Tareas/T06_GestorDevolucion.cs` |
| T07 | Buscar clientes por nombre | 4 | A | P2 | — | `src/MiniSiges/Tareas/T07_BuscadorClientes.cs` |
| T10 | Subtotal por categoría | 5 | A | P3 | — | `src/MiniSiges/Tareas/T10_ResumenCategorias.cs` |
| T11 | Número de factura | 6 | A | P3 | — | `src/MiniSiges/Tareas/T11_FormatoFactura.cs` |
| T13 | Validar email | 7 | A | P4 | — | `src/MiniSiges/Tareas/T13_ValidadorEmail.cs` |
| T16 | Fecha de entrega | 8 | A | P4 | — | `src/MiniSiges/Tareas/T16_CalendarioEntrega.cs` |
| T18 | Cambiar estado de pedido | 9 | A | P5 | — | `src/MiniSiges/Tareas/T18_TransicionPedido.cs` |
| T20 | Top N clientes | 10 | A | P5 | — | `src/MiniSiges/Tareas/T20_RankingClientes.cs` |
| T01 | Validar RUC | 1 | B | P1 | P5 | `src/MiniSiges/Tareas/T01_ValidadorRuc.cs` |
| T04 | Aplicar descuento | 2 | B | P1 | P5 | `src/MiniSiges/Tareas/T04_CalculadoraDescuento.cs` |
| T05 | Reservar stock | 3 | B | P2 | P1 | `src/MiniSiges/Tareas/T05_GestorReserva.cs` |
| T08 | Buscar productos por código | 4 | B | P2 | P1 | `src/MiniSiges/Tareas/T08_BuscadorProductos.cs` |
| T09 | Total de una venta | 5 | B | P3 | P2 | `src/MiniSiges/Tareas/T09_TotalesVenta.cs` |
| T12 | Número de boleta | 6 | B | P3 | P2 | `src/MiniSiges/Tareas/T12_FormatoBoleta.cs` |
| T14 | Validar celular | 7 | B | P4 | P3 | `src/MiniSiges/Tareas/T14_ValidadorTelefono.cs` |
| T15 | Vencimiento de crédito | 8 | B | P4 | P3 | `src/MiniSiges/Tareas/T15_CalendarioCredito.cs` |
| T17 | Cambiar estado de venta | 9 | B | P5 | P4 | `src/MiniSiges/Tareas/T17_TransicionVenta.cs` |
| T19 | Top N productos | 10 | B | P5 | P4 | `src/MiniSiges/Tareas/T19_RankingProductos.cs` |

## Especificación de cada tarea

### T01 · Validar RUC — tanda B, P1

Clase `ValidadorRuc` en `src/MiniSiges/Tareas/T01_ValidadorRuc.cs`

```csharp
public static bool EsValido(string? ruc)
```

- Devuelve true si el RUC tiene exactamente 11 dígitos numéricos.
- Debe empezar con 10, 15, 17 o 20; cualquier otro prefijo es inválido.
- Se ignoran los espacios al inicio y al final.
- null, cadena vacía o con letras/guiones → false.

Prueba rápida: `dotnet run --project pruebas/MiniSiges.Pruebas -- T01`

### T02 · Validar DNI — tanda A, P1

Clase `ValidadorDni` en `src/MiniSiges/Tareas/T02_ValidadorDni.cs`

```csharp
public static bool EsValido(string? dni)
```

- Devuelve true si el DNI tiene exactamente 8 dígitos numéricos.
- Se ignoran los espacios al inicio y al final.
- Espacios internos, letras o guiones → false.
- null o cadena vacía → false.

Prueba rápida: `dotnet run --project pruebas/MiniSiges.Pruebas -- T02`

### T03 · Calcular IGV — tanda A, P1

Clase `CalculadoraIgv` en `src/MiniSiges/Tareas/T03_CalculadoraIgv.cs`

```csharp
public static decimal Calcular(decimal baseImponible)
```

- Devuelve el IGV (18 %) de la base imponible.
- Redondea a 2 decimales con MidpointRounding.AwayFromZero.
- Base 0 → 0.
- Base negativa → ArgumentException.

Prueba rápida: `dotnet run --project pruebas/MiniSiges.Pruebas -- T03`

### T04 · Aplicar descuento — tanda B, P1

Clase `CalculadoraDescuento` en `src/MiniSiges/Tareas/T04_CalculadoraDescuento.cs`

```csharp
public static decimal Aplicar(decimal monto, decimal porcentaje)
```

- Devuelve el monto final después de aplicar el porcentaje de descuento.
- Redondea a 2 decimales con MidpointRounding.AwayFromZero.
- El porcentaje debe estar entre 0 y 50 (ambos incluidos); fuera de rango → ArgumentOutOfRangeException.
- Monto negativo → ArgumentException.

Prueba rápida: `dotnet run --project pruebas/MiniSiges.Pruebas -- T04`

### T05 · Reservar stock — tanda B, P2

Clase `GestorReserva` en `src/MiniSiges/Tareas/T05_GestorReserva.cs`

```csharp
public static void Reservar(Producto producto, int cantidad)
```

- Resta la cantidad del stock del producto.
- cantidad ≤ 0 → ArgumentException.
- Si la cantidad supera el stock → InvalidOperationException y el stock NO cambia.
- Se puede reservar exactamente todo el stock (queda en 0).

Prueba rápida: `dotnet run --project pruebas/MiniSiges.Pruebas -- T05`

### T06 · Registrar devolución — tanda A, P2

Clase `GestorDevolucion` en `src/MiniSiges/Tareas/T06_GestorDevolucion.cs`

```csharp
public static void Devolver(Producto producto, int cantidad, int cantidadVendida)
```

- Suma la cantidad devuelta al stock del producto.
- cantidad ≤ 0 → ArgumentException.
- Si la cantidad supera la cantidad vendida → InvalidOperationException y el stock NO cambia.
- Se puede devolver exactamente lo vendido.

Prueba rápida: `dotnet run --project pruebas/MiniSiges.Pruebas -- T06`

### T07 · Buscar clientes por nombre — tanda A, P2

Clase `BuscadorClientes` en `src/MiniSiges/Tareas/T07_BuscadorClientes.cs`

```csharp
public static List<Cliente> PorNombre(IEnumerable<Cliente> clientes, string? texto)
```

- Devuelve los clientes cuyo Nombre CONTIENE el texto.
- Sin distinguir mayúsculas ni tildes ("jose" encuentra a "José").
- Ignora espacios al inicio y al final del texto; texto null o vacío → lista vacía.
- Resultado ordenado por Nombre ascendente. clientes null → ArgumentNullException.

Prueba rápida: `dotnet run --project pruebas/MiniSiges.Pruebas -- T07`

### T08 · Buscar productos por código — tanda B, P2

Clase `BuscadorProductos` en `src/MiniSiges/Tareas/T08_BuscadorProductos.cs`

```csharp
public static List<Producto> PorCodigo(IEnumerable<Producto> productos, string? prefijo)
```

- Devuelve los productos cuyo Codigo EMPIEZA con el prefijo.
- Sin distinguir mayúsculas ("beb" encuentra "BEB-001").
- Ignora espacios al inicio y al final del prefijo; prefijo null o vacío → lista vacía.
- Resultado ordenado por Codigo ascendente. productos null → ArgumentNullException.

Prueba rápida: `dotnet run --project pruebas/MiniSiges.Pruebas -- T08`

### T09 · Total de una venta — tanda B, P3

Clase `TotalesVenta` en `src/MiniSiges/Tareas/T09_TotalesVenta.cs`

```csharp
public static decimal Total(Venta venta)
```

- Total = suma de subtotales de las líneas (Precio × Cantidad) + IGV 18 % sobre esa suma.
- El IGV se redondea a 2 decimales (AwayFromZero) antes de sumarlo.
- Venta sin líneas → 0. Venta en estado Anulada → 0.
- venta null → ArgumentNullException.

Prueba rápida: `dotnet run --project pruebas/MiniSiges.Pruebas -- T09`

### T10 · Subtotal por categoría — tanda A, P3

Clase `ResumenCategorias` en `src/MiniSiges/Tareas/T10_ResumenCategorias.cs`

```csharp
public static Dictionary<string, decimal> SubtotalPorCategoria(Venta venta)
```

- Agrupa las líneas por Categoria del producto y suma Precio × Cantidad (sin IGV).
- Las categorías se agrupan sin distinguir mayúsculas; la clave es la categoría tal como aparece la primera vez.
- Venta sin líneas o Anulada → diccionario vacío.
- venta null → ArgumentNullException.

Prueba rápida: `dotnet run --project pruebas/MiniSiges.Pruebas -- T10`

### T11 · Número de factura — tanda A, P3

Clase `FormatoFactura` en `src/MiniSiges/Tareas/T11_FormatoFactura.cs`

```csharp
public static string Formatear(int serie, int numero)
```

- Devuelve "F" + serie con 3 dígitos + "-" + número con 8 dígitos. Ej.: (1, 123) → "F001-00000123".
- serie válida: 1 a 999; fuera de rango → ArgumentOutOfRangeException.
- numero válido: 1 a 99 999 999; fuera de rango → ArgumentOutOfRangeException.
- Sin espacios en el resultado.

Prueba rápida: `dotnet run --project pruebas/MiniSiges.Pruebas -- T11`

### T12 · Número de boleta — tanda B, P3

Clase `FormatoBoleta` en `src/MiniSiges/Tareas/T12_FormatoBoleta.cs`

```csharp
public static string Formatear(int serie, int numero)
```

- Devuelve "B" + serie con 3 dígitos + "-" + número con 8 dígitos. Ej.: (2, 45) → "B002-00000045".
- serie válida: 1 a 999; fuera de rango → ArgumentOutOfRangeException.
- numero válido: 1 a 99 999 999; fuera de rango → ArgumentOutOfRangeException.
- Sin espacios en el resultado.

Prueba rápida: `dotnet run --project pruebas/MiniSiges.Pruebas -- T12`

### T13 · Validar email — tanda A, P4

Clase `ValidadorEmail` en `src/MiniSiges/Tareas/T13_ValidadorEmail.cs`

```csharp
public static bool EsValido(string? email)
```

- Debe tener exactamente un '@', con texto antes y después.
- El dominio (después de '@') debe contener al menos un '.', y no puede empezar ni terminar con '.'.
- No puede contener espacios (en ninguna posición).
- null o vacío → false.

Prueba rápida: `dotnet run --project pruebas/MiniSiges.Pruebas -- T13`

### T14 · Validar celular — tanda B, P4

Clase `ValidadorTelefono` en `src/MiniSiges/Tareas/T14_ValidadorTelefono.cs`

```csharp
public static bool EsValido(string? telefono)
```

- Celular peruano: 9 dígitos que empiezan con 9.
- Se acepta el prefijo opcional "+51" al inicio.
- Se aceptan espacios entre grupos ("+51 987 654 321"); cualquier otro carácter → false.
- null o vacío → false.

Prueba rápida: `dotnet run --project pruebas/MiniSiges.Pruebas -- T14`

### T15 · Vencimiento de crédito — tanda B, P4

Clase `CalendarioCredito` en `src/MiniSiges/Tareas/T15_CalendarioCredito.cs`

```csharp
public static DateTime FechaVencimiento(DateTime emision, int dias)
```

- Vencimiento = fecha de emisión (solo la fecha, sin hora) + dias calendario.
- Si cae sábado o domingo, se mueve al lunes siguiente.
- dias válido: 1 a 90; fuera de rango → ArgumentOutOfRangeException.
- El resultado no tiene hora (00:00).

Prueba rápida: `dotnet run --project pruebas/MiniSiges.Pruebas -- T15`

### T16 · Fecha de entrega — tanda A, P4

Clase `CalendarioEntrega` en `src/MiniSiges/Tareas/T16_CalendarioEntrega.cs`

```csharp
public static DateTime FechaEntrega(DateTime pedido, int diasHabiles)
```

- Suma diasHabiles a la fecha del pedido (solo la fecha); son hábiles de lunes a sábado.
- Los domingos no cuentan; el resultado nunca es domingo.
- diasHabiles válido: ≥ 1; si no → ArgumentOutOfRangeException.
- El resultado no tiene hora (00:00).

Prueba rápida: `dotnet run --project pruebas/MiniSiges.Pruebas -- T16`

### T17 · Cambiar estado de venta — tanda B, P5

Clase `TransicionVenta` en `src/MiniSiges/Tareas/T17_TransicionVenta.cs`

```csharp
public static void Cambiar(Venta venta, EstadoVenta nuevo)
```

- Permitidas: Pendiente → Pagada o Anulada; Pagada → Entregada o Anulada.
- Anulada y Entregada son finales: no cambian a ningún estado.
- Transición no permitida (incluido el mismo estado) → InvalidOperationException y el estado NO cambia.
- venta null → ArgumentNullException.

Prueba rápida: `dotnet run --project pruebas/MiniSiges.Pruebas -- T17`

### T18 · Cambiar estado de pedido — tanda A, P5

Clase `TransicionPedido` en `src/MiniSiges/Tareas/T18_TransicionPedido.cs`

```csharp
public static void Cambiar(Pedido pedido, EstadoPedido nuevo)
```

- Permitidas: Registrado → EnPreparacion o Cancelado; EnPreparacion → Despachado o Cancelado; Despachado → Entregado.
- Entregado y Cancelado son finales: no cambian a ningún estado.
- Transición no permitida (incluido el mismo estado) → InvalidOperationException y el estado NO cambia.
- pedido null → ArgumentNullException.

Prueba rápida: `dotnet run --project pruebas/MiniSiges.Pruebas -- T18`

### T19 · Top N productos — tanda B, P5

Clase `RankingProductos` en `src/MiniSiges/Tareas/T19_RankingProductos.cs`

```csharp
public static List<(string Codigo, int Cantidad)> Top(IEnumerable<Venta> ventas, int n)
```

- Suma la cantidad vendida por código de producto y devuelve los n primeros, de mayor a menor.
- Se excluyen las ventas Anuladas.
- Empate en cantidad → ordenar por Codigo ascendente. Si hay menos de n productos, devuelve los que haya.
- n ≤ 0 → ArgumentOutOfRangeException. ventas null → ArgumentNullException.

Prueba rápida: `dotnet run --project pruebas/MiniSiges.Pruebas -- T19`

### T20 · Top N clientes — tanda A, P5

Clase `RankingClientes` en `src/MiniSiges/Tareas/T20_RankingClientes.cs`

```csharp
public static List<(string Nombre, decimal Monto)> Top(IEnumerable<Venta> ventas, int n)
```

- Suma el monto (Precio × Cantidad, sin IGV) por cliente y devuelve los n primeros, de mayor a menor.
- Se excluyen las ventas Anuladas. Agrupar por Cliente.Id; mostrar Cliente.Nombre.
- Empate en monto → ordenar por Nombre ascendente. Si hay menos de n clientes, devuelve los que haya.
- n ≤ 0 → ArgumentOutOfRangeException. ventas null → ArgumentNullException.

Prueba rápida: `dotnet run --project pruebas/MiniSiges.Pruebas -- T20`
