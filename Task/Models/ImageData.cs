namespace Task.Models
{
    public class ImageData
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public List<string> AppliedEffects { get; set; } = new();
    }
}
