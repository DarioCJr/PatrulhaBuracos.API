using Entities;
using Microsoft.EntityFrameworkCore;
using Infra.Context;
using PatrulhaBuracos.API.Pagination;
using PatrulhaBuracos.API.Infra.Generic;
using PatrulhaBuracos.API.Domain.Interface.Repository;


namespace Infra.Repositories
{
    public class FormRepository : APIRepository<Form>, IFormRepository
    {
        private readonly APIContext _context;

        public FormRepository(APIContext context) : base(context)
        {
            _context = context;
        }

        public Form GetForm(int id)
        {
            var form =
                            (
                            from f in _context.Forms
                            where f.Id == id
                            select f
                            ).First();

            return form;
        }
        public async Task<Form> GetFormAsync(int id)
        {
            var form = await
                            (
                            from f in _context.Forms
                            where f.Id == id
                            select f
                            ).FirstAsync();

            return form;
        }
    }
}
