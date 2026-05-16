$(document).ready(function () {

    $("#roleGrid").jqGrid({

        url: '/Role/GetAllRoles',

        datatype: "json",

        mtype: "GET",

        colModel: [

            {
                label: 'Role ID',
                name: 'roleId',
                key: true,
                width: 100
            },

            {
                label: 'Role Name',
                name: 'roleName',
                width: 200
            },

            {
                label: 'Active',
                name: 'active',
                width: 100
            }

        ],

        pager: "#rolePager",

        rowNum: 10,

        viewrecords: true,

        height: 'auto',

        autowidth: true,

        jsonReader: {
            repeatitems: false,
            root: function (obj) {
                return obj;
            },
            id: "roleId"
        }

    });

});