namespace Project1
{
    public class TaskItem
    {
        public string Description { get; set; }
        public int DurationDays { get; set; }
        public Room Room { get; set; }
        public Contractor Contractor { get; set; }

        public TaskItem(string description, int durationDays, Room room, Contractor contractor)
        {
            Description = description;
            DurationDays = durationDays;
            Room = room;
            Contractor = contractor;
        }

        public override string ToString()
        {
            return $"Завдання: {Description}, " +
                   $"Тривалість: {DurationDays} дн., " +
                   $"Кімната: {Room.Name}, " +
                   $"Підрядник: {Contractor.Name}";
        }
    }
}
