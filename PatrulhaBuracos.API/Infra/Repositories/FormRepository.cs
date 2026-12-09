using Entities;
using Interface;
using Microsoft.EntityFrameworkCore;
using Infra.Context;
using PatrulhaBuracos.API.Pagination;

namespace Infra.Repositories
{
    public class FormRepository : IFormRepository
    {
        private readonly APIContext _context;

        public FormRepository(APIContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Form>> GetFormsAsync(FormParams formParams)
        {
            return await(
                    from form in _context.Forms.Skip((formParams.PageNumber -1) *  formParams.PageSize)
                    select form
                    ).Take(formParams.PageSize).ToListAsync();
        }
        public async Task<Form> GetFormAsync(int id)
        {
            //var form = await _context.Forms.FindAsync(id);

            var form = await (
                            from f in _context.Forms
                            where f.Id == id
                            select f).FirstAsync();

            return form;
        }
        public object GetFormCoords(int id)
        {
            //var form = await _context.Forms.FindAsync(id);

            var form = (
                            from f in _context.Forms
                            where f.Id == id
                            select new {latitude = f.Latitude,
                                        longitude = f.Longitude}).First();

            return form;
        }
        public Form Create(Form form)
        {
            _context.Forms.Add(form);

            return form;
        }
        public Form Delete(int id)
        {
            var form = _context.Forms.Find(id);

            _context.Remove(form);

            return form;
        }
        public Form Update(Form form)
        {
            _context.Forms.Update(form);

            return form;
        }
    }
}
