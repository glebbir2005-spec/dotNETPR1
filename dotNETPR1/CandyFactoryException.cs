using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dotNETPR1
{
    internal class CandyFactoryException : Exception
    {
        public CandyFactoryException(string message, Logger logger) : base(message)
        {
            logger?.Log("Внештатная ситуация", message);
        }

        public CandyFactoryException(string message, Exception innerException, Logger logger) : base(message, innerException)
        {
            logger?.Log("Внештатная ситуация", $"{message}: {innerException.Message}");
        }
    }
}
