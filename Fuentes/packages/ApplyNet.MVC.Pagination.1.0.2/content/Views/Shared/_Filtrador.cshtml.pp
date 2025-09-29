@model $rootnamespace$.Models.ViewModels.PaginaCabeceraViewModel
<input type="hidden" name="pagina" value="1" />
<div class="row">
    <div class="col-sm-3">
        @if (string.IsNullOrEmpty(Model.etiquetaBotonCrearNuevo) || string.IsNullOrEmpty(Model.urlBotonCrearNuevo))
        {
            <div></div>
        }
        else
        {
            <a href="@Model.urlBotonCrearNuevo" class="btn btn-success">
                <span class="glyphicon glyphicon-plus"></span> @Model.etiquetaBotonCrearNuevo
            </a>
        }
    </div>
    <div class="col-sm-4">
        <form action="@Model.urlCambioEstado" role="form" class="form-horizontal">
            <div class="form-group">
                <label class="control-label col-sm-4">&nbsp;@Model.etiquetaFiltroEstado</label>
                <div class="col-sm-8">
                    @if (Model.Estados.Count > 0)
                    {
                        @Html.DropDownList("estado", new SelectList(Model.Estados, "id", "nombre", Model.estado), new { id = "cbEstado", @class = "form-control" })
                    }
                    else
                    {
                        <input type="hidden" name="estado" id="estado" value="0" />
                    }
                </div>
            </div>
        </form>
    </div>
    <div class="col-sm-5">
        <div class="form-group">
            <div class="col-md-9 col-md-offset-3">
                <form class="form-horizontal" action="@Model.urlBuscador" role="form" id="frmFiltrar">
                    <div class="input-group">
                        @Html.TextBox("texto", null, new { @class = "form-control", @placeholder = Model.etiquetaBuscador, @style = "max-width: 100% !important;width: 100% !important" })
                        <div class="input-group-addon btnBuscadorGeneral">
                            <span class="glyphicon glyphicon-search"></span> Buscar
                        </div>
                    </div>
                </form>
            </div>
        </div>
    </div>
</div>
<script type="text/javascript">
    $(document).ready(function () {
        $("#cbEstado").change(function () {
            $(this).closest('form').submit();
        });
        $(".btnBuscadorGeneral").click(function () {
            $(this).closest('form').submit();
        });
    });
</script>
