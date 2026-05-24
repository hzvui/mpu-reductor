using System;
using Unigine;

[Component(PropertyGuid = "dcc2d3b567be47b9b6a169e6c60f0022f9d229fe")]
public class VRInstructionDisplay : VRBaseUI
{
    // This component is safe in PC and VR.
    // Do not attach VR-only head-follow positioning components to the same ObjectGui
    // if you plan to disable vrOnly for PC testing.
    [ShowInEditor]
    public bool vrOnly = false;

    [ShowInEditor]
    public bool showDescription = true;

    [ShowInEditor]
    public int panelPadding = 20;

    [ShowInEditor]
    public int titleHeight = 70;

    [ShowInEditor]
    public int imageAreaX = 20;

    [ShowInEditor]
    public int imageAreaY = 85;

    [ShowInEditor]
    public int imageAreaWidth = 472;

    [ShowInEditor]
    public int imageAreaHeight = 407;

    [ShowInEditor]
    public int fontSize = 24;

    private AssemblyGuide assemblyGuide = null;
    private WidgetSprite stepImageSprite = null;
    private WidgetLabel descriptionLabel = null;
    private Image currentImage = null;
    private string currentImagePath = "";
    private int currentStepIndex = int.MinValue;
    private bool initialized = false;

    protected override void InitGui()
    {
        bool isVrRuntime = VR.ApiType != VR.API.NULL;

        if (vrOnly && !isVrRuntime)
        {
            if (node != null)
                node.Enabled = false;
            return;
        }

        if (node != null)
            node.Enabled = true;

        assemblyGuide = FindComponentInWorld<AssemblyGuide>();

        CreateGui();
        initialized = true;
        Refresh(true);
    }

    private void Update()
    {
        if (!initialized)
            return;

        if (vrOnly && VR.ApiType == VR.API.NULL)
        {
            if (node != null)
                node.Enabled = false;
            return;
        }

        Refresh(false);
    }

    private void CreateGui()
    {
        if (gui == null)
            return;

        descriptionLabel = new WidgetLabel(gui);
        descriptionLabel.FontSize = fontSize;
        descriptionLabel.FontWrap = 1;
        descriptionLabel.TextAlign = Gui.ALIGN_CENTER;
        descriptionLabel.Width = MathLib.Max(1, gui.Width - panelPadding * 2);
        descriptionLabel.Height = titleHeight;
        descriptionLabel.SetPosition(panelPadding, panelPadding);
        gui.AddChild(descriptionLabel, Gui.ALIGN_OVERLAP);

        stepImageSprite = new WidgetSprite(gui);
        stepImageSprite.Width = imageAreaWidth;
        stepImageSprite.Height = imageAreaHeight;
        stepImageSprite.SetPosition(imageAreaX, imageAreaY);
        gui.AddChild(stepImageSprite, Gui.ALIGN_OVERLAP);
    }

    private void Refresh(bool force)
    {
        if (assemblyGuide == null)
            assemblyGuide = FindComponentInWorld<AssemblyGuide>();

        if (assemblyGuide == null || assemblyGuide.Steps == null || assemblyGuide.Steps.Length == 0)
        {
            SetText("Инструкция недоступна");
            ClearImage();
            return;
        }

        int index = assemblyGuide.currentStepIndex;

        if (!force && index == currentStepIndex)
            return;

        currentStepIndex = index;

        if (index < 0)
        {
            SetText("Ожидание начала сборки");
            ClearImage();
            return;
        }

        if (index >= assemblyGuide.Steps.Length)
        {
            SetText("Сборка завершена!");
            ClearImage();
            return;
        }

        AssemblyStep step = assemblyGuide.Steps[index];
        if (step == null)
        {
            SetText("");
            ClearImage();
            return;
        }

        SetText(showDescription ? step.Description : "");

        string imagePath = NormalizeAssetPath(step.texturePath);
        SetImage(imagePath, step.imageWidth, step.imageHeight);
    }

    private void SetText(string text)
    {
        if (descriptionLabel != null)
            descriptionLabel.Text = text ?? "";
    }

    private void SetImage(string imagePath, int sourceWidth, int sourceHeight)
    {
        if (string.IsNullOrEmpty(imagePath))
        {
            ClearImage();
            return;
        }

        if (imagePath == currentImagePath)
            return;

        ClearImage();

        try
        {
            currentImage = new Image(imagePath);
            currentImagePath = imagePath;

            if (stepImageSprite != null)
            {
                stepImageSprite.SetImage(currentImage);
                ApplyImageFit(sourceWidth, sourceHeight);
                stepImageSprite.Hidden = false;
            }
        }
        catch (Exception ex)
        {
            Log.Error("VRInstructionDisplay: failed to load image '" + imagePath + "': " + ex.Message + "\n");
            ClearImage();
        }
    }

    private void ApplyImageFit(int sourceWidth, int sourceHeight)
    {
        if (stepImageSprite == null)
            return;

        int srcW = sourceWidth > 0 ? sourceWidth : imageAreaWidth;
        int srcH = sourceHeight > 0 ? sourceHeight : imageAreaHeight;

        float scaleX = (float)imageAreaWidth / (float)MathLib.Max(1, srcW);
        float scaleY = (float)imageAreaHeight / (float)MathLib.Max(1, srcH);
        float scale = MathLib.Min(scaleX, scaleY);

        int targetW = MathLib.Max(1, (int)(srcW * scale));
        int targetH = MathLib.Max(1, (int)(srcH * scale));

        int x = imageAreaX + (imageAreaWidth - targetW) / 2;
        int y = imageAreaY + (imageAreaHeight - targetH) / 2;

        stepImageSprite.Width = targetW;
        stepImageSprite.Height = targetH;
        stepImageSprite.SetPosition(x, y);
    }

    private void ClearImage()
    {
        currentImagePath = "";

        if (stepImageSprite != null)
        {
            stepImageSprite.SetImage(null);
            stepImageSprite.Hidden = true;
        }

        if (currentImage != null)
        {
            currentImage.Dispose();
            currentImage = null;
        }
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
        ClearImage();

        if (descriptionLabel != null)
        {
            descriptionLabel.DeleteLater();
            descriptionLabel = null;
        }

        if (stepImageSprite != null)
        {
            stepImageSprite.DeleteLater();
            stepImageSprite = null;
        }
    }
}
