using Microsoft.AspNetCore.SignalR;

namespace SmartGearOnline.Hubs
{
    public class ProductHub : Hub
    {
        public async Task NotifyProductAdded(string productName)
        {
            await Clients.All.SendAsync("ProductAdded", productName);
        }
    }
}

