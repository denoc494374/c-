using System.ComponentModel.DataAnnotations;

namespace CSharpCRUD
{
    public class User
    {
        [Key]
        public int user_id { get; set; }
        public string? name { get; set; }
        public string? email { get; set; }
    }
}