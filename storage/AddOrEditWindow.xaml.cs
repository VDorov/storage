using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace storage
{
    public partial class AddOrEditWindow : Window
    {
        private AddEditViewModel viewModel;
        public bool ResultOk { get; private set; } = false;
        public AddOrEditWindow(Item item)
        {
            var producerItem = new ProducerWithItems
            {
                Article = item.Article,
                Name = item.Name,
                Amount = item.Amount,
                CompanyId = item.CompanyId,
                CompanyName = "",
                Contacts = null
            };

            viewModel = new AddEditViewModel(producerItem);
            InitializeComponent();
            DataContext = viewModel;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            viewModel.SaveCommand.Execute(null);
            ResultOk = true;
            Close();
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            viewModel.CancelCommand.Execute(null);
            Close();
        }
    }
}
    
