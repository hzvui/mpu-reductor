using System.Collections.Generic;
using Unigine;

[Component(PropertyGuid = "4b656d682954f1a7c756c2daf4c3b471434d231c")]
public class VRMenuSample : VRBaseUI
{
	[ShowInEditor]
	[ParameterFile(Filter = ".ui")]
	public string uiPath = "Components/vr_world_selection_menu.ui";

	// Same adjustable layout parameters as PCWorldSelectionMenu.cs.
	// Values are scaled for the 300x300 ObjectGui canvas.
	[ShowInEditor]
	public int panelWidth = 158;

	[ShowInEditor]
	public int panelHeight = 221;

	[ShowInEditor]
	public int buttonWidth = 102;

	[ShowInEditor]
	public int buttonHeight = 28;

	[ShowInEditor]
	public int gearWidth = 43;

	[ShowInEditor]
	public int gearHeight = 33;

	[ShowInEditor]
	public int titleTop = 19;

	[ShowInEditor]
	public int firstButtonTop = 47;

	[ShowInEditor]
	public int buttonSpacing = 46;

	[ShowInEditor]
	public int gearTop = 175;

	[ShowInEditor]
	public int titleHeight = 18;

	// Extra VR-only controls for vertical text centering in sprite buttons.
	[ShowInEditor]
	public int buttonTextHeight = 16;

	[ShowInEditor]
	public int buttonTextOffsetY = 7;

	private UserInterface menuUi;

	private WidgetSprite backgroundSprite;
	private WidgetLabel titleLabel;

	private WidgetSprite sandboxButtonSprite;
	private WidgetSprite trainingButtonSprite;
	private WidgetSprite examButtonSprite;

	private WidgetLabel sandboxLabel;
	private WidgetLabel trainingLabel;
	private WidgetLabel examLabel;

	private WidgetSprite gearSprite;

	private WidgetButton sandboxButton;
	private WidgetButton trainingButton;
	private WidgetButton examButton;

	private readonly List<Widget> widgets = new List<Widget>();
	private InfoWindow infoWindow;

	protected override void InitGui()
	{
		if (gui == null)
			return;

		infoWindow = FindComponentInWorld<InfoWindow>();
		InitializeMenuUi();
	}

	private void InitializeMenuUi()
	{
		menuUi = new UserInterface(gui, uiPath);

		backgroundSprite = GetWidget<WidgetSprite>("backgroundSprite");
		titleLabel = GetWidget<WidgetLabel>("titleLabel");

		sandboxButtonSprite = GetWidget<WidgetSprite>("sandboxButtonSprite");
		trainingButtonSprite = GetWidget<WidgetSprite>("trainingButtonSprite");
		examButtonSprite = GetWidget<WidgetSprite>("examButtonSprite");

		sandboxLabel = GetWidget<WidgetLabel>("sandboxLabel");
		trainingLabel = GetWidget<WidgetLabel>("trainingLabel");
		examLabel = GetWidget<WidgetLabel>("examLabel");

		gearSprite = GetWidget<WidgetSprite>("gearSprite");

		sandboxButton = GetWidget<WidgetButton>("sandboxButton");
		trainingButton = GetWidget<WidgetButton>("trainingButton");
		examButton = GetWidget<WidgetButton>("examButton");

		if (backgroundSprite == null || titleLabel == null ||
			sandboxButtonSprite == null || trainingButtonSprite == null || examButtonSprite == null ||
			sandboxLabel == null || trainingLabel == null || examLabel == null ||
			gearSprite == null ||
			sandboxButton == null || trainingButton == null || examButton == null)
		{
			Log.Error("VRMenuSample: one or more widgets were not found in '" + uiPath + "'.\n");
			return;
		}

		ConfigureWidget(backgroundSprite);
		ConfigureWidget(titleLabel);

		ConfigureWidget(sandboxButtonSprite);
		ConfigureWidget(trainingButtonSprite);
		ConfigureWidget(examButtonSprite);

		ConfigureWidget(sandboxLabel);
		ConfigureWidget(trainingLabel);
		ConfigureWidget(examLabel);

		ConfigureWidget(gearSprite);

		ConfigureWidget(sandboxButton);
		ConfigureWidget(trainingButton);
		ConfigureWidget(examButton);

		backgroundSprite.Width = panelWidth;
		backgroundSprite.Height = panelHeight;

		titleLabel.Width = panelWidth;
		titleLabel.Height = titleHeight;
		titleLabel.TextAlign = Gui.ALIGN_CENTER;

		SetupButtonVisual(sandboxButtonSprite, sandboxLabel, sandboxButton);
		SetupButtonVisual(trainingButtonSprite, trainingLabel, trainingButton);
		SetupButtonVisual(examButtonSprite, examLabel, examButton);

		gearSprite.Width = gearWidth;
		gearSprite.Height = gearHeight;

		RecalculateLayout();

		sandboxButton.EventClicked.Connect(World1Clicked);
		trainingButton.EventClicked.Connect(World2Clicked);
		examButton.EventClicked.Connect(World3Clicked);

		Log.Message("VRMenuSample: loaded ObjectGui menu with sprite visuals and transparent click buttons.\n");
	}

	private void SetupButtonVisual(WidgetSprite sprite, WidgetLabel label, WidgetButton clickButton)
	{
		sprite.Width = buttonWidth;
		sprite.Height = buttonHeight;

		label.Width = buttonWidth;
		label.Height = buttonTextHeight;
		label.TextAlign = Gui.ALIGN_CENTER;

		clickButton.Width = buttonWidth;
		clickButton.Height = buttonHeight;
		clickButton.Background = 0;
		clickButton.Text = "";
	}

	private void ConfigureWidget(Widget widget)
	{
		if (widget == null)
			return;

		widget.Lifetime = Widget.LIFETIME.WORLD;
		gui.AddChild(widget, Gui.ALIGN_OVERLAP);
		widgets.Add(widget);
	}

	private T GetWidget<T>(string widgetName) where T : Widget
	{
		if (menuUi == null)
			return null;

		int id = menuUi.FindWidget(widgetName);
		if (id < 0)
			return null;

		return menuUi.GetWidget(id) as T;
	}

	private void RecalculateLayout()
	{
		if (gui == null)
			return;

		int panelX = (gui.Width - panelWidth) / 2;
		int panelY = (gui.Height - panelHeight) / 2;

		int buttonX = panelX + (panelWidth - buttonWidth) / 2;
		int gearX = panelX + (panelWidth - gearWidth) / 2;

		backgroundSprite.SetPosition(panelX, panelY);
		titleLabel.SetPosition(panelX, panelY + titleTop);

		PlaceButton(sandboxButtonSprite, sandboxLabel, sandboxButton, buttonX, panelY + firstButtonTop);
		PlaceButton(trainingButtonSprite, trainingLabel, trainingButton, buttonX, panelY + firstButtonTop + buttonSpacing);
		PlaceButton(examButtonSprite, examLabel, examButton, buttonX, panelY + firstButtonTop + buttonSpacing * 2);

		gearSprite.SetPosition(gearX, panelY + gearTop);
	}

	private void PlaceButton(WidgetSprite sprite, WidgetLabel label, WidgetButton clickButton, int x, int y)
	{
		sprite.SetPosition(x, y);
		label.SetPosition(x, y + buttonTextOffsetY);
		clickButton.SetPosition(x, y);
	}

	private void World1Clicked()
	{
		if (infoWindow != null)
			infoWindow.ChangeWorld();

		World.LoadWorld("learning");
	}

	private void World2Clicked()
	{
		if (infoWindow != null)
			infoWindow.ChangeWorld();

		World.LoadWorld("diplom_vr");
	}

	private void World3Clicked()
	{
		if (infoWindow != null)
			infoWindow.ChangeWorld();

		World.LoadWorld("exam");
	}

	private void Shutdown()
	{
		if (sandboxButton != null)
			sandboxButton.EventClicked.Disconnect(World1Clicked);
		if (trainingButton != null)
			trainingButton.EventClicked.Disconnect(World2Clicked);
		if (examButton != null)
			examButton.EventClicked.Disconnect(World3Clicked);

		foreach (Widget widget in widgets)
			widget?.DeleteLater();

		widgets.Clear();
		menuUi = null;
	}
}
