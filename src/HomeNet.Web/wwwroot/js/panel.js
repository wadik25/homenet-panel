// Small browser helpers the Blazor components call. Everything else runs on the server.
"use strict";

window.homenet = {
  // Native <dialog>: focus trap, Escape and backdrop come from the browser.
  showDialog(dialog, dotnet) {
    dialog.onclose = () => dotnet.invokeMethodAsync("OnDialogClosed");
    if (!dialog.open) dialog.showModal();
  },
  closeDialog(dialog) {
    if (dialog.open) dialog.close();
  },
};

// "/" jumps to the search field, as the hint in the field says.
document.addEventListener("keydown", (event) => {
  if (event.key !== "/" || event.ctrlKey || event.metaKey || event.altKey) return;
  if (event.target.closest("input, textarea, select, [contenteditable], dialog")) return;
  const search = document.querySelector("[data-search]");
  if (search) {
    event.preventDefault();
    search.focus();
  }
});
