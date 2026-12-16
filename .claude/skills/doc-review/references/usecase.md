# Chuẩn Use Case Diagram & Use Case Specification

Nguồn: OMG UML 2.5.1 §18 (Use Cases) `[UML]`; Ambler, *Elements of UML 2.0 Style* / agilemodeling.com/style/useCaseDiagram.htm `[AMB]`; Cockburn, *Writing Effective Use Cases* `[CKB]`; anti-pattern use case (SJSU, Pearce). Mã rule in đậm khớp với rule script `scan.py` khi có.

## A. Ký hiệu — sai là lỗi chuẩn [UML]

| # | Rule | Mức |
|---|---|---|
| A1 | Actor = hình người (hoặc hộp `«actor»` cho hệ thống), **ngoài** system boundary. `UC-ACTOR-INSIDE` | BLOCKER |
| A2 | Use case = ellipse **trong** boundary; boundary là hình chữ nhật có tên hệ thống ("DEVORA System"). `UC-BOUNDARY`, `UC-OUTSIDE` | MAJOR |
| A3 | Actor ↔ UC: **association** đường liền. Không có mũi tên là chuẩn phổ biến; mũi tên chỉ dùng nếu nhóm quy ước rõ (thể hiện initiator). `UC-ASSOC-ARROW` | MINOR |
| A4 | Actor ↔ actor: chỉ **generalization** (mũi tên tam giác rỗng chỉ vào actor cha). Không có association actor–actor. `UC-ACTOR-ACTOR`, `UC-GEN-DIR` | BLOCKER |
| A5 | UC ↔ UC: chỉ `«include»`, `«extend»` (nét đứt, mũi tên mở, có nhãn stereotype) hoặc generalization. Association thường giữa 2 UC là sai. `UC-UC-ASSOC`, `UC-UC-NOLABEL`, `UC-DEP-SOLID` | MAJOR |
| A6 | `«include»`: mũi tên từ **base → included** (base luôn gọi included). `«extend»`: mũi tên từ **extending → base** (UC mở rộng chỉ về UC gốc). Ngược chiều là lỗi phổ biến nhất. `UC-DEP-DIR` | BLOCKER |
| A7 | include/extend không bao giờ nối với actor. `UC-STEREO-ACTOR` | BLOCKER |
| A8 | Generalization không nối actor với UC. `UC-GEN-MIXED` | BLOCKER |
| A9 | Không có phần tử mồ côi (actor/UC không nối gì), không có đường nối lỏng. `UC-ORPHAN`, `EDGE-DANGLING` | MAJOR / BLOCKER |

Script **không** tự chắc được hướng include/extend về mặt ngữ nghĩa — model phải đọc danh sách cạnh trong `scan.md` (dòng `include: A → B`) và kiểm: với include, A có *luôn luôn* cần B không? Với extend, A có phải là hành vi *tuỳ chọn/có điều kiện* chèn vào B không? Nếu ngược → BLOCKER A6.

## B. Dùng include / extend / generalization đúng nghĩa [UML][AMB]
- B1 `«include»` = hành vi **bắt buộc**, dùng chung bởi ≥ 2 UC hoặc tách ra cho gọn (vd. Register Account → Verify OTP; Upload Product Version → Scan Uploaded File).
- B2 `«extend»` = hành vi **tuỳ chọn/có điều kiện**; UC gốc vẫn hoàn chỉnh khi không chạy phần extend (vd. Draft Request with AI Assistant extends Post Custom Request). Nên ghi extension point/điều kiện trong đặc tả, không bắt buộc trên hình.
- B3 Generalization UC chỉ khi UC con "is like" UC cha và có logic mới đáng kể (vd. Pay by … nếu có nhiều phương thức). Không dùng để gom nhóm.
- B4 Dùng include/extend **tiết chế**; tối đa ~2 tầng lồng nhau [AMB]. Diagram toàn include/extend = đang **functional decomposition** (anti-pattern "use case diagram as workflow").
- B5 Không dùng include để biểu diễn **thứ tự** (Login → Browse → Checkout). Use case diagram không có trình tự; trình tự thuộc activity/BPMN.
- B6 Không có UC "Login" bị include vào mọi UC — đăng nhập là precondition, không phải include (lỗi rất hay gặp ở FPTU).

## C. Đặt tên & mức goal [AMB][CKB]
- C1 Tên UC = **động từ mạnh + danh từ** theo ngôn ngữ nghiệp vụ: "Fund Milestone", "Open Dispute". `UC-VERB`
- C2 Một UC = **một mục tiêu** của actor (user-goal level, "sea level" của Cockburn: actor làm xong trong 1 lần, có giá trị). Tránh: quá thấp (Click Pay Button, Enter OTP — mức sub-function, UI step) `UC-UI-TRIGGER`; quá cao (Manage Everything).
- C3 "Manage X" (CRUD gộp) chấp nhận được nếu nhóm/GV quy ước; khi đó đặc tả phải liệt kê đủ Create/View/Update/Delete. Nếu tách thì tách nhất quán toàn tài liệu.
- C4 Tên có "and/or" thường là 2 mục tiêu → cân nhắc tách hoặc đổi tên ("Approve or Reject Seller Verification" có thể thành "Review Seller Verification"). `UC-TWO-GOALS` — chỉ là CHECK.
- C5 Actor tên danh từ số ít, theo vai trò (Buyer, Seller, Admin), không theo chức danh (Manager A) hay tên người.
- C6 Không đưa **đối tượng nội bộ** (Database, Server, Controller, Hangfire) làm actor; thay bằng actor thời gian "System Scheduler"/«timer» hoặc actor hệ thống ngoài thật (SePay, ClamAV) [anti-pattern "internal objects as actors"].
- C7 Cùng một UC có cùng ID và cùng tên trên mọi diagram và mọi bảng. `UC-ID-CONFLICT`, `XC-UC-NAME`

## D. Bố cục & đọc được [AMB]
- D1 Actor chính bên trái, actor hệ thống/phụ (supporting) bên phải.
- D2 UC sắp theo trình tự thời gian từ trên xuống khi có thể; UC included đặt bên phải UC gọi, UC extend đặt dưới UC gốc.
- D3 Không có đường cắt nhau chằng chịt; chữ đọc được khi in A4; mỗi diagram có tiêu đề/mã khớp caption trong docx. `DIAGRAM-TITLE`
- D4 Diagram không chứa ghi chú kỹ thuật (API, bảng DB, nút bấm).

## E. Use case specification (nếu nhóm viết đặc tả chi tiết) [CKB]
Template FPTU chỉ yêu cầu bảng ID/Use Case/Actors/Description ở 2.2.2 và chi tiết ở 3.2.x. Nếu nhóm làm đặc tả đầy đủ (khuyến khích cho UC tiền/escrow/dispute), kiểm:
- E1 Trường: UC ID & Name · Primary actor · Secondary actors · Trigger · Description/Goal · Preconditions · Postconditions (success) + Minimal guarantee (khi thất bại) · Main success scenario · Alternative flows · Exception flows · Business rules · Priority / Frequency · Non-functional notes.
- E2 Main flow: các bước đánh số, mỗi bước một câu chủ–vị rõ ai làm ("Buyer selects…", "System verifies…"), **không có if/else** trong main flow — rẽ nhánh đưa vào alternative/exception, đánh số theo bước gốc (3a, 3b, 5a1…).
- E3 Bước mô tả **ý định**, không mô tả UI ("Buyer confirms the order" chứ không "Buyer clicks the green button").
- E4 Exception flow phải có cho mọi bước có thể hỏng (thanh toán thất bại, webhook trùng, hết hạn, scan nhiễm mã độc, mất quyền).
- E5 Precondition là điều kiện **đã đúng** trước khi bắt đầu (Buyer signed in; order is in HOLDING), không phải bước phải làm. Postcondition kiểm chứng được (trạng thái mới của order/escrow/ledger).
- E6 Business rules tham chiếu `BR-xx` có ở 5.1; message tham chiếu `MSG-xx` có ở 5.3.
- E7 Không mâu thuẫn với diagram: actor, include/extend trong đặc tả (bước "include UC-045 Scan Uploaded File") khớp hình.

## F. Kiểm riêng DEVORA [PRJ]
- F1 Mọi UC thuộc ít nhất một feature §3.5 proposal; không có UC ngoài phạm vi. UC đánh dấu `(ext)`/nét đứt = **mở rộng ngoài phạm vi đăng ký**: chấp nhận nếu tài liệu ghi rõ "out of registered scope / future extension" (legend trên diagram + chú thích trong bảng); nếu không ghi → BLOCKER.
- F2 AI actor (AI Provider) không bao giờ nối vào UC release escrow, refund, quyết định dispute, thanh toán.
- F3 UC chỉ-web (checkout, upload, delivery, dispute, mọi admin) không được gắn kênh mobile; UC mobile chỉ: account, xem sản phẩm/demo, request & bid, push, lịch sử.
- F4 Dispute: Buyer/Seller mở và gửi chứng cứ; **chỉ Admin** quyết định. Refund: Admin approve → REFUND_PENDING; hoàn tất khi xác nhận tham chiếu bên ngoài.
- F5 Có UC/job của System Scheduler: auto-release escrow, hết hạn link thanh toán, quét file, gửi notification, retry; SePay là actor hệ thống gửi webhook.
- F6 Custom request: Post request → bid (seller, có thể hạ giá trước giờ đóng) → buyer chọn bid (không bắt buộc rẻ nhất) → milestone giá cố định, mỗi milestone fund/deliver/accept riêng, revision ≤ 2.
