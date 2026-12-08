using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Interface
{
    public interface IRepository
    {
        IEnumerable<Form> GetForms();
        Form GetForm(int id);
        Form Create(Form form);
        Form Update(Form form);
        Form Delete(int id);

    }
}
