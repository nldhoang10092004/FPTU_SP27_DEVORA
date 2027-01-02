# DVR-36 — R3 Business Flows (BPMN) & Foundation Spec Edits (for Trung)

> Branch: `doc/DVR-36-bpmn-foundation-specs` · Owner: HuanNK  
> Scope: Section II.1 (Fig. 2–4), FE-01..FE-04 (`BR-01–BR-17`, `BR-35`), wireframes `SC-01..SC-13`.

> **Merge note:** Do NOT overwrite `Report3_Software Requirement Specification.docx` from this branch. Use `main` (after PR #20) as the base and apply the text edits & images below.

> **Status (01/01/2027, DVR-42):** all edits below are applied in Report 3. `<MSG-TBD>` became `MSG117` (UC-033), `MSG118` (UC-029) and `MSG119` (UC-060). The SMS delivery of `VERIFY_PHONE` codes is simulated in the capstone.

## 1. Updated Diagrams (`docs/reports/R3_diagrams/`)

Redrawn in **pure black & white / monochrome BPMN 2.0** (clean 1-line title, no subtitle or footer bars; editable `.drawio` XML + 2× crisp `.png`).

| Figure | Files | Key BPMN 2.0 fixes (after PR #22 review) |
|---|---|---|
| Fig. 2 — BF-01 Buy a Ready-Made Product | `bf01.drawio`, `bf01.png` | Separate **Pool `DEVORA`** (`Buyer`, `DEVORA System`, `Seller`) and **Pool `SePay (Sandbox)`**; solid sequence flows inside `DEVORA`, dashed message flows only across pools. **Event-based gateway** for payment wait (`Timer 24 h` vs `Webhook`). `REJECTED (401)` / `DUPLICATE (200 OK)` loop back to waiting gateway; `UNMATCHED` goes to **Payment Reconciliation (`UC-040`)**. **Event-based gateway** placed right after escrow hold creation (`expires_at`) so optional file download never blocks auto-release. `Release ONCE` and `Order COMPLETED` live in `DEVORA System`. |
| Fig. 3 — BF-02 Custom Request with Milestones | `bf02.drawio`, `bf02.png` | Pool `DEVORA` (`Buyer`, `DEVORA System`, `Seller (VERIFIED)`) + call/sub-process **`[+] Pay via SePay (BF-01)`**. **Boundary timer (`due date`)** attached to `Deliver files` → auto-cancel, `REFUND_PENDING` → Admin confirms external refund (`UC-053`) → `REFUNDED` (does not route to BF-03). **Event-based gateway** with 4 branches: `Accept`, `Request revision (used < 2)`, `Open dispute (any time in window)`, `Timer auto-release`. Separate incoming/outgoing edges on `Compare bids`, `Propose / approve milestones`, and `Pay via SePay`. |
| Fig. 4 — BF-03 Dispute and Refund Resolution | `bf03.drawio`, `bf03.png` | **No blocking parallel join** waiting on Buyer & Seller. Once `hold → DISPUTED` and `dispute → OPEN`, Admin can immediately `Take case (UNDER_REVIEW, UC-052)`. Buyer/Seller messages & evidence are optional/non-blocking anytime while `OPEN`/`UNDER_REVIEW`. |

*Note on A4 readability:* Place BF-01 and BF-02 on **landscape pages** (or split each diagram into 2 halves) when embedding into Word so labels remain comfortably readable when printed.

### Section II.1 Product Overview check
- **BF-02 paragraph:** clarify *"verified sellers bid (price, timeline, approach)"* to align with R1 Seller Verification.
- **BF-02 overdue handling:** align paragraph with `UC-076` / `BR-45` update below (auto-cancel & `REFUND_PENDING`, not merely "flag").

---

## 2. Exact Text Edits for Report 3 (send to Trung)

*Assign the next free `MSGxx` IDs in R3 Table 10 wherever marked `<MSG-TBD>`.*

### 2.1 UC-033 Submit Seller Verification (Section 3.3.1) — resolves R3 Review M2
*Consistent single flow: email and phone MUST already be verified before opening/submitting UC-033.*
- **Update Preconditions:**
  > • The user is a seller whose status is `UNVERIFIED` or `REJECTED` and who has no `PENDING` request.  
  > • The user's **email address and phone number are both verified** (`email_verified_at` and `phone_verified_at` are set; phone is verified via SC-11 / UC-002 `VERIFY_PHONE`).
- **Normal flow:** Keep clean 3-step submission flow (enter legal name, ID number, upload ID document ≤ 5 MB, optional portfolio note → encrypt & store privately, create `PENDING` request → `MSG51`).
- **Add Exception flow EX-2:**
  > **EX-2 – Email or phone not verified**  
  > 1. The system blocks submission and shows `<MSG-TBD>` *"Please verify your email and phone number before submitting seller verification."* (link to SC-11).
- **Update Business rules:** add `BR-03` alongside `BR-17, BR-55`.

### 2.2 BR-17 Seller Verification (Section 5.1)
> **BR-17** | Seller verification: sellers must have both email and phone verified (`VERIFY_PHONE` OTP, BR-03) before submitting a verification request; one `PENDING` request per seller; identity data encrypted at rest; rejection requires a reason; only `VERIFIED` sellers receive the verified badge, can submit paid listings for publishing (UC-029), and can place bids on custom requests (UC-060).

### 2.3 UC-029 Submit Product for Publishing & BR-11
- **UC-029 Preconditions:** add *"The seller's verification status is `VERIFIED` and the shop is not suspended."*
- **UC-029 Normal flow step 2:** include `VERIFIED` seller status in the checklist check *(keep `UC-109 Run Automated Listing Checks` from PR #20 when combining!)*.
- **UC-029 EX-1:** if unverified, show `<MSG-TBD>` linking to SC-37 Seller Verification.
- **BR-11:** add `VERIFIED` seller status (`BR-17`) to the publishing checklist.

### 2.4 UC-060 Submit Bid & BR-38
- **UC-060 Preconditions:** add *"the seller's verification status is `VERIFIED`."*
- **UC-060 EX-3 – Seller not verified:** show `<MSG-TBD>` *"Complete seller verification before placing a bid."* (link to SC-37).
- **BR-38 (update to match UC-060):** add *"Only `VERIFIED` sellers (BR-17) whose shop is not suspended may submit bids."*

### 2.5 UC-013 View Product Details (SC-03) — file list before purchase
- Add to **Function description & Normal flow step 2:**
  > Show the list of deliverable files included in the current `READY` version before purchase (file name, type/extension, size, and ClamAV scan status `CLEAN`) — required by proposal §3.5 and Digital Goods Dispute Policy.

### 2.6 Overdue Milestone Auto-Cancel Alignment (BF-02, UC-076, BR-26, BR-44, BR-45, Fig. 28 & 30)
To match **proposal §3.5 Exception Handling** (*"the order or milestone is cancelled automatically and a refund request is created"*), update these R3 entries together:
- **UC-076** (rename `Flag Overdue Milestones` → **`Cancel Overdue Milestones`**): when a **`FUNDED` or `REVISION_REQUESTED`** milestone passes `due_at`, scheduler atomically sets milestone → `CANCELLED`, moves hold → `REFUND_PENDING`, writes the **`REFUND_REQUESTED` ledger transaction** (matching UC-052 step 4), creates a `PENDING` refund record for Admin confirmation (`UC-053`), and notifies both parties.
- **UC-076, BR-44, BR-45:** the overdue rule applies to milestones in status **`FUNDED` or `REVISION_REQUESTED`** whose `due_at` has passed.
- **UC-070 step 2, BR-42:** when a revision is requested, the system sets a new due date in the same transaction: `due_at = max(current due_at, request time + MILESTONE_REVISION_DAYS)` (computed by the system, not entered by the buyer), and notifies the seller of the new due date.
- **Platform Settings (SC-52):** add **`MILESTONE_REVISION_DAYS`** (default **3**). Changing this setting never changes `due_at` values already stored. *(Adding the key to `docs/db/schema.sql` will be done in a separate PR.)*
- **Contract after overdue auto-cancel (decided — add to `UC-076` and `BR-45`):** the contract remains **`ACTIVE`** and all remaining milestones stay unchanged; to stop the whole contract, both parties use the mutual cancellation flow (`UC-073`, `UC-074`).
- **`UC-036 EX-2` amount mismatch (decided):** outcome is **`UNMATCHED`** and sent to Payment Reconciliation (`UC-040`). `REJECTED` is used **only** for invalid signatures (`EX-1`). Remove `"(or REJECTED for an amount mismatch)"` from `EX-2`. *(BF-01 diagram already matches — no diagram change needed.)*
- **BR-26 (Escrow transitions):** allow **`HOLDING → REFUND_PENDING`** (system auto-cancel of an overdue milestone, `UC-076`).
- **BR-44 (Cancellation):** clarify that overdue auto-cancellation is the one system-initiated exception where a `FUNDED` or `REVISION_REQUESTED` milestone moves directly to `REFUND_PENDING` without requiring a manual buyer dispute; all other funded cancellations go through agreement or dispute.
- **BR-45 (Overdue milestones):** change *"flag"* → *"automatically cancel the milestone (`FUNDED` or `REVISION_REQUESTED` past `due_at`), write `REFUND_REQUESTED` to the ledger, and move the escrow hold to `REFUND_PENDING` for external refund confirmation (`UC-053`). The contract remains `ACTIVE` and remaining milestones are unchanged (stopping the whole contract uses mutual cancellation `UC-073`, `UC-074`)."*
- **Figure 28 (Escrow hold states):** add transition `HOLDING → REFUND_PENDING` labeled `overdue auto-cancel (UC-076)`.
- **Figure 30 (Milestone states):** add **`FUNDED → CANCELLED`** and **`REVISION_REQUESTED → CANCELLED`**, both labeled `overdue (UC-076)`.

---

## 3. Consistency Notes (`FE-01..FE-04`, `BR-01–BR-17`, `BR-35`)
- **DVR-67 reminder:** `docs/db/schema.sql` table `categories` has no `parent` or `order` columns; team must decide before coding `DVR-67` whether to update `schema.sql` via PR or update R3.
- **PR #21 sync:** `doc/DVR-34-update-r3` should also pull these updated diagrams & edits.

---

## 4. Wireframes `SC-01..SC-13` (`assets/image/`)

Matching `DVR-53` (`assets/image/R3_SC40..SC54_*.drawio/.png`): `600×420` `.drawio` (XML verified) + `1800×1260` monochrome `.png`, **`₫` currency format per `BR-12`** (e.g. `1.080.000 ₫`).

| Screen | Files | UC / Channel |
|---|---|---|
| SC-01 Home | `R3_SC01_Home.drawio/.png` | UC-012 `[W, M]` |
| SC-02 Product Search & Browse | `R3_SC02_Product_Search_Browse.drawio/.png` | UC-012, UC-081 `[W, M]` |
| SC-03 Product Details | `R3_SC03_Product_Details.drawio/.png` | UC-013 `[W, M]` (incl. file list before purchase) |
| SC-04 Seller Shop | `R3_SC04_Seller_Shop.drawio/.png` | UC-014 `[W, M]` |
| SC-05 Sign In | `R3_SC05_Sign_In.drawio/.png` | UC-003, UC-004 `[W, M]` |
| SC-06 Register | `R3_SC06_Register.drawio/.png` | UC-001 `[W, M]` |
| SC-07 OTP Verification (popup) | `R3_SC07_OTP_Verification.drawio/.png` | UC-002 `[W, M]` |
| SC-08 Forgot / Reset Password | `R3_SC08_Forgot_Reset_Password.drawio/.png` | UC-005 `[W, M]` |
| SC-09 Dispute Policy | `R3_SC09_Dispute_Policy.drawio/.png` | UC-048 `[W, M]` (BR-31 reasons, no change-of-mind, effective date, default 48 h configurable) |
| SC-10 Support Chatbot (widget) | `R3_SC10_Support_Chatbot.drawio/.png` | UC-083 `[W, M]` |
| SC-11 My Profile | `R3_SC11_My_Profile.drawio/.png` | UC-008, UC-009 `[W, M]` |
| SC-12 Change Password | `R3_SC12_Change_Password.drawio/.png` | UC-007 `[W, M]` |
| SC-13 Sign-in Sessions | `R3_SC13_Sign_In_Sessions.drawio/.png` | UC-010, UC-011 `[W]` |

*Note:* All payment, escrow, refund, and dispute flows require manual review by another teammate after updates (AI Use Declaration).

---

## 5. Revision Log (Review Fixes Applied)

| Commit | Summary of Changes |
|---|---|
| `7c4b7e9` | Fixed initial PR #22 review: **BF-01** split `DEVORA` & `SePay (Sandbox)` pools, event-based gateway for 24 h payment wait & `expires_at` auto-release (download never blocks timer), `REJECTED`/`DUPLICATE` loop back, `UNMATCHED` → `UC-040`; **BF-02** sub-process `[+] Pay via SePay (BF-01)`, boundary timer `due date` → auto-cancel → `REFUND_PENDING` → `UC-053` → `REFUNDED`, 4-branch review gateway, separated edges; **BF-03** removed blocking parallel join (`OPEN` → Admin `UC-052`); removed personal email; added §2.6 (`UC-076`, `BR-26`, `BR-44`, `BR-45`, Fig. 28/30), consistent `UC-033`, `BR-38` alignment, `UC-013` pre-purchase file list; fixed `SC-03`, `SC-09`, and `₫` currency formatting. |
| `9eb9ee2` | Synced branch with latest `origin/main` (including PR #18, #19, #20) with zero conflicts; kept `main`'s latest `Report3_Software Requirement Specification.docx`. |
| `fa883f7` | Resolved independent `/doc-review` findings: **BF-03** replaced intra-pool message flows with BPMN Text Annotations + dotted associations (`BLOCKER`); **BF-01** added `Files Downloaded` & `Payment Sent` End events, `Split (+)` before QR/Wait and `Merge (×)` before release; **BF-02** added `Admin` lane for `UC-053`; descriptive End event names across BF-01–03; nested `lane_*` inside `pool_*` and nodes inside `lane_*` in XML; **SC-09** aligned valid dispute reasons 1:1 with `docs/db/schema.sql` (`ck_disputes_reason`: missing files, corrupted files, malware, not as described, criteria not met); **SC-01** `₫` currency; **SC-11** added `Sample data is synthetic.`. |
| `7670939` | Resolved remaining PR #22 comment items: §2.6 added `REFUND_REQUESTED` ledger entry (`UC-076`/`BR-45`), flagged open team decision on overdue `REVISION_REQUESTED` (`BR-43` pause), added remaining-milestone/contract handling note, flagged `UC-036 EX-2` outcome alignment; **BF-02** changed `both approve` → `proposal sent`; **SC-01** `2.000.000–5.000.000 ₫`; **SC-02** added total result count; **SC-06** added `Continue with Google`, `Create account`, and `Terms of Use and the Digital Goods Policy`; **SC-08** updated to reference SC-07 popup (with Resend); **SC-11** added username, join date, and `Sign out of all devices`; **SC-13** added `Sign-in` time column, `This device`, and `Sign out` buttons. |
| `945da8b` | Applied final team decisions from PR #22 comment: §2.6 (`UC-076`, `BR-45`) contract remains `ACTIVE` after overdue milestone auto-cancel (remaining milestones unchanged; full stop uses `UC-073`/`UC-074`); `UC-036 EX-2` amount mismatch is strictly `UNMATCHED` → `UC-040` (`REJECTED` only for invalid signature `EX-1`). |
| *(latest)* | Resolved remaining PR #22 review `6582255379` & comment items: §2.6 finalized `REVISION_REQUESTED` overdue rule (`UC-076`/`BR-44`/`BR-45`), `UC-070`/`BR-42` `due_at = max(current due_at, request time + MILESTONE_REVISION_DAYS)`, `Platform Settings` `MILESTONE_REVISION_DAYS` (default 3), and Fig. 30 `REVISION_REQUESTED → CANCELLED`; **BF-01** rerouted `Complete order → Review product` and `bank transfer` around empty space (not behind boxes); **BF-02** routed `Auto-release` timer below `Open dispute` / `Dispute (BF-03)` and added `new due date` to revision label; **SC-06/SC-11** replaced real member name with synthetic `Alex Tran` / `alex_demo`; **SC-07/11/12/13** moved developer notes out of UI into footers. |
