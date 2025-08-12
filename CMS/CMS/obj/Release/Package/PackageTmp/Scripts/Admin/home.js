$(document).ready(function () {


    $('#doc-list').DataTable({
        // set the initial value
        "pageLength": 10,
        "pagingType": "bootstrap_full_number",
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
        , "columns": [{
            "orderable": true,
            className: 'text-center'
        }, {
            "orderable": true,
            className: 'text-center',
            render: function (data, type, row) {
                console.log(data);
                return '<span class="label label-success">' + data + '</span>';
            }
        }, {
            "orderable": true,
            render: function (data, type, row) {
                console.log(data);
                return '<span class="label label-success">' + data + '</span>';
            }
        }, {
            "orderable": true
        }, {
            "orderable": true,
            className: 'text-center'
        }]
    });
})