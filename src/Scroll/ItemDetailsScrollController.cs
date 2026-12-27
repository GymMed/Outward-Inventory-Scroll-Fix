using UnityEngine;
using UnityEngine.UI;

namespace OutwardInventoryScrollFix.Scroll
{
    /// <summary>
    /// Paginator-style scrolling for ItemDetailsDisplay:
    /// each activation moves by about one viewport height (normalized page step), animated smoothly
    /// via vanilla's m_targetScrollPos/m_movingScrollview flow.
    /// </summary>
    internal static class ItemDetailsScrollController
    {
        /// <summary>
        /// Attempts to page-scroll the ItemDetailsDisplay content by one viewport height.
        /// Direction mapping: Up increases verticalNormalizedPosition target (shows higher content),
        /// Down decreases it (shows lower content). Animated by vanilla (m_targetScrollPos/m_movingScrollview).
        /// </summary>
        public static bool TryPageScroll(ItemDetailsDisplay display, ScrollDirection direction)
        {
            if (display == null)
                return false;

            // Do not interrupt an in-progress animated scroll.
            if (display.m_movingScrollview)
                return false;

            ScrollRect scrollRect = display.m_contentScrollView;
            if (scrollRect == null)
                return false;

            RectTransform viewport = scrollRect.viewport;
            RectTransform content = scrollRect.content;
            if (viewport == null || content == null)
                return false;

            float viewportHeight = ResolveViewportHeight(display, viewport);
            float contentHeight = content.rect.height;

            if (viewportHeight <= 0f || contentHeight <= 0f)
                return false;

            // No scroll range / nothing to page.
            if (contentHeight <= viewportHeight)
                return false;

            // Keep cached viewport size in sync when we have a valid live measurement.
            if (viewport != null && viewport.rect.height > 0f)
                display.m_viewPortSize = viewportHeight;

            float step01 = Mathf.Clamp01(viewportHeight / contentHeight);
            if (step01 <= 0f)
                return false;

            float current = scrollRect.verticalNormalizedPosition;
            float target = direction == ScrollDirection.Up
                ? current + step01
                : current - step01;

            target = Mathf.Clamp01(target);

            if (Mathf.Approximately(target, current))
                return false;

            // Drive vanilla animated scroll (smooth) to the paginator target.
            display.m_targetScrollPos = target;
            display.m_movingScrollview = true;

            if (display.m_btnScrollUp != null)
                display.m_btnScrollUp.interactable = false;
            if (display.m_btnScrollDown != null)
                display.m_btnScrollDown.interactable = false;

            return true;
        }

        // Backwards-compatible name used by existing patches; now performs paginator (page) scrolling.
        public static bool TryScroll(ItemDetailsDisplay display, ScrollDirection direction)
        {
            return TryPageScroll(display, direction);
        }

        public static void TryFixViewportSize(ItemDetailsDisplay display)
        {
            if (display == null || display.m_contentScrollView == null)
                return;

            if (display.m_viewPortSize > 0f)
                return;

            RectTransform viewport = display.m_contentScrollView.viewport;
            float height = ResolveViewportHeight(display, viewport);
            if (height > 0f)
                display.m_viewPortSize = height;
        }

        public static float ResolveViewportHeight(ItemDetailsDisplay display, RectTransform viewport)
        {
            // Prefer live viewport rect (handles hidden-at-init / layout changes), fall back to cached value.
            if (viewport != null)
            {
                float height = viewport.rect.height;
                if (height > 0f)
                    return height;

                // Layout may not have produced a rect yet; fall back to the RectTransform size.
                height = viewport.sizeDelta.y;
                if (height > 0f)
                    return height;
            }

            return display != null && display.m_viewPortSize > 0f ? display.m_viewPortSize : 0f;
        }
    }
}
