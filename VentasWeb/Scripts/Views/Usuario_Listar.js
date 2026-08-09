
var tabladata;
$(document).ready(function () {

    cargarAreas();

    tabladata = $('#tbdata').DataTable({
        "ajax": {
            "url": urls.obtener,
            "type": "GET",
            "datatype": "json"
        },

        "columns": [

            {
                "data": "IdUsuario"
            },

            {
                "data": "Nombres"
            },

            {
                "data": "Clave"
            },

            {
                "data": "Fecha",
            },

            {
                "data": "Area"
            },

            {
                "data": "IdUsuario",
                "render": function (data, type, row, meta) {

                    return "<button class='btn btn-primary btn-sm' type='button' onclick='abrirPopUpForm(" + JSON.stringify(row) + ")'>" +
                        "<i class='fas fa-pen'></i></button>" +

                        "<button class='btn btn-danger btn-sm ml-2' type='button' onclick='eliminar(" + data + ")'>" +
                        "<i class='fa fa-trash'></i></button>";

                },

                "orderable": false,
                "searchable": false,
                "width": "90px"
            }

        ],

        "language": {
            "url": urls.idiomaDataTable
        },

        responsive: true
    });

})

function cargarAreas() {

    $.ajax({
        url: urls.listarArea,
        type: "GET",
        dataType: "json",
        success: function (data) {

            $("#cboArea").empty();

            $("<option>").attr({
                value: 0
            }).text("Seleccione área").appendTo("#cboArea");


            $.each(data.data, function (i, item) {

                $("<option>").attr({
                    value: item.IdArea
                }).text(item.Nombre).appendTo("#cboArea");

            });

        },

        error: function (error) {
            console.log(error);
        }

    });

}
function abrirPopUpForm(json) {
    $("#txtid").val(0);
    if (json != null) {
        $("#txtid").val(json.IdUsuario);
        $("#txtNombres").val(json.Nombres);
        $("#txtClave").val(json.Clave);
        $("#cboArea").val(json.IdArea);
        $("#txtFecha").val(json.Fecha);
        $("#txtClave").prop("disabled", true);
    } else {
        $("#txtNombres").val("");
        $("#txtClave").val("");
        $("#cboArea").val($("#cboArea option:first").val());
        $("#txtFecha").val("");
        $("#txtClave").prop("disabled", false);
    }
    $('#FormModal').modal('show');
}
function Guardar() {
    if ($("#form").valid()) {
        var request = {
            objeto: {
                IdUsuario: $("#txtid").val(),
                Nombres: $("#txtNombres").val(),
                Clave: $("#txtClave").val(),
                IdArea: $("#cboArea").val(),
                Fecha: $("#txtFecha").val()
            }
        };
        jQuery.ajax({
            url: urls.guardar,
            type: "POST",
            data: JSON.stringify(request),
            dataType: "json",
            contentType: "application/json; charset=utf-8",
            success: function (data) {
                if (data.resultado) {
                    tabladata.ajax.reload();
                    $('#FormModal').modal('hide');
                } else {
                    swal("Mensaje", "No se pudo guardar los cambios", "warning");
                }
            },
            error: function (error) {
                console.log(error);
            }
        });
    }
}
function eliminar(id) {
    swal({
        title: "Mensaje",
        text: "¿Desea eliminar el usuario seleccionado?",
        type: "warning",
        showCancelButton: true,
        confirmButtonText: "Si",
        confirmButtonColor: "#DD6B55",
        cancelButtonText: "No",
        closeOnConfirm: true
    }, function () {
        jQuery.ajax({
            url: urls.eliminar + "?id=" + id,
            type: "GET",
            dataType: "json",
            contentType: "application/json; charset=utf-8",
            success: function (data) {
                if (data.resultado) {
                    tabladata.ajax.reload();
                } else {
                    swal("Mensaje", "No se pudo eliminar el usuario", "warning");
                }
            },
            error: function (error) {
                console.log(error);
            }
        });
    });
}