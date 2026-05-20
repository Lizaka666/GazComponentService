using GasCalculatorApi.Data;
using GasCalculatorApi.Models;
using GasCalculatorApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GasCalculatorApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GasCalculatorController : ControllerBase
    {
        private readonly GasDbContext _context;
        private readonly CalculationService _calcService;

        public GasCalculatorController(GasDbContext context, CalculationService calcService)
        {
            _context = context;
            _calcService = calcService;
        }

        // 1. Получить все смеси для выпадающего списка
        [HttpGet("mixtures")]
        public async Task<ActionResult<List<Mixture>>> GetMixtures()
        {
            var mixtures = await _context.Mixtures.ToListAsync();
            return Ok(mixtures);
        }

        // 2. Рассчитать смесь из базы данных по её идентификатору
        [HttpGet("calculate/{id}")]
        public async Task<ActionResult<List<GasCalculationResult>>> CalculateDbMixture(int id)
        {
            var results = await _calcService.CalculateAsync(id);
            if (results == null) return NotFound("Смесь не найдена");
            return Ok(results);
        }

        // Получить все газы из справочника для выпадающих списков
        [HttpGet("gases")]
        public async Task<ActionResult<List<Gas>>> GetGases()
        {
            var gases = await _context.Gases.OrderBy(g => g.Name).ToListAsync();
            return Ok(gases);
        }

        // 3. Сохранить готовую смесь и её компоненты в базу данных
        [HttpPost("save-mixture")]
        public async Task<IActionResult> SaveMixture([FromBody] SaveMixtureRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name) || request.Pressure <= 0 || request.Volume <= 0)
            {
                return BadRequest("Некорректные параметры смеси");
            }

            var mix = new Mixture
            {
                Name = request.Name,
                // Если свойства добавлены в модель, раскомментируй:
                // Pressure = request.Pressure,
                // Volume = request.Volume,
                Items = new List<MixtureItem>()
            };

            foreach (var res in request.Components)
            {
                var gas = await _context.Gases.FirstOrDefaultAsync(g => g.Name == res.Name);
                if (gas == null)
                {
                    gas = new Gas { Name = res.Name, M = res.MolarMass, Z = res.Compressibility };
                    _context.Gases.Add(gas);
                }

                var mixtureItem = new MixtureItem
                {
                    Gas = gas,
                    Nominal = res.IsBalanceGas ? null : res.MolarFraction,
                    IsBalanceGas = res.IsBalanceGas
                };
                mix.Items.Add(mixtureItem);
            }

            _context.Mixtures.Add(mix);
            await _context.SaveChangesAsync();
            return Ok();
        }

        // 4. Добавить новый чистый газ в справочник базы данных
        [HttpPost("save-gas")]
        public async Task<IActionResult> SaveGas([FromBody] SaveGasRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name) || request.M <= 0 || request.Z <= 0)
            {
                return BadRequest("Некорректные параметры газа");
            }

            // Защита от дубликатов: проверяем, нет ли уже такого газа в базе
            var exists = await _context.Gases.AnyAsync(g => g.Name.ToLower() == request.Name.ToLower());
            if (exists)
            {
                return BadRequest("Такой газ уже существует в справочнике");
            }

            var gas = new Gas
            {
                Name = request.Name,
                M = request.M,
                Z = request.Z
            };

            _context.Gases.Add(gas);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }

    // Вспомогательный класс (модель запроса) для передачи данных через REST
    public class SaveMixtureRequest
    {
        public string Name { get; set; } = "";
        public double Pressure { get; set; }
        public double Volume { get; set; }
        public List<GasCalculationResult> Components { get; set; } = new();
    }

    // Твой новый класс запроса для передачи параметров нового газа
    public class SaveGasRequest
    {
        public string Name { get; set; } = "";
        public double M { get; set; }
        public double Z { get; set; }
    }
}