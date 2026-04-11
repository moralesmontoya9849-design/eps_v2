// Implementación DAO con Microsoft.Data.SqlClient: SQL explícito y conexión manual (abrir/cerrar en try/finally)
using System.Data;
using lib_dominio.Entidades;
using lib_repositorios.Interfaces;
using Microsoft.Data.SqlClient;

namespace lib_repositorios.Dao
{
    public class CategoriaSqlDao : ICategoriaDao
    {
        private readonly string _cadenaConexion;

        public CategoriaSqlDao(string cadenaConexion)
        {
            _cadenaConexion = cadenaConexion ?? throw new ArgumentNullException(nameof(cadenaConexion));
        }

        public IReadOnlyList<Categoria> ListarTodas()
        {
            const string sql = "SELECT Id, Nombre, Descripcion, Codigo, Activo, FechaCreacion FROM dbo.Categoria ORDER BY Id;";
            var lista = new List<Categoria>();
            var conexion = new SqlConnection(_cadenaConexion);
            try
            {
                conexion.Open();
                using var comando = new SqlCommand(sql, conexion);
                using var lector = comando.ExecuteReader();
                while (lector.Read())
                    lista.Add(Mapear(lector));
            }
            finally
            {
                if (conexion.State == ConnectionState.Open)
                    conexion.Close();
                conexion.Dispose();
            }

            return lista;
        }

        public Categoria? ObtenerPorId(int id)
        {
            const string sql = "SELECT Id, Nombre, Descripcion, Codigo, Activo, FechaCreacion FROM dbo.Categoria WHERE Id = @Id;";
            Categoria? resultado = null;
            var conexion = new SqlConnection(_cadenaConexion);
            try
            {
                conexion.Open();
                using var comando = new SqlCommand(sql, conexion);
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                using var lector = comando.ExecuteReader();
                if (lector.Read())
                    resultado = Mapear(lector);
            }
            finally
            {
                if (conexion.State == ConnectionState.Open)
                    conexion.Close();
                conexion.Dispose();
            }

            return resultado;
        }

        public int Insertar(Categoria entidad)
        {
            const string sql = @"INSERT INTO dbo.Categoria (Nombre, Descripcion, Codigo, Activo)
VALUES (@Nombre, @Descripcion, @Codigo, @Activo);
SELECT CAST(SCOPE_IDENTITY() AS INT);";
            var conexion = new SqlConnection(_cadenaConexion);
            try
            {
                conexion.Open();
                using var comando = new SqlCommand(sql, conexion);
                comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 50).Value = entidad.Nombre;
                comando.Parameters.Add("@Descripcion", SqlDbType.VarChar, 200).Value = (object?)entidad.Descripcion ?? DBNull.Value;
                comando.Parameters.Add("@Codigo", SqlDbType.VarChar, 10).Value = (object?)entidad.Codigo ?? DBNull.Value;
                comando.Parameters.Add("@Activo", SqlDbType.Bit).Value = entidad.Activo;
                var escalar = comando.ExecuteScalar();
                return Convert.ToInt32(escalar);
            }
            finally
            {
                if (conexion.State == ConnectionState.Open)
                    conexion.Close();
                conexion.Dispose();
            }
        }

        public bool Actualizar(Categoria entidad)
        {
            const string sql = @"UPDATE dbo.Categoria
SET Nombre = @Nombre, Descripcion = @Descripcion, Codigo = @Codigo, Activo = @Activo
WHERE Id = @Id;";
            var conexion = new SqlConnection(_cadenaConexion);
            try
            {
                conexion.Open();
                using var comando = new SqlCommand(sql, conexion);
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = entidad.Id;
                comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 50).Value = entidad.Nombre;
                comando.Parameters.Add("@Descripcion", SqlDbType.VarChar, 200).Value = (object?)entidad.Descripcion ?? DBNull.Value;
                comando.Parameters.Add("@Codigo", SqlDbType.VarChar, 10).Value = (object?)entidad.Codigo ?? DBNull.Value;
                comando.Parameters.Add("@Activo", SqlDbType.Bit).Value = entidad.Activo;
                return comando.ExecuteNonQuery() > 0;
            }
            finally
            {
                if (conexion.State == ConnectionState.Open)
                    conexion.Close();
                conexion.Dispose();
            }
        }

        public bool Eliminar(int id)
        {
            const string sql = "DELETE FROM dbo.Categoria WHERE Id = @Id;";
            var conexion = new SqlConnection(_cadenaConexion);
            try
            {
                conexion.Open();
                using var comando = new SqlCommand(sql, conexion);
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                return comando.ExecuteNonQuery() > 0;
            }
            finally
            {
                if (conexion.State == ConnectionState.Open)
                    conexion.Close();
                conexion.Dispose();
            }
        }

        private static Categoria Mapear(SqlDataReader lector)
        {
            return new Categoria
            {
                Id = lector.GetInt32(lector.GetOrdinal("Id")),
                Nombre = lector.GetString(lector.GetOrdinal("Nombre")),
                Descripcion = lector.IsDBNull(lector.GetOrdinal("Descripcion")) ? null : lector.GetString(lector.GetOrdinal("Descripcion")),
                Codigo = lector.IsDBNull(lector.GetOrdinal("Codigo")) ? null : lector.GetString(lector.GetOrdinal("Codigo")),
                Activo = lector.GetBoolean(lector.GetOrdinal("Activo")),
                FechaCreacion = lector.GetDateTime(lector.GetOrdinal("FechaCreacion"))
            };
        }
    }
}
