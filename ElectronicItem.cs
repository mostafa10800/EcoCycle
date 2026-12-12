namespace EcoCycle
{
    
    public class ElectronicItem : RecyclableItem
    {
        public string DeviceType { get; set; } = "";   

        public ElectronicItem(int id, string name, double weight,
                              ItemCondition condition, string deviceType, string addedBy = "unknown")
            : base(id, name, weight, condition, addedBy)
        {
            DeviceType = deviceType;
        }

        public override RecycleCategory Category
        {
            get { return RecycleCategory.Electronic; }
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

            return Weight * 20.0 * multiplier;
        }

        public override string GetExtraInfo()
        {
            return DeviceType;
        }
    }
}
