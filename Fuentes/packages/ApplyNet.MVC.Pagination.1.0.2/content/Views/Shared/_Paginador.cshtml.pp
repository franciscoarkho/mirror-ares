@model $rootnamespace$.Models.ViewModels.PaginaCabeceraViewModel
@{
    string referenciaInicial = string.Format("javascript:{0}(1)", Model.funcionPaginadora);
    string referenciaFinal = string.Format("javascript:{0}({1})", Model.funcionPaginadora, Model.paginas);
}
<div class="row">
    <div class="col-sm-12 text-right">
        <ul class="pagination pagination-sm" style="margin-top:0; margin-bottom:-5px">
            <li><a href="@referenciaInicial">&laquo;</a></li>
            @foreach (var pag in Model.paginasMostradas)
            {
                string activo = string.Empty;
                if (pag.Key == Model.pagina)
                {
                    activo = "class=\"active\"";
                }
                string referencia = string.Format("javascript:{0}({1})", Model.funcionPaginadora, pag.Key);
                <li @Html.Raw(activo)><a href="@referencia">@pag.Value</a></li>
            }
            <li>
                <a href="@referenciaFinal">&raquo;</a>
                <input type="hidden" id="hidPaginaActual" value="@Model.pagina" />
            </li>
        </ul>
    </div>
</div>
