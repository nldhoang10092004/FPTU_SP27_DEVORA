# CLAUDE.md — Đồ án DEVORA (SEP490, FPT University Đà Nẵng)

> Bối cảnh chung cho mọi phiên Claude làm việc trong thư mục này. Proposal gốc: `docs/SP27_LeThiBichTra_DEVORA.docx` (nộp ngày 14/11/2026) — **không commit** (chứa SĐT/email cá nhân, repo đang public); bản gốc nằm trên Drive chung, có thể không có trong bản clone. Repo: `github.com/nldhoang10092004/FPTU_SP27_DEVORA` — repo dùng **SHA-256** (object format), cần git đủ mới (máy nhóm dùng 2.54); repo local phải init bằng `--object-format=sha256` hoặc clone từ GitHub. **Mọi tài liệu (proposal, báo cáo R1–R7, tài liệu phổ biến, biên bản…) đặt trong `docs/`**; CLAUDE.md giữ ở thư mục gốc. Proposal này là **bản final**; khi CLAUDE.md, handoff kỳ 8 hay roadmap cũ khác với proposal thì **proposal là chuẩn** cho phạm vi đã đăng ký. Phạm vi có thể mở rộng sau (xem 3c).

## 1. Thông tin đồ án

| Mục | Giá trị |
|---|---|
| Môn | SEP490 — Capstone Project, ngành Kỹ thuật phần mềm (SE), FPTU Đà Nẵng |
| Thời gian | Đăng ký 01/01/2027 → 30/04/2027 (kỳ SP27); **nhóm bắt đầu làm từ 05/12/2026** (~21 tuần). Lộ trình sprint: xem `docs/DEVORA_PhoBien_Kickoff.docx` mục 5 |
| Tên | **DEVORA** — An AI-Assisted Digital Solutions Marketplace with Escrow-Based Transaction Protection |
| Viết tắt | **DVR** (dùng làm Jira project key) |
| GVHD | ThS. Lê Thị Bích Tra |
| Nhóm | 5 SV: Nguyễn Lê Duy Hoàng (Leader), Nguyễn Kim Huấn, Trần Lữ Đăng Trung, Nguyễn Thị Thanh Trà, Lê Trần Bảo Phúc |
| Sản phẩm | Web app + Android companion app (không làm iOS) |

## 2. Tóm tắt sản phẩm

Sàn giao dịch **sản phẩm số** (source code, mini app, script tự động, AI agent, prompt template, UI kit) và **yêu cầu đặt làm (custom request)** cỡ nhỏ, có **escrow** bảo vệ giao dịch.

**3 vai trò:** Buyer · Seller · Admin.

**Hai luồng nghiệp vụ chính**
1. **Mua sản phẩm có sẵn:** khám phá → thanh toán (SePay) → webhook xác thực → escrow giữ tiền (mặc định 48h, cấu hình được) → tải file (private storage, link có hạn, đã quét ClamAV) → chấp nhận / hết hạn → release vào **số dư nội bộ** của seller → review.
2. **Custom request:** buyer đăng request có hạn → seller bid (giá, timeline, cách làm; được hạ giá trước giờ đóng) → buyer chọn bid (không bắt buộc rẻ nhất) → hợp đồng nhiều **milestone giá cố định**, mỗi milestone thanh toán + escrow + nghiệm thu riêng.

**Ràng buộc quan trọng (không được vượt phạm vi)**
- SePay **chỉ chạy sandbox**, không có tiền thật. Không tự động payout ra tài khoản ngân hàng. Refund chỉ hoàn tất khi refund bên ngoài được xác nhận (giả lập trong capstone).
- Escrow logic (state machine, append-only ledger, release/refund/dispute) phải **triển khai và test đầy đủ**, idempotent dưới duplicate webhook, retry, concurrent action.
- **AI không bao giờ** thực hiện thanh toán, release escrow hay quyết định dispute. Dispute do admin quyết.
- Không train/fine-tune model; chỉ dùng API LLM/embedding bên ngoài qua provider interface cấu hình được. Không gửi file private, credential, payment data cho AI. Mask email/SĐT/số giống thẻ trước khi gửi.
- Mobile chỉ có: tài khoản, xem sản phẩm/demo, request & bid, push notification, lịch sử. **Checkout, upload, giao file, dispute, mọi chức năng admin chỉ có trên web.**

**Danh sách tính năng (mục 3.5 proposal)** — dùng làm danh sách Epic:
Accounts & Roles · Catalog & Discovery (license terms) · Seller Workspace · Seller Verification · Verified Payment & Orders · Escrow & Ledger · Secure Delivery · Audit Log · Disputes · Digital Goods Dispute Policy · Custom Requests (bid, milestone) · Exception Handling (trễ hạn, revision ≤2, huỷ hợp đồng, link thanh toán hết hạn 24h, file nhiễm mã độc) · Chat & Notifications · Mobile App · AI Request Assistant · Hybrid Search · AI Chatbot · Content Moderation · Administration & Operations.

## 3. Tech stack (đã đăng ký)

- **FE web:** Next.js 16.2, React 19.2, TypeScript 5, Tailwind CSS 4, Node.js 22; Playwright (E2E).
- **Mobile:** React Native + Expo + TypeScript (Android), Expo push; mở notification thì luôn reload state từ API.
- **BE:** ASP.NET Core 10 / .NET 10, EF Core 10 + Npgsql 10; layered: API → Service → Repository → Data access; SignalR (chat, notification); Hangfire (PostgreSQL storage) cho job nền: quét mã độc, hết hạn escrow, notification, retry.
- **DB:** PostgreSQL (nguồn sự thật cho user/order/escrow/ledger/dispute) + pgvector. Redis chỉ khi profiling cho thấy cần, **không bao giờ** là source of truth cho tiền/đơn hàng.
- **Hạ tầng:** Docker trên VPS sau Nginx; môi trường dev / staging / production; S3-compatible storage (public + private, presigned URL); ClamAV.
- **Quy trình kỹ thuật:** Git + GitHub (feature branch, PR, code review), GitHub Actions (build, test, static check, image; tự deploy staging, promote production có duyệt). xUnit (BE), k6 (load), structured logging, health check.

## 2b. Cấu hình agent (hiện chỉ cho Claude Code)

- `.claude/skills/` và `.claude/agents/` — đã tạo thư mục, **chưa có nội dung** (làm sau).
- `.claude/hooks/DVR_Hook.py` — PreToolUse hook (Bash, PowerShell), gắn trong `.claude/settings.json`. Chỉ chặn các dạng lệnh "tất cả" / phá huỷ:
  - **push all / ép / xoá nhánh**: `git push --all | --mirror | -f | --force | --force-with-lease | --delete`, refspec `:nhánh` / `+nhánh`;
  - **xoá hết**: xoá đệ quy `.`, `*`, `..`, `~`, `/`, ổ đĩa, `$HOME` (`rm -r`, `Remove-Item -Recurse`, `rmdir /s`, `del /s`); `git clean -d / -x`;
  - **commit tất cả**: `git add -A | . | * | --all | -u`, `git commit -a | --all` → agent phải **stage từng file theo đường dẫn**;
  - **env/secret**: stage/commit `.env*`, `*.pem`, `*.key`, `credentials*`, `appsettings.Production.json`… (cho phép `.env.example`).
  - Push một nhánh, tạo/merge PR, `git merge/pull`, `gh` được phép. Fail closed: input lỗi hoặc hook lỗi → chặn.
- Hook cần `python` trên PATH. Codex / Antigravity chưa cấu hình — sẽ làm sau.

## 3a. Chiến lược test (đã thống nhất 05/12/2026)

| Tầng | Công cụ | Bằng chứng cho R5 |
|---|---|---|
| Unit test BE | xUnit (+ mock, FluentAssertions) | Report kết quả + coverage |
| Integration BE (tiền, escrow, webhook) | xUnit + Testcontainers (PostgreSQL thật, DB sạch mỗi lần chạy) + `WebApplicationFactory`, SePay giả | Report kết quả; bộ test nhất quán tiền (webhook trùng/đảo thứ tự, release đồng thời, dispute đồng thời…) |
| System/E2E web | Playwright (TypeScript) | Ảnh chụp từng bước, video, trace, HTML report |
| App Android | Maestro (hoặc Detox) — Playwright không test được native app | `takeScreenshot` từng bước + video |
| Load | k6 | Report số liệu |

- Không dùng Selenium (proposal đã chốt Playwright). Maestro là bổ sung công cụ test, không đổi phạm vi.
- **AI viết script test, không để AI tự bấm rồi chụp làm bằng chứng** — bằng chứng phải lấy từ script chạy lại được (CI, hội đồng yêu cầu chạy lại).
- Dùng Playwright Test Agents (≥1.56: planner / generator / healer, qua Playwright MCP; `npx playwright init-agents`), không tự viết tool riêng.
- Quy trình: (1) người viết system test case trong R5 với ID cố định, vd. `TC-ESC-012` → (2) AI generator sinh `.spec.ts`, **tên test chứa ID**, mỗi bước là một `test.step(...)` có chụp ảnh → (3) người review script (cam kết AI Use Declaration) → (4) chạy trên staging/CI, ảnh lưu `evidence/<TC-ID>/step-01.png`… → (5) script gom kết quả + ảnh vào bảng test R5.
- Test thanh toán: E2E dùng endpoint **chỉ bật ở môi trường test** để bắn webhook giả đã ký đúng; webhook SePay sandbox thật test riêng trên staging. Endpoint này không bao giờ bật ở production.

## 3b. Bất biến nghiệp vụ & bài học từ bản demo kỳ 8

> Nguồn: `D:\Code\Devora\PRN232_DEVORA\docs\HANDOFF_DEVORA_CAPSTONE.md` (repo demo `jackyy2004/PRN232_DEVORA`). Demo chỉ để **tham khảo**, đồ án xây lại từ đầu. Demo dùng PayOS — ở đồ án thay bằng **SePay**, giữ nguyên nguyên tắc.

**Thanh toán & đơn hàng**
- Lưu payment attempt **trước** khi tạo link thanh toán. Chỉ webhook đã xác minh chữ ký hoặc lookup server-to-server mới tạo order; return URL / tín hiệu client **không bao giờ** xác nhận đã trả.
- Đối chiếu mã đơn, link id, số tiền kỳ vọng/đã trả, currency. Webhook và reconciliation dùng chung transaction/lock → đúng 1 order cho mỗi payment.
- Order snapshot bất biến (title, amount, fee, seller lúc checkout). Tiền VND nguyên, có cột currency từ đầu.
- Hai đồng hồ tách biệt: link thanh toán hết hạn 24h; escrow 48h, lưu `expiresAt` trong DB (không tính lại từ config); đổi policy không sửa deadline lịch sử.

**Escrow / ledger**
- Release nguyên tử: HOLDING → RELEASED + ghi ledger + cộng ví seller (net sau phí) **đúng một lần**; khoá order + wallet, idempotency key, an toàn khi retry/nhiều worker. Phí 100% không tạo dòng ledger 0.
- Buyer confirm, mở dispute, auto-release (Hangfire) và quyết định admin phải serialize trên cùng order/wallet.
- Escrow thiết kế theo đơn vị chung "khoản được giữ" dùng cho **cả order sản phẩm và milestone** (demo gắn milestone/auction sau nên không nối được vào tiền).

**Dispute / refund**
- Mở dispute (lý do + đổi trạng thái DISPUTED) trong cùng transaction → chặn release.
- APPROVE_REFUND chỉ → REFUND_PENDING; chỉ khi ghi nhận tham chiếu hoàn tiền bên ngoài mới → REFUNDED. Huỷ link thanh toán ≠ refund.
- Chứng cứ ảnh: JPEG/PNG/WebP, kiểm bytes thật, lưu private; chỉ hai bên + admin đọc được. Discussion phân biệt MESSAGE và DECISION.

**File / scan**
- Cover/gallery public; file giao hàng private. Download kiểm buyer + payment đã xác minh + trạng thái + scan hiện tại; header no-store.
- Scan sạch mới publish; scanner không khả dụng **không được** thành PASSED (fail closed). Sửa asset → quét lại.
- Archive/xoá sản phẩm không làm mất snapshot đơn, audit, quyền tải của đơn hợp lệ.

**Auth**
- OTP 5 phút, cooldown 60s, giới hạn sai, hash BCrypt. Access JWT + refresh token opaque xoay vòng, phát hiện reuse, security stamp; logout/khoá/đổi mật khẩu thu hồi session.
- Admin tách khỏi hành động marketplace; admin không mặc định đọc mọi chat riêng.

**Kỹ thuật / quy trình**
- Thiết kế domain model + state machine (order, escrow, dispute, refund, custom request, milestone, bid, moderation) **ngay ở pha Design** trước khi code.
- **DB-first** (quyết định của Leader 19/12/2026, ghi ở DVR-25): `docs/db/schema.sql` là nguồn sự thật duy nhất cho cấu trúc bảng; **không dùng EF Core migrations, không `EnsureCreated()`**. Entity trong `be/src/Devora.Data/Entities` sinh lại bằng `be/scripts/scaffold-db.ps1` — không sửa tay, phần bổ sung đặt ở `Devora.Data/Extensions`. Đổi bảng: thử trên schema cá nhân → sửa `schema.sql` trong PR → Leader áp lên schema `devora` rồi scaffold lại. Integration test tạo DB bằng chính `schema.sql` (container pgvector cùng major version với DB dev dùng chung).
- Integration test chạy trên DB thật cách ly (guard chống chạy vào production), fake cổng thanh toán/SMTP. Thiết kế sớm bộ test nhất quán tiền (webhook trùng/đảo thứ tự, release đồng thời, dispute đồng thời...).
- Không bao giờ commit secrets (demo từng lộ API key); secret scanning trong CI. Cấu hình lint ignore generated output ngay từ đầu.
- Tách dữ liệu demo khỏi dữ liệu thật; không seed review/doanh số giả, không ép PAID bằng SQL, không giả kết quả quét sạch.
- Ngôn ngữ UI: **song ngữ Việt + Anh** trên web và Android (quyết định 19/12/2026, DVR-25); mặc định tiếng Việt, có nút VI | EN; mọi chuỗi giao diện nằm trong hai từ điển `vi`/`en` cùng bộ khoá, không hard-code trong component.
- Thứ tự cắt giảm khi thiếu thời gian: phần tiền, file, dispute **không bao giờ** hạ dưới tiêu chí nghiệm thu.

## 3c. Mở rộng tương lai (ngoài phạm vi đã đăng ký)

Chỉ làm khi phạm vi chính đã nghiệm thu và nhóm/GVHD đồng ý; khi đề xuất phải ghi rõ "mở rộng":
- X1 gợi ý cá nhân hoá · X2 AI tóm tắt chứng cứ dispute · X3 license/subscription nâng cao · X4 payout ra ngân hàng.
- Demo coi là ngoài phạm vi: train/fine-tune model; microservices/K8s/Kafka/blockchain; tự nhận là đơn vị giữ tiền được cấp phép; tự trao request cho bid thấp nhất; phán quyết chia tiền một phần; nhiều seller trên một contract.
- Tài liệu tham khảo trong repo demo: `docs/report_docs/DEVORA_Proposal_Roadmap_6Months.md` (bảng tiêu chí nghiệm thu mục 8), `docs/Input_EXE_DEVORA/` (khảo sát 101 người — dùng cho R1), `docs/planning/gap-analysis-amarketplace-2026-10-18.md`, `.agents/skills/devora-project/references/` (historical-database-design).

## 4. Quy trình đồ án SEP490 (FPTU)

> Nguồn: kinh nghiệm phổ biến về SEP490 + loạt bài của thầy Long Nguyễn Xuân (FUDN) trên dev.to. **Template chính thức, FLM và rubric chấm phải lấy từ GVHD / LMS** — mọi thứ dưới đây cần đối chiếu lại với cô Tra.

### 4.1. Bộ tài liệu (Report 1 → 7)

| Report | Nội dung | Ghi chú |
|---|---|---|
| R1 — Project Introduction | Bối cảnh, vấn đề, hệ thống hiện có, giải pháp, phạm vi, nhóm | Lấy từ proposal |
| R2 — Project Management Plan | Mô hình (Scrum), WBS, ước lượng, lịch sprint, vai trò, rủi ro, quản lý cấu hình, giao tiếp | Ảnh chụp Jira board/timeline |
| R3 — SRS | Use case, business workflow (**BPMN**), business rules, functional spec từng chức năng, screen flow, NFR | Nhiều ảnh |
| R4 — SDD (Software Design Document) | Kiến trúc tổng quan, package diagram, database design (ERD/schema), class diagram, sequence diagram theo chức năng, deployment | Xem 4.2 |
| R5 — Test Documentation | Test plan, unit test case, system test case, test report, bug report | File mẫu: `Report 5_Test Documentation.docx` |
| R6 — Software User Guide | Hướng dẫn cài đặt + sử dụng | Nhiều ảnh |
| R7 — Final Report | Tổng hợp R1–R6 thành báo cáo cuối | |

### 4.2. Hướng viết SDD (Report 4) cho DEVORA
1. **Architecture overview:** sơ đồ tổng thể (Web Next.js, Android Expo → ASP.NET Core API; PostgreSQL+pgvector; Hangfire; SignalR; S3; ClamAV; SePay webhook; LLM/embedding provider). Nêu pattern: layered architecture + DI.
2. **Package diagram** theo các tầng API / Service / Repository / Data.
3. **Database design:** ERD + mô tả bảng; nhấn mạnh order snapshot bất biến, ledger append-only, audit log, các cột mã hoá (IP, thông tin định danh seller).
4. **Detailed design theo từng chức năng (user story):** class diagram + sequence diagram. Ưu tiên kỹ phần khó và ăn điểm: escrow state machine (state diagram), xử lý webhook idempotent, release/refund, upload → scan → publish, presigned download + audit, hybrid search, chatbot RAG.
5. **Deployment diagram:** Docker/Nginx/VPS, 3 môi trường, CI/CD.
- Mỗi sequence/class diagram phải khớp với code thực tế và với spec trong R3 (cùng tên use case/ID).

### 4.3. Jira
- **Đã tạo:** site `nldhoang10092004.atlassian.net`, project **FPTU_DEVORA_SP27**, key **DVR** (team-managed), board "SCRUM board", Sprint 0 = 05/12–19/12/2026. 18 epic **DVR-5 → DVR-22** theo §3.5 proposal, label nhóm: `foundation` (5–8), `core-money` (9–14, priority High), `business` (15–17), `ai` (18–20), `mobile` (21), `operations` (22). DVR-1…4 là issue mẫu do Jira tự sinh.
- Project key: **DVR**, template Scrum. Mời đủ 5 thành viên + GVHD.
- **Epic** = nhóm tính năng (danh sách ở mục 2). **Story** = một chức năng / use case.
- **Sub-task của mỗi Story:** viết spec (R3) → class + sequence diagram (R4) → code BE → code FE (web/mobile) → unit test case (R5, thường do dev BE) → system test case (R5, **người khác** người code) → chạy test; đóng Story khi hết bug.
- **Bug:** link vào Story bị ảnh hưởng. **Task:** việc không thuộc story (setup môi trường, deploy, họp, viết R1/R2...).
- Bật **time tracking** (Original Estimate / Remaining) — mặc định bị ẩn, phải cấu hình cho issue type. Hội đồng phải nhìn board là thấy ai làm gì, ước lượng bao nhiêu giờ trong khoảng thời gian bất kỳ.
- Cập nhật trạng thái hằng ngày; chụp board/burndown đưa vào R2 và slide.
- Commit/PR ghi Jira key, ví dụ `DVR-123: implement escrow release job`.
- **Đặt tên nhánh** theo loại việc, dạng `<loại>/DVR-123-ten-ngan` (kebab-case, không dấu), luôn tách từ `main` mới nhất:

  | Loại việc | Tiền tố | Ví dụ |
  |---|---|---|
  | Code mới (tính năng, skeleton, test, CI) | `feature/` | `feature/DVR-44-be-skeleton` |
  | Sửa bug | `fixbug/` | `fixbug/DVR-130-duplicate-webhook-order` |
  | Tạo / sửa tài liệu (R1–R7, CLAUDE.md, docs/) | `doc/` | `doc/DVR-34-r3-srs` |
  | Sửa tool / skill / hook / agent của Claude (`.claude/`) | `tool/` | `tool/doc-review-skill` |

  Có Jira issue thì bắt buộc ghi key trong tên nhánh; nhánh `tool/` không có issue thì chỉ cần tên ngắn.

### 4.4. Nhịp làm việc
- Daily stand-up (vd. Discord, thread tên `YYYY-MM-DD`): **DONE / DOING (estimate, remain, ngày xong) / ISSUE (hành động, ngày) / NEXT**, mỗi mục kèm Jira ID.
- Kho tài liệu chung (Drive/OneDrive): `01-WIP`, `02-Baselined` (chỉ PM/CC sửa, thư mục con theo mốc, vd. `2027-xx-xx review 1`), `03-References` (template chính thức, đồ án mẫu), `99-Others`. Không để tài liệu chỉ trên một máy.
- Định dạng Word: dùng Styles cho heading/caption; caption bảng ở **trên**, caption hình ở **dưới**; dùng Table of Figures; style code block Consolas 10; nén ảnh (96 ppi) khi file nặng.

### 4.5. Bảo vệ
Dàn ý thường dùng (~45 phút, demo 20–25 phút): Intro → Project management → Requirements (BPMN, use case) → Architecture → Testing (số test case, phân bố bug) → Demo theo luồng nghiệp vụ với dữ liệu thật (không "asdf", bỏ qua đăng ký/quên mật khẩu) → Kết luận & bài học.

## 5. Quy ước khi Claude hỗ trợ

- Trả lời bằng **tiếng Việt**; tài liệu nộp (R1–R7) viết bằng **tiếng Anh** theo template trừ khi GVHD yêu cầu khác.
- Không thêm tính năng ngoài mục 3.5 proposal; nếu đề xuất mở rộng phải ghi rõ là "ngoài phạm vi đăng ký".
- Mọi nội dung về payment/escrow/authorization phải được người trong nhóm review thủ công (cam kết trong AI Use Declaration 3.6.2).
- Dữ liệu test do AI tạo phải gắn nhãn **synthetic**, tách khỏi dữ liệu thật.
- Giữ ID nhất quán giữa Jira, R3 (UC/FR/BR), R4 (diagram) và R5 (test case).
- Khi chưa chắc quy định của trường/GVHD, nói rõ là cần xác nhận thay vì khẳng định.
- **Đồng bộ source trước khi chạy:** trước khi bắt đầu một việc (sửa file, build/test, review, tạo PR), `git fetch origin` rồi lấy bản mới nhất. Việc mới thì tách nhánh từ `origin/main`; nhánh đang làm thì pull nhánh đó và merge `origin/main` vào, xử lý hết conflict rồi mới làm tiếp. Fetch lại lần nữa ngay trước khi push / tạo PR; nếu `main` đã có commit mới thì merge và chạy lại test trước. Dùng merge, không rebase nhánh đã push (rebase cần force push, hook chặn). Còn thay đổi chưa commit của người khác thì không ghi đè, hãy hỏi lại.
- **Kiểm tra comment mới trước khi push / trả lời comment:** ngay trước khi push lên nhánh đã có PR hoặc trả lời comment, đọc lại toàn bộ PR (comment chung, review, comment theo dòng) và commit mới trên nhánh remote. Có comment hoặc commit mới từ lần đọc trước thì xử lý chúng trước, rồi mới push / trả lời; không trả lời dựa trên bản đã đọc cũ.

## 6. Việc cần xác nhận với GVHD
- Template chính thức R1–R7, FLM, rubric, lịch các buổi review/progress.
- Hình thức nộp tài liệu (bản cứng/mềm), ngôn ngữ báo cáo.
- Jira Cloud (miễn phí ≤10 user) hay công cụ khác; GVHD có cần quyền xem không.
- Repo docs dùng Drive hay GitHub; có yêu cầu git flow cụ thể không.
