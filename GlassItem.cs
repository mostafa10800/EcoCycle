namespace EcoCycle
{
    
    public class GlassItem : RecyclableItem
    {
        public string Color { get; set; } = "";  

        public GlassItem(int id, string name, double weight,
                         ItemCondition condition, string color, string addedBy = "unknown")
            : base(id, name, weight, condition, addedBy)
        {
            Color = color;
        }

        public override RecycleCategory Category
        {
            get { return RecycleCategory.Glass; }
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

            return Weight * 8.0 * multiplier;
        }

        public override string GetExtraInfo()
        {
            return Color;
        }
    }
}
