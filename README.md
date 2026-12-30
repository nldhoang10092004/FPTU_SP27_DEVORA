# DEVORA (DVR)

[![CI](https://github.com/nldhoang10092004/FPTU_SP27_DEVORA/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/nldhoang10092004/FPTU_SP27_DEVORA/actions/workflows/ci.yml)

**An AI-Assisted Digital Solutions Marketplace with Escrow-Based Transaction Protection**
FPT University Da Nang · SEP490 Capstone Project · SP27 (01/2027 – 04/2027)

DEVORA is a marketplace for reusable digital products (source code, mini apps, automation scripts, AI agents, prompt templates, UI kits) and small custom deliverables. Buyer payments are held in an application-level escrow until release conditions are met; files are delivered through private storage with malware scanning; disputes are decided by administrators from recorded evidence. Three AI features (request assistant, hybrid search, chatbot) use existing AI services.

- Web application (Next.js) + Android companion app (React Native / Expo)
- Back-end: ASP.NET Core 10, EF Core 10, PostgreSQL + pgvector, SignalR, Hangfire
- Payments: SePay **sandbox only** — no real money is collected, held or refunded during the capstone

## Repository layout

| Path | Content |
|---|---|
| `docs/` | Project documents (reports R1–R7, briefings, meeting notes) |
| `CLAUDE.md` | Project context for AI coding agents |
| `.claude/` | Claude Code configuration: skills, agents, hooks (`hooks/DVR_Hook.py`) |

Source code folders will be added in Sprint 1.

## Conventions

- Task tracking: Jira project **DVR** (single source of truth for tasks)
- Branch: `feature/` (new code) · `fixbug/` (bug fix) · `doc/` (documents) · `tool/` (Claude tools/skills/hooks), e.g. `feature/DVR-123-short-name` · Commit: `DVR-123: message` · PR title contains the Jira key, at least one review
- Never commit secrets (`.env`, keys, production settings). `DVR_Hook.py` blocks AI agents from pushing, merging, changing GitHub, or committing secret files.

## Team

Supervisor: Lê Thị Bích Tra
Members: Nguyễn Lê Duy Hoàng (Leader), Nguyễn Kim Huấn, Trần Lữ Đăng Trung, Nguyễn Thị Thanh Trà, Lê Trần Bảo Phúc
