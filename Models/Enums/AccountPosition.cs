namespace pos_api.Models.Enums
{
    public enum AccountPosition
    {
        // Asset
        CurrentAsset,
        Asset,
        AdvancePayment,
        FixedAssets,
        Supply,
        OutwardConsignment,
        Assembly,
        CashAndBank,
        PurchaseTax,
        AccountsReceivable,

        // Liability
        NonOperatingDebt,
        PrepaidIncome,
        TaxPayable,
        Liability,
        CurrentLiability,
        AssemblyProcess,
        IncomingConsignmentGoods,
        Debt,

        // Capital
        Capital,

        // Revenue
        Revenue,
        TradingRevenue,

        // CostOfGoodsSold
        CostOfGoodsSold,
        OtherCostOfGoodsSold,

        // Cost
        Cost,
        GeneralCost,
        MarketingCost,
        SalaryAndWageCost,
        OperationalCost,
        DepreciationExpense,
        NonInventoryCost,

        // OtherRevenue
        OtherRevenue,

        //OtherCost
        OtherCost,
    }
}
