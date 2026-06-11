using YouTubeTranscript.Views;

namespace YouTubeTranscript;

public partial class App : Application
{
	private readonly Home _homePage;

	public App(Home homePage)
	{
		InitializeComponent();
		_homePage = homePage;
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new NavigationPage(_homePage));
	}
}
