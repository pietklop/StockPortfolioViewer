using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using DAL.Entities;
using log4net;
using Messages.UI.Overview;
using Services.Helpers;

namespace Services.Ui
{
    public class TransactionOverviewService
    {
        private readonly ILog log;
        private readonly StockCacheService _stockCacheService;

        public TransactionOverviewService(ILog log, StockCacheService stockCacheService)
        {
            this.log = log;
            this._stockCacheService = stockCacheService;
        }

        public List<TransactionViewModel> GetStockList(TransactionViewMode viewMode, string isin = null)
        {
            var transactions = _stockCacheService.Transactions
                .Where(t => isin == null || t.Stock.Isin == isin)
                .Where(t => viewMode != TransactionViewMode.LastTwelveMonths || isin != null || t.StockValue.TimeStamp.Date >= DateTime.Today.AddYears(-1))
                .OrderByDescending(t => t.StockValue.TimeStamp).ToList();

            var list = new List<TransactionViewModel>(transactions.Count());

            int month = transactions.First().StockValue.TimeStamp.Month;
            int year = transactions.First().StockValue.TimeStamp.Year;
            var monthlyTransactions = new List<Transaction>();
            var annualTransactions = new List<Transaction>();

            foreach (var transaction in transactions)
            {
                var currSymbol = transaction.Stock.Currency.Symbol;
                var date = transaction.StockValue.TimeStamp.Date;
                if (viewMode != TransactionViewMode.GroupedByYear && date.Month != month)
                {
                    AddMonthlySubTotal();
                    month = date.Month;
                }
                if (date.Year != year)
                {
                    AddAnnualSubTotal();
                    year = date.Year;
                }
                monthlyTransactions.Add(transaction);
                annualTransactions.Add(transaction);

                if (viewMode == TransactionViewMode.LastTwelveMonths || isin.HasValue())
                {
                    var transactionPrice = transaction.StockValue.NativePrice;
                    var currentPrice = transaction.Stock.LastKnownStockValue.StockValue.NativePrice;
                    var performance = (currentPrice - transactionPrice) / transactionPrice;
                    string annualPerformanceString = "";
                    if (MoreThanAYear(date))
                    {
                        var annualPerformance = GrowthHelper.AnnualPerformance(currentPrice / transactionPrice, date) - 1;
                        annualPerformanceString = $" ({annualPerformance.ToPercentage()})";
                    }
                    var performanceString = $"{performance.ToPercentage()}{annualPerformanceString}";
                    list.Add(new TransactionViewModel
                    {
                        Name = transaction.Stock.Name,
                        Date = date.ToShortDateString(),
                        Quantity = transaction.Quantity,
                        Price = transactionPrice.FormatCurrency(currSymbol, false),
                        Performance = performanceString,
                        NativeValue = NativeValue(transaction).FormatCurrency(currSymbol),
                        UserValue = UserValue(transaction).FormatUserCurrency(),
                        Costs = transaction.UserCosts.FormatUserCurrency(),
                        CurrRatio = CurrencyRatio(transaction),
                        HiddenPrice = transaction.StockValue.NativePrice,
                    });
                }
            }
            if (viewMode != TransactionViewMode.GroupedByYear)
                AddMonthlySubTotal();
            if (viewMode != TransactionViewMode.LastTwelveMonths || isin.HasValue())
                AddAnnualSubTotal();

            return list;

            string CurrencyRatio(Transaction transaction)
            {
                if (transaction.Stock.Currency.Key == Constants.UserCurrency) return "=";
                var ratio = transaction.StockValue.NativePrice / transaction.StockValue.UserPrice;
                return ratio.FormatCurrency(transaction.Stock.Currency.Symbol, false);
            }

            void AddMonthlySubTotal()
            {
                if (monthlyTransactions.Count == 0 || isin.HasValue()) return;
                list.Add(new TransactionViewModel
                {
                    Name = $"{TransactionViewModel.SumOf} {new DateTime(2000, month, 1):MMMM} {year}",
                    NativeValue = monthlyTransactions.Sum(UserValue).FormatUserCurrency(),
                    Quantity = monthlyTransactions.Count,
                    Costs = monthlyTransactions.Sum(t => t.UserCosts).FormatUserCurrency(),
                });
                monthlyTransactions.Clear();
            }

            void AddAnnualSubTotal()
            {
                if (annualTransactions.Count == 0 || (isin.HasValue() && viewMode != TransactionViewMode.GroupedByYear) || viewMode == TransactionViewMode.LastTwelveMonths) return;
                list.Add(new TransactionViewModel
                {
                    Name = $"{TransactionViewModel.AnnualSumOf} {year}",
                    NativeValue = annualTransactions.Sum(UserValue).FormatUserCurrency(),
                    Quantity = annualTransactions.Count,
                    Costs = annualTransactions.Sum(t => t.UserCosts).FormatUserCurrency(),
                });
                annualTransactions.Clear();
            }

            double NativeValue(Transaction transaction) => transaction.StockValue.NativePrice * transaction.Quantity;
            double UserValue(Transaction transaction) => transaction.StockValue.UserPrice * transaction.Quantity;

            bool MoreThanAYear(DateTime date) => (DateTime.Today - date).TotalDays > 365;
        }
    }

    public enum TransactionViewMode
    {
        LastTwelveMonths,
        GroupedByYear,
        GroupedByMonth,
    }
}