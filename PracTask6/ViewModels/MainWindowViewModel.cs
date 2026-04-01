using PracTask6.Models;
using System.Collections.ObjectModel;

namespace PracTask6.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        public ObservableCollection<MoneyOperation> Operations { get; } = new()
    {
        new MoneyOperation { Description = "Зарплата", Amount = 50000, IsIncome = true },
        new MoneyOperation { Description = "Продукты", Amount = 3000, IsIncome = false },
        new MoneyOperation { Description = "Фриланс", Amount = 15000, IsIncome = true },
        new MoneyOperation { Description = "Коммуналка", Amount = 4000, IsIncome = false }
    };
    }
}
