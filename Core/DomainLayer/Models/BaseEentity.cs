using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models
{
    public class BaseEentity<Tkey>
    {
        public Tkey Id { get; set; } //PK
    }
}
