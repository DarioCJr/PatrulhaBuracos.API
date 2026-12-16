using Microsoft.EntityFrameworkCore;
using NetTopologySuite;
using NetTopologySuite.Geometries;
using PatrulhaBuracos.API.Domain.Entities.DTOs;
using PatrulhaBuracos.API.Domain.Interface;
using PatrulhaBuracos.API.Infra.Context;
using PatrulhaBuracos.API.Infra.Generic;


namespace PatrulhaBuracos.API.Infra.Repositories
{
    public class MultipolygonRepository : OSMRepository<Multipolygon>, IMultipolygonRepository
    {

        readonly private OSMContext _context;

        public MultipolygonRepository(OSMContext context) : base(context)
        {
            _context = context;
        }

        public Multipolygon GetMultipolygon(int? id)
        {
            var multipolygon = (
                    from ml in _context.Multipolygons
                    where ml.Id == id
                    select ml

                    ).FirstOrDefault();
            return multipolygon;
        }

        public async Task<IEnumerable<Multipolygon>> GetMultipolygonsAsync()
        {
            var multipolygon = await (
                    from ml in _context.Multipolygons
                    select ml
                    ).ToListAsync();

            return multipolygon;
        }

        public async Task<GeodataDTO> ReverseGeocodeAsync(float lon, float lat)
        {

            var geometryFactory = NtsGeometryServices.Instance.CreateGeometryFactory(srid: 4326);

            var coordinates = new[]
            {
                new Coordinate(lon - 0.01, lat - 0.01),
                new Coordinate(lon + 0.01, lat - 0.01),
                new Coordinate(lon + 0.01, lat + 0.01),
                new Coordinate(lon - 0.01, lat + 0.01),
                new Coordinate(lon - 0.01, lat - 0.01),
            };


            Polygon searchArea = geometryFactory.CreatePolygon(coordinates);

            var coords = geometryFactory.CreatePoint(new Coordinate(lon, lat));

            var city = await ( 

                from s in _context.Multipolygons
                where s.Geom.Contains(coords) && (
                                                        s.Place == "suburb" || s.Place == "neighbourhood" || s.Place == "quarter" || (
                                                                                                                                        s.Boundary == "administrative" && (
                                                                                                                                                                            s.AdminLevel == "9" || s.AdminLevel == "10")))
                orderby (s.Place == "suburb" || s.Place == "neighbourhood" || s.Place == "quarter") ? 0 : 1
                select s.Id
                ).FirstOrDefaultAsync();

            var street = await
                (
                from l in _context.Lines
                where l.Name != null && l.Highway != null && l.Geom.Envelope.Intersects(searchArea)
                orderby l.Geom.Distance(coords)
                select l.Id
                ).FirstOrDefaultAsync();

            var suburb = await
                (
                from p in _context.Points
                where p.Name != null && (p.Place == "suburb" || p.Place == "neighbourhood" || p.Place == "quarter") && p.Geom.Envelope.Intersects(searchArea)
                orderby p.Geom.Distance(coords)
                select p.Id
                ).FirstOrDefaultAsync();

            var state = await
                (
                from m in _context.Multipolygons
                where m.Geom.Contains(coords) && (m.Boundary == "administrative" || m.Place == "city" || m.Place == "town" || m.Place == "village" || m.Place == "suburb" || m.Place == "neighbourhood") && m.AdminLevel == "4"
                select m.Id
                ).FirstOrDefaultAsync();

            return new GeodataDTO { IdRua = street, IdBairro = suburb, IdCidade = city, IdEstado = state };

        }
    }
}
