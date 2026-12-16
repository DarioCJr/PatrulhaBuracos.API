using Microsoft.EntityFrameworkCore;
using PatrulhaBuracos.API.Domain.Interface.Repositories;
using PatrulhaBuracos.API.Infra.Context;
using PatrulhaBuracos.API.Infra.Generic;

namespace PatrulhaBuracos.API.Infra.Repositories
{
    public class OtherRelationRepository : OSMRepository<OtherRelation>, IOtherRelationRepository
    {
        readonly private OSMContext _context;

        public OtherRelationRepository(OSMContext context) : base(context)
        {
            _context = context;
        }
        public OtherRelation GetOtherRelation(int Id)
        {
            var otherRelation = (
                from or in _context.OtherRelations
                where or.Id == Id
                select or
                ).FirstOrDefault();
            return otherRelation;
        }

        public async Task<IEnumerable<OtherRelation>> GetOtherRelations()
        {
            var otherRelations = await (
                from or in _context.OtherRelations
                select or
                ).ToListAsync();

            return otherRelations;
        }
    }
}
