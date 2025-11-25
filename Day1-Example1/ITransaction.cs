using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P7_FY_2025_ALL_CSHARP_EXAMPLES
{
    public interface ITransaction
    {
        int FromAccount { get; }
        int ToAccount { get; }
        void WithDraw();
        void Deposit();
        void FundTransfer();
    }
}