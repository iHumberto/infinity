#!/usr/bin/env python3
"""Gera o manifest.json do repositório de plugins do Jellyfin a partir dos releases do GitHub.

O manifest vai como arquivo do release mais recente, servido em
https://github.com/<repo>/releases/latest/download/manifest.json. O CI não commita no
repositório: o GitHub é espelho do Forgejo, e um commit lá seria apagado no próximo sync.

Uso: make-manifest.py <owner/repo> <saida.json>   (precisa de GH_TOKEN ou GITHUB_TOKEN no ambiente)
"""
import hashlib
import json
import os
import sys
import urllib.request

GUID = "9d399ccc-fc66-41e8-b26b-a64aee41b9bd"
TARGET_ABI = "12.4.0.0"


def api(url, token):
    req = urllib.request.Request(url, headers={"Authorization": f"Bearer {token}", "Accept": "application/vnd.github+json"})
    with urllib.request.urlopen(req) as r:
        return json.load(r)


def md5_of(url):
    h = hashlib.md5()
    with urllib.request.urlopen(url) as r:
        for chunk in iter(lambda: r.read(1 << 16), b""):
            h.update(chunk)
    return h.hexdigest()


def main():
    repo, out = sys.argv[1], sys.argv[2]
    token = os.environ.get("GH_TOKEN") or os.environ["GITHUB_TOKEN"]
    releases = []
    page = 1
    while True:
        batch = api(f"https://api.github.com/repos/{repo}/releases?per_page=100&page={page}", token)
        if not batch:
            break
        releases += batch
        page += 1

    versions = []
    for rel in releases:
        if rel["draft"] or rel["prerelease"]:
            continue
        version = rel["tag_name"].lstrip("v")
        asset = next((a for a in rel["assets"] if a["name"] == f"infinity_{version}.zip"), None)
        if asset is None:
            continue  # releases da era CDN (sem zip do plugin)
        versions.append({
            "version": f"{version}.0",
            "changelog": (rel.get("body") or "").strip(),
            "targetAbi": TARGET_ABI,
            "sourceUrl": asset["browser_download_url"],
            "checksum": md5_of(asset["browser_download_url"]),
            "timestamp": rel["published_at"],
        })

    versions.sort(key=lambda v: [int(x) for x in v["version"].split(".")], reverse=True)
    manifest = [{
        "guid": GUID,
        "name": "Infinity",
        "description": "Dark purple theme and home page slideshow for Jellyfin, configured from the dashboard. Based on Finity by prism2001.",
        "overview": "Dark purple theme and slideshow for Jellyfin",
        "owner": "iHumberto",
        "category": "General",
        "imageUrl": f"https://raw.githubusercontent.com/{repo}/main/assets/plugin-thumb.jpg",
        "versions": versions,
    }]
    with open(out, "w", encoding="utf-8") as f:
        json.dump(manifest, f, indent=2, ensure_ascii=False)
    print(f"manifest com {len(versions)} versão(ões): {[v['version'] for v in versions]}")


if __name__ == "__main__":
    main()
