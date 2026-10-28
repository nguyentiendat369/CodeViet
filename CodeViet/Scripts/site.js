(function () {
    'use strict';
    const toast = document.getElementById('toast');
    let toastTimer;
    function notify(message) {
        if (!toast) return;
        toast.textContent = message;
        toast.classList.add('visible');
        clearTimeout(toastTimer);
        toastTimer = setTimeout(() => toast.classList.remove('visible'), 3000);
    }
    const lessonMenu = document.querySelector('.lesson-menu');
    if (lessonMenu && window.matchMedia('(max-width: 640px)').matches) lessonMenu.open = false;
    const toggle = document.querySelector('.nav-toggle');
    if (toggle) {
        toggle.addEventListener('click', function () {
            const open = toggle.getAttribute('aria-expanded') !== 'true';
            toggle.setAttribute('aria-expanded', String(open));
            document.querySelector('.site-header').classList.toggle('nav-open', open);
        });
        document.addEventListener('keydown', function (event) {
            if (event.key === 'Escape') {
                toggle.setAttribute('aria-expanded', 'false');
                document.querySelector('.site-header').classList.remove('nav-open');
            }
        });
    }
    document.querySelectorAll('[data-dismiss]').forEach(button => button.addEventListener('click', () => button.parentElement.remove()));
    document.querySelectorAll('[data-show-password]').forEach(button => {
        button.addEventListener('click', () => {
            const input = button.parentElement.querySelector('input');
            const show = input.type === 'password';
            input.type = show ? 'text' : 'password';
            button.textContent = show ? 'Ẩn' : 'Hiện';
            button.setAttribute('aria-label', show ? 'Ẩn mật khẩu' : 'Hiện mật khẩu');
        });
    });
    document.querySelectorAll('[data-copy]').forEach(button => {
        button.addEventListener('click', async () => {
            const source = document.getElementById(button.dataset.copy);
            try { await navigator.clipboard.writeText(source.textContent); notify('Đã sao chép code.'); }
            catch { notify('Chọn đoạn code và nhấn Ctrl+C để sao chép.'); }
        });
    });
    const tabs = Array.from(document.querySelectorAll('[data-tab]'));
    function openTab(button) {
        tabs.forEach(tab => tab.setAttribute('aria-selected', String(tab === button)));
        document.querySelectorAll('.tab-panel').forEach(panel => { panel.hidden = panel.id !== button.dataset.tab; });
    }
    tabs.forEach((button, index) => {
        button.addEventListener('click', () => openTab(button));
        button.addEventListener('keydown', event => {
            if (!['ArrowLeft', 'ArrowRight', 'Home', 'End'].includes(event.key)) return;
            event.preventDefault();
            const target = event.key === 'Home' ? 0 : event.key === 'End' ? tabs.length - 1 : (index + (event.key === 'ArrowRight' ? 1 : -1) + tabs.length) % tabs.length;
            openTab(tabs[target]); tabs[target].focus();
        });
    });
    const courseFilter = document.querySelector('.course-filter-form select[name="course"]');
    if (courseFilter) {
        courseFilter.addEventListener('change', () => {
            const chapterFilter = courseFilter.form.querySelector('select[name="chapter"]');
            if (chapterFilter) chapterFilter.value = '';
            if (courseFilter.form.requestSubmit) courseFilter.form.requestSubmit();
            else courseFilter.form.submit();
        });
    }
    const editor = document.querySelector('[data-code-editor]');
    if (!editor) return;
    const numbers = document.querySelector('.line-numbers');
    const status = document.getElementById('draft-status');
    let saveTimer;
    function renderLines() { numbers.textContent = Array.from({ length: editor.value.split('\n').length }, (_, i) => i + 1).join('\n'); }
    function saveDraft() {
        try { localStorage.setItem(editor.dataset.draftKey, editor.value); status.textContent = 'Đã lưu bản nháp trên trình duyệt'; }
        catch { status.textContent = 'Trình duyệt không cho phép lưu bản nháp'; }
    }
    try {
        const saved = localStorage.getItem(editor.dataset.draftKey);
        if (saved !== null && saved.length <= 20000) { editor.value = saved; status.textContent = 'Đã khôi phục bản nháp của bạn'; }
    } catch { /* Editing and server submission still work without browser storage. */ }
    editor.addEventListener('input', () => { renderLines(); clearTimeout(saveTimer); saveTimer = setTimeout(saveDraft, 400); });
    editor.addEventListener('scroll', () => { numbers.scrollTop = editor.scrollTop; });
    editor.addEventListener('keydown', event => {
        if (event.key === 'Tab') {
            event.preventDefault();
            const start = editor.selectionStart, end = editor.selectionEnd;
            if (editor.value.length - (end - start) + 4 > 20000) return;
            editor.setRangeText('    ', start, end, 'end');
            editor.dispatchEvent(new Event('input'));
        }
        if ((event.ctrlKey || event.metaKey) && event.key.toLowerCase() === 's') { event.preventDefault(); saveDraft(); }
    });
    document.querySelector('[data-reset-editor]').addEventListener('click', () => {
        if (editor.value !== editor.dataset.starter && !window.confirm('Khôi phục code mẫu sẽ thay bản nháp hiện tại. Tiếp tục?')) return;
        editor.value = editor.dataset.starter;
        renderLines(); saveDraft(); editor.focus();
    });
    document.getElementById('submission-form').addEventListener('submit', saveDraft);
    renderLines();
})();
