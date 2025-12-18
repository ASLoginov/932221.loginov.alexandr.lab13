using Backend3.Infrastructure;
using Backend3.Models;
using Microsoft.AspNetCore.Mvc;

namespace Backend3.Controllers;

public class QuizController : Controller
{
    private const string SessionKey = "QUIZ_STATE";
    private static readonly Random Rng = new();

    [HttpGet]
    public IActionResult Index()
    {
        var st = EnsureState();

        return View("Quiz", ToVm(st, answerPrefill: ""));
    }

    [HttpPost]
    public IActionResult Next(QuizStepVm vm)
    {
        var st = EnsureState();

        if (!ModelState.IsValid)
            return View("Quiz", ToVm(st, vm.Answer));

        if (!int.TryParse(vm.Answer.Trim(), out var ans))
        {
            ModelState.AddModelError(nameof(vm.Answer), "Enter an integer number.");
            return View("Quiz", ToVm(st, vm.Answer));
        }

        st.UserAnswers[^1] = ans;

        st.Questions.Add(GenQuestion());
        st.UserAnswers.Add(null);

        HttpContext.Session.SetJson(SessionKey, st);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Finish(QuizStepVm vm)
    {
        var st = EnsureState();

        if (!ModelState.IsValid)
            return View("Quiz", ToVm(st, vm.Answer));

        if (!int.TryParse(vm.Answer.Trim(), out var ans))
        {
            ModelState.AddModelError(nameof(vm.Answer), "Enter an integer number.");
            return View("Quiz", ToVm(st, vm.Answer));
        }

        st.UserAnswers[^1] = ans;
        HttpContext.Session.SetJson(SessionKey, st);

        return RedirectToAction(nameof(Result));
    }

    [HttpGet]
    public IActionResult Result()
    {
        var st = HttpContext.Session.GetJson<QuizState>(SessionKey);
        if (st == null || st.Questions.Count == 0)
            return RedirectToAction(nameof(Index));

        var answered = st.Questions
            .Select((q, i) => new { q, i, ua = st.UserAnswers[i] })
            .Where(x => x.ua.HasValue)
            .ToList();

        var rows = answered.Select((x, k) => new
        {
            N = k + 1,
            Text = $"{x.q.A} {x.q.Op} {x.q.B} = {x.ua}",
            IsRight = x.ua!.Value == x.q.CorrectAnswer
        }).ToList();

        ViewBag.Right = rows.Count(r => r.IsRight);
        ViewBag.Total = rows.Count;
        ViewBag.Rows = rows;

        return View("QuizResult");
    }

    private QuizState EnsureState()
    {
        var st = HttpContext.Session.GetJson<QuizState>(SessionKey);
        if (st != null && st.Questions.Count > 0) return st;

        st = new QuizState();
        st.Questions.Add(GenQuestion());
        st.UserAnswers.Add(null);

        HttpContext.Session.SetJson(SessionKey, st);
        return st;
    }

    private QuizQuestion GenQuestion()
    {
        var op = Rng.Next(0, 2) == 0 ? '+' : '-';
        return new QuizQuestion
        {
            A = Rng.Next(1, 10),
            B = Rng.Next(1, 10),
            Op = op
        };
    }

    private QuizStepVm ToVm(QuizState st, string? answerPrefill)
    {
        var idx = st.Questions.Count - 1;
        var q = st.Questions[idx];

        return new QuizStepVm
        {
            Index = idx,
            Prompt = $"{q.A} {q.Op} {q.B} =",
            Answer = answerPrefill ?? ""
        };
    }
}
