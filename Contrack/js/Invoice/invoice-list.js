const apiUrl = domain + '/TableDisplay/InvoiceList';
const element = document.querySelector('#TableInvoices');

const dataTableOptions = {
    apiEndpoint: apiUrl,
    /*pageSizes: [5, 10, 20, 30, 50],*/
    pageSize: 10,
    columns: {
        clientName: {
            title: 'clientName',
            render: (data, row) => {
                const clientName = row.invoiceList.ClientName;
                return `<span class="flex items-center grow1 gap-2.5">
                            <span class="flex flex-col gap-0.5">
                                <span class="text-sm font-medium text-gray-900">
                                    `+ clientName + `
                                </span>
                                ` + (row.Remarks == "" ? "" : `<span data-tooltip-placement="right" data-tooltip="#advanced_Comments_` + row.invoiceList.InvoiceUuid + `" class="text-2sm italic1 text-gray-700 font-normal ellipsis-2">
                                    `  + row.invoiceList.Remarks + `
                                </span>`) + `                       
                            </span>
                        </span>` +
                    `<div class="tooltip" id="advanced_Comments_` + row.invoiceList.InvoiceUuid + `">
                            <div class="flex  items-center gap-1">` + row.invoiceList.Remarks + `<i class="ki-solid ki-information-5 text-lg text-warning">
                            </i>
                            </div>
                        </div>`;
            },
        },
        invoiceNo: {
            title: 'invoicenumber',
            render: (data, row) => {
                const invoice_no = row.invoiceList.InvoiceNo;
                return `<span class="flex items-center grow1 gap-2.5">
                            <span class="flex flex-col gap-0.5">
                                <a class="text-primary btn-link1 text-sm1" style="border-bottom:0;" href="` + "/Invoice/CreateInvoice?refid=" + row.invoiceList.InvoiceUuid + "" + `">
                                    `+ invoice_no + `
                                </a>
                                <span data-tooltip="#advanced_Agency_` + row.invoiceList.InvoiceUuid + `" class="text-xs text-gray-700 font-normal ellipsis">
                                    ` + row.invoiceList.AgencyName + `
                                </span>
                            </span>
                        </span>` +
                    `<div class="tooltip" id="advanced_Agency_` + row.invoiceList.InvoiceUuid + `">
                            <div class="flex  items-center gap-1">` + row.invoiceList.AgencyName + `<i class="ki-solid ki-information-5 text-lg text-warning">
                            </i>
                            </div>
                        </div>`;
            }
        },
        invoiceDate: {
            title: 'invoicedate',
            render: (data, row) => {
                return `<div class="flex items-center gap-2.5">
                      <div class="flex flex-col gap-0.5">
                        <span class="flex items-center gap-1.5 leading-none font-medium text-sm text-gray-900">
                           ` + row.invoiceList.InvoiceDate.Text + `
                        </span>
                        <span class="text-center1 text-2sm text-gray-600 font-normal">
                           ` + row.invoiceList.InvoiceDate.SubText + `
                       </span>
                     </div>
                </div>`;
            },
            createdCell(cell) {
                cell.classList.add('nowrap');
            },
        },
        grandTotal: {
            title: 'invoiceamount',
            render: (data, row) => {
                var output = "";
                output = `<div class="flex flex-col gap-0.5">
                        <span class="font-medium text-md text-gray-900">
                            <span class="text-xs text-gray-600">`
                    + row.invoiceList.Currency +
                    `</span> ` + row.invoiceList.GrandTotal + `
                        </span>`;

                output += `</div>`;
                return output;
            },
            createdCell(cell) {
                cell.classList.add('text-end');
                cell.classList.add('nowrap');
            },
        },
        DueDate: {
            title: 'duedate',
            render: (data, row) => {
                if (row.invoiceList.DueDate.DBFormattedText == "")
                    return "";
                else {
                    return `<div class="flex items-center gap-2.5">
                          <div class="flex flex-col gap-0.5">
                             <span class="flex items-center gap-1.5 leading-none font-medium text-sm text-gray-900">
                               ` + row.invoiceList.DueDate.Text + `
                             </span>
                             <span class="text-center1 text-xs ` + (row.invoiceList.DueDate.NumericValue < 0 ? "text-danger" : "text-gray-700") + ` font-normal">
                               ` + row.invoiceList.DueDate.SubText + `
                             </span>
                          </div>
                    </div>`;
                }
            },
            createdCell(cell) {
                cell.classList.add('nowrap');
            },
        },
        createdAt: {
            title: 'createdat',
            render: (data, row) => {
                return `<div class="flex items-center gap-2.5">
                      <div class="flex flex-col gap-0.5">
                        <span class="flex items-center gap-1.5 leading-none font-medium text-sm text-gray-900">
                           ` + row.invoiceList.CreatedAt.Text + `
                        </span>
                        <span class="text-center1 text-2sm text-gray-600 font-normal">
                           By ` + row.invoiceList.CreatedByUsername + `
                       </span>
                     </div>
                </div>`;
            },
            createdCell(cell) {
                cell.classList.add('nowrap');
            },
        },
        statusDesc: {
            title: 'status',
            render: (data, row) => {
                return `${row.invoiceList.Status.SubText}`;
            },
            createdCell(cell) {
                cell.classList.add('text-center');
                cell.classList.add('nowrap');
            },
        },
        action: {
            title: 'action',
            render: (data, row) => {
                var str = "";
                str = `<div class="menu justify-center" data-menu="true" >
                               <div class="menu-item menu-item-dropdown" data-menu-item-offset="0, 10px" data-menu-item-placement="bottom-end" data-menu-item-placement-rtl="bottom-start" data-menu-item-toggle="dropdown" data-menu-item-trigger="click|lg:click">
                                   <button class="menu-toggle btn btn-sm btn-icon btn-light btn-clear">
                                      <i class="ki-filled ki-dots-vertical">
                                      </i>
                                   </button>
                                <div class="menu-dropdown menu-default w-full max-w-[220px]" data-menu-dismiss="true">`;
                str += `<div class="menu-item">
                                <a class="menu-link" href="javascript:void(0);" onclick="DeleteInvoice('` + row.invoiceList.InvoiceUuid + `');">
                                    <span class="menu-icon">
                                        <i class="ki-filled ki-trash">
                                        </i>
                                    </span>
                                    <span class="menu-title">
                                        Delete
                                    </span>
                                </a>
                            </div>`;
                str += `</div>
                                </div>
                                </div> `;
                return str;
            },
            createdCell(cell) {
                cell.classList.add('text-center');
            },
        },
    },
};

const dataTable = new KTDataTable(element, dataTableOptions);

function DeleteInvoice(invoiceuuid) {
    ShowErrorConfirmation({
        title: 'Delete Invoice?',
        message: `Are you sure you want to delete this invoice?`,
        confirmtext: `Yes, Delete`,
        canceltext: `Cancel`,
        onConfirm: () => {
            blockui();
            $.ajax({
                url: '/Invoice/DeleteInvoice?invoiceuuid=' + invoiceuuid,
                type: 'POST',
                success: function (data) {
                    unblockui();
                    if (data.ResultId == "1") {
                        SuccessMessage("Deleted Successfully!");
                    } else {
                        ErrorMessage(data.ResultMessage);
                    }
                    setTimeout(function () {
                        window.location.href = window.location;
                    }, 400);
                },
                error: function () {
                    unblockui();
                    ErrorMessage("Cannot delete invoice");
                    setTimeout(function () {
                        window.location.href = window.location;
                    }, 400);
                }
            });
        }
    });
}