using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferralApp117
{
    public static class CompanyCache
    {
        private static readonly Dictionary<int, Company> _cache = new();

        public static void SetCompanyDetails(int companyId, Company company)
        {
            _cache[companyId] = company;
        }

        public static Company GetCompanyDetails(int companyId)
        {
            return _cache.TryGetValue(companyId, out var company) ? company : null;
        }

        public static void Clear()
        {
            _cache.Clear();
        }
    }
}
