using DUAN_THUEXE.Services;
using DUAN_THUEXE.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DUAN_THUEXE.Controllers;

[Authorize(Roles = "Admin")]
public class QuanLyXeController : Controller
{
    private readonly QuanLyXeService _service;
    public QuanLyXeController(QuanLyXeService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Index(string? tuKhoa, string? trangThai, int trang = 1)
        => View(await _service.LayDanhSachAsync(tuKhoa, trangThai, trang));

    [HttpGet]
    public IActionResult Them() => View(new QuanLyXeFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Them(QuanLyXeFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        try
        {
            var kq = await _service.ThemAsync(model);
            if (!kq.ThanhCong)
            {
                ModelState.AddModelError(string.Empty, kq.ThongBao);
                return View(model);
            }
            TempData["ThanhCong"] = kq.ThongBao;
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidDataException ex)
        {
            ModelState.AddModelError(nameof(model.AnhMoi), ex.Message);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Sua(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return BadRequest();
        var model = await _service.LayDeSuaAsync(id);
        return model == null ? NotFound() : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Sua(string id, QuanLyXeFormViewModel model)
    {
        if (string.IsNullOrWhiteSpace(id) || id != model.MaXe) return BadRequest();
        if (!ModelState.IsValid) return View(model);
        try
        {
            var kq = await _service.SuaAsync(id, model);
            if (!kq.ThanhCong)
            {
                ModelState.AddModelError(string.Empty, kq.ThongBao);
                model.HinhAnhHienTai = (await _service.LayDeSuaAsync(id))?.HinhAnhHienTai;
                return View(model);
            }
            TempData["ThanhCong"] = kq.ThongBao;
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidDataException ex)
        {
            ModelState.AddModelError(nameof(model.AnhMoi), ex.Message);
            model.HinhAnhHienTai = (await _service.LayDeSuaAsync(id))?.HinhAnhHienTai;
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> NgungChoThue(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return BadRequest();
        var kq = await _service.NgungChoThueAsync(id);
        TempData[kq.ThanhCong ? "ThanhCong" : "Loi"] = kq.ThongBao;
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MoLaiChoThue(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return BadRequest();
        var kq = await _service.MoLaiChoThueAsync(id);
        TempData[kq.ThanhCong ? "ThanhCong" : "Loi"] = kq.ThongBao;
        return RedirectToAction(nameof(Index));
    }
}
