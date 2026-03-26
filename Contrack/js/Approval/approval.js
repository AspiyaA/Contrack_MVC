function SaveApprovalAction() {
    if ($("#formApprovalAction").Validate()) {
        blockui();
        var formdata = $("#formApprovalAction").serializeArray();
        $.ajax({
            url: '/Approval/SaveApprovalAction',
            data: formdata,
            type: 'POST',
            success: function (data) {
                unblockui();
                if (data.ResultId == 1) {
                    SuccessMessage("Saved Successfully!");
                    setTimeout(
                        function () {
                            window.location = data.ResultMessage;
                        }, 500);
                }
                else {
                    ErrorMessage(data.ResultMessage);
                }
            },
            error: function (data) {
                unblockui();
                ErrorMessage("Cannot Send for Approval");
            }
        });
    }
}