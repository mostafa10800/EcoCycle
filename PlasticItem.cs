namespace EcoCycle
{
    
    public class PlasticItem : RecyclableItem
    {
        public string PlasticType { get; set; } = "";   

        public PlasticItem(int id, string name, double weight,
                           ItemCondition condition, string plasticType, string addedBy = "unknown")
            : base(id, name, weight, condition, addedBy)
        {
            PlasticType = plasticType;
        }

        
        public override RecycleCategory Category
        {
            get { return RecycleCategory.Plastic; }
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

            return Weight * 10.0 * multiplier;
        }

        public override string GetExtraInfo()
        {
            return PlasticType;
        }
    }
}
