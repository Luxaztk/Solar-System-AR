using System;
using System.Collections.Generic;
using SolarSystemAR.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SolarSystemAR.UI
{
    public sealed class DiscoveryProgressController : MonoBehaviour
    {
        [SerializeField] private Slider progressSlider;
        [SerializeField] private Text progressText;
        [SerializeField, Min(1)] private int totalBodies = 9;
        private readonly HashSet<string> discoveredIds = new();

        public event Action<PlanetData> BodyDiscovered;

        public bool IsDiscovered(PlanetData data) => data != null && discoveredIds.Contains(data.Id);

        public void MarkDiscovered(PlanetData data)
        {
            if (data != null && discoveredIds.Add(data.Id))
            {
                Refresh();
                BodyDiscovered?.Invoke(data);
            }
        }

        private void Start()
        {
            Refresh();
        }

        private void Refresh()
        {
            Display(discoveredIds.Count);
        }

        private void Display(int count)
        {
            progressSlider.value = Mathf.Clamp01((float)count / totalBodies);
            progressText.text = count >= totalBodies
                ? $"Đã khám phá đủ {totalBodies}/{totalBodies}!"
                : $"Đã khám phá {count}/{totalBodies}";
        }

#if UNITY_EDITOR
        public void Configure(Slider slider, Text label, int count)
        {
            progressSlider = slider;
            progressText = label;
            totalBodies = count;
        }

        public void PreviewCount(int count)
        {
            Display(count);
        }
#endif
    }
}
