using PatrulhaBuracos.API.Domain.Interface.Repositories.Generic;

namespace PatrulhaBuracos.API.Domain.Interface.Repositories
{
    public interface IOtherRelationRepository : IOSMRepository<OtherRelation>
    {
        OtherRelation GetOtherRelation(int Id);

        Task<IEnumerable<OtherRelation>> GetOtherRelations();
    }
}
