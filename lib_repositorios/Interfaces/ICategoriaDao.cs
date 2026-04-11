// Interfaz DAO para la entidad Categoria (patrón DAO de persistencia)
// Las operaciones usan SQL explícito en la implementación ADO.NET
using lib_dominio.Entidades;

namespace lib_repositorios.Interfaces
{
    public interface ICategoriaDao
    {
        IReadOnlyList<Categoria> ListarTodas();

        Categoria? ObtenerPorId(int id);

        int Insertar(Categoria entidad);

        bool Actualizar(Categoria entidad);

        bool Eliminar(int id);
    }
}
