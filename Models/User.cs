using System.ComponentModel.DataAnnotations;

namespace DotnetAPI
{
    public partial class User
    {
        public int UserId { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; }

        [Required]
        [RegularExpression("^(Male|Female)$",
            ErrorMessage = "Gender must be Male, Female.")]
        public string Gender { get; set; }

        public bool Active { get; set; }

        public User()
        {
            FirstName ??= "";
            LastName ??= "";
            Email ??= "";
            Gender ??= "";
        }
    }
}
