public class Song
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Artist { get; set; }
    public int DurationInSeconds { get; set; }

    public Song(string title, string artist, int durationInSeconds)
    {
        Id = Guid.NewGuid();
        Title = title;
        Artist = artist;
        DurationInSeconds = durationInSeconds;
    }

    public override string ToString()
    {
        return $"{Title} by {Artist} ({TimeSpan.FromSeconds(DurationInSeconds):mm\\:ss})";
    }
}
