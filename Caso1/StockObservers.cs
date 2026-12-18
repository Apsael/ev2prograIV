namespace Caso1;

public interface IStockObserver
{
    void Notificar(Producto producto);
}

public class AvisoCompras : IStockObserver
{
    public void Notificar(Producto producto)
    {
        Console.WriteLine($"  [Compras] Pedir reposición de {producto.Nombre}: quedan {producto.Stock}");
    }
}

public class AvisoRegente : IStockObserver
{
    public void Notificar(Producto producto)
    {
        Console.WriteLine($"  [Regente] Stock bajo de {producto.Nombre}");
    }
}

public class AvisoDuena : IStockObserver
{
    public void Notificar(Producto producto)
    {
        Console.WriteLine($"  [Dueña] Stock bajo de {producto.Nombre}");
    }
}
