window.artGrader = {
    size: element => {
        const rect = element.getBoundingClientRect();
        return [rect.width, rect.height];
    },
    scrollToId: id => document.getElementById(id)?.scrollIntoView({ behavior: 'smooth', block: 'start' }),
    // Scrolls an element to the middle of the window, so that the sticky header does not hide it.
    reveal: id => document.getElementById(id)?.scrollIntoView({ behavior: 'smooth', block: 'center' }),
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
