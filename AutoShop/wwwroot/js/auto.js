function Delete(IdAuto) {
    console.log(IdAuto);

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
                        //document.getElementById(`row-${IdAuto}`).remove();

                        Swal.fire(
                            'Eliminado',
                            'El registro fue eliminado correctamente',
                            'success'
                        );
                    } else {
                        Swal.fire(
                            'Error',
                            'No se pudo eliminar',
                            'error'
                        );
                    }
                }
            });
        }
    });
}