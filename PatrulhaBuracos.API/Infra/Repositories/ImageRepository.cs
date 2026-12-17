using Entities;
using Infra.Context;
using PatrulhaBuracos.API.Domain.Entities;
using PatrulhaBuracos.API.Domain.Interface.Repositories;
using PatrulhaBuracos.API.Domain.Interface.Repository;
using PatrulhaBuracos.API.Infra.Generic;

namespace PatrulhaBuracos.API.Infra.Repositories
{
    public class ImageRepository : APIRepository<Image>, IImageRepository
    {
        private readonly APIContext _context;

        public ImageRepository(APIContext context) : base(context)
        {
            _context = context;
        }

        public Image GetImage(Guid id)
        {
            var image =
                            (
                            from i in _context.Images
                            where i.Id == id
                            select i
                            ).First();

            return image;
        }
    }
}
