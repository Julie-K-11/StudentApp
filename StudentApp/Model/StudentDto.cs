using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Model
{
    public class StudentDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Group { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public double GPA { get; set; }
    }

    public class CreateStudentDto
    {
        [Required(ErrorMessage = "Ім'я є обов'язковим")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Ім'я повинно бути від 2 до 50 символів")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Прізвище є обов'язковим")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Прізвище повинно бути від 2 до 50 символів")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вік є обов'язковим")]
        [Range(16, 60, ErrorMessage = "Вік повинен бути між 16 та 60")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Група є обов'язковою")]
        [StringLength(20, MinimumLength = 2, ErrorMessage = "Назва групи повинна бути від 2 до 20 символів")]
        public string Group { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email є обов'язковим")]
        [EmailAddress(ErrorMessage = "Некоректний формат Email")]
        public string Email { get; set; } = string.Empty;

        [Range(0.0, 5.0, ErrorMessage = "GPA повинен бути між 0.0 та 5.0")]
        public double GPA { get; set; }
    }

    public class UpdateStudentDto
    {
        [Required(ErrorMessage = "Ім'я є обов'язковим")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Ім'я повинно бути від 2 до 50 символів")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Прізвище є обов'язковим")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Прізвище повинно бути від 2 до 50 символів")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вік є обов'язковим")]
        [Range(16, 60, ErrorMessage = "Вік повинен бути між 16 та 60")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Група є обов'язковою")]
        [StringLength(20, MinimumLength = 2, ErrorMessage = "Назва групи повинна бути від 2 до 20 символів")]
        public string Group { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email є обов'язковим")]
        [EmailAddress(ErrorMessage = "Некоректний формат Email")]
        public string Email { get; set; } = string.Empty;

        [Range(0.0, 5.0, ErrorMessage = "GPA повинен бути між 0.0 та 5.0")]
        public double GPA { get; set; }
    }
}
