using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpensiveTracker.Domain
{
    internal class Category: IEntity, IValidate
    {

        // Data Members
        public Guid Id { get; private set; } = Guid.NewGuid();
        private string _name;
        public string Name { 
            get { return _name; } 

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Value should be null or whitspace");
                _name = value.Trim();
            }
        }
        public CategoryType Type { get; private set; }

        // Constructor
        public Category(string name, CategoryType type)
        {
            _name = name;
            Type = type;
            Validate();
        }

        // Methods
        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                throw new ArgumentException("Category name is required");
            }
        }

        public void Rename(string newName)
        {
            _name = newName;
            Validate();
        }

        public override string ToString() => $"{Name} ({Type})"; 


    }
}
