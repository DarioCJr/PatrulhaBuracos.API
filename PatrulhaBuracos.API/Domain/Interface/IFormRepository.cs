using Entities;
using PatrulhaBuracos.API.Pagination;
using System;
using System.Collections.Generic;
using System.Text;

namespace Interface
{
    public interface IFormRepository
    {
        Task<IEnumerable<Form>> GetFormsAsync(FormParams formParams);
        Task<Form> GetFormAsync(int id);
        object GetFormCoords(int id);
        Form Create(Form form);
        Form Update(Form form);
        Form Delete(int id);

    }
}
