"""Builds the project website (GitHub Pages) into the given folder, by default _site.

One page per language from template.html and texts.json. The overview for school management and the screenshots
come from docs/, the font and the icon from the app, so that the website shows the same as ArtGrader.
"""

import html
import json
import re
import shutil
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
SITE = ROOT / "site"
BASE_URL = "https://oliverchristen.github.io/ArtGrader/"


def version() -> str:
    csproj = (ROOT / "src/ArtGrader.Web/ArtGrader.Web.csproj").read_text(encoding="utf-8")
    return re.search(r"<Version>([^<]+)</Version>", csproj).group(1)


def render(template: str, values: dict[str, str]) -> str:
    def value(match: re.Match) -> str:
        key = match.group(1)
        if key not in values:
            raise KeyError(f"No text for {{{{{key}}}}}")
        return values[key]

    return re.sub(r"\{\{(\w+)\}\}", value, template)


def sitemap(languages: dict[str, str]) -> str:
    """The pages for search engines: each language page and each overview for school management, with its translations."""
    entries = []
    for path in ("{lang}/", "school-management.{lang}.html"):
        translations = "".join(
            f'    <xhtml:link rel="alternate" hreflang="{code}" href="{BASE_URL}{path.format(lang=lang)}"/>\n'
            for lang, code in languages.items()
        )
        entries += [
            f"  <url>\n    <loc>{BASE_URL}{path.format(lang=lang)}</loc>\n{translations}  </url>\n" for lang in languages
        ]
    return (
        '<?xml version="1.0" encoding="UTF-8"?>\n'
        '<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9" xmlns:xhtml="http://www.w3.org/1999/xhtml">\n'
        + "".join(entries)
        + "</urlset>\n"
    )


def main(out: Path) -> None:
    texts = json.loads((SITE / "texts.json").read_text(encoding="utf-8"))
    template = (SITE / "template.html").read_text(encoding="utf-8")
    current = version()

    if out.exists():
        shutil.rmtree(out)
    out.mkdir(parents=True)

    shutil.copy(SITE / "site.css", out / "site.css")
    for script in ("install.sh", "install.ps1"):
        shutil.copy(SITE / script, out / script)
    # Google Search Console checks this file to confirm the owner, also later: it must stay.
    for proof in SITE.glob("google*.html"):
        shutil.copy(proof, out / proof.name)
    shutil.copy(ROOT / "src/ArtGrader.Web/wwwroot/favicon.svg", out / "favicon.svg")
    fonts = out / "fonts"
    fonts.mkdir()
    for name in ("dm-sans-latin-wght-normal.woff2", "DMSans-OFL.txt"):
        shutil.copy(ROOT / "src/ArtGrader.Web/wwwroot/fonts" / name, fonts / name)
    shutil.copytree(ROOT / "docs/screenshots", out / "screenshots")
    for page in (ROOT / "docs").glob("school-management.*.html"):
        shutil.copy(page, out / page.name)

    alternates = "\n".join(
        f'<link rel="alternate" hreflang="{t["html_lang"]}" href="{BASE_URL}{lang}/">' for lang, t in texts.items()
    )
    for lang, t in texts.items():
        values = {
            key: text.replace("{version}", current) for key, text in t.items() if key != "name"
        }
        values["lang"] = lang
        values["base_url"] = BASE_URL
        values["alternates"] = alternates
        values["copy_json"] = json.dumps(t["copy"])
        values["copied_json"] = json.dumps(t["copied"])
        values["language_links"] = " ".join(
            f'<a href="../{other}/" lang="{o["html_lang"]}" title="{html.escape(o["name"])}"'
            + (' aria-current="page"' if other == lang else "")
            + f">{other}</a>"
            for other, o in texts.items()
        )
        page = out / lang / "index.html"
        page.parent.mkdir()
        page.write_text(render(template, values), encoding="utf-8")

    (out / "sitemap.xml").write_text(
        sitemap({lang: t["html_lang"] for lang, t in texts.items()}), encoding="utf-8"
    )

    links = "\n".join(
        f'    <li><a class="btn other" href="{lang}/" lang="{t["html_lang"]}">{html.escape(t["name"])}</a></li>'
        for lang, t in texts.items()
    )
    (out / "index.html").write_text(
        f"""<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>ArtGrader</title>
<link rel="icon" href="favicon.svg" type="image/svg+xml">
<link rel="stylesheet" href="site.css">
{alternates}
<script>
  // Opens the page in the language of the browser; without a match the visitor chooses below.
  const languages = {json.dumps(list(texts))};
  const match = navigator.languages.map(l => l.slice(0, 2).toLowerCase()).find(l => languages.includes(l));
  if (match) location.replace(match + "/");
</script>
</head>
<body>
<main class="choose">
  <img src="favicon.svg" alt="" width="64" height="64" style="justify-self:center">
  <h1>ArtGrader</h1>
  <ul>
{links}
  </ul>
</main>
</body>
</html>
""",
        encoding="utf-8",
    )
    print(f"Built the website for ArtGrader {current} in {out}")


if __name__ == "__main__":
    main(Path(sys.argv[1]) if len(sys.argv) > 1 else ROOT / "_site")
