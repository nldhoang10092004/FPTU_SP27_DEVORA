# Chuẩn các sơ đồ khác (context, screen flow, activity, state, ERD, sequence, class)

R3 dùng: context diagram, screen flow, ERD, activity (trong 3.2.x), state machine (khuyến khích). Sequence/class thuộc R4 nhưng để sẵn để review R4 sau.
Nguồn: OMG UML 2.5.1 `[UML]`; Ambler `[AMB]` (agilemodeling.com/style/*); crow's foot notation (Everest/Barker) `[ERD]`; template FPTU `[TPL]`.

## Context diagram {#context}
- Hệ thống = 1 hình (vòng tròn/hộp) ở giữa, tên "DEVORA". Không có module bên trong.
- Mọi external entity (người dùng theo vai trò + hệ thống ngoài) nằm quanh; mỗi mũi tên có **nhãn dữ liệu** ("payment webhook", "file scan result"), chiều đúng.
- External entity khớp actor ở 2.1 (cả actor hệ thống). Thiếu SePay/ClamAV/S3/Email/Push/LLM là MAJOR.

## Screen flow {#screen-flow}
- [TPL] Mỗi node = 1 màn hình (tên giống bảng 3.1.2); popup dùng ký hiệu khác (oval theo template) ; màn nhiều tab đánh dấu.
- Mũi tên = điều hướng có thật; có thể ghi nhãn hành động ("Checkout", "Pay"). Không có màn mồ côi (không đường vào) trừ màn bắt đầu (Home/Login).
- Tách theo role hoặc theo kênh (Web Buyer, Web Seller, Web Admin, Mobile). Mobile **không** có checkout/upload/dispute/admin [PRJ].
- Nhất quán: screen flow ↔ 3.1.2 Screen Descriptions ↔ 3.1.3 Screen Authorization ↔ mockup 3.2.x (cùng tên màn).
- Màn liên quan tiền: return page sau thanh toán **không** hiển thị "Paid" dựa trên return URL — trạng thái chờ webhook [PRJ].

## Activity diagram {#activity}
| # | Rule | Nguồn |
|---|---|---|
| 1 | Đúng 1 initial node (chấm đen); ≥ 1 activity final (chấm đen viền); flow final (⊗) để kết thúc 1 nhánh. `ACT-NO-INITIAL` | [UML][AMB] |
| 2 | Action = hình chữ nhật bo góc, tên động từ. Không action "black hole" (có vào không ra) hay "miracle" (có ra không vào). | [AMB] |
| 3 | Decision (◇): mọi nhánh ra có **guard** `[condition]`; các guard không chồng lấn và đủ mọi trường hợp (dùng `[else]`). `ACT-GUARD` | [UML][AMB] |
| 4 | Merge (◇) gộp nhánh rẽ; **join** (thanh ngang) gộp nhánh song song — không dùng merge để đồng bộ song song. Fork/join đi cặp; fork 1 vào, join 1 ra. | [UML][AMB] |
| 5 | Swimlane (partition) theo actor/hệ thống, ≤ ~5 lane, tên khớp actor. | [AMB] |
| 6 | Không trộn ký hiệu BPMN (event tròn, gateway ×) vào activity UML và ngược lại. | [UML] |

## State machine diagram {#state} — điểm nhấn cho DEVORA
- Initial pseudostate, final state; state tên tính từ/trạng thái (HOLDING, RELEASED, DISPUTED, REFUND_PENDING, REFUNDED).
- Transition ghi `event [guard] / action` (vd. `buyerConfirm [not disputed] / release funds`, `timer 48h [status=HOLDING] / auto-release`).
- Không có state không tới được hoặc state chết (không lối ra, không phải final).
- Các state khớp enum trong `docs/db/schema.sql` và tên trong BR/đặc tả. Bất biến [PRJ]: không có transition RELEASED → REFUNDED trực tiếp nếu nghiệp vụ không cho; DISPUTED chặn release; APPROVE_REFUND → REFUND_PENDING → REFUNDED.

## ERD {#erd}
| # | Rule | Nguồn |
|---|---|---|
| 1 | Một notation nhất quán trong toàn tài liệu (crow's foot **hoặc** Chen), có legend nếu không phổ biến. | [ERD] |
| 2 | Mỗi quan hệ có **cả** cardinality (1 / nhiều) **và** optionality (0 / bắt buộc) ở hai đầu; xuất phát từ nghiệp vụ, không chỉ từ FK. | [ERD] |
| 3 | Không có quan hệ nhiều–nhiều trực tiếp ở mức logic → bảng trung gian (Order–Product → OrderItem). | [ERD] |
| 4 | Entity tên danh từ số ít, nhất quán (Order, không lẫn Orders/Đơn hàng); tên khớp bảng 3.1.5 và schema. | [ERD][AMB] |
| 5 | Có PK; FK đánh dấu; không thuộc tính đa trị/lặp (3NF hợp lý). | [ERD] |
| 6 | Không có entity mồ côi; không đường nối lỏng. | — |
| 7 | R3: mức khái niệm/logic đủ để hiểu nghiệp vụ; chi tiết kiểu dữ liệu/index để R4 Database Design. | [TPL] |
| 8 | DEVORA [PRJ]: order snapshot (title, amount, fee, seller lúc checkout) là dữ liệu của Order, không chỉ FK tới Product; ledger append-only; escrow/"held amount" dùng chung cho order và milestone; tiền là số nguyên VND + currency. | [PRJ] |

## Sequence diagram (R4) {#sequence}
- Lifeline: actor ngoài cùng bên trái, rồi theo tầng UI → API Controller → Service → Repository → DB; hệ thống ngoài (SePay, S3, ClamAV) bên phải. Tên lifeline khớp class diagram và code (`OrderService`, không "Order Handler"). [AMB]
- Message đồng bộ: mũi tên đặc; bất đồng bộ (webhook, Hangfire enqueue, SignalR push): mũi tên mở; return: nét đứt (chỉ vẽ khi cần). [UML]
- Nhánh dùng combined fragment `alt` (có guard mỗi operand), `opt`, `loop`, `par`, `critical`/note cho lock; không ghi if/else trong tên message. [UML]
- Message phần mềm dùng chữ ký operation (`releaseEscrow(orderId, idempotencyKey)`), khớp method thật. [AMB]
- Một sequence = một scenario (main flow); exception quan trọng tách diagram hoặc `alt`. Phải khớp UC/function ID ở R3.
- DEVORA [PRJ]: webhook xử lý idempotent (kiểm idempotency key / unique constraint trong cùng transaction), lock order + wallet khi release, return URL không tạo order.

## Class diagram (R4) {#class}
- Class tên danh từ số ít PascalCase; 3 ngăn (name/attributes/operations); visibility & type chỉ ở design model. [AMB]
- Mọi association có multiplicity ở 2 đầu; tên association động từ hoặc role name; composition (◆) chỉ khi phần con sống/chết theo cha; generalization tam giác rỗng chỉ vào cha; realization nét đứt + tam giác rỗng tới interface. [UML][AMB]
- Không vẽ mọi dependency; không mô hình scaffolding (getter/setter, DbContext boilerplate). [AMB]
- Khớp code thật và package diagram (API / Service / Repository / Data). [PRJ]
