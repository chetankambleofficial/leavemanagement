var employeeData = [];

$(document).ready(function () {

    LoadEmployees();

    $("#searchEmployee").on("keyup", function () {

        FilterGrid($(this).val());

    });

});


/* LOAD EMPLOYEES */

function LoadEmployees() {

    $.ajax({

        url: '/Employee/GetAllEmployees',

        type: 'GET',

        success: function (response) {

            employeeData = response;

            InitializeGrid(employeeData);

        },

        error: function () {

            alert("Error loading employees");

        }

    });

}


/* GRID */

function InitializeGrid(data) {

    $("#employeeGrid").jqGrid('GridUnload');

    $("#employeeGrid").jqGrid({

        datatype: "local",

        data: data,

        colModel: [

            {
                name: 'employeeId',
                label: 'Employee ID',
                key: true,
                width: 100
            },

            {
                name: 'employeeName',
                label: 'Employee Name',
                width: 220
            },

            {
                name: 'emailId',
                label: 'Email',
                width: 250
            },

            {
                name: 'phone',
                label: 'Phone',
                width: 140
            },

            {
                name: 'dob',
                label: 'DOB',
                width: 120,
                formatter: FormatDate
            },

            {
                name: 'doj',
                label: 'DOJ',
                width: 120,
                formatter: FormatDate
            },

            {
                name: 'active',
                label: 'Status',
                width: 120,
                formatter: StatusFormatter
            },

            {
                label: 'Actions',
                width: 180,
                sortable: false,
                formatter: ActionFormatter
            }

        ],

        height: 420,

        rowNum: 10,

        pager: "#employeePager",

        viewrecords: true,

        autowidth: true,

        loadonce: true
    });
}


/* SEARCH */

function FilterGrid(searchValue) {

    searchValue = searchValue.toLowerCase().trim();

    if (searchValue === "") {

        $("#employeeGrid")
            .jqGrid('clearGridData')
            .jqGrid('setGridParam', {
                data: employeeData
            })
            .trigger('reloadGrid');

        return;
    }

    var filteredData = employeeData.filter(x =>

        x.employeeName.toLowerCase().includes(searchValue)

        ||

        x.emailId.toLowerCase().includes(searchValue)

        ||

        x.phone.toLowerCase().includes(searchValue)

    );

    $("#employeeGrid")
        .jqGrid('clearGridData')
        .jqGrid('setGridParam', {
            data: filteredData
        })
        .trigger('reloadGrid');
}


/* DATE FORMAT */

function FormatDate(cellValue) {

    if (!cellValue)
        return "";

    return cellValue.split('T')[0];
}


/* STATUS */

function StatusFormatter(cellValue) {

    if (cellValue) {

        return `
            <span class="status-active">
                Active
            </span>
        `;
    }

    return `
        <span class="status-inactive">
            Inactive
        </span>
    `;
}


/* ACTION BUTTONS */

function ActionFormatter(cellValue, options, rowObject) {

    return `

        <div class="action-buttons">

            <button class="grid-edit-btn"
                onclick="EditEmployee(${rowObject.employeeId})">

                Edit

            </button>

            <button class="grid-delete-btn"
                onclick="DeleteEmployee(${rowObject.employeeId})">

                Delete

            </button>

        </div>
    `;
}


/* OPEN MODAL */

function OpenEmployeeModal() {

    ClearForm();

    $("#modalTitle").text("Add Employee");

    $("#employeeModal").css("display", "flex");
}


/* CLOSE MODAL */

function CloseEmployeeModal() {

    $("#employeeModal").hide();
}


/* CLEAR FORM */

function ClearForm() {

    $("#Employee_ID").val("");

    $("#Employee_Name").val("");

    $("#Email_ID").val("");

    $("#Phone").val("");

    $("#DOB").val("");

    $("#DOJ").val("");
}


/* EDIT */

function EditEmployee(id) {

    var employee = employeeData.find(x => x.employeeId == id);

    if (!employee)
        return;

    $("#Employee_ID").val(employee.employeeId);

    $("#Employee_Name").val(employee.employeeName);

    $("#Email_ID").val(employee.emailId);

    $("#Phone").val(employee.phone);

    $("#DOB").val(employee.dob.split('T')[0]);

    $("#DOJ").val(employee.doj.split('T')[0]);

    $("#modalTitle").text("Edit Employee");

    $("#employeeModal").css("display", "flex");
}


/* SAVE */

function SaveOrUpdateEmployee() {

    var employee = {

        EmployeeId: $("#Employee_ID").val(),

        EmployeeName: $("#Employee_Name").val(),

        EmailId: $("#Email_ID").val(),

        Phone: $("#Phone").val(),

        DOB: $("#DOB").val(),

        DOJ: $("#DOJ").val()
    };

    var url = '';

    if (employee.EmployeeId == '') {

        url = '/Employee/InsertEmployee';
    }
    else {

        url = '/Employee/UpdateEmployee';
    }

    $.ajax({

        url: url,

        type: 'POST',

        data: employee,

        success: function (response) {

            alert(response.message);

            CloseEmployeeModal();

            LoadEmployees();
        },

        error: function () {

            alert("Error while saving");
        }

    });
}


/* DELETE */

function DeleteEmployee(id) {

    if (confirm("Are you sure to delete?")) {

        $.ajax({

            url: '/Employee/DeleteEmployee',

            type: 'POST',

            data: {
                employeeId: id
            },

            success: function (response) {

                alert(response.message);

                LoadEmployees();
            },

            error: function () {

                alert("Error deleting employee");
            }

        });
    }
}