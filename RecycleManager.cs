using System.IO;

namespace EcoCycle
{
   
    public class RecycleManager
    {
       
        private RecyclableItem[] items;
        private int count;
        private int nextID = 1;
        private const int MAX_ITEMS = 200;

        public int Count
        {
            get { return count; }
        }

        public RecycleManager()
        {
            items = new RecyclableItem[MAX_ITEMS];
            count = 0;
        }

        
        public void AddItem(RecyclableItem item)
        {
            if (count >= MAX_ITEMS)
                throw new InvalidOperationException("الـ Array امتلأت! الحد الأقصى " + MAX_ITEMS + " عنصر.");

            item.ID = nextID;
            nextID++;
            items[count] = item;
            count++;
        }

        
        public bool DeleteItem(int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (items[i].ID == id)
                {
                    
                    for (int j = i; j < count - 1; j++)
                        items[j] = items[j + 1];

                    count--;
                    items[count] = null!;
                    return true;
                }
            }
            return false;
        }

        
        public RecyclableItem? FindByID(int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (items[i].ID == id)
                    return items[i];
            }
            return null;
        }

       
        public RecyclableItem[] GetAllItems()
        {
            RecyclableItem[] result = new RecyclableItem[count];
            Array.Copy(items, result, count);
            return result;
        }

       
        public RecyclableItem[] GetItemsByUser(string username)
        {
            
            int c = 0;
            for (int i = 0; i < count; i++)
                if (items[i].AddedBy == username)
                    c++;

            
            RecyclableItem[] result = new RecyclableItem[c];
            int idx = 0;
            for (int i = 0; i < count; i++)
            {
                if (items[i].AddedBy == username)
                {
                    result[idx] = items[i];
                    idx++;
                }
            }
            return result;
        }

       
        public void ClearAll()
        {
            items  = new RecyclableItem[MAX_ITEMS];
            count  = 0;
            nextID = 1;
        }

        

        public double GetTotalWeight()
        {
            double total = 0;
            for (int i = 0; i < count; i++)
                total += items[i].Weight;
            return total;
        }

        public double GetTotalPoints()
        {
            double total = 0;
            for (int i = 0; i < count; i++)
                total += items[i].CalculatePoints();   
            return total;
        }

        public double GetPointsByUser(string username)
        {
            double total = 0;
            for (int i = 0; i < count; i++)
                if (items[i].AddedBy == username)
                    total += items[i].CalculatePoints();
            return total;
        }

        public int GetCountByCategory(RecycleCategory category)
        {
            int c = 0;
            for (int i = 0; i < count; i++)
                if (items[i].Category == category)
                    c++;
            return c;
        }

        public double GetWeightByCategory(RecycleCategory category)
        {
            double total = 0;
            for (int i = 0; i < count; i++)
                if (items[i].Category == category)
                    total += items[i].Weight;
            return total;
        }

        public double GetPointsByCategory(RecycleCategory category)
        {
            double total = 0;
            for (int i = 0; i < count; i++)
                if (items[i].Category == category)
                    total += items[i].CalculatePoints();
            return total;
        }

      
        public void SaveToFile(string path)
        {
            try
            {
                StreamWriter writer = new StreamWriter(path, append: false);

                writer.WriteLine("# EcoCycle Data File");
                writer.WriteLine("# Saved: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                writer.WriteLine("# NextID: " + nextID);

                for (int i = 0; i < count; i++)
                    writer.WriteLine(items[i].ToFileString());

                writer.Close();
            }
            catch (Exception ex)
            {
                throw new IOException("فشل الحفظ: " + ex.Message);
            }
        }

       
        public void LoadFromFile(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("الفايل مش موجود: " + path);

            RecyclableItem[] temp    = new RecyclableItem[MAX_ITEMS];
            int              tCount  = 0;
            int              tNextID = 1;

            try
            {
                string[] lines = File.ReadAllLines(path);

                foreach (string line in lines)
                {
                    if (line == "" || line.StartsWith("#"))
                    {
                        if (line.StartsWith("# NextID:"))
                            int.TryParse(line.Split(':')[1].Trim(), out tNextID);
                        continue;
                    }

                    
                    string[] parts = line.Split('|');
                    if (parts.Length < 8) continue;

                    string        category  = parts[0].Trim();
                    int           id        = int.Parse(parts[1].Trim());
                    string        name      = parts[2].Trim();
                    double        weight    = double.Parse(parts[3].Trim());
                    ItemCondition condition = (ItemCondition)Enum.Parse(typeof(ItemCondition), parts[4].Trim());
                    DateTime      date      = DateTime.Parse(parts[5].Trim());
                    string        extra     = parts[6].Trim();
                    string        addedBy   = parts[7].Trim();

                    
                    RecyclableItem item;

                    if (category == "Plastic")
                        item = new PlasticItem(id, name, weight, condition, extra, addedBy);
                    else if (category == "Glass")
                        item = new GlassItem(id, name, weight, condition, extra, addedBy);
                    else if (category == "Metal")
                        item = new MetalItem(id, name, weight, condition, extra, addedBy);
                    else if (category == "Paper")
                        item = new PaperItem(id, name, weight, condition, extra, addedBy);
                    else if (category == "Electronic")
                        item = new ElectronicItem(id, name, weight, condition, extra, addedBy);
                    else
                        throw new FormatException("Category غير معروفة: " + category);

                    item.DateAdded = date;

                    if (tCount < MAX_ITEMS)
                    {
                        temp[tCount] = item;
                        tCount++;
                    }
                }

                
                items  = temp;
                count  = tCount;
                nextID = tNextID;
            }
            catch (Exception ex)
            {
                throw new IOException("فشل التحميل: " + ex.Message);
            }
        }
    }
}
