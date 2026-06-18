// External Prompt Queue Implementation

let externalQueueCache = [];

function loadExternalQueue() {
    genericRequest('GetExternalQueue', {}, data => {
        if (data && data.queue) {
            externalQueueCache = data.queue;
            renderExternalQueue();
        }
    });
}

function clearExternalQueue() {
    genericRequest('ClearExternalQueue', {}, data => {
        if (data.success) {
            externalQueueCache = [];
            renderExternalQueue();
        }
    });
}

let externalQueueTemplates = [];

function initQueueTemplates() {
    genericRequest('GetSharedTemplates', {}, data => {
        if (data && data.templates) {
            externalQueueTemplates = Object.entries(data.templates).map(([name, prompt]) => ({ name, prompt }));
            let sel = document.getElementById('queue_template_selector');
            if (!sel) return;
            sel.innerHTML = '<option value="">-- Select Template --</option>';
            externalQueueTemplates.forEach((t, i) => {
                let opt = document.createElement('option');
                opt.value = i;
                opt.innerText = t.name;
                sel.appendChild(opt);
            });
        }
    });
}

function onQueueTemplateSelected() {
    let sel = document.getElementById('queue_template_selector');
    let box = document.getElementById('queue_append_prompt');
    if (!sel || !box) return;
    let idx = parseInt(sel.value);
    if (!isNaN(idx) && idx >= 0 && idx < externalQueueTemplates.length) {
        let t = externalQueueTemplates[idx];
        let current = box.value.trim();
        
        // Check if current is empty or matches an existing template
        let isDefaultOrTemplate = current === "";
        if (!isDefaultOrTemplate) {
            for (let tpl of externalQueueTemplates) {
                if (current === tpl.prompt) {
                    isDefaultOrTemplate = true;
                    break;
                }
            }
        }
        
        if (isDefaultOrTemplate) {
            box.value = t.prompt;
        } else {
            box.value = current + ", " + t.prompt;
        }
    }
}

function appendExternalQueue() {
    let box = document.getElementById('queue_append_prompt');
    if (!box || !box.value.trim()) return;
    genericRequest('AppendToQueue', { prompt: box.value.trim() }, data => {
        if (data.success) {
            box.value = '';
            loadExternalQueue();
        }
    });
}

function removeExternalQueueItem(index) {
    genericRequest('RemoveFromQueue', { index: index }, data => {
        if (data.success) {
            loadExternalQueue();
        }
    });
}

let lastRenderedExternalQueueString = null;

function renderExternalQueue() {
    let listDiv = document.getElementById('prompt_queue_list');
    let countLabel = document.getElementById('queue_count_label');
    if (!listDiv) return;
    
    if (countLabel) countLabel.innerText = `Total: ${externalQueueCache.length}`;
    
    let currentHash = JSON.stringify(externalQueueCache);
    if (currentHash === lastRenderedExternalQueueString) {
        return; // Skip rendering if no change
    }
    lastRenderedExternalQueueString = currentHash;
    
    listDiv.innerHTML = '';
    
    if (externalQueueCache.length === 0) {
        listDiv.innerHTML = '<i class="text-muted">Queue is empty.</i>';
        return;
    }
    
    for (let i = 0; i < externalQueueCache.length; i++) {
        let item = externalQueueCache[i];
        let entry = document.createElement('div');
        entry.className = 'queue-item card bg-secondary text-light mb-2';
        
        let cardBody = document.createElement('div');
        cardBody.className = 'card-body p-2 d-flex justify-content-between align-items-start';
        
        let textDiv = document.createElement('div');
        textDiv.innerText = item.prompt;
        textDiv.style = 'flex-grow: 1; word-break: break-all; margin-right: 10px; font-size: 0.9em;';
        
        let btn = document.createElement('button');
        btn.className = 'btn btn-sm btn-danger';
        btn.innerText = 'X';
        btn.onclick = () => removeExternalQueueItem(i);
        
        cardBody.appendChild(textDiv);
        cardBody.appendChild(btn);
        entry.appendChild(cardBody);
        
        listDiv.appendChild(entry);
    }
}

// Call init when script loads
setTimeout(initQueueTemplates, 1000);


async function runExternalQueue(limit) {
    if (externalQueueCache.length === 0) return;
    
    let promptBox = document.getElementById('alt_prompt_textbox');
    let itemsToRun = (limit === undefined || isNaN(limit) || limit <= 0) ? externalQueueCache.length : Math.min(limit, externalQueueCache.length);
    
    // Disable run buttons while running to prevent double-clicks
    let runBtns = document.querySelectorAll('#Prompt-Queue-Tab .btn-success, #Prompt-Queue-Tab .btn-primary');
    runBtns.forEach(b => b.disabled = true);
    
    try {
        for (let i = 0; i < itemsToRun; i++) {
            // We always read index 0 because we pop it after dispatching
            if (externalQueueCache.length === 0) break;
            let item = externalQueueCache[0];
            
            // Inject the prompt
            promptBox.value = item.prompt;
            promptBox.dispatchEvent(new Event('input'));
            
            // Wait slightly for any debounce
            await new Promise(r => setTimeout(r, 200));
            
            // Fire generate button (triggers the generation request)
            document.getElementById('alt_generate_button').click();
            
            // Pop it from external queue API
            await new Promise(r => {
                genericRequest('RemoveFromQueue', { index: 0 }, data => {
                    if (data.success) {
                        externalQueueCache.shift();
                        lastRenderedExternalQueueString = null; // force re-render
                        renderExternalQueue();
                    }
                    r();
                });
            });
            
            // Wait a bit before firing the next one to avoid hammering
            await new Promise(r => setTimeout(r, 1000));
        }
    } finally {
        runBtns.forEach(b => b.disabled = false);
    }
}

// Auto-refresh the queue periodically
setInterval(() => {
    let queueTab = document.getElementById('Prompt-Queue-Tab');
    if (queueTab && queueTab.classList.contains('active')) {
        loadExternalQueue();
    }
}, 5000);
