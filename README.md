# Evaluación 2 - Programación IV (Caso 1)

Proyecto: `Caso1` (consola .NET)

## Enunciado (resumen)
El programa registra ventas de mostrador en una farmacia: calcula descuento según tipo de cliente, descuenta stock y avisa cuando un producto llega a su mínimo. El programa funciona, pero el diseño original hace costoso agregar cambios.

**Cambios solicitados para demostrar el diseño:**
1. Agregar el tipo de cliente `CONVENIO` (15% de descuento) **sin modificar** el método `Vender`.
2. Agregar un tercer aviso de stock bajo `[Dueña] ...` **sin modificar** la clase `Farmacia`.

## Problemas de diseño identificados (antes)

1. **Violación de OCP (Open/Closed) por `if/else` de tipos de cliente en `Vender`**  
   - Ubicación: `docs/Program.antes.cs`, método `Farmacia.Vender`.
   - El cálculo de descuento depende de una cadena `tipoCliente` con una cadena de `if/else if`.  
   - Para agregar `CONVENIO` había que modificar `Vender`, con riesgo de romper lógica existente.
   - También mezcla responsabilidades: `Vender` decide *qué* descuento aplica y *cómo* se calcula.

2. **Acoplamiento rígido de notificaciones de stock bajo (violación de OCP / falta de abstracción)**  
   - Ubicación: `docs/Program.antes.cs`, bloque `if (p.Stock <= p.Minimo)`.
   - Los avisos `[Compras]` y `[Regente]` están "hardcodeados" dentro de `Farmacia`.  
   - Para agregar un tercer aviso (`[Dueña]`) había que modificar `Farmacia`.
   - `Farmacia` conoce detalles concretos de notificación en vez de depender de una abstracción.

## Patrones aplicados

- **Strategy** (para descuentos): se define `IDescuento` y una estrategia por tipo (`DescuentoNormal`, `DescuentoTerceraEdad`, `DescuentoSeguro`, `DescuentoEmpleado`, `DescuentoConvenio`). `Farmacia` recibe un diccionario de estrategias y delega el cálculo. Agregar un tipo nuevo es crear una clase y registrarla, **sin tocar `Vender`**.
- **Observer** (para avisos de stock bajo): se define `IStockObserver` con implementaciones `AvisoCompras`, `AvisoRegente`, `AvisoDuena`. `Farmacia` mantiene una lista de observadores y los notifica cuando `Stock <= Minimo`. Agregar un aviso nuevo es crear/registrar otro observador, **sin tocar `Farmacia`**.

## Estructura (después)

```
Caso1/
  Caso1.csproj
  Program.cs            # composición + casos de prueba
  Producto.cs           # entidad
  IDescuento.cs         # Strategy (contrato)
  Descuentos.cs         # estrategias concretas (incluye CONVENIO)
  StockObservers.cs     # Observer (contrato + Compras/Regente/Dueña)
  Farmacia.cs           # lógica de venta; delega en Strategy/Observer
docs/
  Program.antes.cs      # copia del código original (sin tocar)
  captura-antes.png
  captura-despues.png
```

## Cómo ejecutar

```bash
cd Caso1
dotnet run
```

## Salida original (antes de reorganizar)
La salida base solicitada por el enunciado se mantiene idéntica:

```
Venta: 20 x Paracetamol 500 mg (NORMAL) = Bs 30.00
Venta: 10 x Amoxicilina 500 mg (TERCERA_EDAD) = Bs 24.00
  [Compras] Pedir reposición de Amoxicilina 500 mg: quedan 2
  [Regente] Stock bajo de Amoxicilina 500 mg
Venta: 8 x Paracetamol 500 mg (SEGURO) = Bs 3.60
  [Compras] Pedir reposición de Paracetamol 500 mg: quedan 2
  [Regente] Stock bajo de Paracetamol 500 mg
Venta: 5 x Ibuprofeno 400 mg (EMPLEADO) = Bs 9.00
```

## Demostración de los dos cambios

Al final de `Program.cs` se agregan:
- Registro del observador `AvisoDuena` (sin modificar `Farmacia`).
- Una venta con tipo `CONVENIO` (sin modificar `Vender`), que además deja el stock en mínimo para mostrar los 3 avisos.

Salida completa tras la refactorización:

```
Venta: 20 x Paracetamol 500 mg (NORMAL) = Bs 30.00
Venta: 10 x Amoxicilina 500 mg (TERCERA_EDAD) = Bs 24.00
  [Compras] Pedir reposición de Amoxicilina 500 mg: quedan 2
  [Regente] Stock bajo de Amoxicilina 500 mg
Venta: 8 x Paracetamol 500 mg (SEGURO) = Bs 3.60
  [Compras] Pedir reposición de Paracetamol 500 mg: quedan 2
  [Regente] Stock bajo de Paracetamol 500 mg
Venta: 5 x Ibuprofeno 400 mg (EMPLEADO) = Bs 9.00
Venta: 25 x Ibuprofeno 400 mg (CONVENIO) = Bs 42.50
  [Compras] Pedir reposición de Ibuprofeno 400 mg: quedan 10
  [Regente] Stock bajo de Ibuprofeno 400 mg
  [Dueña] Stock bajo de Ibuprofeno 400 mg
```

## Capturas

### Antes (código original)
![Salida antes](docs/captura-antes.png)

### Después (refactor + CONVENIO + aviso Dueña)
![Salida después](docs/captura-despues.png)

## Justificación breve (para la hoja de respuestas)

- **Problema 1 (descuentos):** `Vender` concentraba reglas por tipo de cliente con `if/else` sobre strings. *Patrón: Strategy.* Cada descuento es una clase que implementa `IDescuento`. `Vender` solo pide `Calcular(importe)`. Se agrega `DescuentoConvenio` y se registra en `Program.cs` sin tocar `Vender`.
- **Problema 2 (avisos):** `Farmacia` imprimía avisos concretos dentro de un `if`. *Patrón: Observer.* `Farmacia` notifica a una lista de `IStockObserver`. Se agrega `AvisoDuena` y se registra con `AgregarObservador` sin tocar `Farmacia`.
