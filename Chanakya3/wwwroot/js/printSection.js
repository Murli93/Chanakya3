// Minimal printing helper exposed to window for JS interop
window.printSection = (elementId) => {
    const el = document.getElementById(elementId);
    if (!el) {
        console.warn('printSection: element not found', elementId);
        return;
    }

    // Create a new window and copy styles + content
    const printWindow = window.open('', '_blank', 'noopener');
    printWindow.document.write('<!doctype html><html><head><meta charset="utf-8"><title>Print</title>');

    // copy stylesheets and inline styles
    document.querySelectorAll('link[rel="stylesheet"], style').forEach(node => {
        printWindow.document.write(node.outerHTML);
    });

    printWindow.document.write('</head><body>');
    printWindow.document.write(el.outerHTML);
    printWindow.document.write('</body></html>');
    printWindow.document.close();
    printWindow.focus();

    // Give browser a moment to render before printing
    setTimeout(() => {
        printWindow.print();
        printWindow.close();
    }, 250);
};

// wwwroot/js/printSection.js
window.downloadFileFromUrl = async function (url, filename, dotNetObjRef) {
    try {
        const response = await fetch(url, { method: 'GET' });

        if (!response.ok) {
            let errorText = '';
            try { errorText = await response.text(); } catch { }
            const baseMsg = `Download failed. Server responded with ${response.status} ${response.statusText}.`;
            const fullMsg = errorText ? `${baseMsg}\n\nDetails: ${errorText}` : baseMsg;
            alert(fullMsg);
            if (dotNetObjRef) dotNetObjRef.invokeMethodAsync('OnDownloadComplete', false, fullMsg);
            return;
        }

        const blob = await response.blob();
        const downloadUrl = window.URL.createObjectURL(blob);

        const link = document.createElement('a');
        link.href = downloadUrl;
        link.download = filename || '';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);

        window.URL.revokeObjectURL(downloadUrl);

        if (dotNetObjRef) dotNetObjRef.invokeMethodAsync('OnDownloadComplete', true, null);
    } catch (err) {
        alert('Error while downloading file. Please try again or contact support.');
        if (dotNetObjRef) dotNetObjRef.invokeMethodAsync('OnDownloadComplete', false, err.toString());
    }
};

window.showBlockingAlert = function (msg) { alert(msg); return true; };
window.downloadFile = function (n, b) {
    var l = document.createElement('a'); l.download = n;
    l.href = 'data:application/octet-stream;base64,' + b;
    document.body.appendChild(l); l.click(); document.body.removeChild(l);
};