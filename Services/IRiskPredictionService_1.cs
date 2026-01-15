using System.Threading.Tasks;
using Raicu_Eva_Lab5_1.Models;

namespace Raicu_Eva_Lab5_1.Services
{
    public interface IRiskPredictionService 
    { 
        Task<string> PredictRiskAsync(RiskInput_1 input); 
    }
}