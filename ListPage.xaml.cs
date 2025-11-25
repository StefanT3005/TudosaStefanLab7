using TudosaStefanLab7.Models;

namespace TudosaStefanLab7;

public partial class ListPage : ContentPage
{
    public ListPage()
    {
        InitializeComponent();
    }
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        slist.Date = DateTime.UtcNow;
        await App.Database.SaveShopListAsync(slist);
        await Navigation.PopAsync();
    }
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        await App.Database.DeleteShopListAsync(slist);
        await Navigation.PopAsync();
    }

    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductPage((ShopList)
       this.BindingContext)
        {
            BindingContext = new Product()
        });
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var shopl = (ShopList)BindingContext;

        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);

    }

    async void OnDeleteItemButtonClicked(object sender, EventArgs e)
    {
        var selectedProduct = listView.SelectedItem as Product;
        if (selectedProduct == null)
        {
            await DisplayAlert("Info", "Selecteaza un produs din lista.", "OK");
            return;
        }

        var currentList = BindingContext as ShopList;

        var confirm = await DisplayAlert("Confirmare",
                                         "Stergi produsul selectat din lista curenta?",
                                         "Da", "Nu");
        if (!confirm)
            return;

        await App.Database.DeleteListProductAsync(currentList.ID, selectedProduct.ID);

        listView.ItemsSource = await App.Database.GetListProductsAsync(currentList.ID);
    }


}