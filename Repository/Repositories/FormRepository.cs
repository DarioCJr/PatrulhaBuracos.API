using Entities;
using Interface;
using Microsoft.EntityFrameworkCore;
using Repository.Context;

namespace Repository.Repositories
{
    public class FormRepository : IRepository
    {
        private readonly APIContext _context;

        public FormRepository(APIContext context)
        {
            _context = context;
        }

        public Form Create(Form form)
        {
            _context.Forms.Add(form);
            _context.SaveChanges();

            return form;
        }

        public Form Delete(int id)
        {
            var form = _context.Forms.Find(id);

            _context.Remove(form);

            return form;
        }

        public Form GetForm(int id)
        {
            var form = _context.Forms.Find(id);

            return form;
        }

        public IEnumerable<Form> GetForms()
        {
            return _context.Forms.ToList();
        }

        public Form Update(Form form)
        {
            _context.Entry(form).State = EntityState.Modified;
            _context.SaveChanges();

            return form;
        }
    }
}
