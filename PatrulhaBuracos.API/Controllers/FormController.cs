using Entities;
using Microsoft.AspNetCore.Mvc;
using Infra.Repositories;
using PatrulhaBuracos.API.Domain.Interface;
using PatrulhaBuracos.API.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using PatrulhaBuracos.API.Domain.Interface.Repository;
using PatrulhaBuracos.API.Domain.Entities;
using PatrulhaBuracos.API.Domain.Interface.Repositories.Generic;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PatrulhaBuracos.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [EnableRateLimiting("fixed")]
    public class FormController : ControllerBase
    {

        private readonly IUnitOfWork _uof;
        private readonly IFormRepository _formRepository;
        private readonly IGeodataRepository _geodataRepository;
        private readonly IMultipolygonRepository _multipolygonRepository;

        public FormController(IUnitOfWork uof, IFormRepository formRepository, IGeodataRepository geodataRepository, IMultipolygonRepository osmRepository)
        {
            _uof = uof;
            _formRepository = formRepository;
            _geodataRepository = geodataRepository;
            _multipolygonRepository = osmRepository;
        }



        //[Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Form>>> Get([FromQuery] PaginationParams formParams)
        {

            var forms = await _formRepository.GetAll();

            return Ok(forms);
        }

        //[Authorize]
        [HttpGet("{id}", Name = "ObterForm")]

        public ActionResult<Form> Get(int id)
        {

            var form = _formRepository.GetForm(id);

            if (form is null)
                throw new Exception("Id corresponde a nenhum formulario existente");

            return Ok(form);
        }
        //[Authorize]
        [HttpGet("/Geodata/{id}", Name = "ObterGeodata")]

        public ActionResult<Geodata> GetGeodata(int id)
        {

            var geodata = _geodataRepository.GetGeodata(id);

            if (geodata is null)
                throw new Exception("Id corresponde a nenhuma Data de Geolocalização existente");

            return Ok(geodata);
        }
        [HttpGet("/FormCoords/{id}")]

        public ActionResult GetCoords(int id)
        {

            var geodata = _geodataRepository.GetGeodata(id);


            if (geodata is null)
                throw new Exception("Id corresponde a nenhum formulario existente");


            return Ok(geodata);
        }
        [HttpGet("/FormCoords/")]

        public async Task<ActionResult<IEnumerable<Geodata>>> GetAllCoords()
        {

            var geobank = await _geodataRepository.GetGeobankAsync();

            if (geobank is null)
                throw new Exception("Não há formularios.");

            //_uof.Commit();

            return Ok(geobank);
        }



        [HttpPost]

        public ActionResult Post(FormDTO form)
        {
            var geodataDTO = _multipolygonRepository.ReverseGeocode(form.Longitude, form.Latitude);

            var geodataCriada = _geodataRepository.Create(new Geodata
            {
                IdRua = geodataDTO.IdRua,
                IdBairro = geodataDTO.IdBairro,
                IdCidade = geodataDTO.IdCidade,
                IdEstado = geodataDTO.IdEstado,
                Longitude = form.Longitude,
                Latitude = form.Latitude
            });

            var formCriado = _formRepository.Create(

                new Form
                {
                    Arquivo = form.Arquivo,
                    Email = form.Email,
                    NumContato = form.NumContato,
                    Geodata = geodataCriada
                    
                }


                );


            _uof.Commit();

            return new CreatedAtRouteResult("ObterForm", new { id = formCriado.Id }, formCriado);
        }


        //[Authorize]
        [HttpPut("{id}")]

        public ActionResult Put(int id, Form form)
        {
            if (form.Id != id)
                throw new Exception("Id corresponde a formulario inserido.");

            _formRepository.Update(form);
            _uof.CommitAsync();
            return Ok(form);
        }

        //[Authorize]
        [HttpDelete("{id}")]

        public ActionResult Delete(int id)
        {
            var form = _formRepository.GetForm(id);

            if (form is null)
                throw new Exception("Id corresponde a nenhum formulario existente");

            var formExcluido = _formRepository.Delete(form);

            _uof.CommitAsync();

            return Ok(form);
        }
    }
}
