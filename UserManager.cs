using System.IO;

namespace EcoCycle
{
 
    public class UserManager
    {
        
        private User[] users;
        private int    count;
        private const int    MAX_USERS    = 50;
        private const string DEFAULT_FILE = "users.dat";

        public int Count
        {
            get { return count; }
        }

        public UserManager()
        {
            users = new User[MAX_USERS];
            count = 0;
            LoadDefaultUsers();
        }

       
        private void LoadDefaultUsers()
        {
            if (File.Exists(DEFAULT_FILE))
            {
                try
                {
                    LoadFromFile(DEFAULT_FILE);
                    return;
                }
                catch { /* لو الفايل فيه مشكلة، ابدأ بالافتراضيين */ }
            }

            AddUser(new User("admin", "admin123", UserRole.Admin));
            AddUser(new User("user1", "user123",  UserRole.User));
            AddUser(new User("user2", "pass456",  UserRole.User));
        }

      
        public void AddUser(User user)
        {
            if (count >= MAX_USERS)
                throw new InvalidOperationException("المشروع وصل الحد الأقصى من المستخدمين.");

            if (FindByUsername(user.Username) != null)
                throw new ArgumentException("اليوزرنيم ده موجود بالفعل: " + user.Username);

            users[count] = user;
            count++;
        }

     
        public bool DeleteUser(string username)
        {
            for (int i = 0; i < count; i++)
            {
                if (users[i].Username == username)
                {
                    for (int j = i; j < count - 1; j++)
                        users[j] = users[j + 1];

                    count--;
                    users[count] = null!;
                    return true;
                }
            }
            return false;
        }

       
        public User? FindByUsername(string username)
        {
            for (int i = 0; i < count; i++)
            {
                if (users[i].Username.ToLower() == username.ToLower())
                    return users[i];
            }
            return null;
        }

      
        public User? Login(string username, string password)
        {
            User? user = FindByUsername(username);

            if (user != null && user.Password == password)
                return user;

            return null;
        }

      
        public User[] GetAllUsers()
        {
            User[] result = new User[count];
            Array.Copy(users, result, count);
            return result;
        }

        
        public void SaveToFile(string path)
        {
            try
            {
                StreamWriter writer = new StreamWriter(path, append: false);
                writer.WriteLine("# EcoCycle Users File");

                for (int i = 0; i < count; i++)
                    writer.WriteLine(users[i].ToFileString());

                writer.Close();
            }
            catch (Exception ex)
            {
                throw new IOException("فشل حفظ المستخدمين: " + ex.Message);
            }
        }

        
        public void LoadFromFile(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("مش لاقي فايل المستخدمين: " + path);

            User[] temp   = new User[MAX_USERS];
            int    tCount = 0;

            string[] lines = File.ReadAllLines(path);

            foreach (string line in lines)
            {
                if (line == "" || line.StartsWith("#"))
                    continue;

                temp[tCount] = User.FromFileString(line);
                tCount++;
            }

            users = temp;
            count = tCount;
        }

        
        public void PersistDefaults()
        {
            SaveToFile(DEFAULT_FILE);
        }
    }
}
