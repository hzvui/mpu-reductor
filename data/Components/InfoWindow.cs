using Unigine;

[Component(PropertyGuid = "ff417f460334bb8669f9667b3cb46a062f054e8b")]
public class InfoWindow : Component
{
    public NodeReference windowNodeReference;

    [ShowInEditor]
    private int InstructionPosX = 0;

    [ShowInEditor]
    private int InstructionPosY = 5;

    [ShowInEditor]
    [Parameter(Title = "Ширина картинки по умолчанию")]
    private int InstructionWidth = 367;

    [ShowInEditor]
    [Parameter(Title = "Высота картинки по умолчанию")]
    private int InstructionHeight = 425;

    [ShowInEditor]
    [ParameterFile]
    private string DefaultInstructionImagePath = "";

    private Gui gui;
    private WidgetSprite instructionImage;
    private bool instructionHidden = false;
    private string currentStepImagePathOverride = "";
    private int currentStepImageWidthOverride = -1;
    private int currentStepImageHeightOverride = -1;
    private Image currentInstructionTexture = null;

    private void Init()
    {
        gui = Gui.GetCurrent();
        RefreshInstructionImage();
    }

    public void SetNotificationUiPath(string path)
    {
    }

    public void SetInstruction(string text, int fallbackStep = -1)
    {
        SetInstruction(text, "", fallbackStep);
    }

    public void SetInstruction(string text, string imagePath, int fallbackStep = -1)
    {
        SetInstruction(text, imagePath, -1, -1, fallbackStep);
    }

    public void SetInstruction(string text, string imagePath, int imageWidth, int imageHeight, int fallbackStep = -1)
    {
        currentStepImagePathOverride = NormalizeAssetPath(imagePath);
        currentStepImageWidthOverride = imageWidth;
        currentStepImageHeightOverride = imageHeight;
        RefreshInstructionImage();
    }

    public void SetInstructionStep(int step)
    {
        RefreshInstructionImage();
    }

    public void SetInstructionText(string text)
    {
        SetInstruction(text, "", -1);
    }

    public int GetInstructionStage(string text, int fallbackStep = -1)
    {
        return -1;
    }

    public string ResolveInstructionImagePath(string text, int fallbackStep = -1)
    {
        return ResolveInstructionImagePath(text, "", fallbackStep);
    }

    public string ResolveInstructionImagePath(string text, string explicitImagePath, int fallbackStep = -1)
    {
        string normalizedPath = NormalizeAssetPath(explicitImagePath);
        if (!string.IsNullOrEmpty(normalizedPath))
            return normalizedPath;

        return NormalizeAssetPath(DefaultInstructionImagePath);
    }

    public string ResolveInstructionImagePathByStep(int step)
    {
        return NormalizeAssetPath(DefaultInstructionImagePath);
    }

    private void RefreshInstructionImage()
    {
        if (gui == null)
            return;

        string imagePath = !string.IsNullOrEmpty(currentStepImagePathOverride)
            ? currentStepImagePathOverride
            : NormalizeAssetPath(DefaultInstructionImagePath);

        if (instructionImage != null)
        {
            instructionImage.DeleteForce();
            instructionImage = null;
        }

        if (currentInstructionTexture != null)
        {
            currentInstructionTexture.Dispose();
            currentInstructionTexture = null;
        }

        if (string.IsNullOrEmpty(imagePath))
            return;

        try
        {
            currentInstructionTexture = new Image(imagePath);
            instructionImage = new WidgetSprite(gui);
            instructionImage.SetImage(currentInstructionTexture);
            ApplyInstructionImageSize();
            instructionImage.SetPosition(InstructionPosX, InstructionPosY);
            instructionImage.Hidden = instructionHidden;
            gui.AddChild(instructionImage, Gui.ALIGN_OVERLAP);
        }
        catch (System.Exception ex)
        {
            Log.Warning($"InfoWindow: Failed to load instruction image '{imagePath}': {ex.Message}\n");
            if (currentInstructionTexture != null)
            {
                currentInstructionTexture.Dispose();
                currentInstructionTexture = null;
            }
        }
    }

    private void ApplyInstructionImageSize()
    {
        if (instructionImage == null)
            return;

        int targetWidth = currentStepImageWidthOverride > 0 ? currentStepImageWidthOverride : InstructionWidth;
        int targetHeight = currentStepImageHeightOverride > 0 ? currentStepImageHeightOverride : InstructionHeight;

        instructionImage.Width = MathLib.Max(1, targetWidth);
        instructionImage.Height = MathLib.Max(1, targetHeight);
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

    public void ShowNotification(string text, float duration = 3.0f)
    {
    }

    public void ToggleWindow()
    {
        instructionHidden = !instructionHidden;

        if (instructionImage != null)
            instructionImage.Hidden = instructionHidden;
    }

    public void ChangeWorld()
    {
    }

    private void Shutdown()
    {
        if (instructionImage != null)
        {
            instructionImage.DeleteLater();
            instructionImage = null;
        }

        if (currentInstructionTexture != null)
        {
            currentInstructionTexture.Dispose();
            currentInstructionTexture = null;
        }
    }
}
