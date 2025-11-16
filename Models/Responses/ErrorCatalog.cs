using System.Collections.Generic;

namespace AgilionBackend.Models.Responses
{
    public static class ErrorCatalog
    {
        private static readonly Dictionary<int, DialogBox> Errors = new()
        {
                  {
                101,
                new DialogBox
                {
                    Type = DialogType.Lottie,
                    Title = "Uyarı",
                    Message = "Oda bulunamadı. Lütfen geçerli bir oda kodu girin.",
                    ButtonText = "Tamam",
                    ImageName = null,
                    LottieName = "error-warning"
                }
            },

            // Oda kodu boş bırakılmış
            {
                102,
                new DialogBox
                {
                    Type = DialogType.Lottie,
                    Title = "Uyarı",
                    Message = "Oda kodu boş bırakılamaz.",
                    ButtonText = "Tamam",
                    ImageName = null,
                    LottieName = "error-warning"
                }
            },

            // Oda kodu 6 haneli değil
            {
                103,
                new DialogBox
                {
                    Type = DialogType.Lottie,
                    Title = "Uyarı",
                    Message = "Oda kodu 6 haneli olmalıdır.",
                    ButtonText = "Tamam",
                    ImageName = null,
                    LottieName = "error-warning"
                }
            },

            // Oda kodu sadece sayı değil
            {
                104,
                new DialogBox
                {
                    Type = DialogType.Lottie,
                    Title = "Uyarı",
                    Message = "Oda kodu sadece sayılardan oluşmalıdır.",
                    ButtonText = "Tamam",
                    ImageName = null,
                    LottieName = "error-warning"
                }
            },

            // PIN boş bırakılmış
            {
                105,
                new DialogBox
                {
                    Type = DialogType.Lottie,
                    Title = "Uyarı",
                    Message = "PIN girmek zorunludur.",
                    ButtonText = "Tamam",
                    ImageName = null,
                    LottieName = "error-warning"
                }
            },

            // PIN 4 haneli değil
            {
                106,
                new DialogBox
                {
                    Type = DialogType.Lottie,
                    Title = "Uyarı",
                    Message = "PIN 4 haneli olmalıdır.",
                    ButtonText = "Tamam",
                    ImageName = null,
                    LottieName = "error-warning"
                }
            },

            // PIN 0 ile başlıyor
            {
                107,
                new DialogBox
                {
                    Type = DialogType.Lottie,
                    Title = "Uyarı",
                    Message = "PIN 0 ile başlayamaz.",
                    ButtonText = "Tamam",
                    ImageName = null,
                    LottieName = "error-warning"
                }
            },

            // PIN sadece sayı değil
            {
                108,
                new DialogBox
                {
                    Type = DialogType.Lottie,
                    Title = "Uyarı",
                    Message = "PIN sadece sayılardan oluşmalıdır.",
                    ButtonText = "Tamam",
                    ImageName = null,
                    LottieName = "error-warning"
                }
            },

            // Kullanıcı adı boş
            {
                109,
                new DialogBox
                {
                    Type = DialogType.Lottie,
                    Title = "Uyarı",
                    Message = "Kullanıcı adı girmek zorunludur.",
                    ButtonText = "Tamam",
                    ImageName = null,
                    LottieName = "error-warning"
                }
            },

            // Kullanıcı adı uzunluğu yanlış
            {
                110,
                new DialogBox
                {
                    Type = DialogType.Lottie,
                    Title = "Uyarı",
                    Message = "Kullanıcı adı 2-32 karakter arasında olmalıdır.",
                    ButtonText = "Tamam",
                    ImageName = null,
                    LottieName = "error-warning"
                }
            },
            {
                111,
                new DialogBox
                {
                    Type = DialogType.Lottie,
                    Title = "Uyarı",
                    Message = "Yanlış şifre",
                    ButtonText = "Tamam",
                    ImageName = null,
                    LottieName = "error-warning"
                }
            },
            {
                112,
                new DialogBox
                {
                    Type = DialogType.Lottie,
                    Title = "Uyarı",
                    Message = "Oda bulunamadı ya da odada kullanıcı yok.",
                    ButtonText = "Tamam",
                    ImageName = null,
                    LottieName = "error-warning"
                }
            },
            {
                113,
                new DialogBox
                {
                    Type = DialogType.Lottie,
                    Title = "Uyarı",
                    Message = "Kulanıcı bulunamadı.",
                    ButtonText = "Tamam",
                    ImageName = null,
                    LottieName = "error-warning"
                }
            },
            {
                114,
                new DialogBox
                {
                    Type = DialogType.Lottie,
                    Title = "Uyarı",
                    Message = "Roundu sadece owner başlatabilir.",
                    ButtonText = "Tamam",
                    ImageName = null,
                    LottieName = "error-warning"
                }
            },
            {
                115,
                new DialogBox
                {
                    Type = DialogType.Lottie,
                    Title = "Uyarı",
                    Message = "Aktif bir round bulunmaktadır.",
                    ButtonText = "Tamam",
                    ImageName = null,
                    LottieName = "error-warning"
                }
            },
            {
                116,
                new DialogBox
                {
                    Type = DialogType.Lottie,
                    Title = "Uyarı",
                    Message = "Aktif bir round bulunanamadı.",
                    ButtonText = "Tamam",
                    ImageName = null,
                    LottieName = "error-warning"
                }
            }


        };

        public static DialogBox GetDialog(int errorCode)
        {
            if (Errors.TryGetValue(errorCode, out var dialog))
                return dialog;

            // Varsayılan fallback
            return new DialogBox
            {
                Type = DialogType.Lottie,
                Title = "Bilinmeyen Hata",
                Message = "Beklenmedik bir hata oluştu.",
                ButtonText = "Tamam",
                LottieName = "unknown-error"
            };
        }
    }
}
