namespace BookTracker.Models
{
    public class GoogleBooksResponse
    {
        public string Kind { get; set; } = string.Empty;
        public int TotalItems { get; set; }
        public List<GoogleBookItem> Items { get; set; } = new List<GoogleBookItem>();
    }

    public class GoogleBookItem
    {
        public string Kind { get; set; } = string.Empty;
        public string Id { get; set; } = string.Empty;
        public string Etag { get; set; } = string.Empty;
        public string SelfLink { get; set; } = string.Empty;
        public GoogleBookVolumeInfo VolumeInfo { get; set; } = new GoogleBookVolumeInfo();
    }

    public class GoogleBookVolumeInfo
    {
        public string Title { get; set; } = string.Empty;
        public List<string> Authors { get; set; } = new List<string>();
        public string Publisher { get; set; } = string.Empty;
        public string PublishedDate { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<GoogleBookIndustryIdentifier> IndustryIdentifiers { get; set; } = new List<GoogleBookIndustryIdentifier>();
        public int PageCount { get; set; }
        public List<string> Categories { get; set; } = new List<string>();
        public string MaturityRating { get; set; } = string.Empty;
        public bool AllowAnonLogging { get; set; }
        public string ContentVersion { get; set; } = string.Empty;
        public GoogleBookImageLinks ImageLinks { get; set; } = new GoogleBookImageLinks();
        public string Language { get; set; } = string.Empty;
        public string PreviewLink { get; set; } = string.Empty;
        public string InfoLink { get; set; } = string.Empty;
        public string CanonicalVolumeLink { get; set; } = string.Empty;
    }

    public class GoogleBookImageLinks
    {
        public string SmallThumbnail { get; set; } = string.Empty;
        public string Thumbnail { get; set; } = string.Empty;
        public string Small { get; set; } = string.Empty;
        public string Medium { get; set; } = string.Empty;
        public string Large { get; set; } = string.Empty;
        public string ExtraLarge { get; set; } = string.Empty;
    }

    public class GoogleBookIndustryIdentifier
    {
        public string Type { get; set; } = string.Empty;
        public string Identifier { get; set; } = string.Empty;
    }
}
