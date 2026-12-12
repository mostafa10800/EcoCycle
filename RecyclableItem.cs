namespace EcoCycle
{
    public abstract class RecyclableItem
    {
        
        public int           ID        { get; set; }
        public string        Name      { get; set; } = "";
        public double        Weight    { get; set; }
        public ItemCondition Condition { get; set; }
        public DateTime      DateAdded { get; set; }
        public string        AddedBy   { get; set; } = ""; 

        
        public abstract RecycleCategory Category { get; }

        
        protected RecyclableItem(int id, string name, double weight,
                                 ItemCondition condition, string addedBy = "unknown")
        {
            ID        = id;
            Name      = name;
            Weight    = weight;
            Condition = condition;
            DateAdded = DateTime.Now;
            AddedBy   = addedBy;
        }

        
        public abstract double CalculatePoints();
        public abstract string GetExtraInfo();

        
        
        public virtual string ToFileString()
        {
            return Category + "|" +
                   ID + "|" +
                   Name + "|" +
                   Weight + "|" +
                   Condition + "|" +
                   DateAdded.ToString("yyyy-MM-dd HH:mm:ss") + "|" +
                   GetExtraInfo() + "|" +
                   AddedBy;
        }

        public override string ToString()
        {
            return "[" + Category + "] " + Name +
                   " | " + Weight.ToString("F2") + " kg" +
                   " | " + Condition +
                   " | Points: " + CalculatePoints().ToString("F0") +
                   " | " + DateAdded.ToString("dd/MM/yyyy");
        }
    }
}
