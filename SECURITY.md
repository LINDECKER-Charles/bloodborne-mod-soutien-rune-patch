# Security policy

## Reporting a vulnerability

Report it privately through GitHub:
**[Report a vulnerability](https://github.com/LINDECKER-Charles/bloodborne-mod-soutien-rune-patch/security/advisories/new)**
(Security tab of the repository). Do not open a public issue, pull request or Nexus Mods post.

Include the tool version (`bb-guidance-rune-fix --version`), the command you ran, what happened and how to reproduce
it. **Never attach game files** or files the tool generated: they contain FromSoftware data. Describe them instead
(file path, size, SHA-256), or the change that triggers the issue.

You will get an answer within 7 days. Please keep the issue private until a fixed version is published, or for 90
days after that answer, whichever comes first. You will be credited in the advisory unless you prefer otherwise.

## Scope

In scope:

- `bb-guidance-rune-fix` and the libraries it is built from (`src/`, `lib/bloodborne-formats`): for instance a file
  written or removed outside the bbmod merge it manages, a read of bbport's launcher settings beyond its two path keys
  (that file also holds online credentials), or a crash, hang or runaway allocation on a crafted game file, bbmod
  package or settings file.
- The archive and the pipeline that builds it (`.github/workflows/`, `release/`): anything that could ship a tampered
  executable.

Out of scope: the game itself, bbport, shadPS4 and other mods (report to their authors), and the absence of code
signing (see below).

## Supported versions

Only the [latest release](https://github.com/LINDECKER-Charles/bloodborne-mod-soutien-rune-patch/releases/latest)
gets fixes. There are no backports.

## Verify a release

The executable is not code-signed. Each release archive comes with its SHA-256
(`*.zip.sha256`) and a signed
[build provenance attestation](https://docs.github.com/actions/security-for-github-actions/using-artifact-attestations)
proving it was built by this repository's `CI` workflow from the tagged commit. With the
[GitHub CLI](https://cli.github.com/):

```sh
gh attestation verify bb-guidance-rune-fix-<version>-win-x64.zip --repo LINDECKER-Charles/bloodborne-mod-soutien-rune-patch
```

The attestation is for the tool's archive on the GitHub release, and works on any byte-identical copy of it. The
ready-to-use file (`bb-guidance-rune-fix-<version>-ready-1.09.zip`, on the GitHub release and on Nexus Mods) has no
attestation of its own, so `gh attestation verify` does not apply to it: the maintainer builds it from patch 1.09 with
the attested tool of the same release and uploads it with its SHA-256; it contains no executable. The archives of CI
runs that are not releases carry no attestation.

## How the repository protects itself

- **Dependencies**: Dependabot alerts and security updates, and weekly version updates for NuGet packages and GitHub
  Actions (`.github/dependabot.yml`). The build fails on any NuGet package with a known vulnerability, direct or
  transitive (NuGet audit, warnings as errors). Packages come from nuget.org only (`nuget.config`).
- **Code**: CodeQL analyses the C# code, the Nexus Mods publisher (Python) and the workflows on every push and pull
  request, and weekly.
- **Pipeline**: actions pinned by commit SHA, read-only tokens by default, no credentials left in the checkout. The
  archive is built with a read-only token; only the publishing job, which runs none of the repository's code, can
  write and sign. Release tags are immutable. The `Nexus Mods` workflow sends the ready-to-use file of the GitHub
  release, checked against its published SHA-256, with a read-only token and the Python standard library only.
- **Secrets**: the tool needs none and the repository holds none. The Nexus Mods API key is a secret of the
  `nexus-mods` environment, which only `main` can deploy to: pull requests never see it. Secret scanning with push
  protection is on.
