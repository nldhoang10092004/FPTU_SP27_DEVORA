# Chuẩn BPMN 2.0 cho Business Workflow

Nguồn: OMG BPMN 2.0.2 `[BPMN]`; Bruce Silver *BPMN Method & Style*, Camunda "Creating readable process models", Bizagi/Visual Paradigm best practices `[STYLE]`; thầy Long Nguyễn Xuân — "Vẽ quy trình nghiệp vụ bằng BPMN trong DrawIO" `[LNX]`.

[LNX] Từ SP25, SEP490 coi trọng phần business workflow; nhóm của thầy Long **bắt buộc BPMN**. Trong draw.io: More shapes → BPMN 2.0. Bài học từ ví dụ quán cà phê của thầy: tìm ra **lane ẩn** — các hệ thống phải tích hợp/xây (Payment system, hệ thống quản lý) — đó chính là phạm vi phần mềm.

## A. Ký hiệu [BPMN]
| # | Rule | Mức |
|---|---|---|
| A1 | Có **start event** (vòng tròn mảnh) và ≥ 1 **end event** (vòng tròn đậm). Mỗi kết cục khác nhau (thành công / huỷ / hết hạn) nên có end event riêng, đặt tên. `BPMN-NO-EVENT` | MAJOR |
| A2 | **Pool** = một participant độc lập (tổ chức/hệ thống ngoài: DEVORA, SePay); **Lane** = vai trò/hệ thống trong pool (Buyer, Seller, Admin, DEVORA System, Scheduler). `BPMN-NO-LANE` | MAJOR |
| A3 | **Sequence flow** (liền, mũi tên đặc) chỉ trong cùng 1 pool. Giữa 2 pool dùng **message flow** (nét đứt, vòng tròn đầu, mũi tên rỗng). Sequence flow vượt pool là sai. | BLOCKER |
| A4 | Task = hình chữ nhật bo góc, tên **động từ + danh từ** ("Verify webhook signature"). Không có task mồ côi: không luồng vào (miracle) / không luồng ra (black hole). `BPMN-MIRACLE`, `BPMN-BLACKHOLE`, `BPMN-NONAME` | MAJOR |
| A5 | **Gateway** XOR (◇ ×) rẽ nhánh: tên là câu hỏi ("Signature valid?"), mỗi nhánh ra có nhãn điều kiện ("Yes"/"No"). `BPMN-GW-GUARD` | MAJOR |
| A6 | Gateway tách và gateway gộp cùng loại: parallel (+) tách thì phải gộp bằng parallel (+); không gộp nhánh song song bằng XOR (gây deadlock/duplicate). | MAJOR |
| A7 | Không để 2+ luồng vào trực tiếp 1 task thay vì qua gateway gộp (hành vi khác nhau giữa tool). | MINOR |
| A8 | Timer event (đồng hồ) cho mốc thời gian: hết hạn link thanh toán 24h, escrow 48h, đóng bid, milestone trễ hạn. Message event cho webhook/notification. Boundary timer event trên task chờ (vd. "Wait for buyer confirmation" + timer 48h → auto-release). | SUGGESTION/MAJOR nếu nghiệp vụ có hạn mà không vẽ |
| A9 | Phần tử không nằm vắt qua ranh giới 2 lane; mỗi phần tử thuộc đúng 1 lane. `BPMN-OUT-LANE` | MINOR |
| A10 | Data object / data store (Order, Escrow, Ledger) dùng association nét chấm, không dùng sequence flow. | MINOR |

## B. Phong cách [STYLE]
- B1 Đọc từ trái sang phải; luồng chính (happy path) trên 1 đường thẳng; ngoại lệ rẽ xuống dưới.
- B2 Mức chi tiết **nghiệp vụ**, không phải code: không có "call API POST /orders", "insert DB", "if status==1".
- B3 Một sơ đồ ≈ 1 quy trình, ≤ ~30 phần tử; quá dài thì tách sub-process (collapsed, dấu +) và vẽ riêng.
- B4 Lane có nghĩa (vai trò thực hiện), không lane trang trí; lane trống thì bỏ.
- B5 Tên lane/pool khớp actor ở R3 2.1 và UC diagram.
- B6 Không nhầm BPMN với flowchart/activity: BPMN dùng event + gateway + lane, không dùng hình thoi trơn không ký hiệu cho mọi thứ.

## C. Quy trình DEVORA nên có [PRJ]
1. **Mua sản phẩm có sẵn**: Browse → Checkout → tạo payment attempt (trước khi tạo link) → SePay (pool riêng, message flow) → webhook → verify chữ ký + đối chiếu số tiền/mã đơn → tạo order (đúng 1) → escrow HOLDING (timer 48h) → buyer download (link có hạn, file đã quét sạch) → accept **hoặc** timer hết hạn → release vào số dư nội bộ seller (net sau phí) → review. Nhánh: link hết hạn 24h; số tiền lệch; mở dispute (chặn release).
2. **Custom request**: Post request (AI assistant tuỳ chọn) → seller bid / hạ giá trước giờ đóng (timer đóng) → buyer chọn bid → contract nhiều milestone → mỗi milestone: fund → escrow → deliver (quét file) → accept / request revision (≤ 2) / dispute → release.
3. **Dispute & refund**: open dispute (lý do + chứng cứ) → admin xem xét → APPROVE_REFUND → REFUND_PENDING → ghi tham chiếu hoàn tiền ngoài → REFUNDED; hoặc REJECT → release.
4. **Upload → scan → publish** (Seller, ClamAV, Admin moderation): scanner không khả dụng → không publish (fail closed).
- Kiểm: AI không xuất hiện trong lane ra quyết định tiền/dispute; return URL không xác nhận thanh toán (chỉ webhook/lookup server-to-server).
