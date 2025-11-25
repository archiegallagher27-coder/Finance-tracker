using PersonalFinanceTracker.Data;
using PersonalFinanceTracker.Services;
using PersonalFinanceTracker.UI;

var dataStore = new JsonDataStore();
var transactionService = new TransactionService(dataStore);
var summaryService = new SummaryService();

var menu = new Menu(transactionService, summaryService);
menu.Show();
