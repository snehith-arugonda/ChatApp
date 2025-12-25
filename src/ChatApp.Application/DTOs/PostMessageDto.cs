using Microsoft.AspNetCore.Http;

namespace ChatApp.Application.DTOs;

public class PostMessageDto
{
    public string? MessageContent { get; set; }
    public List<IFormFile>? Attachments { get; set; }
}