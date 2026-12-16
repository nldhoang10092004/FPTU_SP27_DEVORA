# Checklist Report 3 — Software Requirement Specification

Cấu trúc theo template chính thức (`Report3_Software Requirement Specification.docx`, khớp phần III của R7).
Mỗi mục: **[TPL] yêu cầu của template** → các điểm kiểm tra. Chi tiết chuẩn vẽ: xem `usecase.md`, `bpmn.md`, `diagrams.md`.

## Toàn tài liệu
- [TPL] Trang bìa: đổi "Hanoi, August 2019" → địa điểm/tháng thật (Da Nang, …). Tên dự án, mã nhóm.
- [TPL] Xoá hết đoạn hướng dẫn `[...]`, placeholder `<<...>>`, ví dụ Cafeteria (Patron, Menu Manager, Meal, BR-01…BR-88 mẫu, MSG01… mẫu).
- [SG] Viết bằng tiếng Anh; thuật ngữ nhất quán (Buyer/Seller/Admin, không lẫn Customer/Vendor).
- [CONV] Heading dùng Styles; caption **bảng ở trên**, **hình ở dưới**; có Table of Figures; hình đọc được khi in A4 (chữ trong sơ đồ ≥ ~9pt, không vỡ).
- [PRJ] ID nhất quán Jira ↔ R3 (UC/FR/BR/MSG) ↔ R4 ↔ R5. Một khái niệm = một ID.

## I. Record of Changes
- [TPL] Bảng Date | A/M/D | In charge | Change Description có ít nhất 1 dòng thật; mỗi lần nộp review thêm dòng; "In charge" là tên người.

## II.1 Product Overview
- [TPL] Mô tả sản phẩm + **context diagram**: hệ thống là 1 hộp ở giữa, mọi external entity (người + hệ thống ngoài) xung quanh, mũi tên có nhãn dữ liệu/luồng.
- DEVORA phải thấy đủ external: Buyer, Seller, Admin, Guest; SePay (sandbox), S3 storage, ClamAV, Email/SMTP, Expo Push, Google Identity (nếu có đăng nhập Google), LLM/embedding provider. [PRJ]
- Context diagram không vẽ bên trong hệ thống (không có DB/table/module). Không nhầm với architecture diagram (thuộc R4).
- [LNX] Nên có **BPMN business workflow** tổng quát (mua sản phẩm có sẵn + custom request/milestone) — thầy Long yêu cầu BPMN cho phần nghiệp vụ; template không có mục riêng → đặt ở II.1 hoặc thêm mục "Business Workflow". Kiểm theo `bpmn.md`.

## II.2.1 Actors
- [TPL] Bảng # | Actor | Description. Mỗi actor: vai trò + mục tiêu chính + kênh (web/mobile).
- Actor = **vai trò**, không phải chức danh/người cụ thể [AMB]. Bao gồm actor hệ thống (SePay, ClamAV, AI Provider, Email, Push) và actor thời gian (Scheduler/Timer — Hangfire job) nếu UC diagram có.
- Danh sách actor trong bảng == actor trên mọi UC diagram == role trong Screen Authorization (Guest/Buyer/Seller/Admin). Script đã cross-check — đọc mục `XC-ACTOR`.
- Nếu có generalization actor (Seller kế thừa Buyer, Buyer/Admin kế thừa Registered User): mô tả rõ trong bảng và vẽ 1 sơ đồ actor hierarchy.

## II.2.2.1 Use Case Diagram(s)
- [TPL] Có diagram thể hiện actor–UC và UC–UC; được chia nhiều diagram.
- Kiểm đầy đủ theo `usecase.md` (ký hiệu UML, include/extend, tên Verb+Object, boundary, mức goal).
- Chia diagram theo actor hoặc theo feature/epic; mỗi diagram ≤ ~15–20 UC để đọc được trên 1 trang A4.
- Có 1 diagram tổng quan (overview) hoặc bảng mapping diagram ↔ feature để người đọc không lạc.

## II.2.2.2 Use Case Descriptions
- [TPL] Bảng ID | Use Case | Actors | Use Case Description — **mọi UC trên diagram đều có dòng** (cross-check `XC-UC-*`), tên khớp từng chữ.
- Description 1–3 câu nói **mục tiêu/giá trị** cho actor, không mô tả UI.
- [CKB][SUGGESTION] Với UC quan trọng (thanh toán, escrow release, dispute, upload→scan→publish, custom request/bid/milestone) nên có đặc tả đầy đủ: Primary actor, Trigger, Preconditions, Postconditions (success + minimal guarantee), Main flow đánh số, Alternative/Exception flows tham chiếu số bước, Business rules (BR-xx). Template không bắt buộc ở 2.2.2 → nếu làm, đặt ở 3.2.x "Function details" hoặc phụ lục. Đây là "điểm nhấn".

## II.3.1 System Functional Overview
### 3.1.1 Screens Flow
- [TPL] Sơ đồ màn hình + chuyển màn; popup ký hiệu oval/khác, màn nhiều tab đánh dấu. Kiểm theo `diagrams.md#screen-flow`.
- Tách web và mobile (mobile chỉ: account, xem sản phẩm/demo, request & bid, push, lịch sử) [PRJ]. Checkout/upload/delivery/dispute/admin **không** xuất hiện trên mobile.
### 3.1.2 Screen Descriptions
- [TPL] Bảng # | Feature | Screen | Description; mọi màn trong screen flow có dòng và ngược lại; Feature khớp tên Epic/feature.
### 3.1.3 Screen Authorization
- [TPL] Ma trận Screen (và Screen Activity) × Role, đánh X. Role = actor ở 2.1.
- Kiểm hợp lý: Admin không có hành động marketplace (mua/bán) [PRJ]; Guest chỉ xem; Seller kế thừa quyền Buyer nếu mô hình như vậy; admin không mặc định đọc chat riêng [PRJ].
- Có các dòng Query All/Own/Managed Data, Add/Update/Delete khi phù hợp — thể hiện phân quyền dữ liệu (own vs all).
### 3.1.4 Non-Screen Functions
- [TPL] Bảng # | Feature | System Function | Description cho batch/cron/service/API.
- DEVORA phải có [PRJ]: xử lý webhook SePay (verify chữ ký, idempotent), escrow auto-release khi hết hạn (48h, `expiresAt` lưu DB), hết hạn link thanh toán 24h, quét ClamAV file upload, gửi notification/push, retry job (Hangfire), index embedding cho hybrid search, (reconciliation nếu có). Mỗi job khớp UC của actor Scheduler/System trên UC diagram.
### 3.1.5 Entity Relationship Diagram
- [TPL] ERD + bảng # | Entity | Description. Kiểm theo `diagrams.md#erd`.
- Mức **khái niệm/logic** (entity nghiệp vụ), chi tiết bảng/cột để R4. Entity khớp `docs/db/schema.sql` về tên và quan hệ chính.
- Phải thấy được [PRJ]: Order snapshot bất biến, Payment attempt, Escrow/"held amount" dùng chung cho order và milestone, Ledger entry (append-only), Wallet/Balance, Dispute + Evidence, Refund, Custom Request, Bid, Contract, Milestone, Audit log, Product/Version/File + scan status.

## II.3.2+ <Feature> / <Function> (stage `final`)
- [TPL] Mỗi function (màn hình hoặc non-screen) có đủ 4 phần: **Function trigger** (navigation path / lịch chạy), **Function description** (actor, mục đích, interface, xử lý dữ liệu), **Screen layout** (mockup), **Function details** (dữ liệu, validation, business rules, normal + abnormal cases).
- Feature = Epic (theo danh sách §3.5 proposal / CLAUDE.md §2); Function ≈ UC. Ghi UC-ID ở heading hoặc dòng đầu để trace.
- Function details: liệt kê field (tên, type, required, max length, format), validation → message code `MSG-xx` ở 5.3; business rule → `BR-xx` ở 5.1.
- Abnormal cases bắt buộc nghĩ tới với DEVORA [PRJ]: webhook trùng/đảo thứ tự, link thanh toán hết hạn 24h, số tiền webhook ≠ kỳ vọng, file nhiễm mã độc / scanner không khả dụng (fail closed), revision > 2, milestone trễ hạn, mở dispute khi đang release, refund pending vs refunded.
- Nếu có activity diagram/flowchart cho function → kiểm theo `diagrams.md#activity`. State machine (order, escrow, dispute, refund, request, milestone, bid, moderation) → `diagrams.md#state` — đây là điểm nhấn cho phần tiền.
- Mockup: có dữ liệu thật/synthetic hợp lý (không "asdf"), khớp screen flow và screen description.

## II.4 Non-Functional Requirements (stage `final`)
- [TPL] 4.1 External Interfaces (UI, phần cứng, phần mềm: SePay, S3, ClamAV, SMTP, Expo, LLM; giao thức HTTPS/webhook/SignalR).
- [TPL] 4.2 Quality attributes **đo được**: usability, reliability (availability %, MTTR), performance (response time p95, throughput — khớp kế hoạch k6), security (JWT, OTP 5 phút, cooldown 60s, BCrypt, mã hoá cột nhạy cảm, audit log), maintainability. Câu kiểu "system must be fast" là lỗi MAJOR.
- [PRJ] Ràng buộc AI: không gửi file private/credential/payment cho AI, mask email/SĐT/số giống thẻ; AI không release/refund/quyết định dispute.

## II.5 Requirement Appendix (stage `final`)
### 5.1 Business Rules
- [TPL] Bảng ID | Rule Definition, ID dạng BR-xx.
- [LNX] BR là **quy định/chính sách/luật**, không phải tính năng. Ví dụ đúng: "Escrow is held for 48 hours after delivery before auto-release." Sai (đó là FR): "The system shows a countdown on the order page."
- [LNX] Phân loại được: definitional / constraint / calculation (phí, net sau phí) / event-triggered (hết hạn → auto-release). Mỗi BR được ít nhất một function ở 3.2 tham chiếu; mỗi tham chiếu BR-xx trong 3.2 có định nghĩa ở 5.1.
- [PRJ] BR DEVORA cốt lõi phải có: escrow 48h cấu hình được nhưng deadline lịch sử không đổi; link thanh toán 24h; chỉ webhook đã xác minh tạo order; release đúng 1 lần; phí 100% không tạo ledger 0; dispute chặn release; APPROVE_REFUND → REFUND_PENDING → REFUNDED khi có tham chiếu ngoài; revision ≤ 2; buyer không bắt buộc chọn bid rẻ nhất; OTP 5 phút/cooldown 60s.
### 5.2 Common Requirements
- Phân trang, định dạng ngày giờ/tiền VND (số nguyên, có currency), timezone, i18n, upload limits, quy ước validate chung.
### 5.3 Application Messages List
- [TPL] # | Message code | Type | Context | Content. Mọi `MSG-xx` dùng ở 3.2 có ở đây và ngược lại; content tiếng Anh, có placeholder `{...}` khi cần.
