using UnityEngine;

namespace SiTu8X.LivingWorld
{
    /// <summary>
    /// Zero-GC acoustic guitar strumming & rhythmic clapping loop for 2004 university students sitting on collective stairs.
    /// </summary>
    public sealed class StudentGuitarAndClapLoop : MonoBehaviour
    {
        [SerializeField] private Transform guitaristStrumArm;
        [SerializeField] private Transform guitaristHead;
        [SerializeField] private Transform[] clapperLeftArms;
        [SerializeField] private Transform[] clapperRightArms;
        [SerializeField] private Transform[] crtScreenGlows;

        private void Update()
        {
            if (Time.timeScale <= 0.0001f) return;
            float t = Time.time;

            // Acoustic guitar strumming rhythm (~108 BPM)
            if (guitaristStrumArm != null)
            {
                float strum = Mathf.Sin(t * 9.2f) * 18f;
                guitaristStrumArm.localRotation = Quaternion.Euler(-46f + strum, -24f, -12f);
            }
            if (guitaristHead != null)
            {
                guitaristHead.localRotation = Quaternion.Euler(6f + Mathf.Sin(t * 4.6f) * 7f, Mathf.Sin(t * 1.4f) * 8f, 0f);
            }

            // Friends clapping hands together on the beat
            float clap = Mathf.Abs(Mathf.Sin(t * 4.6f));
            float inwardYaw = Mathf.Lerp(26f, 4f, 1f - clap);
            if (clapperLeftArms != null)
            {
                for (int i = 0; i < clapperLeftArms.Length; i++)
                {
                    if (clapperLeftArms[i] != null)
                        clapperLeftArms[i].localRotation = Quaternion.Euler(-48f, inwardYaw, 10f);
                }
            }
            if (clapperRightArms != null)
            {
                for (int i = 0; i < clapperRightArms.Length; i++)
                {
                    if (clapperRightArms[i] != null)
                        clapperRightArms[i].localRotation = Quaternion.Euler(-48f, -inwardYaw, -10f);
                }
            }

            // Subtle CRT monitor refresh flicker in the 2004 AOE/Half-Life net café
            if (crtScreenGlows != null)
            {
                float pulse = 0.96f + 0.04f * Mathf.Sin(t * 17f);
                for (int i = 0; i < crtScreenGlows.Length; i++)
                {
                    if (crtScreenGlows[i] != null)
                        crtScreenGlows[i].localScale = new Vector3(0.38f * pulse, 0.28f * pulse, 0.02f);
                }
            }
        }
    }
}
