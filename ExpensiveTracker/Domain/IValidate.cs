using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpensiveTracker.Domain
{
    internal interface IValidate
    {
        /// <summary>
        /// Validate the message; Otherwise throw the validation excepection
        /// </summary>
        /// 
        void Validate();
    }
}
