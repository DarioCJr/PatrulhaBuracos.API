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

        public Multipolygon GetMultipolygon(int id)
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

        public GeodataDTO ReverseGeocode(double lon, double lat)
        {

            var geometryFactory = NtsGeometryServices.Instance.CreateGeometryFactory(srid: 4326);

            var coordinates = new[]
            {
                new Coordinate(lon + 0.01, lat + 0.01),
                new Coordinate(lon - 0.01, lat + 0.01),
                new Coordinate(lon - 0.01, lat - 0.01),
                new Coordinate(lon + 0.01, lat - 0.01),
                new Coordinate(lon + 0.01, lat + 0.01),
            };


            Polygon searchArea = geometryFactory.CreatePolygon(coordinates);

            var coords = geometryFactory.CreatePoint(new Coordinate(lon, lat));

            var city = (

                from s in _context.Multipolygons
                where s.Geom.Contains(coords) && (
                                                        s.Place == "suburb" || s.Place == "neighbourhood" || s.Place == "quarter" || (
                                                                                                                                        s.Boundary == "administrative" && (
                                                                                                                                                                            s.AdminLevel == "9" || s.AdminLevel == "10")))
                orderby (s.Place == "suburb" || s.Place == "neighbourhood" || s.Place == "quarter") ? 0 : 1
                select s.Id
                ).FirstOrDefault();

            var street =
                (
                from l in _context.Lines
                where l.Name != null && l.Highway != null && l.Geom.Intersects(searchArea)
                select l.Id
                ).FirstOrDefault();

            var suburb =
                (
                from p in _context.Points
                where p.Name != null && (p.Place == "suburb" || p.Place == "neighbourhood" || p.Place == "quarter") && p.Geom.Intersects(searchArea)
                orderby p.Geom.Distance(coords)
                select p.Id
                ).FirstOrDefault();

            var state =
                (
                from m in _context.Multipolygons
                orderby m.AdminLevel
                where m.Geom.Contains(coords) && (m.Boundary == "administrative" || m.Place == "city" || m.Place == "town" || m.Place == "village" || m.Place == "suburb" || m.Place == "neighbourhood")
                select m.Id
                ).FirstOrDefault();

            return new GeodataDTO { IdRua = street, IdBairro = suburb, IdCidade = city, IdEstado = state };

        }
    }
}
