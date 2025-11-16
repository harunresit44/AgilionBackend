namespace AgilionBackend.Models.Responses
{
    public class DialogBox
    {
        public DialogType Type { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string ButtonText { get; set; } = "Tamam";
        public string? ImageName { get; set; }
        public string? LottieName { get; set; }
    }

    public enum DialogType
    {
        Lottie,
        Image
    }
}
