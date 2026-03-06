using System.ComponentModel.DataAnnotations;

namespace FeedbackApp.Models.ViewModels
{
    public class RegisterViewModel
    {
        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(6), DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), Compare("Password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        public string Role { get; set; } = "Student";
    }

    public class LoginViewModel
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }

    public class CreateSurveyViewModel
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        public List<CreateQuestionViewModel> Questions { get; set; } = new();
    }

    public class CreateQuestionViewModel
    {
        [Required, MaxLength(500)]
        public string Text { get; set; } = string.Empty;

        public QuestionType Type { get; set; } = QuestionType.Text;

        public List<string> Options { get; set; } = new();
    }

    public class SubmitFeedbackViewModel
    {
        public int SurveyId { get; set; }
        public string SurveyTitle { get; set; } = string.Empty;
        public string? SurveyDescription { get; set; }
        public List<AnswerViewModel> Answers { get; set; } = new();
    }

    public class AnswerViewModel
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public QuestionType QuestionType { get; set; }
        public List<QuestionOption> Options { get; set; } = new();

        public string? TextAnswer { get; set; }
        public int? RatingAnswer { get; set; }
        public int? SelectedOptionId { get; set; }
    }

    public class SurveyAnalyticsViewModel
    {
        public Survey Survey { get; set; } = null!;
        public int TotalResponses { get; set; }
        public List<QuestionAnalyticsViewModel> QuestionAnalytics { get; set; } = new();
    }

    public class QuestionAnalyticsViewModel
    {
        public Question Question { get; set; } = null!;
        public double? AverageRating { get; set; }
        public Dictionary<string, int> OptionCounts { get; set; } = new();
        public List<string> TextAnswers { get; set; } = new();
    }
}
