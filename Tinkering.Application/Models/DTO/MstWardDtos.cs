using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tinkering.Application.Models.DTO
{
    public class MstWardDtos 
    {
        public string Code { get; set; } = string.Empty; // Ward Code

        public string Name { get; set; } = string.Empty; // Ward Name

        public string NameEn { get; set; } = string.Empty; // Ward English Name
        public string FullName { get; set; } = string.Empty; // FullName of Ward
        public string FullNameEn { get; set; } = string.Empty; // FullName English of Ward 
    }
}
