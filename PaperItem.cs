namespace EcoCycle
{
    
    public class PaperItem : RecyclableItem
    {
        public string PaperType { get; set; } = "";   

        public PaperItem(int id, string name, double weight,
                         ItemCondition condition, string paperType, string addedBy = "unknown")
            : base(id, name, weight, condition, addedBy)
        {
            PaperType = paperType;
        }

        public override RecycleCategory Category
        {
            get { return RecycleCategory.Paper; }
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

            return Weight * 5.0 * multiplier;
        }

        public override string GetExtraInfo()
        {
            return PaperType;
        }
    }
}
