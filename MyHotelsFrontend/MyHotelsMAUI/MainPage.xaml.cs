#if WINDOWS
using Microsoft.Web.WebView2.Core;
#endif

namespace MyHotelsMAUI;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();

#if WINDOWS
		// O WebView2 (o "browser" do MAUI em Windows) usa a língua do Windows para desenhar as caixas de data:
		// com o Windows em inglês, apareciam em mm/dd/aaaa. Assim usa sempre português de Portugal (dd/mm/aaaa).
		// No Android, o WebView segue a língua do telemóvel.
		blazorWebView.BlazorWebViewInitializing += (_, e) =>
			e.EnvironmentOptions = new CoreWebView2EnvironmentOptions { Language = "pt-PT" };
#endif
	}
}
