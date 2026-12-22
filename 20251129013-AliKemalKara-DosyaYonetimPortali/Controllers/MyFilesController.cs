using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using FilePortal.Helpers;
using FilePortal.Hubs;
using FilePortal.Models;
using FilePortal.Repositories;
using FilePortal.ViewModels;

namespace FilePortal.Controllers
{
    // Kullanıcı tarafı: "Dosyalarım" sayfası. Giriş yapmış herkes kullanabilir.
    [Authorize]
    public class MyFilesController : Controller
    {
        private readonly FileRepository _fileRepository;
        private readonly FolderRepository _folderRepository;
        private readonly ShareRepository _shareRepository;
        private readonly ActivityLogRepository _logRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;
        private readonly INotyfService _notify;
        private readonly IWebHostEnvironment _env;
        private readonly IHubContext<GeneralHub> _generalHub;
        ResultModel _result = new ResultModel();

        public MyFilesController(FileRepository fileRepository, FolderRepository folderRepository, ShareRepository shareRepository,
            ActivityLogRepository logRepository, UserManager<AppUser> userManager, IMapper mapper, INotyfService notify, IWebHostEnvironment env,
            IHubContext<GeneralHub> generalHub)
        {
            _generalHub = generalHub;
            _fileRepository = fileRepository;
            _folderRepository = folderRepository;
            _shareRepository = shareRepository;
            _logRepository = logRepository;
            _userManager = userManager;
            _mapper = mapper;
            _notify = notify;
            _env = env;
        }

        // Giriş yapan kullanıcının Id'si (cookie'deki claim'den okunur)
        private string CurrentUserId
        {
            get { return _userManager.GetUserId(User); }
        }

        // SignalR: dosya sayısı değişince admin dashboard'una yeni sayıyı ve işlemi gönderir
        private async Task SendFileInfoAsync(string eventName, string action, string message)
        {
            var model = new HubModel();
            model.Count = await _fileRepository.Where(f => f.IsActive).CountAsync();
            model.TotalSize = FileHelper.FormatSize(await _fileRepository.Where(f => true).SumAsync(f => f.Size));
            model.Action = action;
            model.Message = message;
            model.UserFullName = User.FindFirst("FullName")?.Value;
            model.Created = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            await _generalHub.Clients.All.SendAsync(eventName, model);
        }

        // SignalR: paylaşım oluşturulunca aktif paylaşım sayısını gönderir
        private async Task SendShareInfoAsync(string eventName, string action, string message)
        {
            var model = new HubModel();
            model.Count = await _shareRepository.Where(s => s.IsActive).CountAsync();
            model.Action = action;
            model.Message = message;
            model.UserFullName = User.FindFirst("FullName")?.Value;
            model.Created = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            await _generalHub.Clients.All.SendAsync(eventName, model);
        }

        public async Task<IActionResult> Index(int? folderId)
        {
            // 1) Kullanıcının bütün klasörlerini al (yol ve alt klasörler için)
            var allFolders = await _folderRepository.Where(f => f.UserId == CurrentUserId).ToListAsync();

            // 2) Açılmak istenen klasör bu kullanıcının değilse 404
            var currentFolder = allFolders.FirstOrDefault(f => f.Id == folderId);
            if (folderId != null && currentFolder == null)
            {
                return NotFound();
            }

            // 3) Üstteki yol: açık klasörden başlayıp ana dizine kadar üst klasörlere çık
            var path = new List<Folder>();
            var folder = currentFolder;
            while (folder != null)
            {
                path.Insert(0, folder);
                folder = allFolders.FirstOrDefault(f => f.Id == folder.ParentFolderId);
            }

            // 4) Bu klasördeki alt klasörler ve çöpte olmayan dosyalar
            var subFolders = allFolders.Where(f => f.ParentFolderId == folderId).OrderBy(f => f.Name).ToList();
            var files = await _fileRepository
                .Where(f => f.UserId == CurrentUserId && f.FolderId == folderId && f.IsActive)
                .OrderByDescending(f => f.Created)
                .ToListAsync();

            var user = await _userManager.GetUserAsync(User);

            var model = new MyFilesModel();
            model.CurrentFolder = _mapper.Map<FolderModel>(currentFolder);
            model.Path = _mapper.Map<List<FolderModel>>(path);
            model.Folders = _mapper.Map<List<FolderModel>>(subFolders);
            model.Files = _mapper.Map<List<FileModel>>(files);
            model.UsedSize = await _fileRepository.GetUsedSizeAsync(CurrentUserId);
            model.QuotaMB = user.QuotaMB;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(IFormFile? file, int? folderId)
        {
            // 1) Kontroller: dosya seçildi mi, uzantı izinli mi, boyut, klasör ve kota
            if (file == null || file.Length == 0)
            {
                _notify.Error("Lütfen bir dosya seçiniz!");
                return RedirectToAction("Index", new { folderId });
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!FileHelper.AllowedExtensions.Contains(extension))
            {
                _notify.Error(extension + " uzantılı dosyalar yüklenemez!");
                return RedirectToAction("Index", new { folderId });
            }

            if (file.Length > FileHelper.MaxFileSize)
            {
                _notify.Error("Dosya boyutu en fazla 20 MB olabilir!");
                return RedirectToAction("Index", new { folderId });
            }

            if (folderId != null)
            {
                var folderCount = await _folderRepository.Where(f => f.Id == folderId && f.UserId == CurrentUserId).CountAsync();
                if (folderCount == 0)
                {
                    return NotFound();
                }
            }

            var user = await _userManager.GetUserAsync(User);
            var usedSize = await _fileRepository.GetUsedSizeAsync(CurrentUserId);
            if (usedSize + file.Length > user.QuotaMB * 1024L * 1024)
            {
                _notify.Error("Depolama kotanız doldu! Çöp kutusunu boşaltabilirsiniz.");
                return RedirectToAction("Index", new { folderId });
            }

            // 2) Dosyayı diske benzersiz bir adla kaydet (aynı isimli dosyalar birbirini ezmesin)
            var storedName = Guid.NewGuid().ToString("N") + extension;
            using (var stream = new FileStream(FileHelper.GetUploadPath(_env, storedName), FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // 3) Dosyanın türünü (pdf, resim ...) uzantıdan bul
            string contentType;
            if (!new FileExtensionContentTypeProvider().TryGetContentType(file.FileName, out contentType))
            {
                contentType = "application/octet-stream";
            }

            // 4) Veritabanına kaydet
            var fileItem = new FileItem();
            fileItem.OriginalName = Path.GetFileName(file.FileName);
            fileItem.StoredName = storedName;
            fileItem.Extension = extension;
            fileItem.ContentType = contentType;
            fileItem.Size = file.Length;
            fileItem.FolderId = folderId;
            fileItem.UserId = CurrentUserId;
            fileItem.IsActive = true;
            fileItem.Created = DateTime.Now;
            fileItem.Updated = DateTime.Now;
            await _fileRepository.AddAsync(fileItem);

            string logText = User.Identity.Name + " '" + fileItem.OriginalName + "' dosyasını yükledi.";
            await _logRepository.AddLogAsync(CurrentUserId, "Dosya Yükleme", logText);
            await SendFileInfoAsync("onFileAdd", "Dosya Yükleme", logText);
            _notify.Success("Dosya Yüklendi.");
            return RedirectToAction("Index", new { folderId });
        }

        public async Task<IActionResult> Download(int id)
        {
            var fileItem = await _fileRepository.GetByIdAsync(id);
            if (fileItem == null)
            {
                return NotFound();
            }

            // Sadece dosyanın sahibi veya admin indirebilir
            if (fileItem.UserId != CurrentUserId && !User.IsInRole("Admin"))
            {
                return NotFound();
            }

            var path = FileHelper.GetUploadPath(_env, fileItem.StoredName);
            return PhysicalFile(path, fileItem.ContentType, fileItem.OriginalName);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddFolder(FolderModel model)
        {
            if (!ModelState.IsValid)
            {
                _notify.Error("Klasör adı 1-100 karakter olmalıdır!");
                return RedirectToAction("Index", new { folderId = model.ParentFolderId });
            }

            // Üst klasör başka kullanıcıya aitse işlem yapılmaz
            if (model.ParentFolderId != null)
            {
                var parentCount = await _folderRepository.Where(f => f.Id == model.ParentFolderId && f.UserId == CurrentUserId).CountAsync();
                if (parentCount == 0)
                {
                    return NotFound();
                }
            }

            var folder = _mapper.Map<Folder>(model);
            folder.Name = model.Name.Trim();
            folder.UserId = CurrentUserId;
            folder.IsActive = true;
            folder.Created = DateTime.Now;
            folder.Updated = DateTime.Now;
            await _folderRepository.AddAsync(folder);

            await _logRepository.AddLogAsync(CurrentUserId, "Klasör Oluşturma", User.Identity.Name + " '" + folder.Name + "' klasörünü oluşturdu.");
            _notify.Success("Klasör Oluşturuldu.");
            return RedirectToAction("Index", new { folderId = model.ParentFolderId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFolder(int id)
        {
            var folder = await _folderRepository.Where(f => f.Id == id && f.UserId == CurrentUserId).FirstOrDefaultAsync();
            if (folder == null)
            {
                return NotFound();
            }

            // Sadece boş klasör silinebilir (çöp kutusundaki dosyalar da sayılır)
            var subFolderCount = await _folderRepository.Where(f => f.ParentFolderId == id).CountAsync();
            var fileCount = await _fileRepository.Where(f => f.FolderId == id).CountAsync();
            if (subFolderCount > 0 || fileCount > 0)
            {
                _notify.Error("Sadece boş klasörler silinebilir (çöp kutusundaki dosyalar dahil)!");
                return RedirectToAction("Index", new { folderId = id });
            }

            await _folderRepository.DeleteAsync(id);
            await _logRepository.AddLogAsync(CurrentUserId, "Klasör Silme", User.Identity.Name + " '" + folder.Name + "' klasörünü sildi.");
            _notify.Success("Klasör Silindi.");
            return RedirectToAction("Index", new { folderId = folder.ParentFolderId });
        }

        // AJAX: dosyayı çöp kutusuna taşır (IsActive = false)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MoveToTrash(int id)
        {
            var fileItem = await _fileRepository.Where(f => f.Id == id && f.UserId == CurrentUserId).FirstOrDefaultAsync();
            if (fileItem == null)
            {
                _result.Status = false;
                _result.Message = "Dosya bulunamadı.";
                return Json(_result);
            }

            fileItem.IsActive = false;
            fileItem.Updated = DateTime.Now;
            await _fileRepository.UpdateAsync(fileItem);
            string logText = User.Identity.Name + " '" + fileItem.OriginalName + "' dosyasını çöpe taşıdı.";
            await _logRepository.AddLogAsync(CurrentUserId, "Çöpe Taşıma", logText);
            await SendFileInfoAsync("onFileUpdate", "Çöpe Taşıma", logText);

            _result.Status = true;
            _result.Message = "Dosya çöp kutusuna taşındı.";
            return Json(_result);
        }

        public async Task<IActionResult> Trash()
        {
            var files = await _fileRepository
                .Where(f => f.UserId == CurrentUserId && !f.IsActive)
                .OrderByDescending(f => f.Updated)
                .ToListAsync();
            var fileModels = _mapper.Map<List<FileModel>>(files);
            return View(fileModels);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id)
        {
            var fileItem = await _fileRepository.Where(f => f.Id == id && f.UserId == CurrentUserId && !f.IsActive).FirstOrDefaultAsync();
            if (fileItem == null)
            {
                return NotFound();
            }

            // Dosyanın klasörü silindiyse ana dizine geri al
            if (fileItem.FolderId != null)
            {
                var folder = await _folderRepository.GetByIdAsync(fileItem.FolderId.Value);
                if (folder == null)
                {
                    fileItem.FolderId = null;
                }
            }

            fileItem.IsActive = true;
            fileItem.Updated = DateTime.Now;
            await _fileRepository.UpdateAsync(fileItem);
            string logText = User.Identity.Name + " '" + fileItem.OriginalName + "' dosyasını geri aldı.";
            await _logRepository.AddLogAsync(CurrentUserId, "Geri Alma", logText);
            await SendFileInfoAsync("onFileUpdate", "Geri Alma", logText);
            _notify.Success("Dosya Geri Alındı.");
            return RedirectToAction("Trash");
        }

        // AJAX: çöpteki dosyayı veritabanından ve diskten tamamen siler
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePermanent(int id)
        {
            var fileItem = await _fileRepository.Where(f => f.Id == id && f.UserId == CurrentUserId && !f.IsActive).FirstOrDefaultAsync();
            if (fileItem == null)
            {
                _result.Status = false;
                _result.Message = "Dosya bulunamadı.";
                return Json(_result);
            }

            await _fileRepository.DeleteAsync(id);
            FileHelper.DeleteFromDisk(_env, fileItem.StoredName);
            string logText = User.Identity.Name + " '" + fileItem.OriginalName + "' dosyasını kalıcı olarak sildi.";
            await _logRepository.AddLogAsync(CurrentUserId, "Kalıcı Silme", logText);
            await SendFileInfoAsync("onFileDelete", "Kalıcı Silme", logText);

            _result.Status = true;
            _result.Message = "Dosya kalıcı olarak silindi.";
            return Json(_result);
        }

        // AJAX: 7 gün geçerli paylaşım linki oluşturur
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateShare(int id)
        {
            var fileItem = await _fileRepository.Where(f => f.Id == id && f.UserId == CurrentUserId && f.IsActive).FirstOrDefaultAsync();
            if (fileItem == null)
            {
                _result.Status = false;
                _result.Message = "Dosya bulunamadı.";
                return Json(_result);
            }

            var share = new Share();
            share.Token = Guid.NewGuid().ToString("N");
            share.ExpireDate = DateTime.Now.AddDays(7);
            share.FileItemId = id;
            share.IsActive = true;
            share.Created = DateTime.Now;
            share.Updated = DateTime.Now;
            await _shareRepository.AddAsync(share);
            string logText = User.Identity.Name + " '" + fileItem.OriginalName + "' için paylaşım linki oluşturdu.";
            await _logRepository.AddLogAsync(CurrentUserId, "Paylaşım", logText);
            await SendShareInfoAsync("onShareAdd", "Paylaşım", logText);

            _result.Status = true;
            _result.Message = "Paylaşım linki oluşturuldu (7 gün geçerli).";
            _result.Data = Url.Action("Shared", "MyFiles", new { token = share.Token }, Request.Scheme);
            return Json(_result);
        }

        // Paylaşım linki: giriş yapmadan dosyayı indirir
        [AllowAnonymous]
        [HttpGet("s/{token}")]
        public async Task<IActionResult> Shared(string token)
        {
            var share = await _shareRepository
                .Where(s => s.Token == token)
                .Include(s => s.FileItem)
                .FirstOrDefaultAsync();

            // Link yoksa, iptal edildiyse, dosya çöpteyse veya süresi dolduysa geçersiz
            if (share == null || !share.IsActive || !share.FileItem.IsActive)
            {
                return NotFound("Paylaşım linki geçersiz veya süresi dolmuş.");
            }
            if (share.ExpireDate != null && share.ExpireDate < DateTime.Now)
            {
                return NotFound("Paylaşım linki geçersiz veya süresi dolmuş.");
            }

            share.DownloadCount = share.DownloadCount + 1;
            await _shareRepository.UpdateAsync(share);

            var path = FileHelper.GetUploadPath(_env, share.FileItem.StoredName);
            return PhysicalFile(path, share.FileItem.ContentType, share.FileItem.OriginalName);
        }
    }
}
