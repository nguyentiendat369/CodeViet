using System.Web.Mvc;
using CodeViet.Services;

namespace CodeViet.Controllers
{
    public class SearchController : BaseController
    {
        // Queries quote code such as List<int>, which request validation rejects; the view encodes the query.
        [ValidateInput(false)]
        public ActionResult Index(string q)
        {
            return View(new SearchService(Db).Find(q));
        }
    }
}
