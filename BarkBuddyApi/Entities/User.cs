namespace BarkBuddyApi.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }    
        public string ProfilePictureUrl { get; set; }
        public DateTime BirthDate { get; set; }
        public string Location { get; set; }
        public string Bio { get; set; }

        public Dog Dog { get; set; }
    }
}
