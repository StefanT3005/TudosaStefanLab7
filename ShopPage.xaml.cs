namespace TudosaStefanLab7;
using Microsoft.Maui.Devices.Sensors;

using Plugin.LocalNotification;
using TudosaStefanLab7.Models;
public partial class ShopPage : ContentPage
{
    public ShopPage()
    {
        InitializeComponent();
    }
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        await App.Database.SaveShopAsync(shop);
        await Navigation.PopAsync();
    }

    async void OnShowMapButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        var address = shop.Adress;

        var locations = await Geocoding.GetLocationsAsync(address);
        var shoplocation = locations?.FirstOrDefault();

        if (shoplocation == null)
        {
            await DisplayAlert("Eroare", "Nu am putut gasi locatia pentru aceasta adresa.", "OK");
            return;
        }

        var myLocation = await Geolocation.GetLocationAsync();
        if (myLocation == null)
        {
            await DisplayAlert("Eroare", "Nu am putut determina locatia ta.", "OK");
            return;
        }

        var distance = myLocation.CalculateDistance(shoplocation, DistanceUnits.Kilometers);

        // Notificare doar daca esti aproape
        if (distance < 5)
        {
            var request = new NotificationRequest
            {
                Title = "Ai de facut cumparaturi in apropiere!",
                Description = address,
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = DateTime.Now.AddSeconds(1)
                }
            };
            LocalNotificationCenter.Current.Show(request);
        }

        // Harta se deschide indiferent de distanta
        var options = new MapLaunchOptions
        {
            Name = "Magazinul meu preferat"
        };
        await Map.OpenAsync(shoplocation, options);
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        if (shop == null)
            return;

        var answer = await DisplayAlert("Stergere magazin",
            "Esti sigur ca vrei sa stergi acest magazin?", "Da", "Nu");

        if (!answer)
            return;

        await App.Database.DeleteShopAsync(shop);
        await Navigation.PopAsync();
    }


}