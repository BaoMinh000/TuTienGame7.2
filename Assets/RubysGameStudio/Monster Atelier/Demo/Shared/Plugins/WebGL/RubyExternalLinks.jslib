mergeInto(LibraryManager.library, {
    RubyOpenExternal: function(url) {
        window.open(UTF8ToString(url), '_blank', 'noopener,noreferrer');
    }
});
