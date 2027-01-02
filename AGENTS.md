# DEVORA — hướng dẫn cho Codex

Áp dụng cho toàn bộ kho mã. Khi bắt đầu mỗi phiên, đọc [CLAUDE.md](CLAUDE.md)
bằng UTF-8 trước khi làm việc. Áp dụng các quy ước chung trong đó cho Codex,
kể cả mục 5. Khi cần cập nhật kiến thức chung, sửa trực tiếp CLAUDE.md để
Claude và Codex cùng đọc một bản. Giữ các chỉ dẫn riêng cho Codex ở đây.

## Skill của dự án

Khi nhận yêu cầu, kiểm tra mô tả trong `.claude/skills/*/SKILL.md`.
Nếu người dùng gọi tên skill hoặc yêu cầu khớp với mô tả, đọc toàn bộ
SKILL.md tương ứng và làm theo quy trình đó. Tìm tài liệu tham chiếu và
script theo đường dẫn tương đối từ thư mục chứa SKILL.md.

Với `/doc-review` hoặc yêu cầu soát R3, SRS và sơ đồ liên quan, dùng
[doc-review](.claude/skills/doc-review/SKILL.md). Giao việc review cho
một agent độc lập, không kế thừa lịch sử hội thoại (`fork_turns="none"`).
Chuyển yêu cầu, đường dẫn đầu vào, tùy chọn và hướng dẫn đọc CLAUDE.md
cùng SKILL.md cho agent đó. Nếu không thể chạy độc lập, báo rõ giới hạn.

## Memory chung với Claude

Đầu phiên, đọc thêm `MEMORY.md` (UTF-8) trong thư mục memory của Claude
cho đúng checkout này. Trên Windows, lấy đường dẫn tuyệt đối của gốc repo,
thay từng ký tự ngoài [A-Za-z0-9] bằng dấu gạch ngang, rồi tìm trong
`~/.claude/projects/<tên vừa tạo>/memory/`. Đọc các ghi chú liên quan
trước khi làm việc. Chú ý các quyết định mới thay thế quy ước cũ.
Nếu không có thư mục này, dùng CLAUDE.md và tài liệu trong repo.

Khi người dùng yêu cầu ghi nhớ hoặc chốt quyết định lâu dài riêng cho
project, cập nhật ghi chú tương ứng và mục lục MEMORY.md ngay tại đó.
Đọc lại trước khi ghi để giữ thay đổi của Claude, theo định dạng hiện có.
Không lưu bí mật, sao chép memory cá nhân vào repo hay dùng memory của
project khác. Chỉ cập nhật CLAUDE.md cho kiến thức được chia sẻ với nhóm.

## Git

Nếu có cấu hình cục bộ `.codex/hooks.json`, Codex có thể dùng chung
`.claude/hooks/DVR_Hook.py` với Claude Code.
Hook chỉ chạy khi project và hook đã được tin cậy trong Codex.
Trước khi thao tác Git, tự đối chiếu các giới hạn ở mục 2b của CLAUDE.md
và kiểm tra trạng thái kho mã để giữ nguyên thay đổi của người khác.
