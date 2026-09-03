namespace CMSWeb_Server.Service
{
    /// <summary>
    /// Class definition from https://devfixes.com/question/change-visibility-of-nav-item-in-blazor-menu-based-on-condition-after-index-load
    /// 
    /// </summary>
    public class AppStateService
    {
        private bool isAdmin;
        public event Action OnChange;
        public bool IsAdmin
        {
            get { return isAdmin; }
            set
            {
                if (isAdmin != value)
                {
                    isAdmin = value;
                    NotifyStateChanged();
                }
            }
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
