using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpensiveTracker.Domain
{
    internal abstract class Transcation: IEntity, IValidate
    {
        public Guid Id { get; private set; } = Guid.NewGuid();

        public DateTime Date { get; private set; }

        private string _description = string.Empty;
        public string Description { 
            get { 
                return _description; 
            } 
            set { 
                _description = (value??string.Empty).Trim(); 
            } 
        }

        /// <summary>
        /// Always store a positive amount; sign is applied by SignedAmount in derived type
        /// </summary>
        public decimal Amount {  get; private set; }

        public Guid CategoryId { get; private set; }

        public virtual string Kind => "Transcation";

        public abstract decimal Signedamount {  get; }


    }
}
