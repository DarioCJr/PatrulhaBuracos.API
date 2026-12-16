using Entities;
using PatrulhaBuracos.API.Domain.Interface.Repository.Generic;
using PatrulhaBuracos.API.Pagination;
using System;
using System.Collections.Generic;
using System.Text;

namespace PatrulhaBuracos.API.Domain.Interface.Repository
{
    public interface IFormRepository : IAPIRepository<Form>
    {
        Form GetForm(int id);

        Task<Form> GetFormAsync(int id);


    }
}
