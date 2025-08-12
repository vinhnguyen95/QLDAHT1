UITree.init();

var arr = [];

var backIndex = 0;

var index = 0;

var contents = '';

$(document).ready(function () {

    $('#doctype-tree').on('select_node.jstree',
        function (e, data) {
            var docTypeId = data.node.id;
            var indexCurrent = arr.indexOf(parseInt(docTypeId));
            backIndex = index;
            index = indexCurrent;
            
            window.location.href = '/Home/Vi#section-' + docTypeId;
        });

    try {
        $.ajax({
            url: "/Home/GetListMenuVi",
            data: {
            },
            dataType: "json",
            type: "POST",
            success: function (result) {
                var listMenu = result.ListMenu;

                var list = BindMenu(listMenu);

                $('#doctype-tree').jstree({
                    'core': {
                        "themes": {
                            "responsive": true
                        },
                        // so that create works
                        "check_callback": true,
                        'data': list
                    },
                    "plugins": ["dnd", "types", "search"]
					,dnd: {
					  "is_draggable": function (node) {
						 e.preventDefault();
						 return false;
					  }
					}
                });

                $('#contents').html(contents);
                $('table').removeAttr("style");
                $('table').addClass("table");
                $('img').addClass("img-responsive");
            },
            error: function (result) {
                alert(result.ListMenu);
            }
        });
    } catch (err) {
        Metronic.unblockUI('body');
        alert(err);
    }

    var to = false;
    $('#doctype-tree-search').keyup(function () {
        if (to) { clearTimeout(to); }
        to = setTimeout(function () {
            var v = $('#doctype-tree-search').val();
            $('#doctype-tree').jstree(true).search(v);
        }, 250);
    });

    $('#doc-search').keyup(function (e) {
        if (e.keyCode == 13) {
            var str = $('#doc-search').val();
            findString(str);
        }
    });
});

function BindMenu(listAll) {
    var listTree = [];
    var parentItems = listAll.filter(x => x.ParentId === null).sort(function (a, b) {
        return a.DisplayOrder - b.DisplayOrder;
    });
    for (var i = 0; i < parentItems.length; i++) {
        var pItem = parentItems[i];
        var actionDown = pItem.FileUpload === null ? '' : "<p><a href='/Home/DownloadFile?fileName=" + pItem.FileUpload + "'><i class='fa fa-download'></i> " + pItem.FileUpload + "</a></p>";
        contents += '<div id="section-' + pItem.Id + '">' + (pItem.Data === null ? pItem.Name : (pItem.Data.includes("</table>") ? '<div class="table-responsive">' + pItem.Data + '</div>' : pItem.Data )) + actionDown + '</div><hr/>' ;
        arr.push(pItem.Id);
        var treeItem = {
            id: pItem.Id,
            text: pItem.Code + ' - ' + pItem.Name,
            state: {
                opened: true,
                selected: i === 0 ? true : false
            },
            parentId: pItem.ParentId,
            children: BindSubMenu(listAll, pItem)
        };
        
        listTree.push(treeItem);
    };
    return listTree;
}

function BindSubMenu(listAll, pItem) {
    var treeItems = [];
    var childItems = listAll.filter(x => x.ParentId === pItem.Id).sort(function (a, b) {
        return a.DisplayOrder - b.DisplayOrder;
    });
    for (var i = 0; i < childItems.length; i++) {
        var cItem = childItems[i];
        var actionDown = cItem.FileUpload === null ? '' : "<p><a href='/Home/DownloadFile?fileName=" + cItem.FileUpload + "'><i class='fa fa-download'></i> " + cItem.FileUpload +"</a></p>";
        contents += '<div id="section-' + cItem.Id + '">' + (cItem.Data === null ? cItem.Name : (cItem.Data.includes("</table>") ? '<div class="table-responsive">' + cItem.Data + '</div>' : cItem.Data)) + actionDown + '</div><hr/>' ;
        arr.push(cItem.Id);
        var treeItem = {
            id: cItem.Id,
            text: cItem.Code + ' - ' + cItem.Name,
            state: {
                opened: true
            },
            parentId: cItem.ParentId,
            children: BindSubMenu(listAll, cItem)
        };
        treeItems.push(treeItem);
    };
    return treeItems;
}

var TRange = null;

function findString(str) {
    if (parseInt(navigator.appVersion) < 4) return;
    var strFound;
    if (window.find) {

        // CODE FOR BROWSERS THAT SUPPORT window.find

        strFound = self.find(str);
        if (!strFound) {
            strFound = self.find(str, 0, 1);
            while (self.find(str, 0, 1)) continue;
        }
    }
    else if (navigator.appName.indexOf("Microsoft") != -1) {
        if (TRange != null) {
            TRange.collapse(false);
            strFound = TRange.findText(str);
            if (strFound) TRange.select();
        }
        if (TRange == null || strFound == 0) {
            TRange = self.document.body.createTextRange();
            strFound = TRange.findText(str);
            if (strFound) TRange.select();
        }
    }
    if (!strFound) alert("Không tìm thấy kết quả phù hợp!");
    return;
}

function BackMenu() {
    var backId = arr[backIndex];
    var currentId = arr[index];
    index = backIndex;
    window.location.href = '/Home/Vi#section-' + backId;
    $('#' + currentId).children().eq(1).removeClass("jstree-clicked");
    $('#' + backId).children().eq(1).addClass("jstree-clicked");
}

function PrevMenu() {
    backIndex = index;
    var nextId = arr[index - 1];
    var currentId = arr[index];
    index -= 1;

    if (nextId === undefined) {
        index = arr.length - 1;
        nextId = arr[index];

        window.location.href = '/Home/Vi#section-' + nextId;
        $('#' + currentId).children().eq(1).removeClass("jstree-clicked");
        $('#' + nextId).children().eq(1).addClass("jstree-clicked");
    } else {
        window.location.href = '/Home/Vi#section-' + nextId;
        $('#' + currentId).children().eq(1).removeClass("jstree-clicked");
        $('#' + nextId).children().eq(1).addClass("jstree-clicked");
    }
}

function NextMenu() {
    backIndex = index;
    var nextId = arr[index + 1];
    var currentId = arr[index];
    index += 1;
    if (nextId === undefined) {
        index = 0;
        nextId = arr[index];
        
        window.location.href = '/Home/Vi#section-' + nextId;
        $('#' + currentId).children().eq(1).removeClass("jstree-clicked");
        $('#' + nextId).children().eq(1).addClass("jstree-clicked");
    } else {
        window.location.href = '/Home/Vi#section-' + nextId;
        $('#' + currentId).children().eq(1).removeClass("jstree-clicked");
        $('#' + nextId).children().eq(1).addClass("jstree-clicked");
    }
}


