using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace UserManagement.Core.Entities
{
    public class User
    {
        [BsonId]
        public Guid Id { get; set; } = Guid.Empty;


        [Required(ErrorMessage ="Name is Required!")]
        [StringLength(50,MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;


        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Range(1,120)]
        public int Age { get; set; }
    }
}
