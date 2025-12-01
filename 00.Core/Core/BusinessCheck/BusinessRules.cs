using Core.Result.Abstract;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.BusinessCheck
{
    public static class BusinessRules
    {
        public static IResult Check(params IResult[] results)
        {
            foreach (var result in results)
            {
                if (!result.Success)
                {
                    return result;
                }
            }
            return null;
        }
    }
}
