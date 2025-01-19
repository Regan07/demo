using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.DashbaordCalender;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.DashbaordCalender
{
    public class DashbaordCalenderService : IDashbaordCalenderService
    {
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IDBRepository<OrderStatusList> _orderStatusRepo;
        private readonly IAuthServices _authServices;
        public DashbaordCalenderService(IDBProcedureRepository dBProcedureRepository, 
                                        IDBRepository<OrderStatusList> orderStatusRepo, 
                                        IAuthServices authServices)
        {
            _dBProcedureRepository = dBProcedureRepository;
            _authServices = authServices;
            _orderStatusRepo = orderStatusRepo;
        }
        public async Task<ProjectResourceCalendar> ProjectResourceCalendarEvents(string startDate, string endDate)
        {
            try
            {
                ProjectResourceCalendar respons = new ProjectResourceCalendar();
                List<ResourceEvent> resourceEvents = new List<ResourceEvent>();
                if (string.IsNullOrEmpty(startDate))
                {
                    DateTime currentDate = DateTime.Now;
                    startDate = new DateTime(currentDate.Year, currentDate.Month, 1).ToString("yyyy-MM-dd");
                }
                if (string.IsNullOrEmpty(endDate))
                {
                    DateTime currentDate = DateTime.Now;
                    DateTime firstDayOfMonth = new DateTime(currentDate.Year, currentDate.Month, 1);
                    endDate = firstDayOfMonth.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd");
                }
                var result = await _dBProcedureRepository.ProjectResourceCalendarEvents(startDate, endDate);
                var invalidOrderStatusForCalendar = await _orderStatusRepo.GetMultiple(x => x.ExcludeFromResourceCalendar == true);
                var invalidOrderStatusIdsForCalendar = invalidOrderStatusForCalendar.Select(x => x.Id).ToList();
                var _resources = result.GroupBy(x => new { x.resourceId, x.title }).Select(r => new ProjectResource
                {
                    id = r.Key.resourceId.ToString(),
                    title = r.Key.title
                });

                var addedEventIds = new List<string>();
                foreach (var item in _resources)
                {
                    var _events = result.Where(x => x.resourceId == item.id && !invalidOrderStatusIdsForCalendar.Contains(x.status ?? 0));
                    foreach (var subItem in _events)
                    {
                        //  if (!addedEventIds.Contains(subItem.eventId))
                        {
                            addedEventIds.Add(subItem.eventId);

                            resourceEvents.Add(new ResourceEvent
                            {
                                id = subItem.eventId,
                                start = subItem.startDate,
                                end = subItem.endDate,
                                title = $"{subItem.number} - {subItem.name}",
                                resourceIds = subItem.resourceId
                            });
                        }
                    }
                }
                respons.resources = _resources;
                respons.events = resourceEvents;
                return respons;
            }
            catch (Exception)
            {

                throw;
            }
            throw new NotImplementedException();
        }
        public async Task<ProjectResourceCalendar> ProjectResourceCalendarEventsByUser(string startDate, string endDate)
        {
            try
            {
                ProjectResourceCalendar respons = new ProjectResourceCalendar();
                List<ResourceEvent> resourceEvents = new List<ResourceEvent>();
                if (string.IsNullOrEmpty(startDate))
                {
                    DateTime currentDate = DateTime.Now;
                    startDate = new DateTime(currentDate.Year, currentDate.Month, 1).ToString("yyyy-MM-dd");
                }
                if (string.IsNullOrEmpty(endDate))
                {
                    DateTime currentDate = DateTime.Now;
                    DateTime firstDayOfMonth = new DateTime(currentDate.Year, currentDate.Month, 1);
                    endDate = firstDayOfMonth.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd");
                }
                var result = await _dBProcedureRepository.ProjectResourceCalendarEventsByUser(startDate, endDate, _authServices.GetUserId());
                var invalidOrderStatusForCalendar = await _orderStatusRepo.GetMultiple(x => x.ExcludeFromResourceCalendar == true);
                var invalidOrderStatusIdsForCalendar = invalidOrderStatusForCalendar.Select(x => x.Id).ToList();
                var _resources = result.GroupBy(x => new { x.resourceId, x.title }).Select(r => new ProjectResource
                {
                    id = r.Key.resourceId.ToString(),
                    title = r.Key.title
                });
                foreach (var item in _resources)
                {
                    var _events = result.Where(x => x.resourceId == item.id && !invalidOrderStatusIdsForCalendar.Contains(x.status ?? 0));
                    foreach (var subItem in _events)
                    {
                        resourceEvents.Add(new ResourceEvent
                        {
                            id = subItem.eventId,
                            start = subItem.startDate,
                            end = subItem.endDate,
                            title = $"{subItem.number} - {subItem.name}",
                            resourceIds = subItem.resourceId
                        });
                    }
                }
                respons.resources = _resources;
                respons.events = resourceEvents;
                return respons;
            }
            catch (Exception)
            {

                throw;
            }
            throw new NotImplementedException();
        }
    }
}
