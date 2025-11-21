namespace PlataformaDeEnsinoHeranca.Entities
{
    class VideoLesson : Lesson
    {
        public string Url { get; set; }
        public int Seconds { get; set; }

        public VideoLesson() { }

        public VideoLesson(string title, string url, int seconds)
            : base(title)
        {
            Url = url;
            Seconds = seconds;
        }

        public override int Duration()
        {
            return Seconds;
        }
    }
}
