$(document).ready(function () {
    try {
        var table = $('#list-user');
        
        // begin: third table
        table.dataTable({
            // Uncomment below line("dom" parameter) to fix the dropdown overflow issue in the datatable cells. The default datatable layout
            // setup uses scrollable div(table-scrollable) with overflow:auto to enable vertical scroll(see: assets/global/plugins/datatables/plugins/bootstrap/dataTables.bootstrap.js). 
            // So when dropdowns used the scrollable div should be removed. 
            //"dom": "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12'f>r>t<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12'p>>",
            "ordering": false,
            "columns": [{
                "orderable": false
            }, {
                "orderable": false
            }, {
                "orderable": false,
                render: function (data, type, row) {
                    console.log(data);
                    return '<span class="label label-' + (data == 1 ? 'success' : 'danger') + '">' + (data == 1 ? 'Hoạt động' : 'Ngừng hoạt động') + '</span>'
                }
            }, {
                "orderable": false
            }],
            "lengthMenu": [
                [10, 20, 50, -1],
                [10, 20, 50, "Tất cả"] // change per page values here
            ],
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
            //,
            //"order": [
            //    [3, "desc"]
            //] // set first column as a default sort by asc
        });
        //$('#list-user tfoot th').each(function (i) {
        //    var title = $('#list-user thead th').eq($(this).index()).text();
        //    if (title == "Trạng thái" || title == "") {
        //        return
        //    }
        //    // or just var title = $('#sample_3 thead th').text();
        //    var serach = '<input type="text" placeholder="Tìm ' + title + '" />';
        //    $(this).html('');
        //    $(serach).appendTo(this).keyup(function () { table.fnFilter($(this).val(), i) })
        //});
        /*
        table.columns().every(function () {
            var that = this;

            $('input', this.footer()).on('keyup change', function () {
                if (that.search() !== this.value) {
                    that
                        .search(this.value)
                        .draw();
                }
            });
        });*/

    } catch (err) {
        alert(err);
    }
        /* $('#list-user').dataTable().columnFilter({
            sPlaceHolder : 'head:before',
            aoColumns: [ { type: "text"},
                         { type: "text"},
                         { type: "text"},
                         null
            ] 
        });
   
    
    var tableSL = $('#list-user').DataTable({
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
        },
        "paging": true,
        rowId: 0,
        "order": [[0, 1, 2, "desc"]],
        "columnDefs": [
            {
                "targets": [2, 3],
                "searchable": false
            },
            { className: "dt-body-center", "targets": [2, 3] },
            {
                "render": function (data, type, row) {
                    return '<span class="label label-' + (row[2] == 1 ? 'success' : 'danger') + '">' + (row[2] == 1 ? 'active' : 'inactive') + '</span>'
                }
            }
        ],
        select: {
            style: 'os'
        }
    });

    $('#list-user').dataTable().columnFilter({
            "bUseColVis": true,
            aoColumns: [null, null, null, { type: "text" }, { type: "text" }, null, { type: "text" }, null, { type: "text" }, { type: "text" }, { type: "text" }, { type: "text" }, null, null]
        });*/
    
});