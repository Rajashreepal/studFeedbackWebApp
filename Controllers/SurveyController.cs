using FeedbackApp.Data;
using FeedbackApp.Models;
using FeedbackApp.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FeedbackApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SurveyController : Controller
    {
        private readonly AppDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public SurveyController(AppDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var surveys = await _db.Surveys
                .Include(s => s.Questions)
                .Include(s => s.Responses)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
            return View(surveys);
        }

        [HttpGet]
        public IActionResult Create() => View(new CreateSurveyViewModel
        {
            Questions = new List<CreateQuestionViewModel>
            {
                new CreateQuestionViewModel()
            }
        });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSurveyViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var userId = _userManager.GetUserId(User)!;
            var survey = new Survey
            {
                Title = model.Title,
                Description = model.Description,
                CreatedByUserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            foreach (var q in model.Questions.Where(q => !string.IsNullOrWhiteSpace(q.Text)))
            {
                var question = new Question { Text = q.Text, Type = q.Type };
                if (q.Type == QuestionType.MultipleChoice)
                {
                    foreach (var opt in q.Options.Where(o => !string.IsNullOrWhiteSpace(o)))
                        question.Options.Add(new QuestionOption { Text = opt });
                }
                survey.Questions.Add(question);
            }

            _db.Surveys.Add(survey);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Survey created successfully!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var survey = await _db.Surveys.FindAsync(id);
            if (survey == null) return NotFound();
            survey.IsActive = !survey.IsActive;
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var survey = await _db.Surveys.FindAsync(id);
            if (survey == null) return NotFound();
            _db.Surveys.Remove(survey);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Survey deleted.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Analytics(int id)
        {
            var survey = await _db.Surveys
                .Include(s => s.Questions).ThenInclude(q => q.Options)
                .Include(s => s.Questions).ThenInclude(q => q.Answers)
                .Include(s => s.Responses)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (survey == null) return NotFound();

            var vm = new SurveyAnalyticsViewModel
            {
                Survey = survey,
                TotalResponses = survey.Responses.Count
            };

            foreach (var question in survey.Questions)
            {
                var qa = new QuestionAnalyticsViewModel { Question = question };

                if (question.Type == QuestionType.Rating)
                {
                    var ratings = question.Answers
                        .Where(a => a.RatingAnswer.HasValue)
                        .Select(a => a.RatingAnswer!.Value)
                        .ToList();
                    qa.AverageRating = ratings.Any() ? ratings.Average() : null;
                }
                else if (question.Type == QuestionType.MultipleChoice)
                {
                    foreach (var opt in question.Options)
                    {
                        qa.OptionCounts[opt.Text] = question.Answers
                            .Count(a => a.SelectedOptionId == opt.Id);
                    }
                }
                else
                {
                    qa.TextAnswers = question.Answers
                        .Where(a => !string.IsNullOrWhiteSpace(a.TextAnswer))
                        .Select(a => a.TextAnswer!)
                        .ToList();
                }

                vm.QuestionAnalytics.Add(qa);
            }

            return View(vm);
        }
    }
}
