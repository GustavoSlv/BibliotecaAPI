using BibliotecaAPI.Dtos.AutorDto;
using BibliotecaAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaAPI.Controllers
{
    //crie a rota da api para o controller de autores

    [Route("api/[controller]")]
    [ApiController]
    public class AutoresController : ControllerBase
    {

        private readonly AutoresService _autoresServices;
        private readonly ExcelService excelService;

        public AutoresController( AutoresService autoresServices, ExcelService excelService)
        {
            _autoresServices = autoresServices;
            this.excelService = excelService;
        }

        [HttpGet]
        public async Task<ActionResult<RespostaGetAutoresDto>> GetAutoresAsync([FromQuery] AutorQueryStringDto queryDto)
        {
            return await _autoresServices.GetAutoresAsync(queryDto);
        }

        [HttpGet("exportar")]
        public async Task<IActionResult>ExportarExcel([FromQuery] AutorQueryStringDto filtros)
        {
            var autores = await _autoresServices.ObterAutoresParaExportacaoAsync(filtros);
            var arquivo = excelService.GerarExcelAutores(autores);
            return File(
                arquivo,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Autores.xlsx"
            );
        }





        [HttpGet("{id}", Name ="ObterAutorPorID")]
        public async Task<ActionResult<AutorReadDto>> GetAutorAsync(int id)
        {
            var autorDto = await _autoresServices.GetAutorAsync(id);

            if(autorDto is null)
            {
                return NotFound();
            }

            return Ok(autorDto);
        }





        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<AutorReadDto>> PostAutorAsync(AutorCreateDto dto)
        {
            var autorDto = await _autoresServices.PostAutorAsync(dto);

            return CreatedAtRoute(
                "ObterAutorPorId",
                new { id = autorDto.Id },
                autorDto);
        }






        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]

        public async Task<ActionResult<AutorReadDto>> PutAutorAsync(int id, AutorUpdateDto dto)
        {
            var autor = await _autoresServices.PutAutorAsync(id, dto);

            if(autor is null)
            {
                return NotFound();
            }

            return Ok(autor);
        }





        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]

        public async Task<ActionResult<bool>> DeleteAutorAsync(int id)

        {
            var (sucesso, msgErro) = await _autoresServices.DeleteAutorAsync(id);
            
            if(msgErro == "Autor não encontrado.")
            {
                return NotFound(msgErro);
            }

            if(msgErro == "Não é possível excluir o autor, pois existem livros associados a ele.")
            {
                return BadRequest(msgErro);
            }

            return NoContent();

        }


        
    }
}
