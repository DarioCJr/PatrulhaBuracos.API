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
using PatrulhaBuracos.API.Domain.Interface.Repositories;
using PatrulhaBuracos.API.Domain.Entities.DTOs;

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
        private readonly ILineRepository _lineRepository;
        private readonly IPointRepository _pointRepository;

        public FormController(IUnitOfWork uof, IFormRepository formRepository, IGeodataRepository geodataRepository, IMultipolygonRepository multipolygonRepository, ILineRepository lineRepository, IPointRepository pointRepository)
        {
            _uof = uof;
            _formRepository = formRepository;
            _geodataRepository = geodataRepository;
            _multipolygonRepository = multipolygonRepository;
            _lineRepository = lineRepository;
            _pointRepository = pointRepository;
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
        [HttpGet("/Async/{id}", Name = "ObterFormAsync")]
        public async Task<ActionResult<Form>> GetAsync(int id)
        {

            var form = await _formRepository.GetFormAsync(id);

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
        //[Authorize]
        [HttpGet("/Geodata/Filter", Name = "FiltrarGeodata")]
        public async Task<ActionResult<IEnumerable<Geodata>>> FilterGeodata(
            [FromQuery] GeodataDTO geofilter)
        {
            var geodata = await _geodataRepository.FilterGeobankAsync(geofilter);
            return Ok(geodata);
        }
        [HttpGet("/Geodata/Name", Name = "FiltrarNomesGeodata")]
        public async Task<ActionResult<IEnumerable<Geodata>>> NameFilterGeodata(
                                                                            [FromQuery] ReverseDTO? search)
        {
            //IEnumerable<Geodata> query;
            ////Rua
            // query = (from g in await _geodataRepository.GetAll()
            //                              where _lineRepository.GetLine(g.IdRua).Name.StartsWith(search.NomeRua ?? "")
            //                              select g);
            ////Bairro
            //query = query.Concat(from g in await _geodataRepository.GetAll()
            //             where _pointRepository.GetPoint(g.IdBairro).Name.StartsWith(search.NomeBairro ?? "")
            //                     select g);
            ////Cidade
            //query = query.Concat(from g in await _geodataRepository.GetAll()
            //             where _multipolygonRepository.GetMultipolygon(g.IdCidade).Name.StartsWith(search.NomeCidade ?? "")
            //                     select g);
            ////Estado
            //query = query.Concat(from g in await _geodataRepository.GetAll()
            //             where _multipolygonRepository.GetMultipolygon(g.IdEstado).Name.StartsWith(search.NomeEstado ?? "")
            //                     select g);
            bool ifsearch = search == null;
            bool nomeRua = search.NomeRua == null;
            bool nomeBairro = search.NomeBairro == null;
            bool nomeCidade = search.NomeEstado == null;
            bool nomeEstado = search.NomeEstado == null;

            IEnumerable<Geodata> query;

            query = (
                       from g in await _geodataRepository.GetAll()

                       where (nomeRua && nomeBairro && nomeCidade && nomeEstado) || (
                       _lineRepository.GetLine(g.IdRua).Name.StartsWith(search.NomeRua ?? " ") ||
                        _pointRepository.GetPoint(g.IdBairro).Name.StartsWith(search.NomeBairro ?? " ") ||
                       _multipolygonRepository.GetMultipolygon(g.IdCidade).Name.StartsWith(search.NomeCidade ?? " ") ||
                       _multipolygonRepository.GetMultipolygon(g.IdEstado).Name.StartsWith(search.NomeEstado ?? " ")
                       )
                       select g
                       );

            return Ok(query);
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

        [HttpGet("/Reverse/{latitude}/{longitude}")]
        public async Task<ActionResult> ReverseGeocode(float latitude, float longitude)
        {
            var geodataDTO = await _multipolygonRepository.ReverseGeocodeAsync(longitude, latitude);

            string nomeRua = _lineRepository.GetLine(geodataDTO.IdRua).Name;
            string nomeBairro = _pointRepository.GetPoint(geodataDTO.IdBairro).Name;
            string nomeCidade = _multipolygonRepository.GetMultipolygon(geodataDTO.IdCidade).Name;
            string nomeEstado = _multipolygonRepository.GetMultipolygon(geodataDTO.IdEstado).Name;

            return Ok(new ReverseDTO
            {
                NomeRua = nomeRua,
                NomeBairro = nomeBairro,
                NomeCidade = nomeCidade,
                NomeEstado = nomeEstado,
                Geodata = geodataDTO

            });
        }



        [HttpPost]

        public async Task<ActionResult> Post(FormDTO form)
        {

            var geodataCriada = _geodataRepository.CreateAsync(new Geodata
            {
                IdRua = form.Geodata.IdRua ?? 0,
                IdBairro = form.Geodata.IdBairro ?? 0,
                IdCidade = form.Geodata.IdCidade ?? 0,
                IdEstado = form.Geodata.IdEstado ?? 0,
                Longitude = form.Longitude,
                Latitude = form.Latitude
            });

            var formCriado = _formRepository.CreateAsync(

                new Form
                {
                    Arquivo = form.Arquivo,
                    Email = form.Email,
                    NumContato = form.NumContato,
                    Geodata = await geodataCriada

                }


                );


            await _uof.CommitAsync();

            return new CreatedAtRouteResult("ObterFormAsync", new { id = formCriado.Id }, formCriado);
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
