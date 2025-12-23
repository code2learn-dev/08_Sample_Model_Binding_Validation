$.validator.addMethod("maxfilesize", function (value, element, param) {
    if (element.files.length === 0) return true;
    return element.files[0].size <= param;
});

//jQuery.validator.unobtrusive.adapters.addSingleVal("maxfilesize", ["max"], function (options) {
//    //console.log(options);
//    //if (max) {
//    //    options.rules["maxfilesize"] = parseInt(max, 10);
//    //    options.messages["maxfilesize"] = options.message;
//    //}
//});

$.validator.addMethod("fileextensions", function (value, element, param) {
    if (element.files.length === 0) return true; // let "required" handle empties 

    // Get filename extension from selected file (more reliable than value)
    var name = element.files[0].name || "";
    var ext = name.split('.').pop().toLowerCase();


    // Normalize allowed list: remove leading dots, trim, lowercase
    var allowed = param.split(',')
        .map(function (s) { return s.trim().replace(/^\./, '').toLowerCase(); });

    return allowed.indexOf(ext) !== -1;
});

$.validator.unobtrusive.adapters.addSingleVal("fileextensions", "extens", function (options) {
    options.rules["fileextensions"] = options.params.extens;
    options.messages["fileextensions"] = options.message;
});
