using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tinkering.Application.Models.DTO
{
    public class MstProviceDtos
    {
        public string Code { get; set; } = string.Empty; // Province Code

        public string Name { get; set; } = string.Empty; // Provine Name

        public string NameEn { get; set; } = string.Empty; // Provine English Name
        public string FullName { get; set; } = string.Empty; // Full name of province
    }
}
