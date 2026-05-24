using Unigine;

[Component(PropertyGuid = "5f9ec4ee5d6f4b8ca2a5f4b57a57b801b7e31b0a")]
public class WorldSwitcherOverlay : Component
{
    [ShowInEditor]
    [ParameterFile(Filter = ".ui")]
    private string UiPath = "data/Components/UI/WorldSwitcherOverlay.ui";

    [ShowInEditor]
    [ParameterFile(Filter = ".world")]
    private string SandboxWorldPath = "";

    [ShowInEditor]
    [ParameterFile(Filter = ".world")]
    private string InstructionWorldPath = "";

    [ShowInEditor]
    [ParameterFile(Filter = ".world")]
    private string ExamWorldPath = "";

    [ShowInEditor]
    private bool VisibleOnStart = false;

    [ShowInEditor]
    private bool ToggleByMKey = true;

    [ShowInEditor]
    private Node LegacyWorldMenuNode = null;

    private Gui gui;
    private UserInterface ui;
    private Widget root;

    private WidgetButton sandboxButton;
    private WidgetButton instructionButton;
    private WidgetButton examButton;
    private WidgetButton closeButton;

    private int lastGuiWidth = -1;
    private int lastGuiHeight = -1;

    private bool IsPcMode()
    {
        return InputSystem.CurrentName == "pc_input";
    }

    private void Init()
    {
        gui = Gui.GetCurrent();
        if (gui == null)
        {
            Log.Warning("WorldSwitcherOverlay: Gui.GetCurrent() returned null.\n");
            return;
        }

        string path = NormalizeAssetPath(UiPath);
        if (string.IsNullOrEmpty(path))
        {
            Log.Warning("WorldSwitcherOverlay: UiPath is empty.\n");
            return;
        }

        ui = new UserInterface(gui, path);

        // Important: add only the content widget, not the top-level window.
        // Otherwise UNIGINE renders the default window frame behind the custom panel.
        root = FindWidgetSafe("world_switcher_root");
        if (root == null)
            root = FindWidgetSafe("menu_root");
        if (root == null)
            root = FindWidgetSafe("vbox");
        if (root == null)
            root = FindWidgetSafe("world_switcher_window");

        if (root == null)
        {
            Log.Warning("WorldSwitcherOverlay: root widget not found in '" + path + "'.\n");
            return;
        }

        sandboxButton = FindWidgetSafe("sandboxButton") as WidgetButton;
        instructionButton = FindWidgetSafe("instructionButton") as WidgetButton;
        examButton = FindWidgetSafe("examButton") as WidgetButton;
        closeButton = FindWidgetSafe("closeButton") as WidgetButton;

        if (sandboxButton != null)
            sandboxButton.EventClicked.Connect(OpenSandboxWorld);
        if (instructionButton != null)
            instructionButton.EventClicked.Connect(OpenInstructionWorld);
        if (examButton != null)
            examButton.EventClicked.Connect(OpenExamWorld);
        if (closeButton != null)
            closeButton.EventClicked.Connect(Hide);

        gui.AddChild(root, Gui.ALIGN_OVERLAP | Gui.ALIGN_FIXED);
        root.Hidden = !VisibleOnStart || !IsPcMode();

        CenterOnScreen(true);
    }

    private Widget FindWidgetSafe(string name)
    {
        if (ui == null || string.IsNullOrEmpty(name))
            return null;

        int id = ui.FindWidget(name);
        if (id < 0)
            return null;

        return ui.GetWidget(id);
    }

    private void Update()
    {
        if (!IsPcMode())
        {
            if (root != null)
                root.Hidden = true;
            return;
        }

        DisableLegacyMenu();

        if (ToggleByMKey && Input.IsKeyPressed(Input.KEY.M))
            Toggle();

        CenterOnScreen(false);
    }

    public void Show()
    {
        if (root == null || !IsPcMode())
            return;

        DisableLegacyMenu();
        root.Hidden = false;
        CenterOnScreen(true);
    }

    public void Hide()
    {
        if (root != null)
            root.Hidden = true;
    }

    public void Toggle()
    {
        if (root == null || !IsPcMode())
            return;

        DisableLegacyMenu();
        root.Hidden = !root.Hidden;
        if (!root.Hidden)
            CenterOnScreen(true);
    }

    public void OpenSandboxWorld()
    {
        LoadWorldByPath(SandboxWorldPath, "sandbox");
    }

    public void OpenInstructionWorld()
    {
        LoadWorldByPath(InstructionWorldPath, "instruction");
    }

    public void OpenExamWorld()
    {
        LoadWorldByPath(ExamWorldPath, "exam");
    }

    private void LoadWorldByPath(string path, string worldName)
    {
        string normalized = NormalizeAssetPath(path);
        if (string.IsNullOrEmpty(normalized))
        {
            Log.Warning("WorldSwitcherOverlay: path for '" + worldName + "' world is empty.\n");
            return;
        }

        Log.Message("WorldSwitcherOverlay: loading world '" + normalized + "'.\n");
        World.LoadWorld(normalized);
    }

    private void CenterOnScreen(bool force)
    {
        if (gui == null || root == null)
            return;

        int guiWidth = gui.Width;
        int guiHeight = gui.Height;

        if (!force && guiWidth == lastGuiWidth && guiHeight == lastGuiHeight)
            return;

        lastGuiWidth = guiWidth;
        lastGuiHeight = guiHeight;

        root.Arrange();

        int x = (guiWidth - root.Width) / 2;
        int y = (guiHeight - root.Height) / 2;

        root.SetPosition(x, y);
    }

    private void DisableLegacyMenu()
    {
        if (!IsPcMode())
            return;

        if (LegacyWorldMenuNode != null)
            LegacyWorldMenuNode.Enabled = false;
    }

    private string NormalizeAssetPath(string path)
    {
        if (string.IsNullOrEmpty(path))
            return "";

        string normalized = path.Replace('\\', '/');
        if (normalized.StartsWith("data/"))
            normalized = normalized.Substring(5);

        return normalized;
    }

    private void Shutdown()
    {
        if (sandboxButton != null)
            sandboxButton.EventClicked.Disconnect(OpenSandboxWorld);
        if (instructionButton != null)
            instructionButton.EventClicked.Disconnect(OpenInstructionWorld);
        if (examButton != null)
            examButton.EventClicked.Disconnect(OpenExamWorld);
        if (closeButton != null)
            closeButton.EventClicked.Disconnect(Hide);

        if (gui != null && root != null)
            gui.RemoveChild(root);

        root = null;
        ui = null;
        gui = null;
    }
}
