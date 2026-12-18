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
using PatrulhaBuracos.API.Domain.Entities.Enumerator;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PatrulhaBuracos.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [EnableRateLimiting("sliding")]
    public class FormController : ControllerBase
    {

        private readonly IUnitOfWork _uof;
        private readonly IFormRepository _formRepository;
        private readonly IGeodataRepository _geodataRepository;
        private readonly IMultipolygonRepository _multipolygonRepository;
        private readonly ILineRepository _lineRepository;
        private readonly IPointRepository _pointRepository;
        private readonly IImageRepository _imageRepository;




        private const long MaxBytes = 5 * 1024 * 1024;
        private readonly string _storagePath = "/var/app-data/images";

        public FormController(IUnitOfWork uof, IFormRepository formRepository, IGeodataRepository geodataRepository, IMultipolygonRepository multipolygonRepository, ILineRepository lineRepository, IPointRepository pointRepository, IImageRepository imageRepository)
        {
            _uof = uof;
            _formRepository = formRepository;
            _geodataRepository = geodataRepository;
            _multipolygonRepository = multipolygonRepository;
            _lineRepository = lineRepository;
            _pointRepository = pointRepository;
            _imageRepository = imageRepository;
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
        [HttpGet("/Geodata/Names/{id}", Name = "ObterGeodataNames")]

        public async Task<ActionResult<string[]>> GetGeodataNames(int id)
        {

            var geodata = _geodataRepository.GetGeodata(id);

            if (geodata is null)
                return NotFound();

            var line = _lineRepository.GetLine(geodata.IdRua);
            var point = _pointRepository.GetPoint(geodata.IdBairro);
            var city = _multipolygonRepository.GetMultipolygon(geodata.IdCidade);
            var state = _multipolygonRepository.GetMultipolygon(geodata.IdEstado);
            var data = _formRepository.GetForm(geodata.IdForm).Data;

            if (line is null || point is null || city is null || state is null)
                return NotFound();

            string[] geodataNames = [line.Name, point.Name, city.Name, state.Name, data.ToString()];

            return Ok(geodataNames);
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
            bool nomeRua = search.NomeRua == null;
            bool nomeBairro = search.NomeBairro == null;
            bool nomeCidade = search.NomeEstado == null;
            bool nomeEstado = search.NomeEstado == null;

            IEnumerable<Geodata> query;
            // Isso deveria estar apenas em um repositorio? Como?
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
        [HttpGet("/Geodata/Date", Name = "FiltrarDataGeodata")]
        public async Task<ActionResult<IEnumerable<Geodata>>> DateFilterGeodata(
                                                                            [FromQuery] DateTime? search)
        {
            bool Data = search == null;

            IEnumerable<Geodata> query;
            // Isso deveria estar apenas em um repositorio? Como?
            query = (
                       from g in await _geodataRepository.GetAll()

                       where (Data) ||
                       _formRepository.GetForm(g.IdForm).Data < search    
                       select g
                       );

            return Ok(query);
        }
        [HttpGet("/Geodata/Status", Name = "FiltrarStatusGeodata")]
        public async Task<ActionResult<IEnumerable<Geodata>>> StatusFilterGeodata(
                                                                            [FromQuery] GeodataStatus? search)
        {
            bool Status = search == null;

            IEnumerable<Geodata> query;
            // Isso deveria estar apenas em um repositorio? Como?
            query = (
                       from g in await _geodataRepository.GetAll()

                       where (Status) ||
                       g.Status == search    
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



            var formCriado = _formRepository.CreateAsync(

                new Form
                {
                    Email = form.Email,
                    NumContato = form.NumContato

                }


                );

            var geodataCriada = _geodataRepository.CreateAsync(new Geodata
            {
                Form = await formCriado,
                IdRua = form.Geodata.IdRua ?? 0,
                IdBairro = form.Geodata.IdBairro ?? 0,
                IdCidade = form.Geodata.IdCidade ?? 0,
                IdEstado = form.Geodata.IdEstado ?? 0,
                IdImage = form.Geodata.IdImage,
                Longitude = form.Longitude,
                Latitude = form.Latitude
            });


            await _uof.CommitAsync();

            return new CreatedAtRouteResult("ObterFormAsync", new { id = formCriado.Id }, formCriado);
        }

        [HttpPost("/UploadImage/")]
        [RequestSizeLimit(MaxBytes)]
        public async Task<IActionResult> Upload(
        [FromForm] IFormFile file,
        CancellationToken cancellationToken)
        {

            Directory.CreateDirectory(_storagePath);

            var id = Guid.NewGuid();
            var path = Path.Combine(_storagePath, id.ToString("N") + ".img");

           var image = new Image { Id = id , ContentType = file.ContentType, StorageKey = file.Name + ".report"};

            var newImage = _imageRepository.Create(image);

            await using (var output = System.IO.File.Create(path))
            {
                await file.CopyToAsync(output, cancellationToken);
            }

            _uof.Commit();

            return CreatedAtAction(nameof(Download), new { newImage.Id }, newImage);
        }

        [HttpGet("/DownloadImage/{id:guid}")]
        public IActionResult Download(Guid id)
        {
            // Check authorization for this image here.
            var path = Path.Combine(_storagePath, id.ToString("N") + ".img");

            var image = _imageRepository.GetImage(id);

            if (!System.IO.File.Exists(path))
                return NotFound();

            // Use the detected/recorded image type, not a client-provided value.
            return PhysicalFile(path, image.ContentType);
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
        [HttpPatch("/Geodata/{id}")]
        public ActionResult<Geodata> UpdateStatus(
            int id,
            [FromBody] UpdateGeodataStatusRequest request)
        {

            var geodata = _geodataRepository.GetGeodata(id);

            if (geodata is null)
                return NotFound();

            geodata.Status = request.Status;

            _geodataRepository.Update(geodata);
            _uof.Commit();

            return Ok(geodata);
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
