using System;
using Microsoft.AspNetCore.SignalR;
namespace SignalrChat.Hubs;

public class ChatHub : Hub
{
    // The browser will call this sendMessage() method to send a message to all clients.
    public async Task SendMessage(string user, string message)
    {
        // The server calls the receiveMessage() function on all connected client browsers.
        await Clients.All.SendAsync("ReceiveMessage", user, message);
    }
}

