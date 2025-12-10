using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IPdfWatermarkServices
    {
        string AddWatermark(string sourcePdfPath, string watermarkText, string watermarkColor);
    }
}
