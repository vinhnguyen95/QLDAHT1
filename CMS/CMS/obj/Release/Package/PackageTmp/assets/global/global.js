

$(document).ready(function() {
    if ('@TempData["Message"]' === "Success") {
        toastr['success']("Cập nhật thành công!", "Cập nhật.");
    }

});


function getActionUrl(action, controller, id) {
  return rootUrl + controller + "/" + action + "?id=" + id;
}

var Global = {
  RowToData: RowToData,
  DatePicker: DatePicker,
  CurrencyFormat: CurrencyFormat,
  CurrencyRemove: CurrencyRemove,
  CurrencyValue: CurrencyValue,
  ErrorAlert: ErrorAlert
};

function ErrorAlert(msg) {
    bootbox.alert({
        message: msg
    });
}

function RowToData(row) {
  return $(row).find('td').map(function (i, el) {
    return el.innerHTML.trim();
  }).get();
}

function DatePicker(obj) {
  if (jQuery().datepicker) {
    $(obj).datepicker({
      rtl: Metronic.isRTL(),
      orientation: "left",
      autoclose: true,
      format: 'dd-mm-yyyy',
      todayHighlight: true
    });

    //$('body').removeClass("modal-open"); // fix bug when inline picker is used in modal
  }
}

function CurrencyFormat(obj, fractional) {
  $(obj).number(true, fractional ? fractional : 0, decimalSeparator, thousandsSeparator);
}

function CurrencyRemove(value) {
    return (value + '').replace(new RegExp("\\" + thousandsSeparator, 'g'), '');
}

function CurrencyValue(value, fractional) {
    return $.number(value, fractional ? fractional : 0, decimalSeparator, thousandsSeparator);
}

$.fn.serializeJSON = function (removePrefix) {
  var unindexed_array = $(this).serializeArray();
  var indexed_array = {};

  $.map(unindexed_array, function (n, i) {
    indexed_array[removePrefix === '' ? n['name'] : n['name'].replace(removePrefix, '')] = n['value'];
  });

  return indexed_array;
};

$.fn.serializeValue = function () {
  var a = $(this).serializeArray();
  var b = [];

  $.map(a, function (n, i) {
    b.push(n['value']);
  });

  return b;
}

String.prototype.replaceAll = function (search, replacement) {
  var target = this;
  return target.split(search).join(replacement);
};

Number.prototype.toFormatted = function () {
  return this.toString().replace(/\B(?=(\d{3})+(?!\d))/g, thousandsSeparator);
};

function getDisplayFromValue(arr, displayField, valueField, value) {
  for (var i = 0; i < arr.length; i++) {
    if (arr[i][valueField] === value) {
      return arr[i][displayField];
    }
  }
}

function clearForm() {
    $(".form-horizontal").find('input[type=text], textarea, input[type=email]').val("");
}

$.fn.blockInput = function () {
  $(this).on('keydown', function (e) { e.preventDefault(); return false; })
}

