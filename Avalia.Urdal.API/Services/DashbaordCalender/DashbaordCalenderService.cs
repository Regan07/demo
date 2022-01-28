using Avalia.Urdal.DAL.Interfaces;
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
        public DashbaordCalenderService(IDBProcedureRepository dBProcedureRepository)
        {
            _dBProcedureRepository = dBProcedureRepository;
        }
        public ProjectResourceCalendar ProjectResourceCalendarEvents(string startDate, string endDate)
        {
            try
            {
                ProjectResourceCalendar respons = new ProjectResourceCalendar();
                List<ResourceEvent> resourceEvents = new List<ResourceEvent>();
                List<ProjectResourceCalendar_dbresult> result= _dBProcedureRepository.ProjectResourceCalendarEvents(startDate, endDate);
                var _resources= result.GroupBy(x => new { x.resourceId,x.title }).Select(r => new ProjectResource
                {
                    id = r.Key.resourceId.ToString(),
                    title = r.Key.title
                });
                foreach (var item in _resources)
                {
                    var _events = result.Where(x => x.resourceId == item.id);
                    foreach (var subItem in _events)
                    {
                        resourceEvents.Add(new ResourceEvent
                        {
                            id=subItem.eventId,
                            start=subItem.startDate,
                            end = subItem.endDate,
                            title =subItem.number,
                            resourceIds= subItem.resourceId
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
