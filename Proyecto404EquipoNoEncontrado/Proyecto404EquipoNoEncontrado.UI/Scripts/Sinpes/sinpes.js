$(document).ready(function () {

    $("#TelefonoDestinatario").blur(function () {

        var telefono = $(this).val();

        $.get('/Sinpes/ObtenerPorTelefono', { telefono: telefono })
            .done(function (data) {

                if (data && data.nombre) {
                    $("#NombreDestinatario").val(data.nombre);
                } else {
                    $("#NombreDestinatario").val("");
                }

            })
            .fail(function () {
                $("#NombreDestinatario").val("");
            });

    });

    $(document).ready(function () {
        console.log("JS cargado ✅");
    });

});