using Google.Protobuf.WellKnownTypes;

namespace GymApi.Models
{
    public class Lesson
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Trainer { get; set; }
        public int DurationMinutes {  get; set; }
        public int Level { get; set; }
        public DateTime RegTime { get; set; }

    }
}
