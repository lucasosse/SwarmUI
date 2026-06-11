import json
import os
import argparse
import tkinter as tk
from tkinter import messagebox, ttk

# Paths
DATA_DIR = os.path.join(os.path.dirname(__file__), "..", "Data")
QUEUE_FILE = os.path.join(DATA_DIR, "PromptQueue.json")
TEMPLATES_FILE = os.path.join(DATA_DIR, "QuickTemplates.json")

DEFAULT_TEMPLATE_TEXT = "masterpiece, best quality, newest, khyle, ebora, karasuchan, , , , <lora:eboraCIVITAI:0.3>, <lora:KarasuChanIllustriousXL-byKonan:0.7>, <lora:Khyle-Illustrious:1.4>"

def load_templates():
    if os.path.exists(TEMPLATES_FILE):
        try:
            with open(TEMPLATES_FILE, "r", encoding="utf-8") as f:
                return json.load(f)
        except:
            pass
    return {}

def load_queue():
    if os.path.exists(QUEUE_FILE):
        with open(QUEUE_FILE, "r", encoding="utf-8") as f:
            try:
                return json.load(f)
            except:
                pass
    return []

def save_queue(queue):
    os.makedirs(os.path.dirname(QUEUE_FILE), exist_ok=True)
    with open(QUEUE_FILE, "w", encoding="utf-8") as f:
        json.dump(queue, f, indent=4)

def append_to_queue(prompt):
    queue = load_queue()
    queue.append({"prompt": prompt})
    save_queue(queue)
    return queue

def run_gui():
    root = tk.Tk()
    root.title("SwarmUI Prompt Queue Manager")
    root.geometry("900x500")
    
    # Templates Frame
    frame_left = tk.Frame(root)
    frame_left.pack(side=tk.LEFT, fill=tk.BOTH, expand=True, padx=10, pady=10)
    
    templates = load_templates()
    template_names = list(templates.keys())
    template_names.insert(0, "Personal Default")
    
    tk.Label(frame_left, text="1. Select Template to Prefill:", font=("Arial", 10, "bold")).pack(pady=(0, 5))
    template_var = tk.StringVar(value=template_names[0])
    dropdown = ttk.Combobox(frame_left, textvariable=template_var, values=template_names, state="readonly", width=40)
    dropdown.pack(pady=5)
    
    tk.Label(frame_left, text="2. Edit Prompt:", font=("Arial", 10, "bold")).pack(pady=(10, 5))
    text_box = tk.Text(frame_left, height=15, width=40)
    text_box.pack(fill=tk.BOTH, expand=True, pady=5)
    
    def on_template_select(event):
        selected = template_var.get()
        template_text = DEFAULT_TEMPLATE_TEXT
        if selected != "Personal Default" and selected in templates:
            template_text = templates[selected]
        
        # Prefill the textbox
        current = text_box.get("1.0", tk.END).strip()
        if current == "" or current == DEFAULT_TEMPLATE_TEXT or current in templates.values():
            text_box.delete("1.0", tk.END)
            text_box.insert(tk.END, template_text)
        else:
            text_box.insert(tk.END, ", " + template_text)
            
    dropdown.bind("<<ComboboxSelected>>", on_template_select)
    text_box.insert(tk.END, DEFAULT_TEMPLATE_TEXT)
    
    # Queue Frame
    frame_right = tk.Frame(root)
    frame_right.pack(side=tk.RIGHT, fill=tk.BOTH, expand=True, padx=10, pady=10)
    
    tk.Label(frame_right, text="Current Queue:", font=("Arial", 10, "bold")).pack(pady=(0, 5))
    
    list_frame = tk.Frame(frame_right)
    list_frame.pack(fill=tk.BOTH, expand=True)
    
    scrollbar = tk.Scrollbar(list_frame)
    scrollbar.pack(side=tk.RIGHT, fill=tk.Y)
    
    queue_listbox = tk.Listbox(list_frame, yscrollcommand=scrollbar.set, selectmode=tk.EXTENDED)
    queue_listbox.pack(side=tk.LEFT, fill=tk.BOTH, expand=True)
    scrollbar.config(command=queue_listbox.yview)
    
    def refresh_queue_list():
        queue_listbox.delete(0, tk.END)
        q = load_queue()
        for idx, item in enumerate(q):
            prompt_str = item.get("prompt", "")
            display_str = prompt_str[:80] + ("..." if len(prompt_str) > 80 else "")
            queue_listbox.insert(tk.END, f"{idx+1}: {display_str}")
            
    refresh_queue_list()
    
    def on_submit():
        prompt = text_box.get("1.0", tk.END).strip()
        if prompt:
            append_to_queue(prompt)
            refresh_queue_list()
            text_box.delete("1.0", tk.END)
            on_template_select(None)
        else:
            messagebox.showwarning("Warning", "Prompt cannot be empty.")
            
    btn = tk.Button(frame_left, text="Append to Queue ->", command=on_submit, bg="green", fg="white", font=("Arial", 12, "bold"))
    btn.pack(pady=10)
    
    def on_remove():
        selections = queue_listbox.curselection()
        if not selections:
            return
            
        q = load_queue()
        for idx in sorted(selections, reverse=True):
            del q[idx]
        
        save_queue(q)
        refresh_queue_list()

    btn_remove = tk.Button(frame_right, text="Remove Selected", command=on_remove, bg="red", fg="white")
    btn_remove.pack(pady=10)

    def on_double_click(event):
        selections = queue_listbox.curselection()
        if not selections:
            return
        idx = selections[0]
        q = load_queue()
        prompt_str = q[idx].get("prompt", "")
        messagebox.showinfo(f"Queue Item {idx+1}", prompt_str)

    queue_listbox.bind("<Double-1>", on_double_click)

    root.mainloop()

def main():
    parser = argparse.ArgumentParser(description="Append a prompt to SwarmUI PromptQueue")
    parser.add_argument("prompt", type=str, nargs='?', help="The base prompt to append (Optional, if omitted GUI launches)")
    parser.add_argument("--template", type=str, help="The name of the template to use")
    args = parser.parse_args()

    if args.prompt:
        templates = load_templates()
        template_text = DEFAULT_TEMPLATE_TEXT
        if args.template and args.template in templates:
            template_text = templates[args.template]
            
        full_prompt = f"{args.prompt}, {template_text}"
        queue = append_to_queue(full_prompt)
        print(f"Successfully appended to queue! Total items in queue: {len(queue)}")
    else:
        run_gui()

if __name__ == "__main__":
    main()
