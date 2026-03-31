using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tinkering.Domain.Models
{
    public class Sys_Log : IBaseModel
    {
        public long Id { get; set; }

        // Context
        public string? CorrelationId { get; set; }
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public string? Source { get; set; } // e.g., Middleware, Controller, Service

        // Request
        public string? HttpMethod { get; set; }
        public string? Path { get; set; }
        public string? QueryString { get; set; }
        public int? StatusCode { get; set; }
        public long? DurationMs { get; set; }

        // Payloads (truncated if large)
        public string? RequestBody { get; set; }
        public string? ResponseBody { get; set; }

        // Error
        public string? Level { get; set; } // Info, Warning, Error
        public string? Message { get; set; }
        public string? ExceptionType { get; set; }
        public string? ExceptionMessage { get; set; }
        public string? ExceptionStackTrace { get; set; }

        // Audit fields
        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; }
        public string CreateBy { get; set; } = "system";
        public bool FlagActive { get; set; } = true;
    }
}


