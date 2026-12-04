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
    // The column header of the grade list stays below the exam header while rows of the list are in view, and goes
    // with the last row when that scrolls away. Sticky positioning cannot do this: the list scrolls sideways in its own
    // box, and a sticky header sticks to that box, not to the window.
    stickTableHead: table => {
        const examHead = document.querySelector('.exam-head');
        const apply = () => {
            const head = table.tHead;
            const last = table.tBodies[0]?.rows[table.tBodies[0].rows.length - 1];
            if (!table.isConnected || !head || !last) {
                return;
            }
            const stickAt = examHead ? examHead.getBoundingClientRect().bottom : 0;
            // Only the cells move, so the row group still has its place in the table.
            const rect = head.getBoundingClientRect();
            const end = last.getBoundingClientRect().bottom - rect.height;
            const offset = Math.max(0, Math.min(stickAt, end) - rect.top);
            // Set on every call: Blazor may render new cells, which start without the transform.
            head.classList.toggle('stuck', offset > 0);
            for (const cell of head.querySelectorAll('th')) {
                cell.style.transform = offset > 0 ? `translateY(${offset}px)` : '';
            }
        };
        // The exam header folds in an animation frame after the scroll event; its new size comes back here.
        const resized = new ResizeObserver(apply);
        resized.observe(table);
        if (examHead) {
            resized.observe(examHead);
        }
        window.addEventListener('scroll', apply, { passive: true });
        window.addEventListener('resize', apply);
        apply();
        return {
            dispose: () => {
                resized.disconnect();
                window.removeEventListener('scroll', apply);
                window.removeEventListener('resize', apply);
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
    // Shows the photos of a work large on top of the page. The wheel zooms around the pointer, dragging moves the
    // zoomed photo, a click without dragging or Escape closes it. Arrows switch between the photos of one work.
    zoom: (urls, texts, opener, start = 0) => {
        if (!urls.length || document.querySelector('.zoom-overlay')) {
            return;
        }
        const overlay = document.createElement('div');
        overlay.className = 'zoom-overlay';
        overlay.setAttribute('role', 'dialog');
        overlay.setAttribute('aria-modal', 'true');
        overlay.setAttribute('aria-label', texts.label);
        overlay.tabIndex = -1;
        const image = document.createElement('img');
        image.alt = texts.label;
        image.draggable = false;
        const hint = document.createElement('div');
        hint.className = 'zoom-hint';
        overlay.append(image, hint);
        const arrow = (className, label, delta) => {
            const button = document.createElement('button');
            button.type = 'button';
            button.className = `zoom-arrow ${className}`;
            button.setAttribute('aria-label', label);
            button.textContent = delta < 0 ? '‹' : '›';
            button.addEventListener('click', event => {
                event.stopPropagation();
                show(index + delta);
            });
            button.addEventListener('pointerdown', event => event.stopPropagation());
            overlay.append(button);
        };
        if (urls.length > 1) {
            arrow('prev', texts.previous, -1);
            arrow('next', texts.next, 1);
        }

        let index = 0;
        let fitWidth = 0;
        let fitHeight = 0;
        let scale = 1;
        let maxScale = 4;
        let x = 0;
        let y = 0;
        const margin = 32;

        const apply = () => {
            const width = fitWidth * scale;
            const height = fitHeight * scale;
            x = width <= innerWidth ? (innerWidth - width) / 2 : Math.min(0, Math.max(innerWidth - width, x));
            y = height <= innerHeight ? (innerHeight - height) / 2 : Math.min(0, Math.max(innerHeight - height, y));
            image.style.transform = `translate(${x}px, ${y}px) scale(${scale})`;
            overlay.classList.toggle('zoomed', scale > 1.001);
        };
        const fit = () => {
            const ratio = Math.min((innerWidth - 2 * margin) / image.naturalWidth, (innerHeight - 2 * margin) / image.naturalHeight);
            fitWidth = image.naturalWidth * ratio;
            fitHeight = image.naturalHeight * ratio;
            image.style.width = `${fitWidth}px`;
            image.style.height = `${fitHeight}px`;
            // At least 4×, and far enough to see each pixel of the photo three times as large.
            maxScale = Math.max(4, Math.min(12, 3 / ratio));
            scale = 1;
            apply();
        };
        const show = next => {
            index = (next + urls.length) % urls.length;
            hint.textContent = urls.length > 1 ? `${index + 1} / ${urls.length} · ${texts.hint}` : texts.hint;
            image.style.visibility = 'hidden';
            image.onload = () => {
                fit();
                image.style.visibility = '';
            };
            image.src = urls[index];
        };
        const zoomAt = (factor, px, py) => {
            const next = Math.min(maxScale, Math.max(1, scale * factor));
            x = px - (px - x) * (next / scale);
            y = py - (py - y) * (next / scale);
            scale = next;
            apply();
        };

        let drag = null;
        overlay.addEventListener('wheel', event => {
            event.preventDefault();
            zoomAt(Math.exp(-event.deltaY * (event.deltaMode === 1 ? 0.05 : 0.0015)), event.clientX, event.clientY);
        }, { passive: false });
        overlay.addEventListener('pointerdown', event => {
            drag = { startX: event.clientX, startY: event.clientY, x, y, moved: false };
            overlay.setPointerCapture(event.pointerId);
        });
        overlay.addEventListener('pointermove', event => {
            if (!drag) {
                return;
            }
            const dx = event.clientX - drag.startX;
            const dy = event.clientY - drag.startY;
            if (!drag.moved && Math.hypot(dx, dy) < 5) {
                return;
            }
            drag.moved = true;
            overlay.classList.add('dragging');
            x = drag.x + dx;
            y = drag.y + dy;
            apply();
        });
        overlay.addEventListener('pointerup', () => {
            const clicked = drag && !drag.moved;
            drag = null;
            overlay.classList.remove('dragging');
            if (clicked) {
                close();
            }
        });
        overlay.addEventListener('pointercancel', () => {
            drag = null;
            overlay.classList.remove('dragging');
        });

        // While the overlay is open, no key reaches the page below: on the review page, 1–4 and Enter would change levels.
        const keys = event => {
            event.stopPropagation();
            if (event.key === 'Escape') {
                close();
            } else if (event.key === 'ArrowLeft' && urls.length > 1) {
                show(index - 1);
            } else if (event.key === 'ArrowRight' && urls.length > 1) {
                show(index + 1);
            } else if (event.key === '+' || event.key === '=') {
                zoomAt(1.4, innerWidth / 2, innerHeight / 2);
            } else if (event.key === '-') {
                zoomAt(1 / 1.4, innerWidth / 2, innerHeight / 2);
            } else {
                return;
            }
            event.preventDefault();
        };
        const resize = () => fit();
        const close = () => {
            document.removeEventListener('keydown', keys, true);
            window.removeEventListener('resize', resize);
            document.documentElement.classList.remove('zoom-open');
            overlay.remove();
            opener?.focus();
        };
        document.addEventListener('keydown', keys, true);
        window.addEventListener('resize', resize);
        document.documentElement.classList.add('zoom-open');
        document.body.append(overlay);
        overlay.focus();
        show(start);
    },
    quit: () => {
        const form = document.createElement('form');
        form.method = 'post';
        form.action = '/quit';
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

// While a file is dragged over the page, the hidden file input on a collapsed document line catches the drop
// (.dragging-files in app.css). Outside a drag the input lets clicks through, so a click only opens the section.
(() => {
    const root = document.documentElement;
    const clear = () => {
        root.classList.remove('dragging-files');
        document.querySelectorAll('.sheet-collapsed-drop.drop-over').forEach(zone => zone.classList.remove('drop-over'));
    };
    document.addEventListener('dragover', event => {
        if (!event.dataTransfer?.types.includes('Files')) {
            return;
        }
        root.classList.add('dragging-files');
        const zone = event.target.closest?.('.sheet-collapsed-drop');
        document.querySelectorAll('.sheet-collapsed-drop.drop-over').forEach(other => {
            if (other !== zone) {
                other.classList.remove('drop-over');
            }
        });
        zone?.classList.add('drop-over');
    });
    document.addEventListener('dragleave', event => {
        if (!event.relatedTarget) {
            clear();
        }
    });
    // After the drop is handled by the input, not before, so the input still takes it.
    document.addEventListener('drop', () => setTimeout(clear));
    document.addEventListener('dragend', clear);
})();

// A button with data-zoom (a JSON list of photo URLs) opens the photos large. Listening on the document keeps it
// working after Blazor redraws the buttons.
document.addEventListener('click', event => {
    const button = event.target.closest('[data-zoom]');
    if (!button) {
        return;
    }
    event.preventDefault();
    event.stopPropagation();
    window.artGrader.zoom(JSON.parse(button.dataset.zoom), {
        label: button.dataset.zoomLabel ?? '',
        hint: button.dataset.zoomHint ?? '',
        previous: button.dataset.zoomPrevious ?? '',
        next: button.dataset.zoomNext ?? '',
    }, button, Number(button.dataset.zoomStart ?? 0));
});
