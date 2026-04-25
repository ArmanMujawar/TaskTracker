using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Todo
    {

        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Please fill the Title")]
        [StringLength(50)]
        
        public String Title { get; set; }

        [Required(ErrorMessage = "Please fill the Description")]
        [StringLength(250)]
        
        public String ? Description { get; set; }


    }
}
