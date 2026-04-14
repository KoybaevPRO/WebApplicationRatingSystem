using System.ComponentModel.DataAnnotations;

namespace WebApplicationRatingSystem.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите ФИО")]
        [StringLength(25, ErrorMessage = "Не больше 25 символов")]
        public string FullName { get; set; } = "";

        [Required(ErrorMessage = "Введите предмет")]
        [StringLength(20, ErrorMessage = "Не больше 20 символов")]
        public string Subject { get; set; } = "";

        [Range(0, 20, ErrorMessage = "От 0 до 20")]
        public int CurrentScore { get; set; }

        [Range(0, 15, ErrorMessage = "От 0 до 15")]
        public int RatingScore { get; set; }

        public bool IsPassed { get; set; } = false;
    }
}