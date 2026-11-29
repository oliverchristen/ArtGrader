window.artGrader = {
    size: element => {
        const rect = element.getBoundingClientRect();
        return [rect.width, rect.height];
    },
    scrollToId: id => document.getElementById(id)?.scrollIntoView({ behavior: 'smooth', block: 'start' }),
    // Scrolls an element to the middle of the window, so that the sticky header does not hide it.
    reveal: id => document.getElementById(id)?.scrollIntoView({ behavior: 'smooth', block: 'center' }),
    // While scrolling down, the top of the exam header (path, title, class, date) folds away bit by bit until only the
    // steps are left. The header's bottom margin grows by what the top loses, so the page below does not move and its
    // height stays the same; otherwise a short page could jump between folded and open at its end.
    foldExamHead: head => {
        const top = head.querySelector('.exam-head-top');
        const root = document.documentElement;
        let natural = 0;
        let baseMargin = 0;
        let frame = 0;
        const measure = () => {
            top.style.height = '';
            head.style.marginBottom = '';
            natural = top.scrollHeight;
            baseMargin = parseFloat(getComputedStyle(head).marginBottom) || 0;
        };
        const apply = () => {
            frame = 0;
            const folded = natural === 0 ? 0 : Math.min(1, Math.max(0, window.scrollY / natural));
            const lost = natural * folded;
            top.style.height = `${natural - lost}px`;
            top.style.opacity = `${Math.max(0, 1 - folded * 1.6)}`;
            top.style.visibility = folded >= 1 ? 'hidden' : '';
            head.style.marginBottom = `${baseMargin + lost}px`;
            root.style.setProperty('--exam-head-bottom', `${Math.round(head.getBoundingClientRect().bottom)}px`);
        };
        const schedule = () => {
            if (!frame) {
                frame = requestAnimationFrame(apply);
            }
        };
        const resize = () => {
            measure();
            apply();
        };
        measure();
        apply();
        window.addEventListener('scroll', schedule, { passive: true });
        window.addEventListener('resize', resize);
        return {
            dispose: () => {
                window.removeEventListener('scroll', schedule);
                window.removeEventListener('resize', resize);
                root.style.removeProperty('--exam-head-bottom');
            },
        };
    },
    // The keys of the review page. Keys typed into a field, keys with Ctrl, Alt or Cmd, and keys while a dialog is open
    // stay with the page. Enter on a button or link stays with that button or link, except on a level button: after a
    // click on a level, Enter completes the work.
    listenToReviewKeys: page => {
        const handled = ['1', '2', '3', '4', 'ArrowUp', 'ArrowDown', 'ArrowLeft', 'ArrowRight', 'Enter'];
        const listener = event => {
            const target = event.target;
            if (event.ctrlKey || event.altKey || event.metaKey || event.repeat || !handled.includes(event.key)) {
                return;
            }
            if (target.closest('input, textarea, select, [contenteditable="true"], .mud-dialog, .mud-popover')) {
                return;
            }
            if (event.key === 'Enter' && target.closest('button, a, [role="button"]') && !target.closest('.levels')) {
                return;
            }
            event.preventDefault();
            page.invokeMethodAsync('OnKeyAsync', event.key);
        };
        document.addEventListener('keydown', listener);
        return { dispose: () => document.removeEventListener('keydown', listener) };
    },
    quit: () => {
        const form = document.createElement('form');
        form.method = 'post';
        form.action = '/beenden';
        document.body.appendChild(form);
        form.submit();
    },
    // During an update: reload this tab as soon as the new ArtGrader answers. It does not return the loop, so that the
    // server does not wait for it.
    reloadAfterUpdate: () => {
        if (window.artGraderReloading) {
            return;
        }
        window.artGraderReloading = true;
        let stopped = false;
        const check = async () => {
            let running = false;
            try {
                const answer = await fetch('/api/ping', { cache: 'no-store' });
                running = answer.ok && (await answer.text()) === 'ArtGrader';
            } catch {
                running = false;
            }
            if (!running) {
                stopped = true;
            } else if (stopped) {
                location.reload();
                return;
            }
            setTimeout(check, 1000);
        };
        setTimeout(check, 1000);
    },
};
