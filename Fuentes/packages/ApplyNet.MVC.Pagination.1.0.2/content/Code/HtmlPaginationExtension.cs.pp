using System;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Web;

namespace $rootnamespace$.Code
{
    public static class HtmlPaginationExtension
    {
        #region Botón ordenar
        /// <summary>
        /// Crea un enlace de encabezado para ordenar el listado
        /// </summary>
        /// <param name="helpers"></param>
        /// <param name="etiqueta">Texto a mostrar en el botón</param>
        /// <param name="propiedad">Nombre de la propiedad a ordenar</param>
        /// <param name="propiedadActual">Nombre de la propiedad sobre la cual esta ordenado actualmente</param>
        /// <param name="ascendente">Indicador si el orden se encuentra ascendente</param>
        /// <returns></returns>
        public static HtmlString BotonOrdenar(this System.Web.Mvc.HtmlHelper helpers, string etiqueta, string propiedad, $rootnamespace$.Models.ViewModels.PaginaCabeceraViewModel cabecera)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<button type=\"button\" class=\"btnOrdenar\" data-id=\"" + propiedad + "\">" + etiqueta);
            if (propiedad.Equals(cabecera.propiedadOrden, StringComparison.InvariantCultureIgnoreCase))
            {
                if (cabecera.propiedadOrdenAscendente)
                {
                    sb.Append("<span><span class=\"caret\"></span></span>");
                }
                else
                {
                    sb.Append("<span class=\"dropup\"><span class=\"caret\"></span></span>");
                }
            }
            sb.Append("</button>");
            return new HtmlString(sb.ToString());
        }
        #endregion

        #region OrderBy
        public static IQueryable<TEntity> OrderBy<TEntity>(this IQueryable<TEntity> source, string orderByValues) where TEntity : class
        {
            IQueryable<TEntity> returnValue = null;

            string orderPair = orderByValues.Trim().Split(',')[0];
            string command = orderPair.ToUpper().Contains("DESC") ? "OrderByDescending" : "OrderBy";

            var type = typeof(TEntity);
            var parameter = Expression.Parameter(type, "p");

            string propertyName = (orderPair.Split(' ')[0]).Trim();

            if (propertyName == "ASC" || propertyName == "DESC")
                return source;

            System.Reflection.PropertyInfo property;
            MemberExpression propertyAccess;

            if (propertyName.Contains('.'))
            {
                // support to be sorted on child fields. 
                String[] childProperties = propertyName.Split('.');
                property = typeof(TEntity).GetProperty(childProperties[0]);
                propertyAccess = Expression.MakeMemberAccess(parameter, property);

                for (int i = 1; i < childProperties.Length; i++)
                {
                    Type t = property.PropertyType;
                    if (!t.IsGenericType)
                    {
                        property = t.GetProperty(childProperties[i]);
                    }
                    else
                    {
                        property = t.GetGenericArguments().First().GetProperty(childProperties[i]);
                    }

                    propertyAccess = Expression.MakeMemberAccess(propertyAccess, property);
                }
            }
            else
            {
                property = type.GetProperty(propertyName);
                propertyAccess = Expression.MakeMemberAccess(parameter, property);
            }

            var orderByExpression = Expression.Lambda(propertyAccess, parameter);

            var resultExpression = Expression.Call(typeof(Queryable), command, new Type[] { type, property.PropertyType },

            source.Expression, Expression.Quote(orderByExpression));

            returnValue = source.Provider.CreateQuery<TEntity>(resultExpression);

            if (orderByValues.Trim().Split(',').Count() > 1)
            {
                // remove first item
                string newSearchForWords = orderByValues.ToString().Remove(0, orderByValues.ToString().IndexOf(',') + 1);
                return source.OrderBy(newSearchForWords);
            }

            return returnValue;
        }
        #endregion

        #region Script para paginas, orden, buscar, etc.
        public static HtmlString PaginationScripts(this System.Web.Mvc.HtmlHelper helpers, $rootnamespace$.Models.ViewModels.PaginaCabeceraViewModel header)
        {
            string javascriptFunction = "<script type=\"text/javascript\">$(document).ready(function () {AsociarEventosPagina();});function AsociarEventosPagina() {$('.btnOrdenar').click(function () { Ordenar($(this)); })}function ShowPagina(p) {$.ajax({url: '{0}',data: { pagina: p },method: 'get',dataType: 'html',success: function (listado) {$('#listado').html(listado);AsociarEventosPagina();}});}function Ordenar(btn) {var prop = btn.attr('data-id');$.ajax({url: '{1}',data: { propiedad: prop },method: 'get',dataType: 'html',success: function (listado) {$('#listado').html(listado);AsociarEventosPagina();}});}</script>";
            return new HtmlString(javascriptFunction.Replace("{0}", header.urlPagina).Replace("{1}", header.urlOrdenar));
        }
        #endregion
    }
}