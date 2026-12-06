using System.Text.Json;
using ArtGrader.Core.Images;
using ArtGrader.Core.Localization;
using ArtGrader.Web.Services;
using static ArtGrader.Core.Localization.Texts;

namespace ArtGrader.Web.PhoneUpload;

/// <summary>The page the phone opens from the QR code. It loads nothing else: script and styles are inline.</summary>
public static class PhonePage
{
    private static readonly Lazy<string> Crypto = new(() => Resource("phone-crypto.js"));

    private static readonly Lazy<string> Icon = new(() =>
        "data:image/svg+xml;base64," + Convert.ToBase64String(ResourceBytes("phone-icon.svg"))
    );

    private static readonly Lazy<string> Font = new(() =>
        Convert.ToBase64String(ResourceBytes("phone-font.woff2"))
    );

    private static byte[] ResourceBytes(string name)
    {
        using var stream = typeof(PhonePage).Assembly.GetManifestResourceStream(name)!;
        using var bytes = new MemoryStream();
        stream.CopyTo(bytes);
        return bytes.ToArray();
    }

    private static string Resource(string name) =>
        new StreamReader(new MemoryStream(ResourceBytes(name))).ReadToEnd();

    private const string CameraIcon =
        """<svg viewBox="0 0 24 24" aria-hidden="true"><path d="M12 15.2a3.2 3.2 0 1 0 0-6.4 3.2 3.2 0 0 0 0 6.4zM9 2 7.17 4H4c-1.1 0-2 .9-2 2v12c0 1.1.9 2 2 2h16c1.1 0 2-.9 2-2V6c0-1.1-.9-2-2-2h-3.17L15 2H9zm3 15c-2.76 0-5-2.24-5-5s2.24-5 5-5 5 2.24 5 5-2.24 5-5 5z"/></svg>""";

    private const string ImageIcon =
        """<svg viewBox="0 0 24 24" aria-hidden="true"><path d="M21 19V5c0-1.1-.9-2-2-2H5c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h14c1.1 0 2-.9 2-2zM8.5 13.5l2.5 3.01L14.5 12l4.5 6H5l3.5-4.5z"/></svg>""";

    private const string NextIcon =
        """<svg viewBox="0 0 24 24" aria-hidden="true"><path d="M12 4l-1.41 1.41L16.17 11H4v2h12.17l-5.58 5.59L12 20l8-8z"/></svg>""";

    private const string CheckIcon =
        """<svg viewBox="0 0 24 24" aria-hidden="true"><path d="M9 16.17 4.83 12l-1.42 1.41L9 19 21 7l-1.41-1.41z"/></svg>""";

    private const string Style = """
        :root { color-scheme: light; }
        * { box-sizing: border-box; }
        body { margin: 0; min-height: 100vh; background-color: var(--bg); background-image: var(--texture); color: var(--ink);
               font-family: "DM Sans", -apple-system, BlinkMacSystemFont, "Segoe UI", "Helvetica Neue", Arial, sans-serif;
               -webkit-font-smoothing: antialiased; }
        .topbar { display: flex; align-items: center; gap: 10px; padding: 12px 18px; border-bottom: 2px solid var(--ink);
               background: color-mix(in srgb, var(--bg) 92%, transparent); }
        .topbar img { width: 34px; height: 34px; }
        .brand-name { display: block; font-size: 1.2rem; font-weight: 800; letter-spacing: -.03em; line-height: 1; }
        .brand-name em { font-style: normal; padding-bottom: 3px; background: var(--underline) bottom / 100% 6px no-repeat; }
        .brand-sub { display: block; font-size: .62rem; letter-spacing: .14em; text-transform: uppercase; color: var(--ink-faint); margin-top: 7px; }
        main { max-width: 34rem; margin: 0 auto; padding: 18px 16px 30px; }
        .sheet { background: var(--card); border: 2px solid var(--ink); border-radius: var(--radius); padding: 18px 16px 16px; }
        .eyebrow { font-size: .68rem; letter-spacing: .16em; text-transform: uppercase; font-weight: 700; display: flex; align-items: center;
               gap: 8px; margin-bottom: 8px; }
        .eyebrow::before { content: ""; width: 20px; height: 9px; border-radius: 999px; background: var(--mark); flex: none; }
        h1 { font-size: 1.75rem; font-weight: 800; letter-spacing: -.035em; line-height: 1.05; margin: 0 0 8px; }
        .lede { color: var(--ink-soft); line-height: 1.45; margin: 0 0 18px; font-size: .95rem; }
        .work { display: flex; align-items: center; justify-content: space-between; gap: 10px; margin: 0 0 12px; }
        .step { display: inline-flex; align-items: center; gap: 10px; background: var(--ink); color: #fff; border-radius: 999px;
               padding: 6px 16px 6px 6px; font-weight: 700; }
        .step .number { width: 30px; height: 30px; border-radius: 50%; display: inline-flex; align-items: center; justify-content: center;
               background: var(--accent); color: var(--ink); font-weight: 800; }
        .count { color: var(--ink-soft); font-size: .9rem; font-weight: 600; }
        .actions { display: grid; gap: 10px; }
        .button { display: flex; align-items: center; justify-content: center; gap: 10px; min-height: 54px; border-radius: 999px;
               border: 2px solid var(--ink); background: var(--card); color: var(--ink); font: inherit; font-weight: 700;
               font-size: 1.02rem; padding: 0 18px; cursor: pointer; }
        .button svg { width: 22px; height: 22px; fill: currentColor; flex: none; }
        .button.primary { background: var(--ink); color: #fff; min-height: 60px; font-size: 1.08rem; }
        .button.primary svg { fill: var(--accent); }
        .button:disabled { opacity: .35; }
        input[type=file] { display: none; }
        .status { display: flex; align-items: center; gap: 8px; margin: 16px 2px 0; min-height: 1.4em; color: var(--ink-soft);
               font-weight: 600; font-size: .92rem; }
        .status .dot { display: none; width: 18px; height: 18px; border-radius: 50%; background: var(--done); flex: none;
               align-items: center; justify-content: center; }
        .status .dot svg { width: 13px; height: 13px; fill: #fff; }
        .status.done .dot { display: inline-flex; }
        .status.sending .dot { display: inline-flex; background: var(--ink-faint); }
        .status.sending .dot svg { display: none; }
        .status.error { color: var(--error); }
        .photos { display: grid; grid-template-columns: repeat(3, 1fr); gap: 14px; padding: 0 4px; }
        .photos:not(:empty) { margin-top: 22px; }
        .photo { position: relative; background: #fff; padding: 5px 5px 7px; border: 2px solid var(--ink); }
        .photo:nth-child(3n+1) { transform: rotate(-1.4deg); }
        .photo:nth-child(3n+2) { transform: rotate(1deg); }
        .photo:nth-child(3n) { transform: rotate(-.5deg); }
        .photo::before { content: ""; position: absolute; top: -8px; left: 50%; width: 13px; height: 13px; border-radius: 50%;
               transform: translateX(-50%); border: 2px solid var(--ink); background: var(--pin1); }
        .photo:nth-child(3n+2)::before { background: var(--pin2); }
        .photo:nth-child(3n)::before { background: var(--pin3); }
        .photo img, .photo .blank { display: block; width: 100%; aspect-ratio: 3 / 4; object-fit: cover; background: var(--line); }
        .photo .mark { position: absolute; right: -7px; bottom: -7px; width: 24px; height: 24px; border-radius: 50%; background: var(--done);
               border: 2px solid var(--card); display: flex; align-items: center; justify-content: center; color: #fff;
               font-weight: 800; font-size: .8rem; line-height: 1; }
        .photo .mark svg { width: 15px; height: 15px; fill: #fff; }
        .photo.sending img { opacity: .45; }
        .photo.sending .mark { background: var(--ink-faint); }
        .photo.failed img { opacity: .35; }
        .photo.failed .mark { background: var(--error); }
        """;

    public static string Html(
        string sessionId,
        PhoneTarget target = PhoneTarget.Works,
        PageColors? colors = null
    )
    {
        var works = target == PhoneTarget.Works;
        var (heading, intro) = target switch
        {
            PhoneTarget.Task => (
                T("Photos of the task"),
                T(
                    "Photograph each page of the task sheet. The pages appear on the computer, where you can black out the school's name."
                )
            ),
            PhoneTarget.Lesson => (
                T("Photos of the teaching material"),
                T(
                    "Photograph each page. The pages appear on the computer, where you can black out the school's name."
                )
            ),
            PhoneTarget.Rubric => (
                T("Photos of the assessment sheet"),
                T(
                    "Photograph each page of the assessment sheet. The pages appear on the computer, where you can black out the school's name."
                )
            ),
            PhoneTarget.ClassList => (
                T("Photo of the class list"),
                T(
                    "Photograph the class list. The local model on the computer reads the names; the photo is not kept."
                )
            ),
            _ => (
                T("Photograph the works"),
                T(
                    "Photograph each work. When a work is complete, tap «Next work». The photos appear on the computer."
                )
            ),
        };
        var texts = JsonSerializer.Serialize(
            new Dictionary<string, string>
            {
                ["work"] = T("Work {0}"),
                ["photo"] = T("1 photo"),
                ["photos"] = T("{0} photos"),
                ["sent"] = T("{0} photos sent"),
                ["sending"] = T("Sending …"),
                ["badLink"] = T(
                    "The link is not complete. Scan the QR code on the computer again."
                ),
                ["unreachable"] = T(
                    "ArtGrader cannot be reached. Is the phone in the same WLAN as the computer?"
                ),
                ["failed"] = T("Not sent"),
            }
        );
        var config = JsonSerializer.Serialize(
            new
            {
                session = sessionId,
                maxSide = ImagePreprocessor.StorageMaxSide,
                works,
                check = CheckIcon,
            }
        );
        var workLine = works
            ? """<div class="work"><span class="step"><span class="number" id="number"></span><span id="work"></span></span><span class="count" id="count"></span></div>"""
            : "";
        var nextButton = works
            ? $"""<button class="button" id="next" type="button" disabled>{Encode(T("Next work"))}{NextIcon}</button>"""
            : "";
        return $$"""
            <!doctype html>
            <html lang="{{Language.HtmlLang}}">
            <head>
              <meta charset="utf-8" />
              <meta name="viewport" content="width=device-width, initial-scale=1" />
              <meta name="referrer" content="no-referrer" />
              <title>ArtGrader</title>
              <link rel="icon" href="{{Icon.Value}}" type="image/svg+xml" />
              <style>{{Head(colors)}}</style>
            </head>
            <body>
              {{TopBar()}}
              <main>
                <section class="sheet">
                  <div class="eyebrow">{{Encode(T("Photos from the phone"))}}</div>
                  <h1>{{Encode(heading)}}</h1>
                  <p class="lede">{{Encode(intro)}}</p>
                  {{workLine}}
                  <div class="actions">
                    <label class="button primary">{{CameraIcon}}{{Encode(
                T("Take photo")
            )}}<input id="camera" type="file" accept="image/jpeg" capture="environment" /></label>
                    <label class="button">{{ImageIcon}}{{Encode(
                T("Choose from photos")
            )}}<input id="library" type="file" accept="image/jpeg" multiple /></label>
                    {{nextButton}}
                  </div>
                  <div class="status" id="status" role="status" aria-live="polite"><span class="dot">{{CheckIcon}}</span><span id="status-text"></span></div>
                  <div class="photos" id="photos"></div>
                </section>
              </main>
              <script>{{Crypto.Value}}</script>
              <script>{{Script(texts, config)}}</script>
            </body>
            </html>
            """;
    }

    public static string Ended(PageColors? colors = null) =>
        $$"""
        <!doctype html>
        <html lang="{{Language.HtmlLang}}">
        <head>
          <meta charset="utf-8" />
          <meta name="viewport" content="width=device-width, initial-scale=1" />
          <title>ArtGrader</title>
          <link rel="icon" href="{{Icon.Value}}" type="image/svg+xml" />
          <style>{{Head(colors)}}</style>
        </head>
        <body>
          {{TopBar()}}
          <main>
            <section class="sheet">
              <div class="eyebrow">{{Encode(T("Photos from the phone"))}}</div>
              <h1>{{Encode(T("This connection has ended"))}}</h1>
              <p class="lede">{{Encode(
            T("The connection to ArtGrader has ended. Scan the QR code on the computer again.")
        )}}</p>
            </section>
          </main>
        </body>
        </html>
        """;

    private static string Head(PageColors? colors)
    {
        var theme = colors ?? PageColors.Atelier;
        return $$"""@font-face { font-family: "DM Sans"; src: url(data:font/woff2;base64,{{Font.Value}}) format("woff2"); font-weight: 100 1000; }"""
            + theme.CssVariables()
            + Style
            + theme.Extra;
    }

    private static string TopBar() =>
        $"""
        <header class="topbar"><img src="{Icon.Value}" alt="" /><span><span class="brand-name">Art<em>Grader</em></span><span class="brand-sub">{Encode(
            T("Visual Arts")
        )}</span></span></header>
        """;

    private static string Encode(string text) => System.Net.WebUtility.HtmlEncode(text);

    private static string Script(string texts, string config) => $$"""
        (() => {
            const texts = {{texts}};
            const config = {{config}};
            const $ = (id) => document.getElementById(id);
            const format = (text, value) => text.replace('{0}', value);
            const status = (text, kind) => {
                $('status-text').textContent = text;
                $('status').className = kind ? `status ${kind}` : 'status';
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
                status(texts.badLink, 'error');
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
                $('number').textContent = state.number;
                $('work').textContent = format(texts.work, state.number);
                $('count').textContent = state.photos === 1 ? texts.photo : format(texts.photos, state.photos);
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
                tile.className = 'photo sending';
                const blank = document.createElement('div');
                blank.className = 'blank';
                const mark = document.createElement('span');
                mark.className = 'mark';
                mark.textContent = '…';
                tile.append(blank, mark);
                $('photos').prepend(tile);
                waiting++;
                status(texts.sending, 'sending');
                queue = queue.then(async () => {
                    try {
                        const blob = await prepare(file);
                        const image = document.createElement('img');
                        image.alt = '';
                        image.src = URL.createObjectURL(blob);
                        blank.replaceWith(image);
                        await send(work, blob);
                        tile.classList.remove('sending');
                        mark.innerHTML = config.check;
                        state.sent++;
                        save();
                        status(format(texts.sent, state.sent), waiting > 1 ? 'sending' : 'done');
                    } catch (error) {
                        tile.classList.remove('sending');
                        tile.classList.add('failed');
                        mark.textContent = '✗';
                        mark.title = texts.failed;
                        status(error.message, 'error');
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
