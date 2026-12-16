# Chấm điểm & nguồn chuẩn — dùng để xếp mức độ nghiêm trọng

## Trọng số (nguồn: `SEP490 StudentGuide_Fall 2023.docx` mục II.5 + `SEP490_Capstone Project Evaluation Form.docx`)

| Phần | OGA (GVHD chấm theo report) | TDA (hội đồng chấm khi bảo vệ) |
|---|---|---|
| R1 Project Introduction | 4% | 5% |
| R2 Project Management Plan | 8% | 5% |
| **R3 Software Requirement** | **16%** | **15%** |
| R4 Software Design | 18% | 10% |
| R5 Testing | 18% | 10% |
| R6 User Guides | 4% | 5% |
| R7 Implementation | 32% | 35% |
| Presentation / Q&A | – | 5% / 10% |

Final = OGA × 50% + TDA × 50%, thang 10, 1 chữ số thập phân.
Tiêu chí chi tiết từng report nằm trong **Assessment Matrix của Syllabus/FLM** — **chưa có trong tay**, phải xin GVHD. Không được bịa rubric số; khi nói về điểm, ghi rõ "theo StudentGuide" hoặc "cần xác nhận GVHD".

Kinh nghiệm của thầy Long Nguyễn Xuân (FUDN, dev.to/longtth): trình bày **đủ** ≈ 7 điểm; cần **điểm nhấn** mới lên 8–10. Phần Requirements khi bảo vệ gồm: business workflow (BPMN), use case diagram, ERD (tuỳ), screen flow (tuỳ), NFR (tuỳ).

## Mốc nộp R3 (StudentGuide, bảng milestone)

| Stage (`--stage`) | Khi nào | R3 phải có |
|---|---|---|
| `review1` | cuối tuần 3 (Plan & Requirement) | Phần I (Record of Changes) + II.1 Product Overview + II.2 User Requirements (actors, UC diagram, UC descriptions) + II.3.1 System Functional Overview (screen flow, screen descriptions, screen authorization, non-screen functions, ERD) |
| `final` (mặc định) | các Software Package / Final | Toàn bộ, gồm II.3.2+ đặc tả từng function, II.4 NFR, II.5 Business Rules / Common Req / Messages |

Ở `review1`, thiếu 3.2+, 4, 5 **không phải lỗi** — chỉ nhắc là "làm sau".
Lưu ý: StudentGuide và template đều ghi English là ngôn ngữ chính thức của tài liệu.

## Mức độ nghiêm trọng

| Mức | Nghĩa | Ví dụ |
|---|---|---|
| **BLOCKER** | Sai ký hiệu chuẩn / thiếu mục bắt buộc của stage / mâu thuẫn — GV/hội đồng bắt lỗi ngay | actor trong boundary, include nối actor, thiếu UC diagram, ID UC trùng khác tên, UC vượt phạm vi đăng ký mà không ghi chú |
| **MAJOR** | Thiếu nhất quán hoặc thiếu nội dung quan trọng, ảnh hưởng điểm | UC trên diagram không có trong bảng mô tả, gateway không ghi điều kiện, template text còn sót |
| **MINOR** | Trình bày / đặt tên / caption | caption sai vị trí, thiếu mã UC, mũi tên trên association |
| **SUGGESTION** | Không sai, nhưng làm thì có "điểm nhấn" | đặc tả UC kiểu Cockburn đầy đủ, state diagram cho escrow, traceability matrix |

`CHECK` chỉ xuất hiện trong `scan.md` (heuristic của script, vd. `UC-VERB`, `UC-TWO-GOALS`): **không bao giờ** đưa thẳng vào báo cáo — model xác minh rồi bỏ đi hoặc nâng thành MINOR/MAJOR/SUGGESTION. Findings mức khác của script cũng phải xác minh trước khi đưa vào.

## Nhãn nguồn — gắn vào mỗi finding

| Nhãn | Nguồn | Độ "cứng" |
|---|---|---|
| `[TPL]` | Template chính thức `Report3_Software Requirement Specification.docx` | Bắt buộc theo cấu trúc |
| `[SG]` | SEP490 StudentGuide Fall 2023 | Bắt buộc (mốc, ngôn ngữ) |
| `[UML]` | OMG UML 2.5.1 (ký hiệu use case, activity, state, sequence, class) | Chuẩn ký hiệu — sai là lỗi |
| `[BPMN]` | OMG BPMN 2.0.2 | Chuẩn ký hiệu — sai là lỗi |
| `[AMB]` | Scott Ambler, *The Elements of UML 2.0 Style* / agilemodeling.com | Khuyến nghị phong cách |
| `[CKB]` | Alistair Cockburn, *Writing Effective Use Cases* | Khuyến nghị cách viết UC |
| `[STYLE]` | Bruce Silver *BPMN Method & Style*, Camunda best practices | Khuyến nghị phong cách BPMN |
| `[LNX]` | Thầy Long Nguyễn Xuân (dev.to/longtth series SEP490) | Kinh nghiệm FUDN, không phải quy định chính thức |
| `[PRJ]` | CLAUDE.md + proposal DEVORA | Bắt buộc với dự án (phạm vi, bất biến nghiệp vụ) |
| `[CONV]` | Quy ước nhóm (CLAUDE.md §4.4: caption bảng ở trên, hình ở dưới…) | Bắt buộc nội bộ |

Nguyên tắc: lỗi chỉ dựa trên `[AMB]`/`[CKB]`/`[STYLE]`/`[LNX]` thì tối đa **MAJOR** (thường MINOR/SUGGESTION), trừ khi nó cũng vi phạm chuẩn ký hiệu.
