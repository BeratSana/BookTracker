using System.ComponentModel.DataAnnotations;

namespace BookTracker.Models
{
    public static class ReadingStatusExtensions
    {
        public static string GetDisplayName(this ReadingStatus status)
        {
            return status switch
            {
                ReadingStatus.WantToRead => "Okumak İstiyorum",
                ReadingStatus.CurrentlyReading => "Şu Anda Okuyorum",
                ReadingStatus.Read => "Okudum",
                ReadingStatus.DidNotFinish => "Yarıda Bıraktım",
                _ => "Bilinmiyor"
            };
        }

        public static string GetDescription(this ReadingStatus status)
        {
            return status switch
            {
                ReadingStatus.WantToRead => "Okuma listenizde bekleyen kitaplar",
                ReadingStatus.CurrentlyReading => "Şu anda okumakta olduğunuz kitaplar",
                ReadingStatus.Read => "Tamamladığınız kitaplar",
                ReadingStatus.DidNotFinish => "Yarıda bıraktığınız kitaplar",
                _ => "Durumu belirsiz kitaplar"
            };
        }

        public static string GetColorClass(this ReadingStatus status)
        {
            return status switch
            {
                ReadingStatus.WantToRead => "text-secondary",
                ReadingStatus.CurrentlyReading => "text-warning",
                ReadingStatus.Read => "text-success",
                ReadingStatus.DidNotFinish => "text-danger",
                _ => "text-muted"
            };
        }

        public static string GetBadgeClass(this ReadingStatus status)
        {
            return status switch
            {
                ReadingStatus.WantToRead => "badge bg-secondary",
                ReadingStatus.CurrentlyReading => "badge bg-warning text-dark",
                ReadingStatus.Read => "badge bg-success",
                ReadingStatus.DidNotFinish => "badge bg-danger",
                _ => "badge bg-light text-dark"
            };
        }

        public static string GetIconClass(this ReadingStatus status)
        {
            return status switch
            {
                ReadingStatus.WantToRead => "fas fa-bookmark",
                ReadingStatus.CurrentlyReading => "fas fa-book-open",
                ReadingStatus.Read => "fas fa-check-circle",
                ReadingStatus.DidNotFinish => "fas fa-times-circle",
                _ => "fas fa-question-circle"
            };
        }

        public static string GetEmojiIcon(this ReadingStatus status)
        {
            return status switch
            {
                ReadingStatus.WantToRead => "📚",
                ReadingStatus.CurrentlyReading => "📖",
                ReadingStatus.Read => "✅",
                ReadingStatus.DidNotFinish => "❌",
                _ => "❓"
            };
        }

        public static List<ReadingStatus> GetAllStatuses()
        {
            return Enum.GetValues<ReadingStatus>().ToList();
        }

        public static string GetChartColor(this ReadingStatus status)
        {
            return status switch
            {
                ReadingStatus.WantToRead => "#6c757d", // Gray
                ReadingStatus.CurrentlyReading => "#ffc107", // Yellow
                ReadingStatus.Read => "#198754", // Green
                ReadingStatus.DidNotFinish => "#dc3545", // Red
                _ => "#dee2e6" // Light Gray
            };
        }
    }
}
