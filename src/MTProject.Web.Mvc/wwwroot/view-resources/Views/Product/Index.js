$(function () {
    var _productService = abp.services.app.product;

    // Load danh sách sản phẩm
    function loadProducts() {
        _productService.getAll({}).done(function (res) {
            var rows = '';
            res.result.items.forEach(p => {
                rows += `<tr>
                    <td>${p.id}</td>
                    <td>${p.name}</td>
                    <td>${p.price}</td>
                    <td>${p.quantity}</td>
                    <td>
                        <button class="btn btn-sm btn-info edit-btn" data-id="${p.id}" data-name="${p.name}" data-price="${p.price}" data-quantity="${p.quantity}">Sửa</button>
                        <button class="btn btn-sm btn-danger delete-btn" data-id="${p.id}">Xóa</button>
                    </td>
                </tr>`;
            });
            $('#ProductTable tbody').html(rows);
        });
    }

    // Thêm sản phẩm
    $('#btnAdd').click(function () {
        abp.services.app.product.create({
            name: "Sản phẩm mới " + Math.floor(Math.random() * 100),
            price: 100000,
            quantity: 1
        }).done(function () {
            abp.notify.info("Thêm sản phẩm thành công");
            loadProducts();
        });
    });

    // Mở modal Edit
    $(document).on('click', '.edit-btn', function () {
        $('#editId').val($(this).data('id'));
        $('#editName').val($(this).data('name'));
        $('#editPrice').val($(this).data('price'));
        $('#editQuantity').val($(this).data('quantity'));
        $('#editProductModal').modal('show');
    });

    // Lưu chỉnh sửa
    $('#btnSaveEdit').click(function () {
        var id = $('#editId').val();
        var updatedProduct = {
            id: id,
            name: $('#editName').val(),
            price: parseFloat($('#editPrice').val()),
            quantity: parseInt($('#editQuantity').val())
        };

        _productService.update(updatedProduct).done(function () {
            abp.notify.success("Cập nhật sản phẩm thành công");
            $('#editProductModal').modal('hide');
            loadProducts();
        });
    });

    // Xóa sản phẩm
    $(document).on('click', '.delete-btn', function () {
        var id = $(this).data('id');
        abp.message.confirm("Bạn có chắc muốn xóa sản phẩm này?", function (isConfirmed) {
            if (isConfirmed) {
                _productService.delete({ id: id }).done(function () {
                    abp.notify.info("Đã xóa sản phẩm");
                    loadProducts();
                });
            }
        });
    });

    // Tải dữ liệu khi trang load
    loadProducts();
});
