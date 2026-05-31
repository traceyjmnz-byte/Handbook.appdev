using Handbook.appdev.Models;
using Handbook.appdev.PageModels;

namespace Handbook.appdev.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}