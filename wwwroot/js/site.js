$(document).ready(function () {

    // GET all products
    $.getJSON("/api/products", function (data) {
        let rows = "";
        $.each(data, function (i, product) {
            rows += `<tr>
                        <td>${product.name}</td>
                        <td>${product.price}</td>
                        <td>
                            <button class="editBtn" data-id="${product.id}">Edit</button>
                            <button class="deleteBtn" data-id="${product.id}">Delete</button>
                        </td>
                     </tr>`;
        });
        $("#productTable").html(rows);
    });

    // POST new product
    $("#addProductForm").submit(function (e) {
        e.preventDefault();
        const product = {
            name: $("#Name").val(),
            price: $("#Price").val(),
            categoryId: $("#CategoryId").val(),
            description: $("#Description").val()
        };
        $.ajax({
            url: "/api/products",
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify(product),
            success: function () {
                alert("Product added successfully!");
                location.reload();
            },
            error: function () {
                alert("Error adding product.");
            }
        });
    });

    // DELETE product
    $(document).on("click", ".deleteBtn", function () {
        const id = $(this).data("id");
        $.ajax({
            url: `/api/products/${id}`,
            type: "DELETE",
            success: function () {
                alert("Product deleted successfully!");
                location.reload();
            },
            error: function () {
                alert("Error deleting product.");
            }
        });
    });
});
