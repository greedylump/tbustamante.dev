import * as pdfjsLib from "/lib/pdfjs/pdf.mjs";

pdfjsLib.GlobalWorkerOptions.workerSrc =
    "/lib/pdfjs/pdf.worker.mjs";

const container = document.getElementById("resumeDocument");
const pdfUrl = container.dataset.pdfUrl;

const zoomOutButton = document.getElementById("resumeZoomOut");
const zoomInButton = document.getElementById("resumeZoomIn");
const fitWidthButton = document.getElementById("resumeFitWidth");
const zoomLabel = document.getElementById("resumeZoomLabel");

let pdfDocument = null;
const isPhone = window.innerWidth < 576;
const isTablet = window.innerWidth < 992;

let scale = isPhone ? 1.25 : isTablet ? 1.10 : 1;
let fitToWidth = !isTablet;

async function loadPdf() {
    const loadingTask = pdfjsLib.getDocument({
        url: pdfUrl
    });

    pdfDocument = await loadingTask.promise;

    await renderDocument();
}

async function renderDocument() {
    if (!pdfDocument) {
        return;
    }

    container.innerHTML = "";

    for (let pageNumber = 1;
        pageNumber <= pdfDocument.numPages;
        pageNumber++) {

        const page = await pdfDocument.getPage(pageNumber);

        let pageScale = scale;

        if (fitToWidth) {
            const baseViewport = page.getViewport({ scale: 1 });

            const availableWidth =
                container.clientWidth - 32;

            pageScale =
                availableWidth / baseViewport.width;
        }

        const viewport = page.getViewport({
            scale: pageScale
        });

        const canvas = document.createElement("canvas");
        canvas.className = "resume-page";

        const context = canvas.getContext("2d");

        const outputScale = window.devicePixelRatio || 1;

        canvas.width =
            Math.floor(viewport.width * outputScale);

        canvas.height =
            Math.floor(viewport.height * outputScale);

        canvas.style.width =
            `${Math.floor(viewport.width)}px`;

        canvas.style.height =
            `${Math.floor(viewport.height)}px`;

        container.appendChild(canvas);

        await page.render({
            canvasContext: context,
            viewport: viewport,
            transform: outputScale !== 1
                ? [outputScale, 0, 0, outputScale, 0, 0]
                : null
        }).promise;
    }

    updateZoomLabel();
}

function updateZoomLabel() {
    zoomLabel.textContent = fitToWidth
        ? "Fit Width"
        : `${Math.round(scale * 100)}%`;
}

zoomInButton.addEventListener("click", async () => {
    fitToWidth = false;
    scale = Math.min(scale + 0.15, 3);

    await renderDocument();
});

zoomOutButton.addEventListener("click", async () => {
    fitToWidth = false;
    scale = Math.max(scale - 0.15, 0.4);

    await renderDocument();
});

fitWidthButton.addEventListener("click", async () => {
    fitToWidth = true;

    await renderDocument();
});

let resizeTimer;

window.addEventListener("resize", () => {
    if (!fitToWidth) {
        return;
    }

    clearTimeout(resizeTimer);

    resizeTimer = setTimeout(() => {
        renderDocument();
    }, 150);
});

loadPdf().catch(error => {
    console.error("Unable to load resume PDF.", error);
    // Build the error message using safe DOM APIs to avoid injecting untrusted HTML
    const p = document.createElement('p');
    p.className = 'text-muted mb-0';
    p.textContent = 'Unable to display the resume preview. ';

    const a = document.createElement('a');
    a.href = pdfUrl;
    a.textContent = 'Open the PDF directly.';

    p.appendChild(a);
    container.innerHTML = '';
    container.appendChild(p);
});