using Entities.Generics;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities
{
    public class Form : Base
    {
        public string Endereco { get; set; }
        public string Arquivo { get; set; }
        public string? Email { get; set; }
        public int? NumContato { get; set; }
    }
}
