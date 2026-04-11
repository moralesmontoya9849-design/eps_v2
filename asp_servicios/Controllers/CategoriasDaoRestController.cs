// API REST sobre el patrón DAO: GET, POST, PUT, DELETE para el recurso Categoría (SQL manual en capa DAO).
// Este controlador no exige el token en JSON (a diferencia de AfiliadosController) para poder probar GET en Swagger.
using System.Net.Mime;
using lib_dominio.Entidades;
using lib_repositorios.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces(MediaTypeNames.Application.Json)]
    public class CategoriasDaoRestController : ControllerBase
    {
        private readonly ICategoriaDao _categoriaDao;

        public CategoriasDaoRestController(ICategoriaDao categoriaDao)
        {
            _categoriaDao = categoriaDao;
        }

        /// <summary>Obtiene todas las categorías (DAO + SELECT SQL).</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Categoria>), StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<Categoria>> GetAll()
        {
            return Ok(_categoriaDao.ListarTodas());
        }

        /// <summary>Obtiene una categoría por Id.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(Categoria), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Categoria> GetById(int id)
        {
            var c = _categoriaDao.ObtenerPorId(id);
            if (c == null)
                return NotFound();
            return Ok(c);
        }

        /// <summary>Crea una categoría (INSERT SQL en DAO).</summary>
        [HttpPost]
        [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<object> Create([FromBody] Categoria entidad)
        {
            if (string.IsNullOrWhiteSpace(entidad.Nombre))
                return BadRequest(new { mensaje = "Nombre es obligatorio" });
            var nuevoId = _categoriaDao.Insertar(entidad);
            entidad.Id = nuevoId;
            return CreatedAtAction(nameof(GetById), new { id = nuevoId }, new { id = nuevoId, entidad });
        }

        /// <summary>Actualiza una categoría (UPDATE SQL en DAO).</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Update(int id, [FromBody] Categoria entidad)
        {
            entidad.Id = id;
            if (!_categoriaDao.Actualizar(entidad))
                return NotFound();
            return NoContent();
        }

        /// <summary>Elimina una categoría (DELETE SQL en DAO). Falla si hay referencias FK.</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {
            if (!_categoriaDao.Eliminar(id))
                return NotFound();
            return NoContent();
        }
    }
}
