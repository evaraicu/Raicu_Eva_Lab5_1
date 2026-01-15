using Microsoft.AspNetCore.Mvc;
// Change the namespaces below to match your actual project name: Raicu_Eva_Lab5_1
using Raicu_Eva_Lab5_1.Models;
using Raicu_Eva_Lab5_1.Services;
using System.Threading.Tasks;

namespace Raicu_Eva_Lab5_1.Controllers
{
    public class RiskPredictionController : Controller
    {
        private readonly IRiskPredictionService _riskService;

        public RiskPredictionController(IRiskPredictionService riskService)
        {
            _riskService = riskService;
        }

        // GET: /RiskPrediction/Index
        [HttpGet]
        public IActionResult Index()
        {
            var model = new RiskPredictionViewModel();
            return View(model);
        }

        // POST: /RiskPrediction/Index          
        [HttpPost]
        public async Task<IActionResult> Index(RiskPredictionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Ensure you are using the correct class name for your input model
            var input = new RiskInput_1
            {
                InspectionType = model.InspectionType,
                ViolationDescription = model.ViolationDescription
            };

            // Call the Web API
            var prediction = await _riskService.PredictRiskAsync(input);
            model.PredictedRisk = prediction;
            return View(model);
        }
    }
}