using App.ApiClient.Models.ApiModels;
using Demo.ApiClient;

namespace Demo.MauiApiConsumer.Pages;

public partial class AddEditProduct : ContentPage
{
	private readonly AppApiClientService _apiClient;
	private Product _product;
	public AddEditProduct(AppApiClientService apiClient, Product product)
	{
		InitializeComponent();
		_apiClient = apiClient;
		_product = product;
		LoadProductDetails();
	}

	private void LoadProductDetails()
	{
		if (_product is not null)
		{
			txtProductCode.Text = _product.ProductCode;
			txtProductName.Text = _product.ProductName;
			txtPrice.Text = _product.Price.ToString("0.00");
		}
	}
	private async void btnSave_Clicked(object sender, EventArgs e)
	{
		if (_product is not null)
		{
			await _apiClient.SaveProduct(new Product
			{
				ProductCode = txtProductCode.Text,
				ProductName = txtProductName.Text,
				Price = decimal.Parse(txtPrice.Text)
			});
		}
		else
		{
			await _apiClient.UpdateProduct(new Product
			{
				Id = _product.Id,
				ProductName = txtProductName.Text,
				ProductCode = txtProductCode.Text,
				Price = decimal.Parse(txtPrice.Text)
			});
		}

		await Navigation.PopModalAsync();
    }

	private async void btnCancel_Clicked(object sender, EventArgs e)
	{
		await Navigation.PopModalAsync();
	}
}