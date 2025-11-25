using C_Sharp_Practice_Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P7_FY_2025_ALL_CSHARP_EXAMPLES
{
    public interface IROI
    {
        //string TypeOfAccount { get; }
        //string AcocuntNumber { get; }
        void GetRateOfInterset();
        Enum_AccountType Enum_AccountType { get; }
    }
}
