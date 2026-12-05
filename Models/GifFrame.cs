namespace MediaConverter.Models
{
    internal sealed class GifFrame
    {
        public string Path { get; private set; }
        public int Number { get; set; }
        public GifFrame(string path, int number) { Path = path; Number = number; }
    }
}
