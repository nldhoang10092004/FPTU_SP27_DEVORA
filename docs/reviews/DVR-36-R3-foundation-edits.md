# DVR-36 — R3 Business Flows (BPMN) & Foundation Spec Edits (for Trung)

> Branch: `doc/DVR-36-bpmn-foundation-specs` · Owner: HuanNK (`thejackyynguyen@gmail.com`)  
> Scope: Section II.1 (Fig. 2–4), FE-01..FE-04 (`BR-01–BR-17`, `BR-35`), mockups `SC-01..SC-13`.

## 1. Updated Diagrams (`docs/reports/R3_diagrams/`)

Redrawn in **pure black & white / monochrome BPMN 2.0** (laser-print ready, editable `.drawio` XML + 2× crisp `.png`) and verified with automated geometry/XML QC (`0 errors, 0 warnings` across all 3 diagrams) plus manual visual & logic audit:

| Figure | Files | Nodes / Edges | Key BPMN 2.0 & logic upgrades |
|---|---|---|---|
| Fig. 2 — BF-01 Buy a Ready-Made Product | `bf01.drawio`, `bf01.png` | 28 / 29 | Swimlanes (Buyer, DEVORA System, SePay Sandbox, Seller); **24 h unpaid expiry** branch (`EXPIRED`, no order); **webhook verification & idempotency** branch (`Dup: 200 OK no-op` / `Bad: log UNMATCHED`); **48 h timer event** for Hangfire auto-release; **parallel split (`+`)** to Seller credit & Buyer completion/review; dashed BPMN message flows (open circle → hollow arrow). |
| Fig. 3 — BF-02 Custom Request with Milestones | `bf02.drawio`, `bf02.png` | 21 / 22 | Swimlanes (Buyer, DEVORA System, Seller `VERIFIED`); aligned with R1 (`VERIFIED` seller only); verified webhook creates escrow hold (`FUNDED`); **overdue milestone branch** (`Auto-cancel → REFUND_PENDING`, R3 Review **M3**); max 2 revisions with clean dashed loop (ClamAV re-scan); non-overlapping loop to next milestone. |
| Fig. 4 — BF-03 Dispute and Refund Resolution | `bf03.drawio`, `bf03.png` | 15 / 15 | Swimlanes (Buyer, DEVORA System, Seller, Admin); atomic `DISPUTED` lock in 1 tx; **parallel fork/join (`+`)** for simultaneous Buyer & Seller evidence collection; Admin XOR decision (`×`) with explicit *no partial split / no AI*; `REFUND_PENDING → REFUNDED` only after external refund reference confirmation; license revoked on refund. |

### Section II.1 Product Overview check
- Text for **BF-01, BF-02, BF-03** in `Report3_Software Requirement Specification.docx` Section II.1 is accurate and matches the redrawn diagrams.
- **Suggested minor alignment** in BF-02 paragraph: clarify *"verified sellers bid (price, timeline, approach)"* so it matches R1 Seller Verification.
- Replace the embedded images for Figures 2, 3, and 4 in the docx with the new `bf01.png`, `bf02.png`, `bf03.png`.

---

## 2. Exact Text Edits for Report 3 (send to Trung)

### 2.1 UC-033 Submit Seller Verification (Section 3.3.1) — resolves R3 Review M2
- **Update Preconditions:**
  > • The user is a seller whose status is `UNVERIFIED` or `REJECTED` and who has no `PENDING` request.  
  > • The user's **email address and phone number are both verified** (`email_verified_at` and `phone_verified_at` are set).
- **Update Normal flow:**
  > 1. If the seller's phone number is not yet verified, the system prompts them to enter a phone number and complete `VERIFY_PHONE` OTP verification (UC-002 / BR-03).  
  > 2. The seller enters Legal name, ID number, uploads the ID document image (JPEG/PNG/WebP, ≤ 5 MB) (and optionally a portfolio note), and clicks "Submit".  
  > 3. The system encrypts the legal name and ID number, stores the image in private storage, creates the request with status `PENDING`, sets the seller status to `PENDING`, records `SELLER.VERIFICATION_SUBMITTED`, and notifies the admins.  
  > 4. The system shows MSG51 "Your verification request has been submitted."
- **Add Exception flow EX-2:**
  > **EX-2 – Email or phone not verified**  
  > 1. The system blocks submission and prompts the seller to verify their email/phone first (link to SC-11 / UC-002).
- **Update Business rules:** add `BR-03` alongside `BR-17, BR-55`.
- *Note:* No SMS provider is registered in the proposal; document that capstone uses a simulated/fake SMS sender for `VERIFY_PHONE` OTP.

### 2.2 BR-17 Seller Verification (Section 5.1)
Replace current wording with:
> **BR-17** | Seller verification: sellers must verify both their email and phone number (`VERIFY_PHONE` OTP, BR-03) before submitting a verification request; one `PENDING` request per seller; identity data encrypted at rest; rejection requires a reason; only `VERIFIED` sellers receive the verified badge, can submit paid listings for publishing (UC-029), and can place bids on custom requests (UC-060).

### 2.3 UC-029 Submit Product for Publishing (Section 3.5.8) — align with R1
- **Update Preconditions:**
  > • The product is `DRAFT` and belongs to the seller.  
  > • The seller's verification status is **`VERIFIED`** and the shop is not suspended (aligned with R1 Seller Verification).
- **Update Normal flow step 2:**
  > 2. The system checks the publishing checklist (BR-11): `VERIFIED` seller status, cover image, category, license type and terms, originality confirmation, and at least one `READY` version whose files are all `CLEAN`.
- **Update Exception flow EX-1:** note that an unverified seller receives a clear checklist item linking to SC-37 Seller Verification.
- **Update Business rules:** add `BR-17` alongside `BR-10, BR-11`.

### 2.4 BR-11 Publishing Checklist (Section 5.1)
Replace current wording with:
> **BR-11** | Publishing checklist: `VERIFIED` seller status (BR-17), cover image, category, license type and terms, originality confirmation, and a `READY` version whose files are all `CLEAN`.

### 2.5 UC-060 Submit Bid (Section 3.12.7) — align with R1
- **Update Preconditions:**
  > • The request is `OPEN` and `closes_at` is in the future; the seller is not the buyer of the request; the seller's verification status is **`VERIFIED`**, the shop is not suspended, and the seller has no bid on it.
- **Add Exception flow EX-3:**
  > **EX-3 – Seller not verified**  
  > 1. The system blocks bidding and prompts the seller to complete Seller Verification (UC-033, SC-37).
- **Update Business rules:** add `BR-17` alongside `BR-38, BR-18`.

---

## 3. Consistency Review: FE-01..FE-04 (`BR-01–BR-17`, `BR-35`)

- **BR-01–BR-07 (Accounts, Password, OTP, Lockout, Sessions, Roles, Status):** consistent with `docs/db/schema.sql` (`users`, `otp_codes`, `user_sessions`, `refresh_tokens`, `user_roles`).
- **BR-08–BR-16 (Channels, Visibility, Lifecycle, Money, Licenses, Images, Files, Fail-closed scan):** consistent with proposal §3.5 and `CLAUDE.md` §3b.
- **BR-11, BR-17:** updated above to align R3 with R1 and resolve R3 Review **M2**.
- **BR-35 (Reviews):** consistent with proposal §3.5 and `CLAUDE.md` §3b.
- **Heads-up for `DVR-67` (Categories):** R3 mentions category `parent` and `order`, but `docs/db/schema.sql` table `categories` has neither column. Team needs to decide before coding `DVR-67` whether to update `schema.sql` via PR or remove `parent`/`order` from R3.

---

## 4. Wireframes `SC-01..SC-13` (completed in draw.io + PNG)

Matching `DVR-53` (`assets/image/R3_SC40..SC54_*.drawio/.png`) convention, all 13 monochrome wireframes (`600×420` draw.io + `1800×1260` crisp PNG, `0` bounds errors, XML verified) are saved in `assets/image/`:

| Screen | Files | UC / Channel |
|---|---|---|
| SC-01 Home | `R3_SC01_Home.drawio/.png` | UC-012 `[W, M]` |
| SC-02 Product Search & Browse | `R3_SC02_Product_Search_Browse.drawio/.png` | UC-012, UC-081 `[W, M]` |
| SC-03 Product Details | `R3_SC03_Product_Details.drawio/.png` | UC-013 `[W, M]` |
| SC-04 Seller Shop | `R3_SC04_Seller_Shop.drawio/.png` | UC-014 `[W, M]` |
| SC-05 Sign In | `R3_SC05_Sign_In.drawio/.png` | UC-003, UC-004 `[W, M]` |
| SC-06 Register | `R3_SC06_Register.drawio/.png` | UC-001 `[W, M]` |
| SC-07 OTP Verification (popup) | `R3_SC07_OTP_Verification.drawio/.png` | UC-002 `[W, M]` |
| SC-08 Forgot / Reset Password | `R3_SC08_Forgot_Reset_Password.drawio/.png` | UC-005 `[W, M]` |
| SC-09 Dispute Policy | `R3_SC09_Dispute_Policy.drawio/.png` | UC-048 `[W, M]` |
| SC-10 Support Chatbot (widget) | `R3_SC10_Support_Chatbot.drawio/.png` | UC-083 `[W, M]` |
| SC-11 My Profile | `R3_SC11_My_Profile.drawio/.png` | UC-008, UC-009 `[W, M]` |
| SC-12 Change Password | `R3_SC12_Change_Password.drawio/.png` | UC-007 `[W, M]` |
| SC-13 Sign-in Sessions | `R3_SC13_Sign_In_Sessions.drawio/.png` | UC-010, UC-011 `[W]` |

*Note:* If the team also wants these imported into Figma later, all `.drawio` source files are clean, layered, and ready for import.
