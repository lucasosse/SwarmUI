// Shared quick templates implementation
let sharedTemplatesCache = {};

function loadQuickTemplates() {
    genericRequest('GetSharedTemplates', {}, data => {
        if (data && data.templates) {
            sharedTemplatesCache = data.templates;
            updateQuickTemplatesDropdown();
        }
    });
}

function saveQuickTemplates() {
    genericRequest('SaveSharedTemplates', { templates: sharedTemplatesCache }, data => {
        if (!data.success) {
            console.error("Failed to save templates.");
        }
    });
}

function updateQuickTemplatesDropdown() {
    let dropdown = document.getElementById('quick_templates_dropdown');
    if (!dropdown) return;
    
    // clear existing options
    while (dropdown.options.length > 1) {
        dropdown.remove(1);
    }
    
    for (let name of Object.keys(sharedTemplatesCache)) {
        let opt = document.createElement('option');
        opt.value = name;
        opt.innerText = name;
        dropdown.appendChild(opt);
    }
}

function saveQuickTemplate() {
    let name = prompt("Enter a name for this template:");
    if (!name) return;
    
    let promptText = document.getElementById('alt_prompt_textbox').value;
    
    sharedTemplatesCache[name] = promptText;
    saveQuickTemplates();
    updateQuickTemplatesDropdown();
}

function applyQuickTemplate() {
    let dropdown = document.getElementById('quick_templates_dropdown');
    let name = dropdown.value;
    if (!name) return;
    
    if (sharedTemplatesCache[name]) {
        let promptBox = document.getElementById('alt_prompt_textbox');
        promptBox.value = sharedTemplatesCache[name];
        promptBox.dispatchEvent(new Event('input'));
    }
    // reset dropdown
    dropdown.value = "";
}

document.addEventListener("DOMContentLoaded", () => {
    setTimeout(loadQuickTemplates, 1000);
});
