window.artGrader = {
    size: element => {
        const rect = element.getBoundingClientRect();
        return [rect.width, rect.height];
    },
    scrollToId: id => document.getElementById(id)?.scrollIntoView({ behavior: 'smooth', block: 'start' }),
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
