// wwwroot/js/scanner.js
window.initUnifiedScanner = function(dotNetRef) {
    if (typeof Html5Qrcode === "undefined") {
        alert("QR/Barcode scanner library not loaded.");
        return;
    }
    // Only create one instance if not already created
    if (!window._qrCodeScannerInstance) {
        window._qrCodeScannerInstance = new Html5Qrcode("scanner-reader");
    }
    window._qrCodeScannerInstance.start(
        { facingMode: "environment" },
        {
            fps: 10,
            qrbox: 250
        },
        (decodedText, decodedResult) => {
            // Play beep sound
            try {
                let beep = document.getElementById("qr-beep-audio");
                if (!beep) {
                    beep = document.createElement("audio");
                    beep.id = "qr-beep-audio";
                    beep.src = "https://cdn.jsdelivr.net/gh/NSB-BPO/Chanakya@main/Chanakya3/wwwroot/js/beep.mp3";
                    beep.preload = "auto";
                    document.body.appendChild(beep);
                }
                beep.currentTime = 0;
                beep.play();
            } catch (e) {
                // Ignore audio errors
            }
            dotNetRef.invokeMethodAsync('OnCodeScanned', decodedText);
            // Do NOT stop the scanner here, so it keeps scanning
        },
        (errorMessage) => {
            // Optionally handle scan errors
        }
    );
};

window.stopUnifiedScanner = function() {
    if (window._qrCodeScannerInstance) {
        window._qrCodeScannerInstance.stop();
        window._qrCodeScannerInstance = null;
    }
    var scannerDiv = document.getElementById("scanner-reader");
    if (scannerDiv) {
        scannerDiv.innerHTML = "";
    }
};