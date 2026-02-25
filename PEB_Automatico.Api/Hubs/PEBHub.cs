using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace PEB_Automatico.Api.Hubs
{
    public class PEBHub : Hub
    {
        public async Task UnirseAJob(string jobId)
            => await Groups.AddToGroupAsync(Context.ConnectionId, jobId);
    }
}
