namespace EcoCycle
{
   
    public class MetalItem : RecyclableItem
    {
        public string MetalType { get; set; } = "";  

        public MetalItem(int id, string name, double weight,
                         ItemCondition condition, string metalType, string addedBy = "unknown")
            : base(id, name, weight, condition, addedBy)
        {
            MetalType = metalType;
        }

        public override RecycleCategory Category
        {
            get { return RecycleCategory.Metal; }
        }

        
        public override double CalculatePoints()
        {
            double multiplier;
            if (Condition == ItemCondition.Good)
                multiplier = 1.5;
            else if (Condition == ItemCondition.Poor)
                multiplier = 0.5;
            else
                multiplier = 1.0;

            return Weight * 15.0 * multiplier;
        }

        public override string GetExtraInfo()
        {
            return MetalType;
        }
    }
}
