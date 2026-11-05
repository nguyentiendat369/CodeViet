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
    document.querySelectorAll('form[data-confirm]').forEach(form => form.addEventListener('submit', event => {
        if (!window.confirm(form.dataset.confirm)) event.preventDefault();
    }));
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
            try { await navigator.clipboard.writeText(source.textContent); notify(button.dataset.copied || 'Đã sao chép code.'); }
            catch { notify('Chọn đoạn chữ và nhấn Ctrl+C để sao chép.'); }
        });
    });
    // Colors C# and Java code without a parser: a name's kind comes from its neighbours and the types
    // declared in the same block, so in Console.WriteLine(...) Console is a type and WriteLine a method.
    const keywords = {
        'C#': new Set('abstract as async await base bool break byte case catch char checked class const continue decimal default delegate do double dynamic else enum event explicit extern finally fixed float for foreach get goto if implicit in int interface internal is lock long nameof namespace new object operator out override params private protected public readonly ref return sbyte sealed set short sizeof stackalloc static string struct switch this throw try typeof uint ulong unchecked unsafe ushort using var virtual void volatile when where while yield'.split(' ')),
        Java: new Set('abstract assert boolean break byte case catch char class const continue default do double else enum extends final finally float for goto if implements import instanceof int interface long native new package private protected public return short static strictfp super switch synchronized this throw throws transient try var void volatile while'.split(' '))
    };
    const lexer = /(?<comment>\/\/[^\n]*|\/\*[\s\S]*?(?:\*\/|$))|(?<string>"""[\s\S]*?(?:"""|$)|(?:\$@|@\$|@)"(?:[^"]|"")*"?|\$?"(?:[^"\\\n]|\\.)*"?|'(?:[^'\\\n]|\\.)*'?)|(?<keyword>@[\p{L}_][\p{L}\p{N}_]*)|(?<number>\b(?:0[xX][\dA-Fa-f_]+|0[bB][01_]+|\d[\d_]*(?:\.\d[\d_]*)?(?:[eE][+-]?\d+)?)[uUlLfFdDmM]*)|(?<word>[\p{L}_][\p{L}\p{N}_]*)/gu;
    function wordKind(code, start, word, words, declared) {
        if (word === 'true' || word === 'false' || word === 'null') return 'number';
        if (words.has(word)) return 'keyword';
        const lineStart = code.lastIndexOf('\n', start - 1) + 1, lineEnd = code.indexOf('\n', start);
        if (/^\s*(?:using|import|package|namespace)\s+(?:static\s+)?[\p{L}\p{N}_.*\s=]+;?\s*$/u.test(code.slice(lineStart, lineEnd < 0 ? code.length : lineEnd))) return null;
        const before = code.slice(Math.max(lineStart, start - 200), start);
        const after = code.slice(start + word.length, start + word.length + 200);
        const next = after.trimStart().charAt(0);
        if (before.trimEnd().endsWith('.')) return next === '(' ? 'function' : null;
        if (declared.has(word) || /(?:\b(?:new|is|as|instanceof)\s+|\b(?:catch|typeof|sizeof|default)\s*\(\s*)$/.test(before) || /\b(?:class|struct|interface|enum|extends|implements|throws)\b[^{};()=]*$/.test(before)) return 'type';
        if (next === '(') return 'function';
        if (!/^\p{Lu}/u.test(word)) return null;
        const generic = /^<[\p{L}\p{N}_\s,.?\[\]<>]*>/u.exec(after);
        if (generic) return after.slice(generic[0].length).trimStart().startsWith('(') ? 'function' : 'type';
        if (/^(?:\.|\[[\s,]*\])/.test(after) || before.endsWith('<') || /^\s*[>,]/.test(after) && /<[^<>;(){}=]*$/.test(before)) return 'type';
        const nextWord = /^\s+([\p{L}_][\p{L}\p{N}_]*)/u.exec(after);
        return nextWord && !words.has(nextWord[1]) ? 'type' : null;
    }
    function highlight(block, words) {
        const code = block.textContent;
        const declared = new Set(Array.from(code.matchAll(/\b(?:class|struct|interface|enum)\s+([\p{L}_][\p{L}\p{N}_]*)/gu), match => match[1]));
        const tokens = document.createDocumentFragment();
        let plain = 0;
        for (const match of code.matchAll(lexer)) {
            const kind = match.groups.word ? wordKind(code, match.index, match[0], words, declared) : Object.keys(match.groups).find(name => match.groups[name] !== undefined);
            if (!kind) continue;
            if (match.index > plain) tokens.append(code.slice(plain, match.index));
            const span = document.createElement('span');
            span.className = 'tok-' + kind;
            span.textContent = match[0];
            tokens.append(span);
            plain = match.index + match[0].length;
        }
        if (plain < code.length) tokens.append(code.slice(plain));
        block.replaceChildren(tokens);
    }
    document.querySelectorAll('.code-panel pre > code').forEach(block => {
        const owner = block.closest('[data-language]');
        if (owner && keywords[owner.dataset.language]) highlight(block, keywords[owner.dataset.language]);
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
    // A submission the judge has not finished asks for its status until it is final.
    document.querySelectorAll('[data-status-url]').forEach(badge => {
        if (!['AwaitingJudge', 'Judging'].includes(badge.dataset.submissionStatus)) return;
        let tries = 0;
        const poll = async () => {
            try {
                const state = await (await fetch(badge.dataset.statusUrl, { credentials: 'same-origin' })).json();
                badge.textContent = state.label;
                badge.className = 'status-badge ' + state.tone;
                if (!state.pending) {
                    if (badge.hasAttribute('data-reload-when-judged')) window.location.reload();
                    return;
                }
            } catch { /* The next poll tries again. */ }
            if (++tries < 400) setTimeout(poll, 1500);
        };
        setTimeout(poll, 1500);
    });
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
    const runButton = document.querySelector('[data-run-code]');
    const runPanel = document.getElementById('run-panel');
    if (!runButton || !runPanel) return;
    const runStatus = runPanel.querySelector('[data-run-status]');
    const runBody = runPanel.querySelector('[data-run-body]');
    const element = (tag, className, text) => {
        const node = document.createElement(tag);
        if (className) node.className = className;
        if (text !== undefined) node.textContent = text;
        return node;
    };
    const ioBlock = (title, text) => {
        const block = element('div');
        block.append(element('h3', '', title), element('pre', '', text));
        return block;
    };
    function showRun(state) {
        runStatus.textContent = state.label;
        runStatus.className = 'status-badge ' + state.tone;
        runBody.replaceChildren();
        if (state.pending) {
            runBody.append(element('p', 'small muted', 'Máy chấm đang chạy code với các test mẫu…'));
            return;
        }
        if (state.message) {
            runBody.append(element('h3', 'run-message-title', state.status === 'CompilationError' ? 'Lỗi biên dịch' : 'Thông báo từ máy chấm'));
            runBody.append(element('pre', 'judge-message', state.message));
        }
        (state.results || []).forEach((result, index) => {
            const item = element('div', 'test-result');
            const head = element('div', 'test-result-head');
            head.append(element('strong', '', 'Test mẫu ' + (index + 1)), element('span', 'status-badge ' + (result.status === 'Accepted' ? 'accepted' : 'failed'), result.label), element('span', 'small muted', result.timeMs + ' ms'));
            const grid = element('div', 'sample-grid test-io');
            grid.append(ioBlock('ĐẦU VÀO', result.input || 'Không có dữ liệu'), ioBlock('KẾT QUẢ ĐÚNG', result.expected), ioBlock('CODE CỦA BẠN IN RA', result.output + (result.error ? '\n' + result.error : '')));
            item.append(head, grid);
            runBody.append(item);
        });
    }
    runButton.addEventListener('click', async () => {
        saveDraft();
        runButton.disabled = true;
        runPanel.hidden = false;
        showRun({ label: 'Đang gửi', tone: 'pending', pending: true });
        try {
            const response = await fetch(runButton.dataset.runCode, { method: 'POST', body: new FormData(document.getElementById('submission-form')), credentials: 'same-origin' });
            const started = await response.json();
            if (!response.ok) throw new Error(started.error || 'Không gửi được code.');
            // A busy judge can take a while: this waits two minutes before saying it has not answered.
            for (let tries = 0; tries < 160; tries++) {
                await new Promise(resolve => setTimeout(resolve, tries === 0 ? 400 : 750));
                const state = await (await fetch(started.url, { credentials: 'same-origin' })).json();
                showRun(state);
                if (!state.pending) return;
            }
            showRun({ label: 'Chưa có kết quả', tone: 'system', pending: false, message: 'Máy chấm chưa phản hồi. Hãy chắc rằng CodeViet.Judge đang chạy.' });
        } catch (error) {
            showRun({ label: 'Không chạy được', tone: 'system', pending: false, message: error.message });
        } finally {
            runButton.disabled = false;
        }
    });
})();
