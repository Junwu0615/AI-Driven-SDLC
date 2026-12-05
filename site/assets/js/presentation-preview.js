const previewControls = document.querySelectorAll("[data-pdf-preview]");
const previewPanel = document.getElementById("pdf-preview");
const desktopLayout = window.matchMedia("(min-width: 52rem)");
let openControl;

function closePreview() {
    if (!openControl) {
        return;
    }

    previewPanel.replaceChildren();
    previewPanel.hidden = true;
    openControl.setAttribute("aria-expanded", "false");
    openControl = undefined;
}

for (const control of previewControls) {
    control.hidden = false;
    control.addEventListener("click", () => {
        const wasOpen = openControl === control;
        closePreview();

        if (wasOpen) {
            return;
        }

        const frame = document.createElement("iframe");
        frame.title = control.dataset.previewTitle;
        frame.src = control.closest(".deck-card").querySelector("[data-pdf-link]").href;
        previewPanel.replaceChildren(frame);
        previewPanel.hidden = false;
        control.setAttribute("aria-expanded", "true");
        openControl = control;
    });
}

desktopLayout.addEventListener("change", (event) => {
    if (!event.matches) {
        closePreview();
    }
});
