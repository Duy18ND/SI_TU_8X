using System.IO;
using System.Runtime.CompilerServices;

namespace UnityEngine
{
    public static class Application
    {
        public static readonly string dataPath = Path.GetFullPath(Path.Combine(Here(), "..", "..", "Assets"));
        public static readonly string streamingAssetsPath = Path.Combine(dataPath, "StreamingAssets");

        private static string Here([CallerFilePath] string file = "") => Path.GetDirectoryName(file);
    }

    public static class Debug
    {
        public static void Log(object o) { }
        public static void LogWarning(object o) { }
        public static void LogError(object o) { }
    }

    public static class Mathf
    {
        public static int Clamp(int v, int a, int b) => v < a ? a : v > b ? b : v;
        public static float Abs(float v) => System.Math.Abs(v);
        public static int Min(int a, int b) => System.Math.Min(a, b);
        public static int Max(int a, int b) => System.Math.Max(a, b);
    }
}
