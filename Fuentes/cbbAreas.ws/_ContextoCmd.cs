using System.Data.Entity;

namespace cbbAres.ws
{
    public class _ContextoCmd : DbContext
    {
        public _ContextoCmd() : base("cmd_connection")
        {
        }
        public void Semilla()
        {
        }
    }
}