$.extend(true, $.fn.dataTable.defaults, {
    // Uncomment below line("dom" parameter) to fix the dropdown overflow issue in the datatable cells. The default datatable layout
    // setup uses scrollable div(table-scrollable) with overflow:auto to enable vertical scroll(see: assets/global/plugins/datatables/plugins/bootstrap/dataTables.bootstrap.js). 
    // So when dropdowns used the scrollable div should be removed. 
    //"dom": "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12'f>r>t<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12'p>>",

    "bStateSave": false, // save datatable state(pagination, sort, etc) in cookie.


    "lengthMenu": [
        [5, 15, 20, -1],
        [5, 15, 20, "Tất cả"] // change per page values here
    ],
    // set the initial value
    "pageLength": 5,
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