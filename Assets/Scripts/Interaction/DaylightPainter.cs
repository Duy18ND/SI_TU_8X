using SiTu8X.Narrative;
using UnityEngine;

namespace SiTu8X.Interaction
{
    /// <summary>
    /// TM8 (STORY_IDEAS E3): paints one moment of the day onto sun, ambient, fog, camera background and street lamps.
    /// The scene as saved is the 15:30 look; every other phase is derived from it, so retuning the scene retunes the day.
    /// </summary>
    public sealed class DaylightPainter
    {
        private struct Look
        {
            public Color Sun;
            public float SunIntensity;
            public float SunPitch;
            public Color Sky;
            public Color Equator;
            public Color Ground;
            public Color Flat;
            public float AmbientIntensity;
            public Color Air;

            public static Look Lerp(in Look a, in Look b, float t)
            {
                return new Look
                {
                    Sun = Color.Lerp(a.Sun, b.Sun, t),
                    SunIntensity = Mathf.Lerp(a.SunIntensity, b.SunIntensity, t),
                    SunPitch = Mathf.Lerp(a.SunPitch, b.SunPitch, t),
                    Sky = Color.Lerp(a.Sky, b.Sky, t),
                    Equator = Color.Lerp(a.Equator, b.Equator, t),
                    Ground = Color.Lerp(a.Ground, b.Ground, t),
                    Flat = Color.Lerp(a.Flat, b.Flat, t),
                    AmbientIntensity = Mathf.Lerp(a.AmbientIntensity, b.AmbientIntensity, t),
                    Air = Color.Lerp(a.Air, b.Air, t)
                };
            }
        }

        private readonly Light _sun;
        private readonly Quaternion _sunDayRotation;
        private readonly Vector3 _sunDayAngles;
        private readonly GameObject _lampRoot;
        private readonly Light[] _lamps;
        private readonly Camera _camera;
        private readonly Color _fogDayColor;
        private readonly Color _cameraDayColor;

        private readonly Look _day;
        private readonly Look _golden;
        private readonly Look _dusk;
        private readonly Look _night;
        private readonly Look _dawn;

        public DaylightPainter(Light sun, GameObject lampRoot, Camera camera)
        {
            _sun = sun;
            _lampRoot = lampRoot;
            _lamps = lampRoot != null ? lampRoot.GetComponentsInChildren<Light>(true) : new Light[0];
            _camera = camera;
            _fogDayColor = RenderSettings.fogColor;
            _cameraDayColor = camera != null ? camera.backgroundColor : _fogDayColor;
            if (sun != null)
            {
                _sunDayRotation = sun.transform.localRotation;
                _sunDayAngles = _sunDayRotation.eulerAngles;
            }

            _day = new Look
            {
                Sun = sun != null ? sun.color : Color.white,
                SunIntensity = sun != null ? sun.intensity : 0f,
                SunPitch = _sunDayAngles.x,
                Sky = RenderSettings.ambientSkyColor,
                Equator = RenderSettings.ambientEquatorColor,
                Ground = RenderSettings.ambientGroundColor,
                Flat = RenderSettings.ambientLight,
                AmbientIntensity = RenderSettings.ambientIntensity,
                Air = _fogDayColor
            };

            _golden = Tinted(new Color(0.90f, 0.74f, 0.62f), 0.95f);
            _golden.Sun = new Color(1f, 0.66f, 0.34f);
            _golden.SunIntensity = _day.SunIntensity * 0.92f;
            _golden.SunPitch = Mathf.Min(_day.SunPitch, 24f);
            _golden.Air = new Color(0.93f, 0.70f, 0.46f);

            _dusk = new Look
            {
                Sun = new Color(0.86f, 0.46f, 0.38f),
                SunIntensity = 0.12f,
                SunPitch = 10f,
                Sky = new Color(0.30f, 0.27f, 0.40f),
                Equator = new Color(0.36f, 0.26f, 0.28f),
                Ground = new Color(0.16f, 0.13f, 0.15f),
                Flat = new Color(0.28f, 0.24f, 0.32f),
                AmbientIntensity = 0.6f,
                Air = new Color(0.42f, 0.30f, 0.36f)
            };

            _night = new Look
            {
                Sun = new Color(0.32f, 0.40f, 0.68f),
                SunIntensity = 0.3f,
                SunPitch = _day.SunPitch,
                Sky = new Color(0.17f, 0.21f, 0.36f),
                Equator = new Color(0.20f, 0.20f, 0.29f),
                Ground = new Color(0.12f, 0.11f, 0.15f),
                Flat = new Color(0.18f, 0.20f, 0.31f),
                AmbientIntensity = 0.35f,
                Air = new Color(0.08f, 0.10f, 0.17f)
            };

            _dawn = Tinted(new Color(0.58f, 0.56f, 0.64f), 0.7f);
            _dawn.Sun = new Color(1f, 0.74f, 0.58f);
            _dawn.SunIntensity = _day.SunIntensity * 0.35f;
            _dawn.SunPitch = 14f;
            _dawn.Air = new Color(0.66f, 0.58f, 0.56f);
        }

        public void Paint(float minute)
        {
            DaylightBlend blend = DaylightCurve.Evaluate(minute);
            Look from = GetLook(blend.From);
            Look to = GetLook(blend.To);
            Look look = Look.Lerp(from, to, blend.T);
            look.SunPitch = DaylightCurve.SunPitch(blend, from.SunPitch, to.SunPitch);
            look.SunIntensity = DaylightCurve.SunIntensity(blend, from.SunIntensity, to.SunIntensity);
            Apply(look);

            bool anyLampOn = false;
            for (int i = 0; i < _lamps.Length; i++)
            {
                if (_lamps[i] == null) continue;
                bool on = DaylightCurve.IsLampOn(i, _lamps.Length, minute);
                _lamps[i].enabled = on;
                anyLampOn |= on;
            }
            if (_lampRoot != null) _lampRoot.SetActive(anyLampOn);
        }

        /// <summary>Puts back exactly what the scene was saved with.</summary>
        public void RestoreScene()
        {
            Apply(_day);
            if (_sun != null) _sun.transform.localRotation = _sunDayRotation;
            if (_camera != null) _camera.backgroundColor = _cameraDayColor;
            for (int i = 0; i < _lamps.Length; i++)
            {
                if (_lamps[i] != null) _lamps[i].enabled = true;
            }
            if (_lampRoot != null) _lampRoot.SetActive(false);
        }

        private Look Tinted(Color tint, float ambientScale)
        {
            Look look = _day;
            look.Sky = _day.Sky * tint;
            look.Equator = _day.Equator * tint;
            look.Ground = _day.Ground * tint;
            look.Flat = _day.Flat * tint;
            look.AmbientIntensity = _day.AmbientIntensity * ambientScale;
            return look;
        }

        private Look GetLook(DaylightPhase phase)
        {
            switch (phase)
            {
                case DaylightPhase.Dawn: return _dawn;
                case DaylightPhase.Golden: return _golden;
                case DaylightPhase.Dusk: return _dusk;
                case DaylightPhase.Night: return _night;
                default: return _day;
            }
        }

        private void Apply(in Look look)
        {
            if (_sun != null)
            {
                _sun.color = look.Sun;
                _sun.intensity = look.SunIntensity;
                _sun.transform.localRotation = Quaternion.Euler(look.SunPitch, _sunDayAngles.y, _sunDayAngles.z);
            }
            RenderSettings.ambientLight = look.Flat;
            RenderSettings.ambientSkyColor = look.Sky;
            RenderSettings.ambientEquatorColor = look.Equator;
            RenderSettings.ambientGroundColor = look.Ground;
            RenderSettings.ambientIntensity = look.AmbientIntensity;
            RenderSettings.fogColor = look.Air;
            if (_camera != null) _camera.backgroundColor = look.Air;
        }
    }
}
