namespace CamOnKeyLight.Core
{
    /// <summary>
    /// Height and position math for opening a window at its content height
    /// when the monitor work area is tall enough.
    /// </summary>
    public static class WindowFit
    {
        public const double DefaultMargin = 16;

        /// <summary>
        /// Usable height inside the work area after leaving a margin.
        /// If the margin would consume the whole work area, the full work
        /// area is returned so the window still has a positive height.
        /// </summary>
        public static double AvailableHeight(double workAreaHeight, double margin)
        {
            if (workAreaHeight <= 0)
                return 0;

            double usable = workAreaHeight - Math.Max(0, margin);
            return usable > 0 ? usable : workAreaHeight;
        }

        /// <summary>
        /// Choose a window height that shows the full content when the work
        /// area is tall enough. Otherwise cap the height so the window stays
        /// inside the work area, leaving <paramref name="margin"/> when that
        /// still leaves a usable height.
        /// </summary>
        public static double HeightFor(double contentHeight, double workAreaHeight, double minHeight, double margin)
        {
            double desired = Math.Max(0, contentHeight);
            if (minHeight > 0)
                desired = Math.Max(desired, minHeight);

            if (workAreaHeight <= 0)
                return desired;

            if (desired <= workAreaHeight)
                return desired;

            return Math.Min(desired, AvailableHeight(workAreaHeight, margin));
        }

        /// <summary>
        /// Keep a window origin so the window stays inside the work area.
        /// If the window is taller or wider than the work area, align it to
        /// the work area origin.
        /// </summary>
        public static double ClampOrigin(double origin, double size, double workOrigin, double workSize)
        {
            if (workSize <= 0)
                return origin;

            double maxOrigin = workOrigin + workSize - size;
            if (maxOrigin < workOrigin)
                return workOrigin;

            if (origin < workOrigin)
                return workOrigin;
            if (origin > maxOrigin)
                return maxOrigin;
            return origin;
        }
    }
}
