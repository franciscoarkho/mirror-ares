using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Web;

namespace cbbAres.ws
{
    internal sealed class Configuration : DbMigrationsConfiguration<_Contexto>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }
    }
    public class _Contexto : DbContext
    {
        public _Contexto() : base("ares_connection")
        {

        }
    }
}