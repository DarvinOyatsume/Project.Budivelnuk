using System.Collections.Generic;

namespace Project1
{
    public class Project
    {
        public string Name { get; set; }
        public List<Room> Rooms { get; set; } = new List<Room>();
        public List<Contractor> Contractors { get; set; } = new List<Contractor>();
        public List<TaskItem> Tasks { get; set; } = new List<TaskItem>();

        public Project(string name)
        {
            Name = name;
        }
    }
}