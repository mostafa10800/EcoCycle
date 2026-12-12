namespace EcoCycle
{
    
    public class User
    {
        public string   Username    { get; set; } = "";
        public string   Password    { get; set; } = "";
        public UserRole Role        { get; set; }
        public double   TotalPoints { get; set; }
        public int      ItemsAdded  { get; set; }

        public User(string username, string password, UserRole role)
        {
            Username    = username;
            Password    = password;
            Role        = role;
            TotalPoints = 0;
            ItemsAdded  = 0;
        }

        
        public bool IsAdmin
        {
            get { return Role == UserRole.Admin; }
        }

     
       
        public string ToFileString()
        {
            return Username + "|" +
                   Password + "|" +
                   Role + "|" +
                   TotalPoints + "|" +
                   ItemsAdded;
        }

       
        public static User FromFileString(string line)
        {
            string[] parts = line.Split('|');

            string   username = parts[0];
            string   password = parts[1];
            UserRole role     = (UserRole)Enum.Parse(typeof(UserRole), parts[2]);

            User user = new User(username, password, role);
            user.TotalPoints = double.Parse(parts[3]);
            user.ItemsAdded  = int.Parse(parts[4]);

            return user;
        }

        public override string ToString()
        {
            return Username + " [" + Role + "]" +
                   " — Points: " + TotalPoints.ToString("F0") +
                   "  Items: " + ItemsAdded;
        }
    }
}
