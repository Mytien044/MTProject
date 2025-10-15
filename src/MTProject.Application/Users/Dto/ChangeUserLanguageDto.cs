using System.ComponentModel.DataAnnotations;

namespace MTProject.Users.Dto
{
    public class ChangeUserLanguageDto
    {
        [Required]
        public string LanguageName { get; set; }
    }
}