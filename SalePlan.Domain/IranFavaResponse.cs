using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicantManagement.Domain
{
    public class IranFavaResponse<T>
    {
        public IranFavaResponse()
        {
        }

        public IranFavaResponse(T data, string message = null)
        {
            Succeeded = true;
            Message = message;
            result = data;
        }

        public IranFavaResponse(string message)
        {
            Succeeded = false;
            Message = message;
        }

        public bool Succeeded { get; set; }

        public string Message { get; set; }

        public object error { get; set; }

        public T result { get; set; }
    }
}
