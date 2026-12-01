
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_IdentityEmail.Context;
using MYAcademy_IdentityEmail.Entities;

namespace MYAcademy_IdentityEmail.Controllers
{
    public class DashboardController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly EmailContext _context;

        public DashboardController(UserManager<AppUser> userManager, EmailContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("SignIn", "Login");

            var inbox = _context.Messages
                .Where(x => x.ReceiverEmail == user.Email)
                .Count();

            var sendbox = _context.Messages
                .Where(x => x.SenderEmail == user.Email)
                .Count();

            var okunamış = _context.Messages
                .Where(x => x.ReceiverEmail == user.Email && x.IsRead == false)
                .Count();

            var isStarred = _context.Messages
                .Where(x => x.ReceiverEmail == user.Email && x.IsStarred == true)
                .Count();

            var isDraft = _context.Messages
                .Where(x => x.SenderEmail == user.Email && x.IsDraft == true)
                .Count();

            var deletedByReceiver = _context.Messages
                .Where(x => x.ReceiverEmail == user.Email && x.IsDeletedByReceiver == true)
                .Count();

            var deletedBySender = _context.Messages
                .Where(x => x.SenderEmail == user.Email && x.IsDeletedBySender == true)
                .Count();

            var toplam_silinenMsj = deletedByReceiver + deletedBySender;


            // Bugünün tarihinden 6 gün geriye gidiyoruz.
            // Böylece bugün dahil toplam 7 günlük süre elde ediyoruz.
            var startDate = DateTime.Today.AddDays(-6);


            // Messages tablosuna gidiyoruz.
            var messages = _context.Messages

                // Sadece giriş yapan kullanıcının gelen mesajlarını alıyoruz.
                // Ayrıca mesajın gönderilme tarihi son 7 gün içerisinde olmalı.
                .Where(x => x.ReceiverEmail == user.Email
                         && x.SendDate >= startDate)

                // Mesajları gönderildikleri tarihe göre grupluyoruz.
                // Örneğin aynı gün gelen 5 mesajı tek grup yapıyoruz.
                .GroupBy(x => x.SendDate.Date)

                // Her grubun tarihini ve o tarihteki mesaj sayısını alıyoruz.
                .Select(x => new
                {
                    // Grubun tarihi
                    Date = x.Key,

                    // O gün gelen toplam mesaj sayısı
                    Count = x.Count()
                })

                // Sorguyu çalıştırıp listeye dönüştürüyoruz.
                .ToList();


            ViewBag.Inbox = inbox;
            ViewBag.Sendbox = sendbox;
            ViewBag.Unread = okunamış;
            ViewBag.Starred = isStarred;
            ViewBag.Draft = isDraft;
            ViewBag.Deleted = toplam_silinenMsj;
            ViewBag.Messages = messages;



            return View();
        }
    }
}
