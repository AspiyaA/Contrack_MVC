function OpenInvoiceLineItemModal(detailuid, current) {
    blockui();
    $.ajax({
        url: '/Invoice/InvoiceModal?detailuuid=' + detailuid,
        type: 'GET',
        data: current == undefined ? { "InvoiceDetailUUID": "" } : {
            "Qty": $(current).closest("tr").find(".qty").val(),
            "InvoiceAmount": $(current).closest("tr").find(".invoiceamount").val(),
            "QuoteQty": $(current).closest("tr").find(".quoteqty").val(),
            "QuoteAmount": $(current).closest("tr").find(".quoteamount").val()
        },
        /*contentType: "application/json",*/
        success: function (data) {
            unblockui();
            $("#modalsection").html(data).find(".select2").select2();
            const ModalVendorInvoiceLineItem = document.querySelector('#ModalInvoiceLineItem');
            const modal = KTModal.getInstance(ModalVendorInvoiceLineItem);
            modal.show();
        },
        error: function (data) {
            unblockui();
            ErrorMessage("Error in Processing Request")
        }
    });
}

function ShowJobType(type) {
    if (type == 1) {
        $(".existing").show();
        $(".newitem").hide();
    }
    else {
        $(".existing").hide();
        $(".newitem").show();
    }
}

function FillDescription(current) {
    $("#txt_Description").val($(current).find("option:selected").text());
}

function SaveInvoiceItemAndNext() {
    SaveInvoiceItem("1");
}

function SaveInvoiceItemAndClose() {
    SaveInvoiceItem("2");
}

function SaveInvoiceItem(saveflag) {
    var validated = $("#formInvoiceLineItem").Validate();
    if (validated) {
        blockui();
        //SaveMiscData();
        var form = document.getElementById('formInvoiceLineItem');
        var formdata = new FormData(form);
        $.ajax({
            url: '/Invoice/SaveInvoiceLineItem',
            data: formdata,
            type: 'POST',
            processData: false,  // Prevent jQuery from converting the data to a string
            contentType: false,  // Prevent jQuery from setting the Content-Type header
            //dataType: "json",
            //contentType: "application/json",
            success: function (data) {
                unblockui();
                $("#section_invoice_details").html(data);
                if (saveflag == "1")// Save and Next
                {
                    var selectvalue = $('input[name="TypeEncrypted"]:checked').val();
                    $("#formInvoiceLineItem").ResetForm();
                    $("#formInvoiceLineItem").find(".select2").select2();
                    $("#formInvoiceLineItem").find("#hdn_InvoiceDetailUUID").val("");
                    $('input[name="TypeEncrypted"][value="' + selectvalue + '"]').prop('checked', true).trigger('click');
                }
                else// if (saveflag == "2")// Save and Close
                {
                    const ModalVendorInvoiceLineItem = document.querySelector('#ModalInvoiceLineItem');
                    const modal = KTModal.getInstance(ModalVendorInvoiceLineItem);
                    modal.hide();
                }
            },
            error: function (data) {
                unblockui();
                ErrorMessage("Cannot Save Line Item");
            }
        });
    }
}

function DeleteInvoiceItem(detailuid) {
    ShowErrorConfirmation({
        title: 'Delete Line Item?',
        message: `Are you sure you want to delete this line item`,
        confirmtext: `Yes, Delete`,
        canceltext: `Cancel`,
        onConfirm: () => {
            blockui();
            $.ajax({
                url: '/Invoice/DeleteInvoiceLineItem?detailuid=' + detailuid,
                type: 'POST',
                success: function (data) {
                    unblockui();
                    $("#section_invoice_details").html(data);
                    CalculateTotal();
                },
                error: function (data) {
                    unblockui();
                    ErrorMessage("Error in Deleting Request");
                }
            });
        }
    });
}

function CalculateTotal() {
    let invoiceprice = 0;

    $("#section_invoice_details tbody tr").each(function () {
        var qty = parseFloat(($(this).find(".qty").val() || "0").replace(/,/g, ''));
        var amount = parseFloat(($(this).find(".invoiceamount").val() || "0").replace(/,/g, ''));

        if (!isNaN(qty) && !isNaN(amount)) {
            invoiceprice += (qty * amount);
        }
    });
    let formattedinvoice = invoiceprice.toLocaleString('en-US', {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    });

    $("#labelInvoiceLineitemAmount").html(formattedinvoice);
}

$(document).ready(function () {
    setTimeout(function () { CalculateTotal(); }, 500);

    $("html").on("keyup keypress change blur", ".qty, .invoiceamount", function () {
        var $row = $(this).closest("tr");

        var qty = parseFloat(($row.find(".qty").val() || "0").replace(/,/g, ''));
        var amount = parseFloat(($row.find(".invoiceamount").val() || "0").replace(/,/g, ''));

        if (isNaN(qty)) qty = 0;
        if (isNaN(amount)) amount = 0;

        let totalprice = qty * amount;

        let formatted = totalprice.toLocaleString('en-US', {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
        });
        var $target = $row.find(".totallabel, .totalprice, .rowtotal, .invoicelabel, .selllabel");
        if ($target.length > 0) {
            $target.text(formatted);
        } else {
            $row.find("td").eq(5).text(formatted);
        }

        CalculateTotal();
    });
    $(document).on("keydown", "#section_invoice_details tbody input", function (e) {
        const currentCell = $(this);
        const currentRow = currentCell.closest("tr");
        var textboxesclass = "";

        if ($(currentCell).hasClass("qty")) {
            textboxesclass = "qty";
        }
        else if ($(currentCell).hasClass("invoiceamount")) {
            textboxesclass = "invoiceamount";
        }

        if (textboxesclass !== "") {
            if (e.key === "ArrowDown" || e.key === 'Enter') {
                e.preventDefault();
                const nextRow = currentRow.nextAll("tr").first();
                if (nextRow.length) {
                    nextRow.find("." + textboxesclass).focus();
                }
            } else if (e.key === "ArrowUp") {
                e.preventDefault();
                const prevRow = currentRow.prevAll("tr").first();
                if (prevRow.length) {
                    prevRow.find("." + textboxesclass).focus();
                }
            }
        }
    });

    $('#frmCreateInvoice').on('submit', function (e) {
        var saveaction = "";
        const submitter = e.originalEvent?.submitter;

        if (submitter) {
            const $btn = $(submitter);
            saveaction = $btn.val();
        }
        if (saveaction === "Download") {
            return;
        }
        else {
            $('.invoicebuttons').prop('disabled', true);
            e.preventDefault();
            var validated = false;
            if (saveaction === "SaveFew") {
                validated = true;
            }
            else {
                validated = $("#frmCreateInvoice").Validate();
            }
            if (validated && saveaction == "Approve") {
                var trlengh = $("#section_invoice_details").find("tbody>tr").length;
                if (trlengh == 0) {
                    ErrorMessage("Please add at least one line item to proceed with invoice approval");
                    $('.invoicebuttons').prop('disabled', false);
                    return;
                }
            }

            if (validated) {
                blockui();
                var form = document.getElementById('frmCreateInvoice');
                var formdata = new FormData(form);
                $("#section_invoice_details tbody tr").each(function () {
                    var $row = $(this);

                    var $qtyText = $row.find("input.qty, input[name$='.Qty']").not("[type='hidden']").first();
                    var $qtyHidden = $row.find("input[type='hidden'][name$='.Qty']").first();
                    var qtyName = $qtyText.attr("name") || ($qtyHidden.length ? $qtyHidden.attr("name") : null);

                    if (qtyName && $qtyText.length > 0) {
                        formdata.set(qtyName, $qtyText.val().replace(/,/g, ''));
                    }
                    var $amtText = $row.find("input.invoiceamount, input[name$='.InvoiceAmount']").not("[type='hidden']").first();
                    var $amtHidden = $row.find("input[type='hidden'][name$='.InvoiceAmount']").first();
                    var amtName = $amtText.attr("name") || ($amtHidden.length ? $amtHidden.attr("name") : null);

                    if (amtName && $amtText.length > 0) {
                        formdata.set(amtName, $amtText.val().replace(/,/g, ''));
                    }
                });
                $.ajax({
                    url: '/Invoice/CreateInvoice',
                    data: formdata,
                    type: 'POST',
                    processData: false,  // Prevent jQuery from converting the data to a string
                    contentType: false,  // Prevent jQuery from setting the Content-Type header  
                    success: function (data) {
                        unblockui();
                        if (data.ResultId == 1) {
                            if (saveaction == "Approval") {
                                var uuid = $("#hdn_InvoiceUuid").val();
                                var approvalmodule = $("#hdn_ApprovalModule").val();
                                if (uuid == "") {
                                    uuid = data.TargetUUID;
                                    $("#hdn_InvoiceUuid").val(data.TargetUUID);
                                }
                                OpenSendInvoiceForApproval(uuid, approvalmodule);
                            }
                            else {
                                SuccessMessage("Invoice Saved Successfully!");
                                setTimeout(
                                    function () {
                                        window.location.href = data.ResultMessage;
                                    }, 500);
                            }
                        }
                        else {
                            ErrorMessage(data.ResultMessage);
                        }
                        $('.invoicebuttons').prop('disabled', false);
                    },
                    error: function (data) {
                        unblockui();
                        ErrorMessage("Cannot Save Invoice");
                        $('.invoicebuttons').prop('disabled', false);
                    }
                });
            }
            else {
                ErrorMessage("Some of required items needs to be filled");
                $('.invoicebuttons').prop('disabled', false);
            }
        }
    });
});

function OpenSendInvoiceForApproval(invoiceuuid, approvalmodule) {
    blockui();
    $.ajax({
        url: '/Approval/ProcessApproval',
        type: 'POST',
        data: { uuid: invoiceuuid, approvalmodule: approvalmodule },
        success: function (data) {
            unblockui();
            if (typeof data === "string") {
                // Partial View
                $("#modalsection").html(data).find(".select2").select2();
                OpenModal('ModalSendApproval');
            }
            else {
                // JSON Result
                if (data.ResultId == 1) {
                    SuccessMessage("Approved Successfully!");
                    setTimeout(function () {
                        window.location = data.ResultMessage;
                    }, 500);
                }
                else {
                    ErrorMessage(data.ResultMessage);
                }
            }
        },
        error: function () {
            unblockui();
            ErrorMessage("Cannot Open");
        }
    });
}

function OpenApproveReject(invoiceuuid, status, approvalmodule) {
    blockui();

    $.ajax({
        url: '/Approval/GetApproveReject',
        type: 'GET',
        data: {
            uuid: invoiceuuid,
            approvalstatus: status,
            approvalmodule: approvalmodule
        },
        success: function (data) {
            unblockui();
            if (typeof data === "object" && data.ResultId !== undefined) {
                ErrorMessage(data.ResultMessage);
                return;
            }
            $("#modalsection").html(data);
            OpenModal('ModalInvoiceApproveReject');
        },
        error: function () {
            unblockui();
            ErrorMessage("Cannot Open");
        }
    });
}

// From booking.js
if ($("#ddlinvoiceclient").length > 0) {
    var $ddlCustomer = $("#ddlinvoiceclient");
    $ddlCustomer.customerSelect2({ multiline: false, minLength: 1 });
}

function loadBillToByClient(client) {
    var detailid = typeof client === "string" ? client : $(client).val();
    if (!detailid) {
        $("#txt_BillTo").val("");
        $("#ddlCurrency").val("").select2();
        return;
    }
    blockui();
    $.ajax({
        url: "/Booking/GetBillToByClient",
        type: "POST",
        data: { clientdetailid: detailid },
        success: function (res) {
            unblockui();
            if (!res || !res.success) {
                $("#txt_BillTo").val("");
                $("#ddlCurrency").val("").select2();
                return;
            }
            $("#txt_BillTo").val(res.billTo || "");
            $("#ddlCurrency").val(res.currency).select2();
        },
        error: function () {
            unblockui();
            $("#txt_BillTo").val("");
            $("#ddlCurrency").val("").select2();
        }
    });
}