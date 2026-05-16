
$(document).ready(function () {

    $("#designationGrid").jqGrid({

        url: '/Designation/GetAllDesignations',

        datatype: "json",

        mtype: "GET",

        colModel: [

            {
                label: 'ID',
                name: 'designationId',
                key: true,
                width: 80
            },

            {
                label: 'Designation Name',
                name: 'designationName',
                width: 220
            },

            {
                label: 'Short Name',
                name: 'designationShortName',
                width: 150
            },

            {
                label: 'Active',
                name: 'active',
                width: 100
            }

        ],

        pager: "#designationPager",

        rowNum: 10,

        rowList: [10, 20, 30],

        viewrecords: true,

        height: 'auto',

        autowidth: true,

        caption: "Designation Master List",

        jsonReader: {

            repeatitems: false,

            root: function (obj) {
                return obj;
            },

            id: "designationId"
        }

    });

});

