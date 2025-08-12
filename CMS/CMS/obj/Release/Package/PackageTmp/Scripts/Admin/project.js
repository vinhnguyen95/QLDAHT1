$(document).ready(function () {
    try {


        var table = $('#tbl-project').DataTable({
            "ordering": false,
            "lengthMenu": [
                [10, 20, 50, -1],
                [10, 20, 50, "Tất cả"] // change per page values here
            ],
//            'columnDefs': [
//                //hide the second & fourth column
//                { 'visible': false, 'targets': [4, 5, 6] }
//            ],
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
        });

        var select = $('<select class="form-control select2me"><option value="">Tất cả</option></select>')
            .appendTo($("#tbl-project thead tr:eq(1) td").eq(1)).on('change', function () {
                var val = $(this).val();
  
                table.column(1)
                    .search(val ? '^' + val + '$' : '', true, false)
                    .draw();
            });

        table.column(1).data().unique().sort().each(function (d, j) {
            select.append('<option value="' + d + '">' + d + '</option>')
        });

    } catch (err) {
        alert(err);
    }
});