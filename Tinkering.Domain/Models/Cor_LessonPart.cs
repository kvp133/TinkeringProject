using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tinkering.Domain.Models
{
    public class Cor_LessonPart : IBaseModel
    {
        [Key]
        public long LessonPartId { get; set; }

        [ForeignKey(nameof(Lesson))]
        public long LessonId { get; set; }
        public int OrderIdx { get; set; }
        public string Title { get; set; } = string.Empty;

        public LessonPartType Type { get; set; }

        /// <summary>
        /// Duration in seconds for this lesson part (if applicable)
        /// </summary>
        public int? DurationSeconds { get; set; }

        public LessonPartStatus Status { get; set; } = LessonPartStatus.Pending;

        // Navigation
        public virtual Mst_Lesson? Lesson { get; set; }
        public virtual ICollection<Cor_LessonPartQuiz>? Quizzes { get; set; } = new List<Cor_LessonPartQuiz>();
        public virtual Cor_LessonPartTheory? Theory { get; set; }
        public virtual ICollection<Cor_LessonPartCode>? Codes { get; set; } = new List<Cor_LessonPartCode>();
        public virtual ICollection<Cor_LessonPartCodeTestCase>? TestCases { get; set; } = new List<Cor_LessonPartCodeTestCase>();
        public virtual Cor_LessonPartVideo? Video { get; set; }

        public enum LessonPartStatus
        {
            Pending = 0,
            Approved = 1,
            Rejected = 2
        }

        public enum LessonPartType : int
        {
            Quiz = 0,
            Theory = 1,
            Code = 2,
            Video = 3
        }
        public DateTime? LogUpdDTime { get; set; }
        public string? LogUpdBy { get; set; }
        public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
        public string CreateBy { get; set; } = string.Empty;
        public bool FlagActive { get; set; } = true;
    }
}
