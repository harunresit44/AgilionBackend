using Microsoft.AspNetCore.Http;
using System.Text.Json.Serialization;

namespace AgilionBackend.Models.Responses
{
    public class BaseResponse
    {
        [JsonPropertyOrder(0)]
        public int? Error { get; set; } = null;

        [JsonPropertyOrder(1)]
        public DialogBox? DialogBox { get; set; } = null;

        // ✅ Başarılı durumda (error: null, dialogBox: null + data)
        public static IResult Success(object data)
        {
            var response = new Dictionary<string, object?>
            {
                { "error", null },
                { "dialogBox", null }
            };

            foreach (var prop in data.GetType().GetProperties())
            {
                response[prop.Name] = prop.GetValue(data);
            }

            return Results.Ok(response);
        }


        // ❌ Hatalı durumda (ErrorCatalog’tan hata bilgisi çekilir)
        public static IResult Fail(int errorCode)
        {
            var dialog = ErrorCatalog.GetDialog(errorCode);
            return Results.BadRequest(new
            {
                error = errorCode,
                dialogBox = dialog
            });
        }

    }

    public class BaseResponseException : Exception
{
    public int ErrorCode { get; }

    public BaseResponseException(int errorCode)
    {
        ErrorCode = errorCode;
    }
}


    // 🔹 Dictionary -> ExpandoObject dönüştürme helper
    internal static class ObjectExtensions
    {
        public static IDictionary<string, object?> ToExpando(this IDictionary<string, object?> dictionary)
        {
            return new System.Dynamic.ExpandoObject() as IDictionary<string, object?> ?? new Dictionary<string, object?>();
        }
    }
}
