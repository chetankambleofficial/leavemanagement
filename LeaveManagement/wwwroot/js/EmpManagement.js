$(document).ready(function () {

    $("#employeeGrid").jqGrid({
        url: '/EmpManagement/GetEmployees',
        datatype: "json",
        mtype: "GET",

        jsonReader: {
            root: function (obj) {
                return obj;
            },
            repeatitems: false,
            id: "Employee_ID"
        },

        loadError: function (xhr, status, error) {
            console.log("GRID ERROR:", error);
        },

        colModel: [
            {
                label: 'Action',
                formatter: function (_, __, row) {
                    return `<a href='/EmpManagement/Edit/${row.Employee_ID}'>Edit</a>`;
                }
            },
            { name: 'Employee_ID' },
            { name: 'Employee_Name' },
            { name: 'Email_ID' },
            { name: 'Phone' },
            { name: 'Role_Name' },
            { name: 'Designation_Name' },
            { name: 'Reporting_Manager' },
            { name: 'DOJ' }
        ],

        pager: "#employeePager",
        rowNum: 10,
        viewrecords: true,
        height: "auto",
        autowidth: true
    });

});