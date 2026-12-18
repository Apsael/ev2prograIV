namespace Caso1;

public interface IDescuento
{
    string TipoCliente { get; }
    decimal Calcular(decimal importe);
}
