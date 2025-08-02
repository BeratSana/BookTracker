using BookTracker.Models;

namespace BookTracker.ViewModels
{
    public class BookDetailsViewModel
    {
        public GoogleBookItem GoogleBookItem { get; set; } = new GoogleBookItem();

        public bool IsInUserLibrary { get; set; }

        public string Title => GoogleBookItem.VolumeInfo?.Title ?? "Bilinmeyen Başlık";

        public string Authors => GoogleBookItem.VolumeInfo?.Authors != null 
            ? string.Join(", ", GoogleBookItem.VolumeInfo.Authors) 
            : "Bilinmeyen Yazar";

        public string Description => GoogleBookItem.VolumeInfo?.Description ?? "Açıklama mevcut değil.";

        public string Publisher => GoogleBookItem.VolumeInfo?.Publisher ?? "Bilinmeyen Yayıncı";

        public string PublishedDate => GoogleBookItem.VolumeInfo?.PublishedDate ?? "Bilinmeyen Tarih";

        public string PageCount => GoogleBookItem.VolumeInfo?.PageCount > 0 
            ? GoogleBookItem.VolumeInfo.PageCount.ToString() 
            : "Bilinmiyor";

        public string Categories => GoogleBookItem.VolumeInfo?.Categories != null 
            ? string.Join(", ", GoogleBookItem.VolumeInfo.Categories) 
            : "Kategori yok";

        public string Language => GoogleBookItem.VolumeInfo?.Language ?? "Bilinmiyor";

        public string ThumbnailUrl
        {
            get
            {
                var imageLinks = GoogleBookItem.VolumeInfo?.ImageLinks;
                if (imageLinks == null) return string.Empty;

                return imageLinks.Large ??
                       imageLinks.Medium ??
                       imageLinks.Small ??
                       imageLinks.Thumbnail ??
                       imageLinks.SmallThumbnail ??
                       string.Empty;
            }
        }

        public string ISBN10 => GoogleBookItem.VolumeInfo?.IndustryIdentifiers
            ?.FirstOrDefault(id => id.Type == "ISBN_10")?.Identifier ?? string.Empty;

        public string ISBN13 => GoogleBookItem.VolumeInfo?.IndustryIdentifiers
            ?.FirstOrDefault(id => id.Type == "ISBN_13")?.Identifier ?? string.Empty;

        public string PreviewLink => GoogleBookItem.VolumeInfo?.PreviewLink ?? string.Empty;

        public string InfoLink => GoogleBookItem.VolumeInfo?.InfoLink ?? string.Empty;
    }
}
