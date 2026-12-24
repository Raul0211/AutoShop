
const MODELO_BASE = {
    idCliente: 0,
    nombre: "",
    apellido: "",
    email: "",
    telefono: "",
    direccion: "",
    rfc: "",
    urlFoto: ""
}

function mostrarModal(modelo = MODELO_BASE) {
    $("#txtId").val(modelo.idCliente)
    $("#txtNombre").val(modelo.nombre ?? "")
    $("#txtApellido").val(modelo.apellido ?? "")
    $("#txtEmail").val(modelo.email ?? "")
    $("#txtTelefono").val(modelo.telefono ?? "")
    $("#txtDireccion").val(modelo.direccion ?? "")
    $("#txtRFC").val(modelo.rfc ?? "")
    $("#txtFoto").val("")
    //$("#imgUsuario").attr("src", modelo.urlFoto)

    $("#modalData").modal("show")
}

// Devuelve el valor del input sin espacios, o null si queda vacío (columnas que admiten NULL)
function valorONulo(selector) {
    const valor = $(selector).val().trim()
    return valor === "" ? null : valor
}

$("#btnNuevo").click(function () {
    mostrarModal();
})

// Delegado en document para que funcione en todas las filas de la tabla
$(document).on("click", ".btn-editar", function () {
    const id = $(this).data("id")

    $.get(`/Cliente/Obtener/${id}`, function (data) {
        if (data.success) {
            mostrarModal(data.data)
        } else {
            Swal.fire("Error", data.message, "error")
        }
    })
})

$(document).on("click", ".btn-borrar", function () {
    const id = $(this).data("id")

    Swal.fire({
        title: "¿Está seguro de borrar?",
        text: "Este contenido no se puede recuperar",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#DD6B55",
        confirmButtonText: "Sí, borrar",
        cancelButtonText: "Cancelar"
    }).then((result) => {
        if (!result.isConfirmed) return

        $.ajax({
            type: "DELETE",
            url: `/Cliente/Delete/${id}`,
            headers: {
                "RequestVerificationToken": $("#modalData input[name='__RequestVerificationToken']").val()
            },
            success: function (data) {
                if (data.success) {
                    $(`#row-${id}`).remove()
                    Swal.fire("Eliminado", data.message, "success")
                } else {
                    Swal.fire("Error", data.message, "error")
                }
            },
            error: function () {
                Swal.fire("Error", "No se pudo borrar el cliente", "error")
            }
        })
    })
})

$("#btnGuardar").click(function () {
    const rfc = valorONulo("#txtRFC")

    const modelo = {
        idCliente: parseInt($("#txtId").val()) || 0,
        nombre: $("#txtNombre").val().trim(),
        apellido: $("#txtApellido").val().trim(),
        email: valorONulo("#txtEmail"),
        telefono: valorONulo("#txtTelefono"),
        direccion: valorONulo("#txtDireccion"),
        rfc: rfc ? rfc.toUpperCase() : null
    }

    if (modelo.nombre === "" || modelo.apellido === "") {
        toastr.warning("El nombre y el apellido son obligatorios")
        return
    }

    $.ajax({
        type: "POST",
        url: "/Cliente/Guardar",
        contentType: "application/json",
        data: JSON.stringify(modelo),
        headers: {
            "RequestVerificationToken": $("#modalData input[name='__RequestVerificationToken']").val()
        },
        success: function (data) {
            if (data.success) {
                $("#modalData").modal("hide")
                toastr.success(data.message)
                setTimeout(() => location.reload(), 800)
            } else {
                Swal.fire({ title: "Error", html: data.message, icon: "error" })
            }
        },
        error: function () {
            Swal.fire("Error", "No se pudo guardar el cliente", "error")
        }
    })
})
