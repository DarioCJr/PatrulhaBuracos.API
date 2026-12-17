using Entities;
using PatrulhaBuracos.API.Domain.Entities;
using PatrulhaBuracos.API.Domain.Interface.Repository.Generic;

namespace PatrulhaBuracos.API.Domain.Interface.Repositories
{
    public interface IImageRepository : IAPIRepository<Image>
    {
        Image GetImage(Guid id);
    }
}
