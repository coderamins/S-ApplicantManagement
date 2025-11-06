using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;

namespace ApplicantManagement.Domain.Helper
{
    public static class PrincipalExtension
    {
        public static ClaimsIdentity Identity(this IPrincipal user)
        {
            return (ClaimsIdentity)user.Identity;
        }

        public static int UserId(this IPrincipal user)
        {
            return Convert.ToInt32(user.Identity().Claims.First(c => c.Type == ClaimTypes.Sid).Value);
        }

        public static string UserName(this IPrincipal user)
        {
            return user.Identity().Claims.First(c => c.Type == ClaimTypes.UserData).Value;
        }

        public static string FullName(this IPrincipal user)
        {
            return user.Identity().Claims.First(c => c.Type == ClaimTypes.Name).Value;
        }

        public static List<string> Roles(this IPrincipal user)
        {
            return user.Identity().Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value).ToList();
        }

        public static string CompanyNames(this IPrincipal user)
        {
            var claim = user.Identity().Claims.FirstOrDefault(c => c.Type == "CompanyNames");
            return (claim == null) ? null : claim.Value;
        }

        public static string LeasingCompanyNames(this IPrincipal user)
        {
            var claim = user.Identity().Claims.FirstOrDefault(c => c.Type == "LeasingCompanyNames");
            return (claim == null) ? null : claim.Value;
        }

        //public static int DataBases(this IPrincipal user)
        //{
        //    return Convert.ToInt32(user.Identity().Claims.First(c => c.Type == ClaimTypes.PostalCode).Value);
        //}

    }
}
