using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Entities.Generics
{
    public class Base
    {
        [Key]
        public int? Id { get; set; }

    }
}
