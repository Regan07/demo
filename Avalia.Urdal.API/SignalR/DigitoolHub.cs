using Avalia.Urdal.API.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.SignalR
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class DigitoolHub : Hub<IDigitoolHub>
    {
        public static List<SignalRConnection> connections = new List<SignalRConnection>();

        public async Task SendTaskAssignedNotification(int to_user_id)
        {
            //var domain = getDomain();
            //var connectionsList = connections.Where(x => x.Domain == domain && x.UserId == to_user_id);
            //if (connectionsList != null)
            //{
            //    foreach (var connection in connectionsList)
            //    {
            //        await Clients.Client(connection.ConnectionId).ReceiveTaskAssignedNotification("");
            //    }
            //}
        }

        public override async Task OnConnectedAsync()
        {
            //int userId = getUserId();
            //string domain = getDomain();
            //try
            //{
            //    var existingCon = connections.FirstOrDefault(x => x?.Domain == domain && x?.UserId == userId);
            //    if (existingCon != null)
            //    {
            //        connections.Remove(existingCon);
            //    }
            //    SignalRConnection signalRConnection = new SignalRConnection();
            //    signalRConnection.UserId = userId;
            //    signalRConnection.Domain = domain;
            //    signalRConnection.ConnectionId = Context.ConnectionId;
            //    connections.Add(signalRConnection);
            //}
            //catch (Exception)
            //{

            //}
            //try
            //{
            //    await Groups.AddToGroupAsync(Context.ConnectionId, domain);
            //    await base.OnConnectedAsync();
            //}
            //catch (Exception)
            //{
            //}
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            //int userId = getUserId();
            //string domain = getDomain();
            //try
            //{
            //    var existingCon = connections.FirstOrDefault(x => x?.Domain == domain && x?.UserId == userId);
            //    if (existingCon != null)
            //    {
            //        connections.Remove(existingCon);
            //    }
            //}
            //catch (Exception)
            //{
            //}

            //try
            //{
            //    await Groups.RemoveFromGroupAsync(Context.ConnectionId, domain);
            //}
            //catch (Exception)
            //{
            //}
            //try
            //{

            //    await base.OnDisconnectedAsync(exception);
            //}
            //catch (Exception)
            //{
            //}
        }

        private int getUserId()
        {
            int userId = 0;
            var strVal = Context.User.FindFirst(Constants.ID)?.Value;

            if (string.IsNullOrEmpty(strVal))
            {
                throw new Exception("Not a valid user!");
            }
            if (!string.IsNullOrEmpty(strVal))
            {
                userId = Int32.Parse(strVal);
            }
            return userId;
        }

        private string getDomain()
        {
            var strVal = Context.User.FindFirst(Constants.DOMAIN)?.Value;

            if (string.IsNullOrEmpty(strVal))
            {
                throw new Exception("Not a valid user!");
            }
            return strVal;
        }
    }
}
