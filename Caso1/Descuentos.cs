namespace Caso1;

public class DescuentoNormal : IDescuento
{
    public string TipoCliente => "NORMAL";
    public decimal Calcular(decimal importe) => 0;
}

public class DescuentoTerceraEdad : IDescuento
{
    public string TipoCliente => "TERCERA_EDAD";
    public decimal Calcular(decimal importe) => importe * 0.20m;
}

public class DescuentoSeguro : IDescuento
{
    public string TipoCliente => "SEGURO";
    public decimal Calcular(decimal importe)
    {
        decimal descuento = importe * 0.70m;
        if (descuento > 15) descuento = 15; // el seguro cubre hasta Bs 15 por venta
        return descuento;
    }
}

public class DescuentoEmpleado : IDescuento
{
    public string TipoCliente => "EMPLEADO";
    public decimal Calcular(decimal importe) => importe * 0.10m;
}

public class DescuentoConvenio : IDescuento
{
    public string TipoCliente => "CONVENIO";
    public decimal Calcular(decimal importe) => importe * 0.15m;
}
