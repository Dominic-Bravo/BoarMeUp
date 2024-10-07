using App.ApiClient.Models.ApiModels;
using Demo.ApiClient;
using Demo.MauiApiConsumer.Pages;

namespace Demo.MauiApiConsumer
{
	public partial class MainPage : ContentPage
	{
		private readonly AppApiClientService _apiCLient;
		public MainPage(AppApiClientService apiClient)
		{
			InitializeComponent();

			_apiCLient = apiClient;
		}

		private async void btnAdd_Clicked(object sender, EventArgs e)
		{
			await Navigation.PushModalAsync(new AddEditProduct(_apiCLient, null));
		}

		private async void btnShowProducts_Clicked(object sender, EventArgs e)
		{
			await LoadProducts();
		}

		private async void productListView_ItemTapped(object sender, ItemTappedEventArgs e)
		{
			var product = (Product)e.Item;
			var action = await DisplayActionSheet("Action", "Cancel", null, "Edit", "Delete");

			switch(action)
			{
				case "Edit":
					await Navigation.PushModalAsync(new AddEditProduct(_apiCLient, product));
					break;
				case "Delete":
					await _apiCLient.DeleteProduct(product.Id);
					await LoadProducts();
					break;
			}
		}

		private async Task LoadProducts() 
		{
			var products = await _apiCLient.GetProducts();
			productListView.ItemsSource = products;
		}
	}

}
