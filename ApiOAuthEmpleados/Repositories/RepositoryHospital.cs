using ApiOAuthEmpleados.Data;
using ApiOAuthEmpleados.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace ApiOAuthEmpleados.Repositories
{
    public class RepositoryHospital
    {
        private HospitalContext context;
        public RepositoryHospital(HospitalContext context)
        {
            this.context = context;
        }

        public async Task<List<Empleado>> GetEmpleadosAsync()
        {
            return await this.context.Empleados.ToListAsync();
        }

        public async Task<Empleado> FindEmpleadoAsync(int idEmpleado)
        {
            return await this.context.Empleados.Where(e => e.IdEmpleado == idEmpleado).FirstOrDefaultAsync();
        }

        public async Task<Empleado> LogInEmpleado(string apellido, int idEmpleado)
        {
            return await this.context.Empleados
                .Where(e => e.IdEmpleado == idEmpleado && e.Apellido == apellido).FirstOrDefaultAsync();                
        }
        
    }
}
