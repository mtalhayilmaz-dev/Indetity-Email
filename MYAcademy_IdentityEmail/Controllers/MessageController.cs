using MailKit.Search;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmail.Context;
using MYAcademy_IdentityEmail.Entities;

namespace MYAcademy_IdentityEmail.Controllers
{
    [Authorize]
    public class MessageController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public MessageController(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> InBox(string search)
        {
            var user = await _userManager.GetUserAsync(User);

            // Yalnızca aktif kullanıcının e-postasına gelen VE silinmemiş mesajlar
            var value = _context.Messages
                .Where(x => x.ReceiverEmail == user.Email && x.IsDeletedByReceiver == false)
                .ToList();

            // Okunmamış ve Toplam mesaj sayıları
            ViewBag.TotalCount = value.Where(x => x.IsRead == false).Count();
            ViewBag.totalMsj = value.Count();

            // Kullanıcıların listesini View'a gönderiyoruz (Ad Soyad bulmak için)
            ViewBag.Users = _userManager.Users.ToList();

            // Arama
            if (search != null)
            {
                value = value.Where(x => x.Subject.Contains(search)
                    || x.SenderEmail.Contains(search)
                    || x.MessageDetail.Contains(search)).ToList();
            }

            // Arama bittikten sonra yeniden eskiye sırala
            var messages = value.OrderByDescending(x => x.SendDate).ToList();

            return View(messages);
        }

        public async Task<IActionResult> SendBox(string search)
        {
            var value = await _userManager.GetUserAsync(User);

            // Yalnızca benim gönderdiğim VE silmediğim mesajlar
            var messageList = _context.Messages
                .Where(x => x.SenderEmail == value.Email && x.IsDeletedBySender == false)
                .OrderByDescending(x => x.SendDate)
                .ToList();

            // Arama yeri (Alıcı maili, konu veya içerik)
            if (search != null)
            {
                messageList = messageList.Where(x => x.Subject.Contains(search)
                    || x.ReceiverEmail.Contains(search)
                    || x.MessageDetail.Contains(search)).ToList();
            }

            return View(messageList);
        }

        public IActionResult CreateBox()
        {
            return View();
        }

        [HttpGet]
        public IActionResult CreateMessage()
        {
            List<SelectListItem> Kategori = (from x in _context.Categories.ToList()
                                             select new SelectListItem
                                             {
                                                 Text = x.CategoryName,
                                                 Value = x.categoryID.ToString()
                                             }).ToList();
            ViewBag.KategoriList = Kategori;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateMessage( Message m)
        {
            var values = await _userManager.GetUserAsync(User);

            var users = await _userManager.FindByEmailAsync(m.ReceiverEmail);


            if (users == null)
            {
                ModelState.AddModelError("ReceiverEmail", "Alıcı Sistemde Bulunamadı Kayıtlı Degil");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.KategoriList = (from x in _context.Categories.ToList()
                                        select new SelectListItem
                                        {
                                            Text = x.CategoryName,
                                            Value = x.categoryID.ToString()
                                        }).ToList();
                return View(m);
            }

            m.SendDate = DateTime.Now;
            m.SenderEmail = values.Email;
            m.IsRead = false;

            _context.Messages.Add(m);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Mesaj başarıyla gönderildi.";
            return RedirectToAction("SendBox");
        }

        public async Task<IActionResult> MessageDetail(int id)
        {
            var user = await _context.Messages
                .Include(x => x.Category)
                .FirstOrDefaultAsync(x => x.MessageID == id);

            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> SaveDraft(Message m)
        {
            var user = await _userManager.GetUserAsync(User);
            m.SenderEmail = user.Email;
            m.SendDate = DateTime.Now;
            m.IsRead = false;
            m.IsDraft = true;

            _context.Messages.Add(m);
            await _context.SaveChangesAsync();
            return RedirectToAction("Taslak");
        }


        [HttpPost]
        public async Task<IActionResult> DeleteDraft(int id)
        {
           

            var deger = await _context.Messages.FindAsync(id);
            _context.Messages.Remove(deger);
            await _context.SaveChangesAsync();
            return RedirectToAction("Taslak");


        }

        [HttpGet]
        public IActionResult UpdateDraft(int id)
        {
            var values = _context.Messages.Find(id);
            ViewBag.KategoriList = _context.Categories
            .Select(x => new SelectListItem
            {
                Text = x.CategoryName,
                Value = x.categoryID.ToString()
            }).ToList();
            return View(values);
        }


        [HttpPost]
        public IActionResult UpdateDraft(Message m)
        {
            _context.Messages.Update(m);
            _context.SaveChanges();
            return RedirectToAction("Taslak");
        }


        public async Task<IActionResult> Taslak()
        {
           

            var values = await _context.Messages
                .Where(x =>x.IsDraft == true)
                .OrderByDescending(x => x.SendDate)
                .ToListAsync();

            return View(values);
        }


        public IActionResult YıldızList()
        {
            var value = _context.Messages.Where(x => x.IsStarred==true).ToList();
            ViewBag.TaskCount = value.Count();
            return View(value);
        }



        public IActionResult YıldızlıMsjTrue(int id)
        {
            var value = _context.Messages.Find(id);
            value.IsStarred = true;
            _context.SaveChanges();
            return RedirectToAction("InBox");
        }

        public IActionResult YıldızlıMsjFalse(int id)
        {
            var value = _context.Messages.Find(id);
            value.IsStarred = false;
            _context.SaveChanges();
            return RedirectToAction("YıldızList");
        }


        public IActionResult DeleteByReceiver(int id)
        {
            var value = _context.Messages.Find(id);
            value.IsDeletedByReceiver = true;
            _context.SaveChanges();
            return RedirectToAction("InBox");

        }
        public IActionResult DeleteBySender(int id)
        {
            var value = _context.Messages.Find(id);
            value.IsDeletedBySender = true;
            _context.SaveChanges();
            return RedirectToAction("SendBox");

        }

        public async Task<IActionResult> TrashBox()
        {
            var user = await _userManager.GetUserAsync(User);

            var value = await _context.Messages.Where(x =>
                (x.ReceiverEmail == user.Email && x.IsDeletedByReceiver == true)
                || x.SenderEmail == user.Email && x.IsDeletedBySender == true
            ).OrderByDescending(x => x.SendDate).ToListAsync();
            return View(value);
        }

        public async Task<IActionResult> RestoreMessage(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var value = _context.Messages.Find(id);
            if (value.ReceiverEmail == user.Email)
            {
                value.IsDeletedByReceiver = false;
            }

            if (value.SenderEmail == user.Email)
            {
                value.IsDeletedBySender = false;
            }

            _context.SaveChanges();

            return RedirectToAction("TrashBox");

        }

        public IActionResult HardDelete(int id)
        {
            var value = _context.Messages.Find(id);
            _context.Remove(value);
            _context.SaveChanges();
            return RedirectToAction("TrashBox");
        }






    }
}