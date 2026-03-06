using System.ComponentModel.DataAnnotations;

namespace FeedbackApp.Models
{
    public class Survey
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        public string CreatedByUserId { get; set; } = string.Empty;

        public ICollection<Question> Questions { get; set; } = new List<Question>();
        public ICollection<FeedbackResponse> Responses { get; set; } = new List<FeedbackResponse>();
    }

    public class Question
    {
        public int Id { get; set; }

        [Required, MaxLength(500)]
        public string Text { get; set; } = string.Empty;

        public QuestionType Type { get; set; } = QuestionType.Text;

        public int SurveyId { get; set; }
        public Survey Survey { get; set; } = null!;

        public ICollection<QuestionOption> Options { get; set; } = new List<QuestionOption>();
        public ICollection<Answer> Answers { get; set; } = new List<Answer>();
    }

    public class QuestionOption
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Text { get; set; } = string.Empty;

        public int QuestionId { get; set; }
        public Question Question { get; set; } = null!;
    }

    public enum QuestionType
    {
        Text,
        Rating,
        MultipleChoice
    }

    public class FeedbackResponse
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        public Survey Survey { get; set; } = null!;
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
        public string AnonymousToken { get; set; } = Guid.NewGuid().ToString();

        public ICollection<Answer> Answers { get; set; } = new List<Answer>();
    }

    public class Answer
    {
        public int Id { get; set; }
        public int ResponseId { get; set; }
        public FeedbackResponse Response { get; set; } = null!;
        public int QuestionId { get; set; }
        public Question Question { get; set; } = null!;

        public string? TextAnswer { get; set; }
        public int? RatingAnswer { get; set; }
        public int? SelectedOptionId { get; set; }
    }
}
