
const MODELO_BASE = {
    idCliente: 0,
    nombre: "",
    apellido: "",
    email: "",
    telefono: "",
    direccion: "",
    urlFoto: ""
}

function mostrarModal(modelo = MODELO_BASE) {
    $("#txtId").val(modelo.idCliente)
    $("#txtNombre").val(modelo.nombre)
    $("#txtApellido").val(modelo.apellido)
    $("#txtEmail").val(modelo.email)
    $("#txtTelefono").val(modelo.telefono)
    $("#txtDireccion").val(modelo.direccion)
    $("#txtFoto").val("")
    //$("#imgUsuario").attr("src", modelo.urlFoto)
    //console.log("CF7");

    //console.log(modelo.nombre);
    //console.log(modelo.idRol)

    $("#modalData").modal("show")
}

$("#btnNuevo").click(function () {
    mostrarModal();
})