using System;

namespace SiTu8X.Narrative
{
    /// <summary>
    /// T32: which graphics chips get the light mode (render scale 0.8, 2 shadow cascades, 60 fps cap).
    /// Integrated chips share system memory, so their reported video memory says little: go by the name first.
    /// </summary>
    public static class GpuRules
    {
        public const int SmallVideoMemoryMb = 2048;

        public static bool IsIntegrated(string deviceName, int videoMemoryMb)
        {
            string name = deviceName ?? string.Empty;
            if (name.Length == 0) return true; // unknown chip: the light mode is the safe guess

            if (Has(name, "Intel")) return !Has(name, "Arc");
            if (IsAmdApu(name)) return true;
            return videoMemoryMb > 0 && videoMemoryMb < SmallVideoMemoryMb;
        }

        /// <summary>
        /// Ryzen APUs end in "Graphics": "AMD Radeon(TM) Graphics", "AMD Radeon(TM) RX Vega 10 Graphics",
        /// "AMD Radeon 780M Graphics". Discrete cards do not: "AMD Radeon RX 6600", "Radeon RX Vega 56".
        /// </summary>
        private static bool IsAmdApu(string name)
        {
            if (!Has(name, "Radeon") && !Has(name, "AMD")) return false;
            return Has(name, "Graphics") || (Has(name, "Vega") && !Has(name, " RX "));
        }

        private static bool Has(string text, string part) => text.IndexOf(part, StringComparison.OrdinalIgnoreCase) >= 0;
    }
}
