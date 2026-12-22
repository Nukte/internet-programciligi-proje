namespace FilePortal.ViewModels
{
    // AJAX isteklerine dönen cevap. JavaScript tarafına JSON olarak gider: { status, message, data }
    public class ResultModel
    {
        public bool Status { get; set; }
        public string Message { get; set; }

        // İsteğe göre ek bilgi (örn: paylaşım linki, kullanıcının yeni durumu)
        public object? Data { get; set; }
    }
}
