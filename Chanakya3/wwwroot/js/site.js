window.SetPdfSrc = function(elementId, src) {
    const viewer = document.getElementById(elementId);
    if (viewer) {
        // Use srcdoc with embed for better PDF display
        viewer.src = src;
    }
};

window.SetImageSrc = function(elementId, src) {
    const viewer = document.getElementById(elementId);
    if (viewer) {
        viewer.src = src;
    }
};

window.blazorClearClientCookies = function () {
    document.cookie = "CLGID=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;";
};

window.blazorGetCookie = function (name) {
    const value = `; ${document.cookie}`;
    const parts = value.split(`; ${name}=`);
    if (parts.length === 2)
        return parts.pop().split(';').shift();
    return null;
};
