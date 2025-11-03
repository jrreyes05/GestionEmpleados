using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SQLite;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using GestionEmpleados.Models;

namespace GestionEmpleados.Services
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _database;

        public DatabaseService()
        {
            var dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "empleados.db3"
            );

            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Empleado>().Wait();
        }

        // Obtener todos los empleados
        public Task<List<Empleado>> GetEmpleadosAsync()
        {
            return _database.Table<Empleado>().ToListAsync();
        }

        // Obtener un empleado por ID
        public Task<Empleado> GetEmpleadoAsync(int id)
        {
            return _database.Table<Empleado>()
                           .Where(e => e.Id == id)
                           .FirstOrDefaultAsync();
        }

        // Guardar un nuevo empleado
        public Task<int> SaveEmpleadoAsync(Empleado empleado)
        {
            if (empleado.Id != 0)
            {
                // Actualizar empleado existente
                return _database.UpdateAsync(empleado);
            }
            else
            {
                // Insertar nuevo empleado
                return _database.InsertAsync(empleado);
            }
        }

        // Eliminar un empleado
        public Task<int> DeleteEmpleadoAsync(Empleado empleado)
        {
            return _database.DeleteAsync(empleado);
        }

        // Contar total de empleados
        public Task<int> GetTotalEmpleadosAsync()
        {
            return _database.Table<Empleado>().CountAsync();
        }
    }
}
