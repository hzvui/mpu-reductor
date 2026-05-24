using Unigine;

[Component(PropertyGuid = "7a1d9c5e4f2b6a8d1e3c9b7f4a6d2c8e1f5b7a9c")]
public class StepSuccessNotification : Component
{
    [ShowInEditor]
    [ParameterFile(Filter = ".ui")]
    public string notificationUi = "";

    [ShowInEditor]
    [ParameterSlider(Title = "Показывать (сек)", Min = 0.5f, Max = 10.0f)]
    public float showTime = 2.5f;

    [ShowInEditor]
    [ParameterSlider(Title = "Длительность анимации (сек)", Min = 0.1f, Max = 2.0f)]
    public float animationTime = 0.35f;

    [ShowInEditor]
    public int imageWidth = 480;

    [ShowInEditor]
    public int imageHeight = 128;

    [ShowInEditor]
    public int marginRight = 24;

    [ShowInEditor]
    public int marginBottom = 24;

    [ShowInEditor]
    public int hiddenOffset = 40;

    private const string SpriteWidgetName = "notificationSprite";

    private enum NotificationState
    {
        Hidden,
        Showing,
        Visible,
        Hiding,
    }

    private Gui screenGui;
    private UserInterface ui;
    private WidgetSprite notificationSprite;
    private ivec2 previousSize = new ivec2(0, 0);

    private NotificationState state = NotificationState.Hidden;
    private float visibleTimer = 0.0f;
    private float animationElapsed = 0.0f;
    private float animationFromX = 0.0f;
    private float animationToX = 0.0f;
    private float currentX = 0.0f;
    private int targetY = 0;
    private int visibleX = 0;
    private int hiddenX = 0;

    private void Init()
    {
        screenGui = Gui.GetCurrent();

        if (screenGui == null)
        {
            Log.Warning("StepSuccessNotification: Gui.GetCurrent() returned null\n");
            return;
        }

        if (string.IsNullOrEmpty(notificationUi))
        {
            Log.Warning("StepSuccessNotification: notificationUi is not assigned\n");
            return;
        }

        ui = new UserInterface(screenGui, notificationUi);

        int spriteId = ui.FindWidget(SpriteWidgetName);
        if (spriteId < 0)
        {
            Log.Warning($"StepSuccessNotification: widget '{SpriteWidgetName}' was not found in '{notificationUi}'\n");
            return;
        }

        notificationSprite = ui.GetWidget(spriteId) as WidgetSprite;
        if (notificationSprite == null)
        {
            Log.Warning("StepSuccessNotification: notificationSprite is not a WidgetSprite\n");
            return;
        }

        notificationSprite.Width = imageWidth;
        notificationSprite.Height = imageHeight;
        notificationSprite.Hidden = true;
        notificationSprite.Lifetime = Widget.LIFETIME.WORLD;

        screenGui.AddChild(notificationSprite, Gui.ALIGN_OVERLAP);

        RecalculateAnchors();
        currentX = hiddenX;
        ApplyCurrentPosition();
        previousSize = screenGui.Size;
    }

    private void Update()
    {
        if (notificationSprite == null || screenGui == null)
            return;

        if (previousSize != screenGui.Size)
        {
            RecalculateAnchors();

            if (state == NotificationState.Hidden)
                currentX = hiddenX;
            else if (state == NotificationState.Visible)
                currentX = visibleX;

            ApplyCurrentPosition();
            previousSize = screenGui.Size;
        }

        float dt = Game.IFps;

        switch (state)
        {
            case NotificationState.Showing:
                UpdateAnimation(dt, visibleX, NotificationState.Visible);
                break;

            case NotificationState.Visible:
                visibleTimer -= dt;
                currentX = visibleX;
                ApplyCurrentPosition();

                if (visibleTimer <= 0.0f)
                    BeginAnimation(hiddenX, NotificationState.Hiding);
                break;

            case NotificationState.Hiding:
                UpdateAnimation(dt, hiddenX, NotificationState.Hidden);
                break;
        }
    }

    public void ShowNotification()
    {
        if (notificationSprite == null)
            return;

        RecalculateAnchors();
        notificationSprite.Hidden = false;
        visibleTimer = showTime;

        if (state == NotificationState.Hidden)
            currentX = hiddenX;

        BeginAnimation(visibleX, NotificationState.Showing);
    }

    public void HideNotification()
    {
        if (notificationSprite == null)
            return;

        RecalculateAnchors();
        BeginAnimation(hiddenX, NotificationState.Hiding);
    }

    private void BeginAnimation(int targetX, NotificationState nextState)
    {
        animationElapsed = 0.0f;
        animationFromX = currentX;
        animationToX = targetX;
        state = nextState;
        ApplyCurrentPosition();
    }

    private void UpdateAnimation(float dt, int finalX, NotificationState finalState)
    {
        float safeAnimationTime = animationTime;
        if (safeAnimationTime <= 0.001f)
            safeAnimationTime = 0.001f;

        animationElapsed += dt;
        float t = animationElapsed / safeAnimationTime;
        if (t > 1.0f)
            t = 1.0f;

        float easedT = EaseInOutCubic(t);
        currentX = animationFromX + (animationToX - animationFromX) * easedT;
        ApplyCurrentPosition();

        if (t >= 1.0f)
        {
            currentX = finalX;
            state = finalState;
            ApplyCurrentPosition();

            if (finalState == NotificationState.Visible)
            {
                visibleTimer = showTime;
            }
            else if (finalState == NotificationState.Hidden)
            {
                notificationSprite.Hidden = true;
            }
        }
    }

    private void RecalculateAnchors()
    {
        if (notificationSprite == null || screenGui == null)
            return;

        visibleX = screenGui.Width - notificationSprite.Width - marginRight;
        targetY = screenGui.Height - notificationSprite.Height - marginBottom;
        hiddenX = screenGui.Width + hiddenOffset;

        if (visibleX < 0)
            visibleX = 0;
        if (targetY < 0)
            targetY = 0;
    }

    private void ApplyCurrentPosition()
    {
        if (notificationSprite == null)
            return;

        notificationSprite.SetPosition((int)currentX, targetY);
    }

    private float EaseInOutCubic(float t)
    {
        if (t < 0.5f)
            return 4.0f * t * t * t;

        float p = -2.0f * t + 2.0f;
        return 1.0f - (p * p * p) / 2.0f;
    }

    private void Shutdown()
    {
        if (notificationSprite != null)
        {
            notificationSprite.DeleteLater();
            notificationSprite = null;
        }

        ui = null;
    }
}
