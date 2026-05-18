using System;
using System.Collections.Generic;
using System.Text;

namespace ProductApp.Exceptions
{
    public class ProductNotFoundException : Exception
    {
        public ProductNotFoundException(string message) : base(message)
        {

        }
    }
}
