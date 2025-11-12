using Examen;
using System.Numerics;

Console.WriteLine("Ingrese el nombre de la empresa");
string nombre = Console.ReadLine();

Empresa empresa = new Empresa() { Nombre = nombre};

int opcion;
do
{
    Console.WriteLine("1. Empleado Administrativo");
    Console.WriteLine("2. Empleado Produccion");
    Console.WriteLine("3. Ver Empleados Administrativos");
    Console.WriteLine("4. Ver Empleados Produccion");
    Console.WriteLine("5. Ver Sueldos Totales");
    Console.WriteLine("6. Salir");
    opcion = int.Parse(Console.ReadLine());
    switch (opcion)
    {
        case 1:
            RegistrarEmpleadoAdministrativo(empresa);
            break;
        case 2:
            RegistrarEmpleadoProduccion(empresa);
            break;
        case 3:
            VerEmpleadosAdministrastivo(empresa);
            break;
        case 4:
            VerEmpleadosProduccion(empresa);
            break;
        case 5:
            ConsultarSueldos(empresa);
            break;
    }
} while (opcion != 6);

void RegistrarEmpleadoAdministrativo (Empresa empresa)
{
    EmpleadoAdministrativo empleadoAdministrativo = new EmpleadoAdministrativo();
    Console.WriteLine("Ingrese el nombre del empleado: ");
    empleadoAdministrativo.Nombre = Console.ReadLine();
    Console.WriteLine("Ingrese el apellido del empleado: ");
    empleadoAdministrativo.Apellido = Console.ReadLine();
    Console.WriteLine("Ingrese el DNI del empleado: ");
    empleadoAdministrativo.DNI = int.Parse(Console.ReadLine());
    Console.WriteLine("Ingrese las horas extras trabajadas: ");
    empleadoAdministrativo.HorasExtras = int.Parse(Console.ReadLine());

    empresa.EmpleadoAdministrativos.Add(empleadoAdministrativo);
}
void RegistrarEmpleadoProduccion(Empresa empresa)
{
    EmpleadoProduccion empleadoProduccion = new EmpleadoProduccion();
    Console.WriteLine("Ingrese el nombre del empleado: ");
    empleadoProduccion.Nombre = Console.ReadLine();
    Console.WriteLine("Ingrese el apellido del empleado: ");
    empleadoProduccion.Apellido = Console.ReadLine();
    Console.WriteLine("Ingrese el DNI del empleado: ");
    empleadoProduccion.DNI = int.Parse(Console.ReadLine());
    Console.WriteLine("Ingrese las horas extras trabajadas: ");
    empleadoProduccion.HorasExtras = int.Parse(Console.ReadLine());

    empresa.EmpleadoProducciones.Add(empleadoProduccion);
}
void VerEmpleadosAdministrastivo(Empresa empresa)
{
    foreach (var empleado in empresa.EmpleadoAdministrativos)
    {
        int sueldo = 1000000;
        sueldo = sueldo * empleado.HorasExtras;
        int i = 0;
        Console.WriteLine($"{i++}, Nombre: {empleado.Nombre}, Apellido: {empleado.Apellido}, DNI: {empleado.DNI}, Horas Extras: {empleado.HorasExtras}, Sueldo: {sueldo}");
    }
}
void VerEmpleadosProduccion(Empresa empresa)
{
    foreach (var empleado in empresa.EmpleadoProducciones)
    {
        int sueldo = 800000;
        sueldo = sueldo * empleado.HorasExtras;
        int i = 0;
        Console.WriteLine($"{i++}, Nombre: {empleado.Nombre}, Apellido: {empleado.Apellido}, DNI: {empleado.DNI}, Horas Extras:{empleado.HorasExtras}, Sueldo: {sueldo}");
    }
}
void ConsultarSueldos(Empresa empresa) 
{
    foreach (var empleado in empresa.EmpleadoAdministrativos)
    {
        int sueldo = 800000;
        sueldo = sueldo * empleado.HorasExtras;
        int i = 0;
        Console.WriteLine($"{i++}, Nombre: {empleado.Nombre}, Apellido: {empleado.Apellido}, DNI: {empleado.DNI}, Horas Extras: {empleado.HorasExtras}, Sueldo: {sueldo}");
        sueldo = sueldo + sueldo;
        Console.WriteLine($"Sueldo total de los empleados administrativos{sueldo}");
    }
    foreach (var empleado in empresa.EmpleadoProducciones)
    {
        int sueldo = 1000000;
        sueldo = sueldo * empleado.HorasExtras;
        int i = 0;
        Console.WriteLine($"{i++}, Nombre: {empleado.Nombre}, Apellido: {empleado.Apellido}, DNI: {empleado.DNI}, Horas Extras: {empleado.HorasExtras}, Sueldo: {sueldo}");
        sueldo = sueldo + sueldo;
        Console.WriteLine($"Sueldo total de los empleados de produccion{sueldo}");
    }
}

