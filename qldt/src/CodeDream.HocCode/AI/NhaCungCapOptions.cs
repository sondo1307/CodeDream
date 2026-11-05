namespace CodeDream.HocCode.AI;

/// <summary>Cấu hình một nhà cung cấp trong appsettings: "AI:NhaCungCap:&lt;ten&gt;".</summary>
public sealed class NhaCungCapOptions
{
    /// <summary>gemini | anthropic | openai (mọi API tương thích OpenAI: Groq, OpenRouter...) | mock</summary>
    public string Loai { get; set; } = "mock";
    public string? BaseUrl { get; set; }
    public List<string> ApiKeys { get; set; } = [];
    /// <summary>Tên tham số giới hạn token ra cho loại "openai" (OpenAI gốc dùng max_completion_tokens).</summary>
    public string MaxTokensField { get; set; } = "max_tokens";
    /// <summary>Bao lâu cho một key nghỉ sau khi bị 429/401/403.</summary>
    public int GiayNghiKhiLoi { get; set; } = 60;
}

public sealed class ChonModel
{
    public string NhaCungCap { get; set; } = "gemini";
    public string Model { get; set; } = "";
}
