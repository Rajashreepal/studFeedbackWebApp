using FeedbackApp.Data;
using FeedbackApp.Models;
using FeedbackApp.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FeedbackApp.Controllers
{
    public class FeedbackController : Controller
    {
        private readonly AppDbContext _db;

        public FeedbackController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var surveys = await _db.Surveys
                .Where(s => s.IsActive)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
            return View(surveys);
        }

        [HttpGet]
        public async Task<IActionResult> Submit(int id)
        {
            var survey = await _db.Surveys
                .Include(s => s.Questions).ThenInclude(q => q.Options)
                .FirstOrDefaultAsync(s => s.Id == id && s.IsActive);

            if (survey == null) return NotFound();

            var vm = new SubmitFeedbackViewModel
            {
                SurveyId = survey.Id,
                SurveyTitle = survey.Title,
                SurveyDescription = survey.Description,
                Answers = survey.Questions.Select(q => new AnswerViewModel
                {
                    QuestionId = q.Id,
                    QuestionText = q.Text,
                    QuestionType = q.Type,
                    Options = q.Options.ToList()
                }).ToList()
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(SubmitFeedbackViewModel model)
        {
            var survey = await _db.Surveys
                .Include(s => s.Questions).ThenInclude(q => q.Options)
                .FirstOrDefaultAsync(s => s.Id == model.SurveyId && s.IsActive);

            if (survey == null) return NotFound();

            var response = new FeedbackResponse
            {
                SurveyId = model.SurveyId,
                SubmittedAt = DateTime.UtcNow,
                AnonymousToken = Guid.NewGuid().ToString()
            };

            foreach (var answer in model.Answers)
            {
                response.Answers.Add(new Answer
                {
                    QuestionId = answer.QuestionId,
                    TextAnswer = answer.TextAnswer,
                    RatingAnswer = answer.RatingAnswer,
                    SelectedOptionId = answer.SelectedOptionId
                });
            }

            _db.FeedbackResponses.Add(response);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Your feedback has been submitted anonymously. Thank you!";
            return RedirectToAction("ThankYou");
        }

        public IActionResult ThankYou() => View();
    }
}
