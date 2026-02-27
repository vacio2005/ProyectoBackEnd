using AutoMapper;
using FinanzasPersonalesMVC.DTOs;
using FinanzasPersonalesMVC.Models;
using FinanzasPersonalesMVC.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FinanzasPersonalesMVC.Controllers
{
    public class GastoController : Controller
    {
        private readonly IGastoRepository _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<GastoController> _logger;

        public GastoController(IGastoRepository repository, IMapper mapper, ILogger<GastoController> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
        }

        // GET: Gasto
        public async Task<IActionResult> Index()
        {
            var gastos = await _repository.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<GastoDto>>(gastos);
            return View(dtos);
        }

        // GET: Gasto/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var gasto = await _repository.GetByIdAsync(id);
            if (gasto == null) return NotFound();
            return View(_mapper.Map<GastoDto>(gasto));
        }

        // GET: Gasto/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Gasto/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GastoCreateDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            var gasto = _mapper.Map<Gasto>(dto);
            try
            {
                await _repository.AddAsync(gasto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creando gasto");
                ModelState.AddModelError(string.Empty, "Ocurrió un error al guardar el gasto.");
                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Gasto/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var gasto = await _repository.GetByIdAsync(id);
            if (gasto == null) return NotFound();
            var dto = _mapper.Map<GastoUpdateDto>(gasto);
            return View(dto);
        }

        // POST: Gasto/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, GastoUpdateDto dto)
        {
            if (id != dto.Id) return BadRequest();
            if (!ModelState.IsValid) return View(dto);

            var gastoOriginal = await _repository.GetByIdAsync(id);
            if (gastoOriginal == null) return NotFound();

            // Actualizamos solo los campos editables
            gastoOriginal.Descripcion = dto.Descripcion;
            gastoOriginal.Monto = dto.Monto;

            try
            {
                await _repository.UpdateAsync(gastoOriginal);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error actualizando gasto id={Id}", id);
                ModelState.AddModelError(string.Empty, "Ocurrió un error al actualizar el gasto.");
                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }


        // GET: Gasto/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var gasto = await _repository.GetByIdAsync(id);
            if (gasto == null) return NotFound();
            return View(_mapper.Map<GastoDto>(gasto));
        }

        // POST: Gasto/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _repository.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error eliminando gasto id={Id}", id);
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
