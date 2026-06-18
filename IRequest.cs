using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NChallenger
{
    interface IRequest<T>
    {
        Task<string> Get(string route);
        Task<List<T>> GetAsList(string route);
    }
}