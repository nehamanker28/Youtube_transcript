using Microsoft.Extensions.Logging;
using YouTubeTranscript.Services;
using YouTubeTranscript.ViewModels;
using YouTubeTranscript.Views;

namespace YouTubeTranscript;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services.AddSingleton<MainPage>();
		builder.Services.AddSingleton<MainViewModel>();
		builder.Services.AddSingleton<AppShell>();
		builder.Services.AddSingleton<Home>();
		builder.Services.AddSingleton<HomeViewModel>();
		builder.Services.AddTransient<LoadingPage>();
		builder.Services.AddTransient<LoadingPageViewModel>();
		builder.Services.AddTransient<SummaryPage>();
		builder.Services.AddTransient<SummaryPageViewModel>();
		builder.Services.AddSingleton<ITranscriptService, MockTranscriptService>();
		builder.Services.AddSingleton<ISummaryService, MockSummaryService>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
