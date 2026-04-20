using Microsoft.AspNetCore.Mvc;
using OpenAI.Chat;
using System.Linq;
using OpenAI.Chat;

public async Task<IActionResult> AI()
{
    var products = _context.Products.ToList();

    string prompt = "Dựa vào dữ liệu sau, hãy gợi ý nhập hàng:\n";

    foreach (var p in products)
    {
        prompt += $"{p.Name}: còn {p.Quantity}, bán {p.SoldPerDay}/ngày\n";
    }

    var chatClient = _client.GetChatClient("gpt-4o-mini");

    var completion = await chatClient.CompleteChatAsync(
        new ChatMessage[]
        {
            new ChatMessage(ChatRole.User, prompt)
        }
    );

    var result = completion.Value.Content.FirstOrDefault()?.Text;

    ViewBag.AI = result ?? "Không có dữ liệu AI";

    return View();
}


