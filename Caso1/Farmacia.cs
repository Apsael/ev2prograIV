namespace Caso1;

public class Farmacia
{
    private readonly List<Producto> productos = new List<Producto>
    {
        new Producto { Nombre = "Paracetamol 500 mg", Precio = 1.50m, Stock = 30, Minimo = 5 },
        new Producto { Nombre = "Amoxicilina 500 mg", Precio = 3.00m, Stock = 12, Minimo = 5 },
        new Producto { Nombre = "Ibuprofeno 400 mg", Precio = 2.00m, Stock = 40, Minimo = 10 },
    };

    private readonly Dictionary<string, IDescuento> descuentos;
    private readonly List<IStockObserver> observadores = new();

    public Farmacia(IEnumerable<IDescuento> descuentosIniciales)
    {
        descuentos = descuentosIniciales.ToDictionary(d => d.TipoCliente, d => d);
    }

    public void AgregarObservador(IStockObserver observador)
    {
        observadores.Add(observador);
    }

    public void Vender(string nombre, int cantidad, string tipoCliente)
    {
        Producto p = productos.Find(x => x.Nombre == nombre)!;
        decimal importe = p.Precio * cantidad;

        if (!descuentos.TryGetValue(tipoCliente, out var estrategia))
        {
            throw new ArgumentException($"Tipo de cliente no soportado: {tipoCliente}");
        }

        decimal descuento = estrategia.Calcular(importe);
        decimal total = importe - descuento;
        p.Stock -= cantidad;
        Console.WriteLine($"Venta: {cantidad} x {nombre} ({tipoCliente}) = Bs {total:0.00}");

        if (p.Stock <= p.Minimo)
        {
            foreach (var obs in observadores)
            {
                obs.Notificar(p);
            }
        }
    }
}
