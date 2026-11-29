using System.Text.Json;
using ArtGrader.Core.Localization;
using ArtGrader.Core.Images;
using ArtGrader.Web.Services;
using static ArtGrader.Core.Localization.Texts;

namespace ArtGrader.Web.PhoneUpload;

/// <summary>The page the phone opens from the QR code. It loads nothing else: script and styles are inline.</summary>
public static class PhonePage
{
    private static readonly Lazy<string> Crypto = new(() =>
    {
        using var stream = typeof(PhonePage).Assembly.GetManifestResourceStream("phone-crypto.js")!;
        return new StreamReader(stream).ReadToEnd();
    });

    private const string Style = """
        :root { color-scheme: light; }
        * { box-sizing: border-box; }
        body { margin: 0; background: var(--bg); color: var(--ink);
               font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", "Helvetica Neue", Arial, sans-serif; }
        main { max-width: 34rem; margin: 0 auto; padding: 20px 16px 40px; }
        h1 { font-size: 1.6rem; font-weight: 800; letter-spacing: -0.02em; margin: 4px 0 6px; }
        p { color: var(--ink-soft); line-height: 1.45; margin: 0 0 14px; }
        .work { font-weight: 700; font-size: 1.1rem; margin: 18px 0 10px; }
        .actions { display: grid; gap: 10px; }
        label.button, button { display: flex; align-items: center; justify-content: center; gap: 8px; min-height: 56px;
               border-radius: var(--radius); border: 2px solid var(--ink); font: inherit; font-weight: 700; font-size: 1.05rem;
               background: var(--card); color: var(--ink); padding: 0 16px; cursor: pointer; }
        label.primary { background: var(--ink); color: var(--card); }
        button:disabled { opacity: .35; }
        input[type=file] { display: none; }
        .status { margin: 14px 0 0; min-height: 1.4em; color: var(--ink-soft); }
        .error { color: var(--error); font-weight: 600; }
        .photos { display: grid; grid-template-columns: repeat(4, 1fr); gap: 6px; margin-top: 14px; }
        .photo { position: relative; aspect-ratio: 1; border-radius: 8px; overflow: hidden; background: var(--line); }
        .photo img { width: 100%; height: 100%; object-fit: cover; }
        .photo span { position: absolute; right: 4px; bottom: 4px; background: var(--card); border-radius: 999px;
               font-size: .8rem; line-height: 1; padding: 4px 6px; }
        .photo.failed img { opacity: .35; }
        """;

    public static string Html(string sessionId, PhoneTarget target = PhoneTarget.Works, PageColors? colors = null)
    {
        var works = target == PhoneTarget.Works;
        var (heading, intro) = target switch
        {
            PhoneTarget.Task => (T("Photos of the task"), T("Photograph each page of the task sheet. The pages appear on the computer, where you can black out the school's name.")),
            PhoneTarget.Lesson => (T("Photos of the teaching material"), T("Photograph each page. The pages appear on the computer, where you can black out the school's name.")),
            PhoneTarget.Rubric => (T("Photos of the assessment sheet"), T("Photograph each page of the assessment sheet. The pages appear on the computer, where you can black out the school's name.")),
            PhoneTarget.ClassList => (T("Photo of the class list"), T("Photograph the class list. The local model on the computer reads the names; the photo is not kept.")),
            _ => (T("Photos for ArtGrader"), T("Photograph each work. When a work is complete, tap «Next work». The photos appear on the computer.")),
        };
        var texts = JsonSerializer.Serialize(new Dictionary<string, string>
        {
            ["work"] = T("Work {0}"),
            ["sent"] = T("{0} photos sent"),
            ["sending"] = T("Sending …"),
            ["badLink"] = T("The link is not complete. Scan the QR code on the computer again."),
            ["unreachable"] = T("ArtGrader cannot be reached. Is the phone in the same WLAN as the computer?"),
            ["failed"] = T("Not sent"),
        });
        var config = JsonSerializer.Serialize(new { session = sessionId, maxSide = ImagePreprocessor.StorageMaxSide, works });
        var workLine = works ? """<div class="work" id="work"></div>""" : "";
        var nextButton = works ? $"""<button id="next" type="button" disabled>{Encode(T("Next work"))}</button>""" : "";
        return $$"""
            <!doctype html>
            <html lang="{{Language.HtmlLang}}">
            <head>
              <meta charset="utf-8" />
              <meta name="viewport" content="width=device-width, initial-scale=1" />
              <meta name="referrer" content="no-referrer" />
              <title>ArtGrader</title>
              <style>{{(colors ?? PageColors.Atelier).CssVariables()}}{{Style}}</style>
            </head>
            <body>
              <main>
                <h1>{{Encode(heading)}}</h1>
                <p>{{Encode(intro)}}</p>
                {{workLine}}
                <div class="actions">
                  <label class="button primary">{{Encode(T("Take photo"))}}<input id="camera" type="file" accept="image/jpeg" capture="environment" /></label>
                  <label class="button">{{Encode(T("Choose from photos"))}}<input id="library" type="file" accept="image/jpeg" multiple /></label>
                  {{nextButton}}
                </div>
                <div class="status" id="status" role="status" aria-live="polite"></div>
                <div class="photos" id="photos"></div>
              </main>
              <script>{{Crypto.Value}}</script>
              <script>{{Script(texts, config)}}</script>
            </body>
            </html>
            """;
    }

    public static string Ended(PageColors? colors = null) => $$"""
        <!doctype html>
        <html lang="{{Language.HtmlLang}}">
        <head>
          <meta charset="utf-8" />
          <meta name="viewport" content="width=device-width, initial-scale=1" />
          <title>ArtGrader</title>
          <style>{{(colors ?? PageColors.Atelier).CssVariables()}}{{Style}}</style>
        </head>
        <body>
          <main>
            <h1>{{Encode(T("This connection has ended"))}}</h1>
            <p>{{Encode(T("The connection to ArtGrader has ended. Scan the QR code on the computer again."))}}</p>
          </main>
        </body>
        </html>
        """;

    private static string Encode(string text) => System.Net.WebUtility.HtmlEncode(text);

    private static string Script(string texts, string config) => $$"""
        (() => {
            const texts = {{texts}};
            const config = {{config}};
            const $ = (id) => document.getElementById(id);
            const format = (text, value) => text.replace('{0}', value);
            const status = (text, error) => {
                $('status').textContent = text;
                $('status').className = error ? 'status error' : 'status';
            };

            const fromBase64Url = (text) => {
                const base64 = text.replace(/-/g, '+').replace(/_/g, '/');
                const binary = atob(base64 + '='.repeat((4 - (base64.length % 4)) % 4));
                return Uint8Array.from(binary, (c) => c.charCodeAt(0));
            };
            // The key stays in this tab only, so that the page still works after a reload.
            const keyStore = `artgrader-key-${config.session}`;
            let key = null;
            try {
                const k = new URLSearchParams(location.hash.slice(1)).get('k') || sessionStorage.getItem(keyStore);
                key = k ? fromBase64Url(k) : null;
                if (key && key.length === 32) {
                    sessionStorage.setItem(keyStore, k);
                }
            } catch {
                key = null;
            }
            if (!key || key.length !== 32) {
                status(texts.badLink, true);
                document.querySelectorAll('input, button').forEach((e) => (e.disabled = true));
                return;
            }
            // Keep the key out of the history and out of a shared screenshot of the address bar.
            history.replaceState(null, '', location.pathname);

            const newWork = () => Array.from(crypto.getRandomValues(new Uint8Array(8)), (b) => b.toString(16).padStart(2, '0')).join('');
            const stored = `artgrader-${config.session}`;
            const state = JSON.parse(sessionStorage.getItem(stored) || 'null') || { work: newWork(), number: 1, photos: 0, sent: 0 };
            const save = () => sessionStorage.setItem(stored, JSON.stringify(state));
            const show = () => {
                if (!config.works) {
                    return;
                }
                $('work').textContent = format(texts.work, state.number);
                $('next').disabled = state.photos === 0;
            };
            show();

            // Makes the photo smaller in the phone, so it travels faster. The browser turns it upright.
            const prepare = async (file) => {
                const url = URL.createObjectURL(file);
                try {
                    const image = new Image();
                    image.src = url;
                    await image.decode();
                    const scale = Math.min(1, config.maxSide / Math.max(image.naturalWidth, image.naturalHeight));
                    const canvas = document.createElement('canvas');
                    canvas.width = Math.round(image.naturalWidth * scale);
                    canvas.height = Math.round(image.naturalHeight * scale);
                    canvas.getContext('2d').drawImage(image, 0, 0, canvas.width, canvas.height);
                    const blob = await new Promise((resolve) => canvas.toBlob(resolve, 'image/jpeg', 0.9));
                    canvas.width = canvas.height = 0;
                    if (blob) {
                        return blob;
                    }
                } catch {
                    // Not an image this browser can read: send it as it is, ArtGrader says what is wrong.
                } finally {
                    URL.revokeObjectURL(url);
                }
                return file;
            };

            const wait = (ms) => new Promise((resolve) => setTimeout(resolve, ms));

            const send = async (work, blob) => {
                const bytes = new Uint8Array(await blob.arrayBuffer());
                const nonce = crypto.getRandomValues(new Uint8Array(12));
                const aad = new TextEncoder().encode(`artgrader-phone-v1|${config.session}|${work}`);
                const sealed = phoneCrypto.seal(key, nonce, bytes, aad);
                const body = new Uint8Array(nonce.length + sealed.length);
                body.set(nonce);
                body.set(sealed, nonce.length);
                for (let attempt = 0; ; attempt++) {
                    let answer;
                    try {
                        answer = await fetch(`/m/${config.session}/photo?work=${work}`, {
                            method: 'POST',
                            headers: { 'Content-Type': 'application/octet-stream' },
                            body,
                            cache: 'no-store',
                        });
                    } catch {
                        if (attempt < 4) {
                            await wait(1000 * 2 ** attempt);
                            continue;
                        }
                        throw new Error(texts.unreachable);
                    }
                    const result = await answer.json().catch(() => ({}));
                    if (!answer.ok) {
                        throw new Error(result.error || texts.failed);
                    }
                    return;
                }
            };

            let queue = Promise.resolve();
            let waiting = 0;
            const add = (file) => {
                const work = state.work;
                state.photos++;
                save();
                show();
                const tile = document.createElement('div');
                tile.className = 'photo';
                const mark = document.createElement('span');
                mark.textContent = '…';
                tile.append(mark);
                $('photos').prepend(tile);
                waiting++;
                status(texts.sending);
                queue = queue.then(async () => {
                    try {
                        const blob = await prepare(file);
                        const image = document.createElement('img');
                        image.alt = '';
                        image.src = URL.createObjectURL(blob);
                        tile.prepend(image);
                        await send(work, blob);
                        mark.textContent = '✓';
                        state.sent++;
                        save();
                        status(format(texts.sent, state.sent));
                    } catch (error) {
                        tile.classList.add('failed');
                        mark.textContent = '✗';
                        mark.title = texts.failed;
                        status(error.message, true);
                    } finally {
                        waiting--;
                    }
                });
            };

            for (const input of [$('camera'), $('library')]) {
                input.addEventListener('change', () => {
                    Array.from(input.files).forEach(add);
                    input.value = '';
                });
            }
            $('next')?.addEventListener('click', () => {
                state.work = newWork();
                state.number++;
                state.photos = 0;
                save();
                show();
                window.scrollTo(0, 0);
            });
            window.addEventListener('beforeunload', (event) => {
                if (waiting > 0) {
                    event.preventDefault();
                }
            });
        })();
        """;
}
