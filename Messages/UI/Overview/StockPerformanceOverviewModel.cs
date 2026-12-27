using System;
using System.ComponentModel;

namespace Messages.UI.Overview
{
    public class StockPerformanceOverviewModel
    {
        [ColumnCellsUnderline]
        public string Name { get; set; }
        [ColumnHide]
        public string Isin { get; set; }
        [Description("Total value of this currently owned stock")]
        [DisplayFormat("C0")]
        [ColumnHide]
        public double Value { get; set; }
        [DisplayFormat("P1")]
        [Description("(Weighed) Performance")]
        public double PerformanceFractionT0 { get; set; }
        [DisplayFormat("P1")]
        [Description("(Weighed) Performance")]
        public double PerformanceFractionTMin1 { get; set; }
        [DisplayFormat("P1")]
        [Description("(Weighed) Performance")]
        public double PerformanceFractionTMin2 { get; set; }
        [DisplayFormat("P1")]
        [Description("(Weighed) Performance")]
        public double PerformanceFractionTMin3 { get; set; }
        [DisplayFormat("P1")]
        [Description("(Weighed) Performance")]
        public double PerformanceFractionTMin4 { get; set; }
        [DisplayFormat("P1")]
        [Description("(Weighed) Performance")]
        public double PerformanceFractionTMin5 { get; set; }
        [DisplayFormat("P1")]
        [Description("(Weighed) Performance")]
        public double PerformanceFractionTMin6 { get; set; }
        [DisplayFormat("P1")]
        [Description("(Weighed) Performance")]
        public double PerformanceFractionTMin7 { get; set; }
    }

    public static class StockPerformanceOverviewModelHelper
    {
        /// <summary>
        /// Names of the performance columns, the index is the number of periods back (0 is the current period)
        /// </summary>
        public static readonly string[] PerformanceColumnNames =
        {
            nameof(StockPerformanceOverviewModel.PerformanceFractionT0),
            nameof(StockPerformanceOverviewModel.PerformanceFractionTMin1),
            nameof(StockPerformanceOverviewModel.PerformanceFractionTMin2),
            nameof(StockPerformanceOverviewModel.PerformanceFractionTMin3),
            nameof(StockPerformanceOverviewModel.PerformanceFractionTMin4),
            nameof(StockPerformanceOverviewModel.PerformanceFractionTMin5),
            nameof(StockPerformanceOverviewModel.PerformanceFractionTMin6),
            nameof(StockPerformanceOverviewModel.PerformanceFractionTMin7),
        };

        public static void SetPerformance(this StockPerformanceOverviewModel model, int interval, double value)
        {
            switch (interval)
            {
                case 0:
                    model.PerformanceFractionT0 = value;
                    break;
                case 1:
                    model.PerformanceFractionTMin1 = value;
                    break;
                case 2:
                    model.PerformanceFractionTMin2 = value;
                    break;
                case 3:
                    model.PerformanceFractionTMin3 = value;
                    break;
                case 4:
                    model.PerformanceFractionTMin4 = value;
                    break;
                case 5:
                    model.PerformanceFractionTMin5 = value;
                    break;
                case 6:
                    model.PerformanceFractionTMin6 = value;
                    break;
                case 7:
                    model.PerformanceFractionTMin7 = value;
                    break;
                default:
                    throw new Exception($"Invalid interval {interval}");
            }
        }
    }
}