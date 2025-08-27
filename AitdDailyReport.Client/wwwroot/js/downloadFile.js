function downloadFile(fileName, mimeType, bytesBase64) {
    var link = document.createElement('a');
    link.download = fileName;
    link.href = URL.createObjectURL(new Blob([new Uint8Array(bytesBase64)], { type: mimeType }));
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
}