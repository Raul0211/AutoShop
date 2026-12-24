function Delete(IdAuto) {
    Swal.fire({
        title: '¿Está seguro de borrar?',
        text: 'Este contenido no se puede recuperar',
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#DD6B55',
        confirmButtonText: 'Sí, borrar',
        cancelButtonText: 'Cancelar'
    }).then((result) => {

        if (result.isConfirmed) {
            $.ajax({
                type: 'DELETE',
                url: `/Auto/Delete/${IdAuto}`,
                success: function (data) {
                    if (data.success) {
                        // Quitar la fila de la tabla sin recargar la página
                        $(`#row-${IdAuto}`).remove();

                        Swal.fire('Eliminado', data.message, 'success');
                    } else {
                        Swal.fire('Error', data.message, 'error');
                    }
                },
                error: function () {
                    Swal.fire('Error', 'No se pudo borrar el automóvil', 'error');
                }
            });
        }
    });
}
