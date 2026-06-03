using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ticket_8.DAL.Context;
using Ticket_8.Models;
using Ticket_8.Utilites.Constants;
using Ticket_8.Utilites.Enums;
using Ticket_8.Utilites.Extentions;
using Ticket_8.ViewModels;

namespace Ticket_8.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = AppRoles.Admin)]
    public class MemberController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public MemberController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            HomeVM vm = new HomeVM
            {
                Members = await _context.Members.ToListAsync()
            };

            return View(vm);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateVM createVM)
        {
            if (!ModelState.IsValid)
                return View(createVM);

            if (createVM.Image == null)
            {
                ModelState.AddModelError("Image", "Şəkil seçilməyib!");
                return View(createVM);
            }

            if (!createVM.Image.ValidateType("image/"))
            {
                ModelState.AddModelError("Image", "Format düzgün deyil!");
                return View(createVM);
            }

            if (!createVM.Image.ValidateSize(3, FileSize.MB))
            {
                ModelState.AddModelError("Image", "Şəkil ölçüsü 3MB-dan böyük ola bilməz!");
                return View(createVM);
            }

            string fileName = await createVM.Image.SaveFile(_env.WebRootPath, "members");

            Member member = new Member
            {
                Name = createVM.Name,
                Description = createVM.Description,
                ImagePath = fileName
            };

            await _context.Members.AddAsync(member);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            Member? member = await _context.Members.FindAsync(id);

            if (member == null)
                return NotFound();

            EditVM editVM = new EditVM
            {
                Id = member.Id,
                Name = member.Name,
                Description = member.Description,
                ExistingImage = member.ImagePath
            };

            return View(editVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditVM editVM)
        {
            if (!ModelState.IsValid)
                return View(editVM);

            Member? member = await _context.Members.FindAsync(editVM.Id);

            if (member == null)
                return NotFound();

            if (editVM.Image != null)
            {
                if (!editVM.Image.ValidateType("image/"))
                {
                    ModelState.AddModelError("Image", "Format düzgün deyil!");
                    return View(editVM);
                }

                if (!editVM.Image.ValidateSize(3, FileSize.MB))
                {
                    ModelState.AddModelError("Image", "Şəkil 3MB-dan böyük ola bilməz!");
                    return View(editVM);
                }

                FileValidator.Delete(_env.WebRootPath, "members", member.ImagePath);
                member.ImagePath = await editVM.Image.SaveFile(_env.WebRootPath, "members");
            }

            member.Name = editVM.Name;
            member.Description = editVM.Description;

            _context.Members.Update(member);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            Member? member = await _context.Members.FindAsync(id);

            if (member == null)
                return NotFound();

            FileValidator.Delete(_env.WebRootPath, "members", member.ImagePath);

            _context.Members.Remove(member);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
