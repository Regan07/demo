using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IDigiQuipServices
    {
        Task SyncEquipment(Equipment equipment, EquipmentModel model, EquipmentFabricate fabricateObj);
    }
}
