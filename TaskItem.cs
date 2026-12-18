namespace SkolskyPlanovac
{
    // Trieda predstavuje jednu ulohu, ktoru si pouzivatel chce naplanovat.
    public class TaskItem
    {
        public string Name { get; set; }
        public string Subject { get; set; }
        public string Priority { get; set; }
        public System.DateTime Deadline { get; set; }
        public bool IsCompleted { get; set; }
        public string Note { get; set; }
    }
}
