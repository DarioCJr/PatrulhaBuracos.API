using Entities;
using Microsoft.AspNetCore.Mvc;
using Infra.Repositories;
using Interface;
using PatrulhaBuracos.API.Domain.Interface;
using PatrulhaBuracos.API.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PatrulhaBuracos.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [EnableRateLimiting("fixed")]
    public class FormController : ControllerBase
    {

        private readonly IUnitOfWork _uof;

        public FormController(IUnitOfWork uof)
        {
            _uof = uof;
        }
        //[Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Form>>> Get([FromQuery] FormParams formParams)
        {

            var forms = await _uof.FormRepository.GetFormsAsync(formParams);

            return Ok(forms);
        }

        //[Authorize]
        [HttpGet("{id}", Name = "ObterForm")]

        public async Task<ActionResult<Form>> Get(int id)
        {
            
            var form = await _uof.FormRepository.GetFormAsync(id);

            if (form is null)
                throw new Exception("Id corresponde a nenhum formulario existente");

            await _uof.CommitAsync();

            return Ok(form);
        }
        [HttpGet("/FormCoords/{id}", Name = "ObterFormCoords")]

        public object GetCoords(int id)
        {
            
            var form = _uof.FormRepository.GetFormCoords(id);

            if (form is null)
                throw new Exception("Id corresponde a nenhum formulario existente");

            _uof.Commit();

            return Ok(form);
        }

        
        [HttpPost]

        public ActionResult Post( Form form)
        {
            var formCriado = _uof.FormRepository.Create(form);

            _uof.Commit();

            return new CreatedAtRouteResult("ObterForm", new { id = formCriado.Id }, formCriado);
        }

        //[Authorize]
        [HttpPut("{id}")]

        public ActionResult Put(int id, Form form)
        {
            if (form.Id != id)
                throw new Exception("Id corresponde a formulario inserido.");

            _uof.FormRepository.Update(form);
            _uof.CommitAsync();
            return Ok(form);
        }

        //[Authorize]
        [HttpDelete("{id}")]

        public async Task<ActionResult> Delete(int id)
        {
            var form = await _uof.FormRepository.GetFormAsync(id);

            if (form is null)
                throw new Exception("Id corresponde a nenhum formulario existente");

            var formExcluido = _uof.FormRepository.Delete(id);

            _uof.CommitAsync();

            return Ok(form);
        }
    }
}
