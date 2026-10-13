using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Solar
{
    public class HUDSystem : UIPanels<HUDSystem>
    {
        private static bool isLock = false;

        public static bool TapToHideLocked;
        //public DialogUI dialogUI;

        private readonly List<Type> _excludeIndexes = new List<Type>();

        private void Start()
        {
            UpdateTimeExt.SpeedUp(1.2f);
            SceneLoader.AddHandle(this);
            isLock = false;
            TapToHideLocked = false;
        }

        private void OnDestroy()
        {
            SceneLoader.RemoveHandle(this);
        }

        public static bool IsLock
        {
            get => isLock;
            set => isLock = value;
        }

        public override void UpdateActiveScroll()
        {
            if (isLock)
                return;

            ScrollingLocked = false == CheckScrollCamera();
            SwipeLocked = ScrollingLocked;
        }

        public void GetActivePanel<T>(List<T> lstPanel) where T : Panel
        {
            lstPanel.Clear();
            foreach (var p in panels)
            {
                if (p is T t)
                    lstPanel.Add(t);
            }
        }


        public void HideAllPanelExclude<T>() where T : Panel
        {
            _excludeIndexes.Clear();

            for (int i = 0; i < panels.Count; i++)
            {
                if (panels[i] is T)
                    continue;

                _excludeIndexes.Add(panels[i].GetType());
            }

            foreach (var p in _excludeIndexes)
            {
                Hide(p);
            }

        }

        public void ShowOrHide<T>(bool showed, out T panel) where T : Panel
        {
            if (showed)
            {
                panel = Show<T>();
                return;
            }

            panel = GetActivePanel<T>();

            Hide<T>();
        }

        /// <summary>
        /// Find Active Panel
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public IEnumerator<T> FindPanel<T>() where T : Panel
        {
            var panel = GetActivePanel<T>();

            while (!panel)
            {
                yield return null;
                panel = GetActivePanel<T>();
            }

            yield return panel;
        }


        public bool ScrollingLocked { get; set; }
        public bool ZoomingLocked { get; set; }
        public bool SwipeLocked { get; set; }
        public bool TouchLocked { get; set; }

        // public void OnBeforeLoadScene()
        // {
        // 	foreach (var panel in panels)
        // 	{
        // 		Destroy(panel.gameObject);
        // 	}
        // 	
        // 	panels.Clear();
        // 	
        // 	foreach (var panel in _cachedPanels)
        // 	{
        // 		Destroy(panel.gameObject);
        // 	}
        // 	
        // 	_cachedPanels.Clear();
        // }

        /// <summary>
        /// Block By panel
        /// </summary>
        /// <returns></returns>
        public bool BlockByPanel()
        {
            foreach (var panel in panels)
                if (panel.gameObject.activeSelf && panel.blockTouched)
                {
                    // Logs.Info($"Block By popup: {panel.name}");
                    return true;
                }

            return false;
        }

        //public void SetHandFxFreeTutOn(RectTransform target)
        //{
        //	handFxFreeTut.gameObject.SetActive(true);
        //	handFxFreeTut.transform.parent = target.parent;
        //          handFxFreeTut.transform.position = target.position;
        //          handFxFreeTut.transform.SetAsLastSibling();
        //      }

        //public void SetHandFxFreeTutOff()
        //{
        //          handFxFreeTut.gameObject.SetActive(false);
        //          handFxFreeTut.transform.parent = this.transform;
        //          handFxFreeTut.transform.SetAsLastSibling();
        //      }
    }
}