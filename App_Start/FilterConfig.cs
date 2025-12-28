using System.Web;
using System.Web.Mvc;

namespace MvcAuthApp
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());

            // 🔥 ADD THIS LINE
            filters.Add(new AuthorizeAttribute());
        }
    }
}
