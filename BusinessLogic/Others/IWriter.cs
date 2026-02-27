using System.Collections.Generic;
using System.IO;

namespace BusinessLogic
{
    public interface IWriter
    {
        public byte[] Write(List<dynamic> inputData);

    }
}