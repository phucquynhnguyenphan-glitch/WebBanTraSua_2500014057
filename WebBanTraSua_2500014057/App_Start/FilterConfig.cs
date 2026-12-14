using System.Web;
using System.Web.Mvc;

namespace WebBanTraSua_2500014057
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
