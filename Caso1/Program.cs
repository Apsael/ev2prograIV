using System.Globalization;
using Caso1;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = System.Text.Encoding.UTF8;

var descuentos = new IDescuento[]
{
    new DescuentoNormal(),
    new DescuentoTerceraEdad(),
    new DescuentoSeguro(),
    new DescuentoEmpleado(),
    new DescuentoConvenio(), // nuevo tipo agregado sin modificar Vender
};

var farmacia = new Farmacia(descuentos);
farmacia.AgregarObservador(new AvisoCompras());
farmacia.AgregarObservador(new AvisoRegente());

farmacia.Vender("Paracetamol 500 mg", 20, "NORMAL");
farmacia.Vender("Amoxicilina 500 mg", 10, "TERCERA_EDAD");
farmacia.Vender("Paracetamol 500 mg", 8, "SEGURO");
farmacia.Vender("Ibuprofeno 400 mg", 5, "EMPLEADO");

// Cambio 2: agregar tercer aviso sin modificar Farmacia
farmacia.AgregarObservador(new AvisoDuena());

// Cambio 1: usar CONVENIO sin modificar Vender (y dispara stock bajo para mostrar 3 avisos)
farmacia.Vender("Ibuprofeno 400 mg", 25, "CONVENIO");
