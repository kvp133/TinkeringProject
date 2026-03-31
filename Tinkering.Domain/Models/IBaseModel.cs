using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tinkering.Domain.Models
{
    public interface IBaseModel
    {
        public DateTime? LogUpdDTime { get; set; } 
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; } 
        public string CreateBy { get; set; } 
        public bool FlagActive { get; set; }
    }
}
