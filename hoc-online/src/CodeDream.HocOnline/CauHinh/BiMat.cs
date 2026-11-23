using Microsoft.Extensions.Configuration.Json;

namespace CodeDream.HocOnline.CauHinh;

/// <summary>
/// Khoá bí mật (khoá tích hợp QLĐT...) để trong bi-mat.json cạnh project, không đưa lên git.
/// File được chèn ngay sau appsettings*.json nên biến môi trường và tham số dòng lệnh vẫn ghi đè được.
/// DeepCode đọc thêm bi-mat.DeepCode.json (nếu có) để dùng khoá riêng.
/// </summary>
public static class BiMat
{
    public const string TenFile = "bi-mat.json";

    const string Mau = """
        {
          // Khoá tích hợp QLĐT: giống biến môi trường TICH_HOP_HOC_CODE_KEY bên QLĐT. File này không đưa lên git.
          "Qldt": {
            "KhoaTichHop": ""
          }
        }

        """;

    /// <summary>Tạo bi-mat.json trống nếu chưa có rồi thêm vào cấu hình. Trả về đường dẫn file.</summary>
    public static string Nap(WebApplicationBuilder builder)
    {
        var goc = builder.Environment.ContentRootPath;
        var file = Path.Combine(goc, TenFile);
        if (!File.Exists(file))
        {
            try { File.WriteAllText(file, Mau); }
            catch (IOException) { /* thư mục chỉ đọc: vẫn chạy được nếu khoá đặt bằng cách khác */ }
            catch (UnauthorizedAccessException) { }
        }

        var nguon = builder.Configuration.Sources;
        var viTri = -1;
        for (var i = 0; i < nguon.Count; i++)
            if (nguon[i] is JsonConfigurationSource j && j.Path?.StartsWith("appsettings", StringComparison.OrdinalIgnoreCase) == true)
                viTri = i;
        IConfigurationSource Tao(string path) => new JsonConfigurationSource
        {
            Path = path, Optional = true, ReloadOnChange = true, FileProvider = builder.Environment.ContentRootFileProvider,
        };
        nguon.Insert(viTri + 1, Tao(TenFile));
        nguon.Insert(viTri + 2, Tao($"bi-mat.{builder.Environment.EnvironmentName}.json"));
        return file;
    }
}
