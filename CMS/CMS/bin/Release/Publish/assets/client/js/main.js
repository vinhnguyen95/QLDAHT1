var mang = [];
var content = "";
var menus = [];
var content_array = [];
var back = [];
var first = 0;
function setContent(ct){
    content = ct;
    content_array = Object.keys(content);
    mang = content_array;
}
function setMenuList(menuList){
    menus = menuList;
}

function getMenuData(search_key) {
    console.log(search_key);
    $.post("/Home/GetData", { keyword: search_key }).then((res)=>{
        var menu_list =res;
        setMenuList(menu_list);
        bindMenu(menu_list);
        bindMenuEvent();
        menuToggle();
    })
}

function getContentData(search_key) {
    console.log(search_key);
    $.post('/Home/GetContent', { keyword: search_key }).then(function (res) {
        setContent(res);
        first = Object.keys(res)[0];
        $('#active').val(0);
        $('#value').val(first);
        back.push(0);
        $('#show_content').html(res[first]);

        $('#' + first).addClass('active');

        $("img").addClass("img-responsive");
    });  
}

function bindMenu(menuList){
    var str = "";
    for(var i = 0; i< menuList.length; i++){
        var menus = menuList[i];

        str += "<li>\n";
        str += `<a href="#">${menus.Code}. ${menus.Name}</a>\n`;
        str += bindSubMenu(menus.Children);
        str += '</li>';
    }
    $('.topnav').html(str);
}

function bindMenuEvent(){

    $('.topnav .submenu li a').click(function(){
        $('#show_content .fw').addClass('show_content');
    });

    $('.submenu>li>a').click(function(e){
        e.preventDefault();
        var id =  $(this).data('id') || 0;
        var value = $(this).data('value') || first;
        var item = mang.filter(o=>o == value)[0];
        var active = mang.indexOf(item);

        back.push(active);
        $('#show_content').html(content[value]);
        $('#active').val(active);
        $('#value').val(value);
        $('ul.submenu>li').removeClass('active');
        $('#' + value).addClass('active');
        $("img").addClass("img-responsive");
    });
}

function menuToggle(){
    $('.topnav>li>a').click(function(e){
        e.preventDefault();
        $(this).next().slideToggle();
        $(this).parent().toggleClass('active');
    });
}



function bindSubMenu(menuList){

    var str = '<ul class="submenu">\n';
    for(var i = 0; i< menuList.length; i++){
        var menus = menuList[i];
        str += `<li id="${menus.Id}"><a href="#" data-value="${menus.Id}" data-id="${menus.Id}">${menus.Code} - ${menus.Name}</a></li>\n`;
    }
    str += '</ul>';
    return str;
}


$(document).ready(() => {

    getContentData("");
    getMenuData("");

    $('#btn-search').click(function(e) {

        var search_key = $('#input-search').val();
        getMenuData(search_key);
        getContentData(search_key);
    });

    $('#input-search').keypress(function (e) {
        if (e.which === 13) {//Enter key pressed
            $('#btn-search').click();//Trigger search button click event
        }
    });
})

function findMenu(key){
    var res = null;
    for (var i = 0; i < menus.length; i++) {
        var menu = menus[i];
        var child=menu.Children.filter(o=>o.id===key);
        if(child.length > 0){
            res = child[0];
            return res;
        }
        else{
            continue;
        }
    }
    return res;
}

function xoa_dau(str) {
    str = str.replace(/à|á|ạ|ả|ã|â|ầ|ấ|ậ|ẩ|ẫ|ă|ằ|ắ|ặ|ẳ|ẵ/g, "a");
    str = str.replace(/è|é|ẹ|ẻ|ẽ|ê|ề|ế|ệ|ể|ễ/g, "e");
    str = str.replace(/ì|í|ị|ỉ|ĩ/g, "i");
    str = str.replace(/ò|ó|ọ|ỏ|õ|ô|ồ|ố|ộ|ổ|ỗ|ơ|ờ|ớ|ợ|ở|ỡ/g, "o");
    str = str.replace(/ù|ú|ụ|ủ|ũ|ư|ừ|ứ|ự|ử|ữ/g, "u");
    str = str.replace(/ỳ|ý|ỵ|ỷ|ỹ/g, "y");
    str = str.replace(/đ/g, "d");
    str = str.replace(/À|Á|Ạ|Ả|Ã|Â|Ầ|Ấ|Ậ|Ẩ|Ẫ|Ă|Ằ|Ắ|Ặ|Ẳ|Ẵ/g, "A");
    str = str.replace(/È|É|Ẹ|Ẻ|Ẽ|Ê|Ề|Ế|Ệ|Ể|Ễ/g, "E");
    str = str.replace(/Ì|Í|Ị|Ỉ|Ĩ/g, "I");
    str = str.replace(/Ò|Ó|Ọ|Ỏ|Õ|Ô|Ồ|Ố|Ộ|Ổ|Ỗ|Ơ|Ờ|Ớ|Ợ|Ở|Ỡ/g, "O");
    str = str.replace(/Ù|Ú|Ụ|Ủ|Ũ|Ư|Ừ|Ứ|Ự|Ử|Ữ/g, "U");
    str = str.replace(/Ỳ|Ý|Ỵ|Ỷ|Ỹ/g, "Y");
    str = str.replace(/Đ/g, "D");
    return str;
}

function myStep(int) {
    var active = $('#active').val();
    var value =  $('#value').val();

    if(active<=0){
        active = 0;
        value = mang[active];
        // prev disable
    }
    if(active > mang.length - 1){
        active = mang.length - 1;
        value = mang[active];
        // next disable
    }

    var next = parseInt(active) + int;

    if(next >= 0 && next <= mang.length - 1){
        back.push(next);
        $('ul.submenu>li').removeClass('active');
        $('#' + mang[next]).addClass('active');
    } 
    $('#' + mang[next]).parent().slideDown();
    $('#' + mang[next]).parent().parent().addClass('active');


    $('#active').val(next);
    $('#value').val(mang[next]);

    var data = content[mang[next]];
    $('#show_content').html(data);
    $("img").addClass("img-responsive");
}


function onBackClick(){
    if(back.length==1){

        return;
    }
    // enable back

    var active = back[back.length - 2];

    if(back.length == 1){
        active = back[0];
    }
    var value =  mang[active];

    $('ul.submenu>li').removeClass('active');
    $('#' + value).addClass('active');

    $('#' + value).parent().slideDown();
    $('#' + value).parent().parent().addClass('active');
    $('#active').val(active);
    $('#value').val(value);
    $("img").addClass("img-responsive");

    back.pop();

    var data = content[value];
    $('#show_content').html(data);
}