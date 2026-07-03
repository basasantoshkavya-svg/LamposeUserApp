namespace LAMPOSE.ViewModels.FoodViewModels
{
    public class MessSubViewModels
    {
        public int PLAN_ID { get; set; }
        public int RESTAURANT_ID { get; set; }
        public string PLAN_NAME { get; set; }
        public string PLAN_TYPE { get; set; }
        public int PLAN_DURATION_DAYS { get; set; }
        public decimal MONTHLY_PRICE { get; set; }
        public int MEALS_PER_DAY { get; set; }
        public int BREAKFAST_INCLUDED { get; set; }
        public int LUNCH_INCLUDED { get; set; }
        public int DINNER_INCLUDED { get; set; }
        public string BREAKFAST_TIME { get; set; }
        public string LUNCH_TIME { get; set; }
        public string DINNER_TIME { get; set; }
        public string PLAN_DESCRIPTION { get; set; }
        public string TERMS_CONDITIONS { get; set; }
        public decimal BREAKFAST_PRICE { get; set; }
        public decimal LUNCH_PRICE { get; set; }
        public decimal DINNER_PRICE { get; set; }
        public decimal discount_price { get; set; }
        public decimal total_amount { get; set; }
    }

    public class UserSubcriptionViewModels
    {
        public int SUBSCRIPTION_ID { get; set; }
        public int USER_ID { get; set; }
        public int RESTAURANT_ID { get; set; }
        public int PLAN_ID { get; set; }
        public int SUBSCRIPTION_CODE { get; set; }

        public DateTime START_DATE { get; set; }
        public DateTime END_DATE { get; set; }
        public DateTime RENEWAL_DATE { get; set; }

        public decimal PLAN_AMOUNT { get; set; }
        public decimal PAID_AMOUNT { get; set; }

        public int PAYMENT_MODE { get; set; }
        public DateTime PAYMENT_DATE { get; set; }

        public int TRANSACTION_ID { get; set; }

        public int TOTAL_MEALS { get; set; }
        public int MEALS_CONSUMED { get; set; }
        public int MEALS_REMAINING { get; set; }

        public int SUBSCRIPTION_STATUS { get; set; }
        public int AUTO_RENEW { get; set; }
        public string PLAN_NAME { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string SEARCH { get; set; } = string.Empty;
        public string RESTAURANT_NAME { get; set; } = string.Empty;
    }
}
