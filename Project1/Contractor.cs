namespace Project1
{
    public class Contractor
    {
        public string Name { get; set; }
        public decimal DailyRate { get; set; }

        public Contractor(string name, decimal dailyRate)
        {
            Name = name;
            DailyRate = dailyRate;
        }
    }
}
