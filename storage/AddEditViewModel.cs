using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace storage
{
    public class AddEditViewModel
    {
        public ProducerWithItems Item { get; set; }
        public ObservableCollection<ProducerWithItems> Producers { get; set; } = new();
        public ProducerWithItems? SelectedProducer { get; set; }

        public string NewProducerName { get; set; } = string.Empty;
        public string NewProducerContacts { get; set; } = string.Empty;

        public RelayCommand CancelCommand { get; }
        public RelayCommand SaveCommand { get; }
        public RelayCommand AddProducerCommand { get; }

        public string SaveButtonText => (Item.Article == 0) ? "Добавить товар" : "Сохранить изменения";

        public AddEditViewModel(ProducerWithItems? item = null)
        {
            Item = item ?? new ProducerWithItems { Article = 0 };

            CancelCommand = new RelayCommand(o => { });

            SaveCommand = new RelayCommand(async o =>
            {
                if (SelectedProducer != null)
                    Item.CompanyId = SelectedProducer.CompanyId;
                if (Item.Article == 0)
                    await DbHelper.AddItemAsync(Item);
                else
                    await DbHelper.EditItemAsync(Item);
            });

            AddProducerCommand = new RelayCommand(async o =>
            {
                var p = new ProducerWithItems
                {
                    CompanyName = NewProducerName,
                    Contacts = long.TryParse(NewProducerContacts, out var c) ? c : null
                };
                await DbHelper.AddProducerAsync(p);
                Producers.Add(p);
                SelectedProducer = p;
            });
            _ = LoadProducers();
        }

        private async Task LoadProducers()
        {
            var list = await DbHelper.GetProducersAsync();
            foreach (var p in list) Producers.Add(p);
            if (Item.CompanyId > 0)
                SelectedProducer = Producers.FirstOrDefault(p => p.CompanyId == Item.CompanyId);
        }
    }
}
