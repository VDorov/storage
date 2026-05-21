using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.DirectoryServices;
using System.Linq;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace storage
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<ProducerWithItems> Items { get; } = new ObservableCollection<ProducerWithItems>();

        public RelayCommand deleteItem { get; }
        public RelayCommand AddItem { get;  }
        public RelayCommand EditCommand { get;  }
        public RelayCommand PrevPageCommand { get; }
        public RelayCommand NextPageCommand { get; }
        private ProducerWithItems? _selectedItem;
        public ProducerWithItems? SelectedItem
        {
            get => _selectedItem;
            set
            {
                _selectedItem = value;
                OnPropertyChanged();
            }
        }
        public List<SortOption> SortOptions { get; } = new List<SortOption>
        {
            new SortOption { DisplayName = "Артикул по возраст", Column = "article", Direction = "ASC" },
            new SortOption { DisplayName = "Артикул по убыв", Column = "article", Direction = "DESC" },
            new SortOption { DisplayName = "Название по возраст", Column = "name", Direction = "ASC" },
            new SortOption { DisplayName = "Название  по убыв", Column = "name", Direction = "DESC" },
            new SortOption { DisplayName = "Количество по возраст", Column = "amount", Direction = "ASC" },
            new SortOption { DisplayName = "Количество  по убыв", Column = "amount", Direction = "DESC" },
            new SortOption { DisplayName = "Поставщик по возраст", Column = "company", Direction = "ASC" },
            new SortOption { DisplayName = "Поставщик  по убыв", Column = "company", Direction = "DESC" },
        };

        private SortOption _selectedSort;
        public SortOption SelectedSort
        {
            get => _selectedSort ?? SortOptions[0];
            set
            {
                if (_selectedSort == value) return;
                _selectedSort = value;
                OnPropertyChanged();
                CurrentPage = 1;
                _ = LoadItemsAsync();
            }
        }
        private List<ProducerWithItems> _items = new List<ProducerWithItems>();
        public int PageSize => 10;
        private int _currentPage = 1;
        public int CurrentPage
        {
            get => _currentPage;
            set
            {
                if (_currentPage != value && value >= 1)
                {
                    _currentPage = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(CanGoPrev));
                    OnPropertyChanged(nameof(CanGoNext));
                    OnPropertyChanged(nameof(PageInfo));
                }
            }
        }
        public int TotalCount { get; private set; }
        public int TotalPages
        {
            get
            {
                return (int)Math.Ceiling(TotalCount / (double)PageSize);
            }
        }
        public bool CanGoPrev
        { 
             get
             {
                return CurrentPage > 1;
             }
        }
        public bool CanGoNext
        {
            get
            {
                return CurrentPage < TotalPages; ;
            }
        }
        public string PageInfo  
        {
            get
            {
                return $"{CurrentPage} из {TotalPages}"; 
            }
        }
        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText == value) return;
                _searchText = value;
                OnPropertyChanged();
                OnSearchChanged();
            }
        }
        private string _minAmountInfo = "-";
        public string MinAmountInfo
        {
            get => _minAmountInfo;
            private set { _minAmountInfo = value; OnPropertyChanged(); }
        }

        public MainViewModel()
        {
            AddItem = new RelayCommand(async (o) =>
            {
                var newItem = new Item();  
                var addWnd = new AddOrEditWindow(newItem);
                addWnd.ShowDialog();
                if (addWnd.ResultOk)
                    await LoadItemsAsync();
            });

            EditCommand = new RelayCommand(
                async (o) =>
                {
                    if (o is ProducerWithItems selected)
                    {
                        var editItem = new Item
                        {
                            Article = selected.Article,
                            Name = selected.Name,
                            Amount = selected.Amount,
                            CompanyId = selected.CompanyId
                        };
                        var addWnd = new AddOrEditWindow(editItem);
                        addWnd.ShowDialog();
                        if (addWnd.ResultOk)
                            await LoadItemsAsync();
                    }
                },
                (o) => o is ProducerWithItems
            );
            deleteItem = new RelayCommand(
                async (o) =>
                {
                    if (o is ProducerWithItems item)
                    {
                        await DbHelper.DeleteItemsByIdAsync(item.Article);
                        await LoadItemsAsync();
                    }
                },
                (o) => { return o is ProducerWithItems; }
            );
            PrevPageCommand = new RelayCommand(
                _ => GoToPage(CurrentPage - 1),
                _ => CanGoPrev);
            NextPageCommand = new RelayCommand(
                _ => GoToPage(CurrentPage + 1),
                _ => CanGoNext);
        }
        public async Task LoadItemsAsync()
        {
            try
            {
                string? searchParam = string.IsNullOrEmpty(SearchText) ? null : SearchText;
                var result = await DbHelper.GetItemsPaginatedAsync(
                    CurrentPage,
                    PageSize,
                    searchParam,
                    SelectedSort.Column,
                    SelectedSort.Direction
                );

                Items.Clear();
                foreach (var item in result.Items)
                    Items.Add(item);

                TotalCount = result.TotalCount;
                _ = LoadMinAmountInfoAsync();
                OnPropertyChanged(nameof(TotalPages));
                OnPropertyChanged(nameof(PageInfo));
                OnPropertyChanged(nameof(CanGoPrev));
                OnPropertyChanged(nameof(CanGoNext));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void GoToPage(int page)
        {
            if (page < 1 || page > TotalPages) return;
            CurrentPage = page;
            _ = LoadItemsAsync();
        }
        private void OnSearchChanged()
        {
            CurrentPage = 1;
            _ = LoadItemsAsync();
        }
        private async Task LoadMinAmountInfoAsync() 
        {
            try
            {
                var result = await DbHelper.GetMinAmountItemAsync();
                if (result.Name != null)
                    MinAmountInfo = $"{result.Name} ({result.Amount} шт.)";
                else
                    MinAmountInfo = "-";
            }
            catch (Exception ex)
            {
                MinAmountInfo = "Ошибка загрузки";
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
