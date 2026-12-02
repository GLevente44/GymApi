namespace GymApi.Models
{
    public class Member
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string City { get; set; }
        public int BirtYear { get; set; }
        public DateTime RegTime { get; set; }
    }
}
