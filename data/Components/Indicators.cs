using System;
using System.Threading.Tasks;
using Unigine;

public static class Indicators
{
    public static Unigine.Node mainObject = null;
    public static Unigine.Node pastObject = null;
    public static bool transform = false;
    public static bool initTransform = false;

    public static bool drawOnDesk = false;
    public static bool stopDrawOnDesk = false;
    public static bool switchTool = false;
    public static bool resetDesk = false;
    public static bool reserDeskByClient = false;

    public static void SetTransform(bool value)
    {
        transform = value;
    }

    public static bool GetTransform()
    {
        return transform;
    }
}