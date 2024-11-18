using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOutlookServices
    {
        Task SyncOrderAsOutlookEvent(Order order, bool isDelete = false);
        Task SyncAppointmentAsOutlookEvent(Appointment appointment, bool isDelete = false);
        Task CreateOrUpdateRecurrentEvents(Appointment appointment);
        Task UpdateASpecificEvent(OccuranceView occuranceModel);
        Task DeleteOccurrenceEvent(AppointmentOccurrence appointmentOccurrence);
        //
        Task SyncOrderPlanAsOutlookEvent(Order order, OrderPlan orderPlan, bool isDelete = false);
        Task DeleteOrderPlanFromOutlook(int orderPlanId);
        //
        Task SyncTaskAsOutlookEvent(DAL.Models.ToDo task, bool isDelete = false);
        Task DeleteTaskFromOutlook(int taskId);
    }
}