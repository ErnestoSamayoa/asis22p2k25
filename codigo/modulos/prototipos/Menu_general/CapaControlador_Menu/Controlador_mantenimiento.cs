using System;
using System.Text;
using System.Data;
using System.IO;
using CapaModelo_Menu;
namespace CapaControlador_Menu
{
    class Controlador_mantenimiento
    {
        Sentencias sn = new Sentencias();

        // Buscar por ID
        public DataTable BuscarPorId(int id)
        {
            return sn.ConsultarPuestoPorId(id);
        }

        // Insertar nuevo puesto
        public void InsertarPuesto(string nombre, double salario, bool estado)
        {
            sn.InsertarPuesto(nombre, salario, estado);
        }

        // Modificar puesto existente
        public void ModificarPuesto(int id, string nombre, double salario, bool estado)
        {
            sn.ModificarPuesto(id, nombre, salario, estado);
        }

        // Eliminar (o desactivar) un puesto
        public void EliminarPuesto(int id)
        {
            sn.EliminarPuesto(id);
        }
    }
}
