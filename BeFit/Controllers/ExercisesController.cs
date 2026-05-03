using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace BeFit.Controllers
{
    [Authorize]
    public class ExercisesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ExercisesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var exercises = _context.Exercise
                .Include(e => e.ExerciseType)
                .Include(e => e.Session)
                .ThenInclude(s => s.User)
                .Where(e => e.Session.UserId == userId || User.IsInRole("Admin"));

            return View(await exercises.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exercise = await _context.Exercise
                .Include(e => e.ExerciseType)
                .Include(e => e.Session)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (exercise == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (exercise.Session.UserId != userId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            return View(exercise);
        }
        public IActionResult Create()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseType, "Id", "Name");

            ViewData["SessionId"] = new SelectList(
                _context.Session.Where(s => s.UserId == userId || User.IsInRole("Admin")),
                "Id",
                "Start"
            );

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Weight,NumOfSeries,NumOfReps,ExerciseTypeId,SessionId")] Exercise exercise)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var session = await _context.Session.FindAsync(exercise.SessionId);

            if (session == null)
            {
                return NotFound();
            }

            if (session.UserId != userId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            if (ModelState.IsValid)
            {
                _context.Add(exercise);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseType, "Id", "Name", exercise.ExerciseTypeId);

            ViewData["SessionId"] = new SelectList(
                _context.Session.Where(s => s.UserId == userId || User.IsInRole("Admin")),
                "Id",
                "Start",
                exercise.SessionId
            );
            return View(exercise);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exercise = await _context.Exercise
                .Include(e => e.Session)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (exercise == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (exercise.Session.UserId != userId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseType, "Id", "Name", exercise.ExerciseTypeId);

            ViewData["SessionId"] = new SelectList(
                _context.Session.Where(s => s.UserId == userId || User.IsInRole("Admin")),
                "Id",
                "Start",
                exercise.SessionId
            );

            return View(exercise);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Weight,NumOfSeries,NumOfReps,ExerciseTypeId,SessionId")] Exercise exercise)
        {
            if (id != exercise.Id)
            {
                return NotFound();
            }
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var oldExercise = await _context.Exercise
                .AsNoTracking()
                .Include(e => e.Session)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (oldExercise == null)
            {
                return NotFound();
            }

            if (oldExercise.Session.UserId != userId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            var selectedSession = await _context.Session.FindAsync(exercise.SessionId);

            if (selectedSession == null)
            {
                return NotFound();
            }

            if (selectedSession.UserId != userId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(exercise);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ExerciseExists(exercise.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseType, "Id", "Name", exercise.ExerciseTypeId);

            ViewData["SessionId"] = new SelectList(
                _context.Session.Where(s => s.UserId == userId || User.IsInRole("Admin")),
                "Id",
                "Start",
                exercise.SessionId
            );
            return View(exercise);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exercise = await _context.Exercise
                .Include(e => e.ExerciseType)
                .Include(e => e.Session)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (exercise == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (exercise.Session.UserId != userId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            return View(exercise);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var exercise = await _context.Exercise
                .Include(e => e.Session)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (exercise == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (exercise.Session.UserId != userId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            _context.Exercise.Remove(exercise);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool ExerciseExists(int id)
        {
            return _context.Exercise.Any(e => e.Id == id);
        }

    }
}
