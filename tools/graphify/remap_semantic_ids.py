"""Remap doc-extracted code IDs to the IDs the C# AST extractor actually emits.

Semantic (doc/image) extraction writes code references as
    {file stem}_{class}            e.g. csharp_parsercore_tokenlengthlimit_tokenlengthlimit
but the C# AST extractor includes the namespace:
    {file stem}_{namespace}_{class} e.g. csharp_parsercore_tokenlengthlimit_parsercore_tokenlengthlimit
Unmatched IDs silently drop doc->code edges and hyperedges at build time.

Run from the repo root, after a build (needs graphify-out/graph.json), with graphify's python:
    "$(cat graphify-out/.graphify_python)" tools/graphify/remap_semantic_ids.py
Then rebuild (e.g. `/graphify . --force`, all served from cache) so the graph picks up the fix.
Add --dry-run to print the mapping without writing the cache.

It also folds doc-defined duplicates of a code type (a doc node labelled exactly
`PropertiesDocument`) into the code node, when the label is a multi-word CamelCase name
that exactly one code node carries.
"""
import collections
import glob
import json
import re
import sys
from pathlib import Path

# IDs that cannot be derived from file stem + class label: a code class named differently,
# or a doc node renamed when its file was re-extracted (other docs still cite the old name).
MANUAL = {
    "docs_ui_reference_theme": "csharp_parserdesigner_theme_parserdesigner_theme",
    "changelog_changelog": "changelog",
    "changelog_wsl_display_scale_matching": "changelog_wsl_display_scale",
    "changelog_linux_launcher_script": "changelog_linux_launcher",
    "changelog_target_version_schema_profiles": "changelog_schema_profiles",
    "docs_development_development_guide": "docs_development_development_and_verification",
    # Doc nodes renamed by the 2026-12-14 (night) re-extraction; other docs still name the old IDs.
    "docs_development": "docs_development_development_and_verification",
    "docs_architecture_architecture": "docs_architecture",
    "docs_event_pipeline_event_preview": "docs_event_pipeline_event_preview_and_tests",
    "docs_user_guide_user_guide": "docs_user_guide",
    "docs_user_guide_submessage_routing_rule": "docs_user_guide_submessages",
    # RecentFiles moved to ParserCore; PaneLayout has its own file in the cross-platform edition.
    "csharp_parserdesigner_crossplatform_recentfiles_parserdesigner_crossplatform_panelayout":
        "csharp_parserdesigner_crossplatform_panelayout_parserdesigner_crossplatform_panelayout",
    "csharp_parserdesigner_crossplatform_recentfiles_parserdesigner_crossplatform_recentfiles":
        "csharp_parsercore_recentfiles_parsercore_recentfiles",
    # Doc nodes renamed by the 2026-12-17 re-extraction of CHANGELOG.md and CROSS_PLATFORM.md.
    "changelog_github_actions_ci": "changelog",
    "changelog_offline_event_preview": "changelog",
    "changelog_release_archives": "changelog",
    "docs_cross_platform_connector_parser_studio_launcher": "docs_cross_platform_ready_to_run_packages",
    "docs_cross_platform_connectorparserstudio_tests": "docs_cross_platform_verification",
    "docs_cross_platform_cross_platform_desktop_edition": "docs_cross_platform",
    "docs_cross_platform_make_archives_tool": "docs_cross_platform_publishing",
    "docs_cross_platform_no_project_license": "docs_cross_platform",
    "docs_cross_platform_package_cross_platform_script": "docs_cross_platform_publishing",
    "docs_cross_platform_saved_appearance_settings": "docs_cross_platform_distribution_settings_folder",
    "docs_cross_platform_serialized_background_regex_workers": "docs_cross_platform_background_regex_workers",
    "docs_cross_platform_string_token_4000_limit": "changelog_string_token_4000_limit",
    "docs_cross_platform_verify_cross_platform_script": "docs_cross_platform_verification",
    "docs_cross_platform_wsl_display_scale": "changelog_wsl_display_scale",
    # JsonParserEvaluator is a partial class; the AST keeps its node in JsonParser.Formats.cs.
    "csharp_parsercore_jsonparser_inspection_parsercore_jsonparserevaluator":
        "csharp_parsercore_jsonparser_formats_parsercore_jsonparserevaluator",
}


def norm(s: str) -> str:
    return re.sub(r"[^0-9a-z]+", "_", s.lower()).strip("_")


def stem(source_file: str) -> str:
    return "_".join(norm(p) for p in Path(source_file).with_suffix("").parts)


def main() -> None:
    graph = json.loads(Path("graphify-out/graph.json").read_text(encoding="utf-8"))

    # Real code IDs come from the C# extractor (.cs source files). Doc-defined nodes
    # never count as code, so a doc node using a namespace-less ID is a ghost.
    code_ids: set[str] = set()
    naive: dict[str, set[str]] = collections.defaultdict(set)
    by_label: dict[str, list[str]] = collections.defaultdict(list)
    exact_label: dict[str, set[str]] = collections.defaultdict(set)
    for n in graph["nodes"]:
        sf, label = n.get("source_file") or "", n.get("label") or ""
        if not sf.endswith(".cs"):
            continue
        code_ids.add(n["id"])
        if re.fullmatch(r"[A-Za-z_]\w*", label):
            naive[stem(sf) + "_" + norm(label)].add(n["id"])
            by_label[norm(label)].append(n["id"])
            exact_label[label].add(n["id"])
    other_ids = {n["id"] for n in graph["nodes"]} - code_ids

    files = glob.glob("graphify-out/cache/semantic/**/*.json", recursive=True)
    docs = {f: json.loads(Path(f).read_text(encoding="utf-8")) for f in files}
    referenced: set[str] = set()
    doc_label: dict[str, str] = {}
    for d in docs.values():
        other_ids |= {n["id"] for n in d.get("nodes", [])}
        doc_label.update({n["id"]: n.get("label") or "" for n in d.get("nodes", [])})
        for e in d.get("edges", []):
            referenced |= {e["source"], e["target"]}
        for h in d.get("hyperedges", []):
            referenced |= set(h["nodes"])
    candidates = (referenced | other_ids) - code_ids

    mapping, unresolved = {}, []
    for m in sorted(candidates):
        if m in MANUAL and MANUAL[m] in code_ids | other_ids:
            mapping[m] = MANUAL[m]
            continue
        cand = naive.get(m, set())
        if len(cand) != 1 and m.startswith("csharp_"):
            # Partial classes live in other files (JsonParser.Inspection.cs): match by unique label.
            prefix = m.rsplit("_", 1)[0].rsplit("_", 1)[0]
            cand = {i for i in by_label.get(m.split("_")[-1], []) if i.startswith(prefix)}
        if len(cand) != 1 and re.fullmatch(r"[A-Z][a-z0-9]+(?:[A-Z][a-z0-9]*)+", doc_label.get(m, "")):
            # A doc node naming a code type exactly (PropertiesDocument) duplicates that type.
            cand = exact_label.get(doc_label[m], set())
        if len(cand) == 1:
            mapping[m] = next(iter(cand))
        elif m not in other_ids:
            unresolved.append(m)

    if "--dry-run" in sys.argv:
        for k, v in sorted(mapping.items()):
            print(f"{k} -> {v}")
        print(f"{len(mapping)} ids would be remapped (dry run, nothing written)")
        return

    changed = ghosts = 0
    for f, d in docs.items():
        n = 0
        kept = [x for x in d.get("nodes", []) if x["id"] not in mapping]
        ghosts += len(d.get("nodes", [])) - len(kept)
        n += len(d.get("nodes", [])) - len(kept)
        d["nodes"] = kept
        for e in d.get("edges", []):
            for k in ("source", "target"):
                if e[k] in mapping:
                    e[k] = mapping[e[k]]
                    n += 1
        for h in d.get("hyperedges", []):
            new = [mapping.get(x, x) for x in h["nodes"]]
            n += sum(a != b for a, b in zip(new, h["nodes"]))
            h["nodes"] = new
        if n:
            Path(f).write_text(json.dumps(d, ensure_ascii=False), encoding="utf-8")
            changed += n

    print(f"remapped {len(mapping)} ids, {changed} changes, {ghosts} ghost nodes removed")
    if unresolved:
        print("unresolved:", *unresolved, sep="\n  ")


if __name__ == "__main__":
    main()
