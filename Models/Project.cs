using System;
using System.ComponentModel.DataAnnotations;

namespace FrontendAppActivity.Models
{
    public class Project
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Project Title is required.")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a project status.")]
        public string Status { get; set; } = "Pending";

        public DateTime DateCreated { get; set; } = DateTime.Now;
    }
}