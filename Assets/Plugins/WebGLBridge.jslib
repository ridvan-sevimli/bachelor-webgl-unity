mergeInto(LibraryManager.library, {
    CallOnSuccess: function () {
        OnSuccess(); 
    },

    CallOnError: function (msgPtr) {
        var msg = UTF8ToString(msgPtr);
        OnError(msg); 
    }
});
