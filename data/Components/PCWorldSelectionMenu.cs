using System.Collections.Generic;
using Unigine;

[Component(PropertyGuid = "2f4fbb4a0e6c0ac3596f1dff7b9de92661a85938")]
public class PCWorldSelectionMenu : Component
{
    public static bool IsMenuVisible { get; private set; }

    [ShowInEditor]
    [ParameterFile(Filter = ".ui")]
    public string uiPath = "Components/pc_world_selection_menu.ui";

    [ShowInEditor]
    public string sandboxWorldName = "learning";

    [ShowInEditor]
    public string trainingWorldName = "diplom_vr";

    [ShowInEditor]
    public string examWorldName = "exam";

    [ShowInEditor]
    public int panelWidth = 664;

    [ShowInEditor]
    public int panelHeight = 928;

    [ShowInEditor]
    public int buttonWidth = 428;

    [ShowInEditor]
    public int buttonHeight = 116;

    [ShowInEditor]
    public int gearWidth = 180;

    [ShowInEditor]
    public int gearHeight = 140;

    [ShowInEditor]
    public int titleTop = 78;

    [ShowInEditor]
    public int firstButtonTop = 196;

    [ShowInEditor]
    public int buttonSpacing = 194;

    [ShowInEditor]
    public int gearTop = 734;

    [ShowInEditor]
    public int titleHeight = 72;

    private Gui screenGui;
    private UserInterface ui;

    private WidgetSprite backgroundSprite;
    private WidgetLabel titleLabel;
    private WidgetButton sandboxButton;
    private WidgetButton trainingButton;
    private WidgetButton examButton;
    private WidgetSprite gearSprite;

    private readonly List<Widget> widgets = new List<Widget>();
    private ivec2 previousGuiSize = new ivec2(0, 0);
    private Input.MOUSE_HANDLE previousMouseHandle = Input.MOUSE_HANDLE.GRAB;
    private bool initialized = false;
    private bool isVrRuntime = false;
    private InfoWindow infoWindow;

    private void Init()
    {
        isVrRuntime = VR.ApiType != VR.API.NULL;
        if (isVrRuntime)
            return;

        screenGui = Gui.GetCurrent();
        if (screenGui == null)
        {
            Log.Warning("PCWorldSelectionMenu: Gui.GetCurrent() returned null\n");
            return;
        }

        if (string.IsNullOrEmpty(uiPath))
        {
            Log.Warning("PCWorldSelectionMenu: uiPath is not assigned\n");
            return;
        }

        infoWindow = FindComponentInWorld<InfoWindow>();
        ui = new UserInterface(screenGui, uiPath);

        backgroundSprite = GetWidget<WidgetSprite>("backgroundSprite");
        titleLabel = GetWidget<WidgetLabel>("titleLabel");
        sandboxButton = GetWidget<WidgetButton>("sandboxButton");
        trainingButton = GetWidget<WidgetButton>("trainingButton");
        examButton = GetWidget<WidgetButton>("examButton");
        gearSprite = GetWidget<WidgetSprite>("gearSprite");

        if (backgroundSprite == null || titleLabel == null || sandboxButton == null || trainingButton == null || examButton == null || gearSprite == null)
        {
            Log.Warning("PCWorldSelectionMenu: one or more UI widgets were not found\n");
            return;
        }

        ConfigureWidget(backgroundSprite);
        ConfigureWidget(titleLabel);
        ConfigureWidget(sandboxButton);
        ConfigureWidget(trainingButton);
        ConfigureWidget(examButton);
        ConfigureWidget(gearSprite);

        sandboxButton.EventClicked.Connect(LoadSandboxWorld);
        trainingButton.EventClicked.Connect(LoadTrainingWorld);
        examButton.EventClicked.Connect(LoadExamWorld);

        backgroundSprite.Width = panelWidth;
        backgroundSprite.Height = panelHeight;

        sandboxButton.Width = buttonWidth;
        sandboxButton.Height = buttonHeight;
        sandboxButton.TextAlign = Gui.ALIGN_CENTER;

        trainingButton.Width = buttonWidth;
        trainingButton.Height = buttonHeight;
        trainingButton.TextAlign = Gui.ALIGN_CENTER;

        examButton.Width = buttonWidth;
        examButton.Height = buttonHeight;
        examButton.TextAlign = Gui.ALIGN_CENTER;

        gearSprite.Width = gearWidth;
        gearSprite.Height = gearHeight;

        titleLabel.Width = panelWidth;
        titleLabel.Height = titleHeight;

        RecalculateLayout();
        SetVisible(false);
        previousGuiSize = screenGui.Size;
        initialized = true;
    }

    private void Update()
    {
        if (!initialized || isVrRuntime || screenGui == null)
            return;

        if (previousGuiSize != screenGui.Size)
        {
            RecalculateLayout();
            previousGuiSize = screenGui.Size;
        }

        if (Input.IsKeyPressed(Input.KEY.ESC) && IsMenuVisible)
        {
            HideMenu();
            return;
        }

        if (Input.IsKeyPressed(Input.KEY.M))
        {
            if (CameraCast.GetDrugged())
                return;

            if (IsMenuVisible)
                HideMenu();
            else
                ShowMenu();
        }
    }

    private void LoadSandboxWorld()
    {
        LoadTargetWorld(sandboxWorldName);
    }

    private void LoadTrainingWorld()
    {
        LoadTargetWorld(trainingWorldName);
    }

    private void LoadExamWorld()
    {
        LoadTargetWorld(examWorldName);
    }

    private void LoadTargetWorld(string worldName)
    {
        if (string.IsNullOrEmpty(worldName))
        {
            Log.Warning("PCWorldSelectionMenu: target world name is empty\n");
            return;
        }

        HideMenu();
        infoWindow?.ChangeWorld();
        World.LoadWorld(worldName);
    }

    public void ShowMenu()
    {
        if (!initialized)
            return;

        previousMouseHandle = Input.MouseHandle;
        Input.MouseHandle = Input.MOUSE_HANDLE.SOFT;
        SetVisible(true);
    }

    public void HideMenu()
    {
        if (!initialized)
            return;

        SetVisible(false);
        Input.MouseHandle = previousMouseHandle;
    }

    private void SetVisible(bool visible)
    {
        IsMenuVisible = visible;

        foreach (Widget widget in widgets)
        {
            if (widget != null)
                widget.Hidden = !visible;
        }
    }

    private void ConfigureWidget(Widget widget)
    {
        if (widget == null)
            return;

        widget.Lifetime = Widget.LIFETIME.WORLD;
        widget.Hidden = true;
        screenGui.AddChild(widget, Gui.ALIGN_OVERLAP);
        widgets.Add(widget);
    }

    private T GetWidget<T>(string widgetName) where T : Widget
    {
        int id = ui.FindWidget(widgetName);
        if (id < 0)
            return null;

        return ui.GetWidget(id) as T;
    }

    private void RecalculateLayout()
    {
        if (screenGui == null)
            return;

        int panelX = (screenGui.Width - panelWidth) / 2;
        int panelY = (screenGui.Height - panelHeight) / 2;
        int buttonX = panelX + (panelWidth - buttonWidth) / 2;
        int gearX = panelX + (panelWidth - gearWidth) / 2;

        backgroundSprite?.SetPosition(panelX, panelY);
        titleLabel?.SetPosition(panelX, panelY + titleTop);
        sandboxButton?.SetPosition(buttonX, panelY + firstButtonTop);
        trainingButton?.SetPosition(buttonX, panelY + firstButtonTop + buttonSpacing);
        examButton?.SetPosition(buttonX, panelY + firstButtonTop + buttonSpacing * 2);
        gearSprite?.SetPosition(gearX, panelY + gearTop);
    }

    private void Shutdown()
    {
        IsMenuVisible = false;

        foreach (Widget widget in widgets)
        {
            widget?.DeleteLater();
        }

        widgets.Clear();
        ui = null;
    }
}
