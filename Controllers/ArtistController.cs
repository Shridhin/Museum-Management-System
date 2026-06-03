using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Museum_Management_System.Data;
using Museum_Management_System.Models;
using Microsoft.AspNetCore.Authorization;
using System.Linq;

namespace Museum_Management_System.Controllers
{
    public class ArtistController : Controller
    {
        private readonly MuseumContext _context;

        public ArtistController(MuseumContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var artists = _context.Artists.ToList();
            return View(artists);
        }

        //uthorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        //uthorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Create(Artist artist)
        {
            if (ModelState.IsValid)
            {
                _context.Artists.Add(artist);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(artist);
        }

        //uthorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var artist = _context.Artists.Find(id);

            if (artist == null)
                return NotFound();

            return View(artist);
        }

        public IActionResult Delete(int id)
        {
            var artist = _context.Artists.Find(id);

            if (artist == null)
                return NotFound();

            return View(artist);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var artist = _context.Artists.Find(id);

            if (artist == null)
                return NotFound();

            _context.Artists.Remove(artist);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
