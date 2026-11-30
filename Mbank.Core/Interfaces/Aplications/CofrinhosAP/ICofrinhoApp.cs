using System;
using System.Collections.Generic;
using System.Text;

namespace Mbank.Core.Interfaces.Aplications.CofrinhosAP
{
    public interface ICofrinhoApp
    {
        public Task<bool> ExcluirCofrinho(Guid id);
    }
}
