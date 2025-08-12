$(document).ready(function () {
    try {
        $('#tbl-checklist').DataTable({
            "columnDefs": [
                //hide the second & fourth column
                { 'visible': false, 'targets': [6, 7, 8] },
                { "width": "1%", "targets": [0, 9, 10, 11] },
                { "width": "10%", "targets": [3] },
                { "width": "30%", "targets": [1] }
            ],
            "paging": false,
            "language": {
                "search": "Tìm kiếm: ",
                "lengthMenu": "  _MENU_ bản ghi",
                "paginate": {
                    "previous": "Prev",
                    "next": "Next",
                    "last": "Last",
                    "first": "First"
                },
                "emptyTable": "Không có dữ liệu trong bảng",
                "info": "Bản ghi _START_ tới _END_ của _TOTAL_ bản ghi",
                "infoEmpty": "Không tìm thấy bản ghi nào",
                "infoFiltered": "(được lọc từ _MAX_ bản ghi)",
                "lengthMenu": "Hiển thị _MENU_ bản ghi",
                "zeroRecords": "Không có bản ghi nào được tìm thấy"
            }
        });

    } catch (err) {
        alert(err);
    }

    $('.date-signer').datepicker({

    }).on('changeDate', function () {
        $.ajax({
            url: "/Project/UpdateCheckList",
            data: { id: this.id, value: this.value, column: 3 },
            dataType: "json",
            type: "POST",
            success: function (response) {
                if (response === 200) {
                    toastr.success('Cập nhật thành công', 'Thông báo');
                } else {
                    toastr.error('Cập nhật thất bại', 'Thông báo');
                }
            }
        });
    });
});

function UpdateTime(id) {
    var value = $('#date-signer-' + id).val();
    console.log(value);
    try {
        $.ajax({
            url: "/Project/UpdateCheckList",
            data: { id: id, value: value, column: 3 },
            dataType: "json",
            type: "POST",
            success: function (response) {
                if (response === 200) {
                    toastr.success('Cập nhật thành công', 'Thông báo');
                } else {
                    toastr.error('Cập nhật thất bại', 'Thông báo');
                }
            }
        });
    } catch (err) {
        console.log(err);
    }
}

function UpdateCheckList(id, value, column) {
    console.log(value);
    try {
        $.ajax({
            url: "/Project/UpdateCheckList",
            data: { id: id, value: value, column: column },
            dataType: "json",
            type: "POST",
            success: function(response) {
                if (response === 200) {
                    toastr.success('Cập nhật thành công', 'Thông báo');
                } else {
                    toastr.error('Cập nhật thất bại', 'Thông báo');
                }
            }
        });
    } catch (err) {
        console.log(err);
    }
}