using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SpeakDiff.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedGoogleAndBTierCompanies : Migration
    {
        // Existing BigTech company ids from SeedBigTechCompaniesAndPositions —
        // reused here (not redeclared as new rows) so new positions can FK
        // into the same companies.
        private static readonly Guid MetaId = new("11111111-0000-0000-0000-000000000001");
        private static readonly Guid AmazonId = new("11111111-0000-0000-0000-000000000002");
        private static readonly Guid AppleId = new("11111111-0000-0000-0000-000000000003");
        private static readonly Guid NvidiaId = new("11111111-0000-0000-0000-000000000004");
        private static readonly Guid TeslaId = new("11111111-0000-0000-0000-000000000005");
        private static readonly Guid MicrosoftId = new("11111111-0000-0000-0000-000000000006");

        // New companies seeded by this migration.
        private static readonly Guid GoogleId = new("11111111-0000-0000-0000-000000000007");
        private static readonly Guid NetflixId = new("11111111-0000-0000-0000-000000000008");
        private static readonly Guid UberId = new("11111111-0000-0000-0000-000000000009");
        private static readonly Guid AirbnbId = new("11111111-0000-0000-0000-000000000010");
        private static readonly Guid SalesforceId = new("11111111-0000-0000-0000-000000000011");
        private static readonly Guid AdobeId = new("11111111-0000-0000-0000-000000000012");
        private static readonly Guid OracleId = new("11111111-0000-0000-0000-000000000013");

        private static readonly DateTimeOffset SeedDate =
            new(2025, 1, 1, 0, 0, 0, TimeSpan.Zero);

        // (PositionId, OldContextualDescription, NewContextualDescription) —
        // shared by Up (applies New) and Down (restores Old) so this seed
        // migration is fully reversible.
        private static (Guid Id, string OldDescription, string NewDescription)[] DescriptionUpdates() => new[]
        {
            (
                new Guid("22220001-0000-0000-0000-000000000001"),
                "Collaborate on cross-functional teams to design, build, and ship high-impact product features across Meta's family of apps. Interviews focus heavily on coding, system design, and behavioral leadership principles (especially Move Fast and Be Bold).",
                "Collaborate on cross-functional teams to design, build, and ship high-impact product features across Meta's family of apps (Facebook, Instagram, WhatsApp, Messenger). The loop is typically 2 coding rounds (DS&A on a shared doc, no IDE), 1 mid-level system design round focused on a scalable service, and 1 behavioral round graded against Meta's core values — especially 'Move Fast' and 'Be Bold'. Interviewers probe how you handle ambiguity and cross-team dependencies, so come with 3-4 STAR stories showing measurable ownership, not just task completion."
            ),
            (
                new Guid("22220001-0000-0000-0000-000000000002"),
                "Own significant components of Meta's infrastructure and product stack. Expected to mentor others, drive technical direction, and operate with high autonomy. System design and leadership signal are key interview dimensions.",
                "Own significant components of Meta's infrastructure and product stack, driving technical direction with minimal oversight. The loop adds a dedicated system design round (usually 45-60 min on a distributed system with 100M+ users) and a deeper behavioral round probing cross-org influence, mentoring, and 'disagree and commit' scenarios. Bar raisers specifically listen for how you scoped ambiguous problems and quantified business impact, not just technical correctness."
            ),
            (
                new Guid("22220001-0000-0000-0000-000000000003"),
                "Build pipelines that power Meta's data-driven decision-making. Interview emphasis on SQL, distributed systems, and data modeling.",
                "Build and operate the pipelines that power Meta's data-driven product decisions, working with tools like Spark, Presto, Hive, and Meta's internal Data Warehouse stack. The loop includes an SQL screen, a data pipeline design round (batch vs. streaming trade-offs, schema evolution), and a coding round in Python or a general-purpose language. Behavioral questions focus on data quality incidents and how you partnered with product/analytics stakeholders."
            ),
            (
                new Guid("22220001-0000-0000-0000-000000000004"),
                "Train and deploy machine-learning models at Facebook/Instagram scale. Deep knowledge of PyTorch, model serving, and feature stores expected.",
                "Train and deploy machine-learning models that directly drive ranking and recommendation at Facebook/Instagram scale (billions of daily inferences). The loop covers ML system design (feature stores, online/offline training-serving skew), a coding round in Python/PyTorch, and a research-depth discussion of a past model you shipped. Interviewers weigh production impact — latency, A/B test lift, model staleness — as heavily as modeling technique."
            ),

            (
                new Guid("22220002-0000-0000-0000-000000000001"),
                "Design and ship services that handle millions of transactions per second. Amazon SDE interviews are famous for the Leadership Principles bar. Expect 4–5 behavioral questions combined with LeetCode-style coding and system design. Ownership and Bias for Action are the most-tested principles.",
                "Design and ship services that handle millions of transactions per second on AWS-native infrastructure. Amazon's loop is 4-5 separate interviews, each pairing 1-2 Leadership Principle behavioral questions with a coding or system design problem — meaning technical answers alone will not pass the bar. Ownership, Bias for Action, and Customer Obsession are the most frequently tested principles; every STAR story should end with a quantified result (e.g. 'reduced latency by 40%'), since Amazon interviewers document and score each principle independently on your feedback form."
            ),
            (
                new Guid("22220002-0000-0000-0000-000000000002"),
                "Own the end-to-end technical design of a product or service. Lead cross-team architectural decisions and mentor junior SDEs. Senior bar at Amazon requires clear examples of Dive Deep, Have Backbone, and Deliver Results. High system design weight in the loop.",
                "Own the end-to-end technical design of a product or service, leading cross-team architectural decisions and mentoring junior SDEs. The Senior SDE loop weights system design heavily (often 2 of 5 rounds), and the bar raiser specifically probes 'Have Backbone, Disagree and Commit' and 'Dive Deep' — expect to defend a technical decision you made that was unpopular, and to explain a production incident down to root cause. Weak answers that stay high-level without concrete metrics are the most common reason senior loops fail."
            ),
            (
                new Guid("22220002-0000-0000-0000-000000000003"),
                "Help AWS customers architect and troubleshoot cloud solutions. First responders for enterprise AWS customers. Strong networking, Linux, and at least one AWS service specialty required. Customer Obsession LP is central to all interviews.",
                "Act as a first responder for enterprise AWS customers, diagnosing production issues across networking, compute, storage, and security services under SLA pressure. Interviews test hands-on troubleshooting (VPC routing, IAM policy debugging, Linux performance triage) plus at least one deep AWS service specialty. Customer Obsession is central here more than any other LP — be ready to describe a time you de-escalated a frustrated customer while still driving toward root cause."
            ),
            (
                new Guid("22220002-0000-0000-0000-000000000004"),
                "Set the long-term technical strategy for an entire business domain. One of Amazon's most prestigious IC tracks. Principals are expected to influence org-level roadmaps, publish tech positions, and be the single-threaded owner of foundational systems. Expect a rigorous writing/doc review as part of the loop.",
                "Set the long-term technical strategy for an entire business domain as one of Amazon's most senior IC roles. Principals are the single-threaded owner of foundational systems and are expected to publish narrative 'tech position' documents that influence org-level roadmaps. The loop includes a writing sample review (Amazon famously runs on 6-pagers, not slides) and a 'bar raiser' panel that tests whether you can drive alignment across teams that don't report to you — vague answers without organizational impact rarely clear this bar."
            ),

            (
                new Guid("22220003-0000-0000-0000-000000000001"),
                "Apple SWE interviews are highly domain-specific — iOS, macOS, silicon, or services depending on the team. Coding, system design, and a strong emphasis on craftsmanship and attention to detail in behavioral rounds.",
                "Build the software that ships inside billions of Apple devices. Interviews are highly domain-specific — iOS, macOS, silicon, or services — and Apple notoriously does not publish standard rubrics, so panels vary by team. Expect whiteboard coding, a domain-specific design round, and behavioral questions that probe craftsmanship and attention to detail (Apple interviewers often ask you to critique your own past work). Confidentiality is taken seriously; avoid naming unreleased products even hypothetically."
            ),
            (
                new Guid("22220003-0000-0000-0000-000000000002"),
                "Deep expertise in Swift, Objective-C interoperability, and performance profiling expected. Senior iOS interviews include architectural design (MVC/MVVM/TCA), memory management, and concurrency with Swift Structured Concurrency.",
                "Own complex features across UIKit, SwiftUI, and Apple's platform frameworks. Senior iOS loops go deep on architectural design (MVC/MVVM/TCA trade-offs), manual memory management edge cases (retain cycles in closures), and Swift Structured Concurrency (actors, Task groups, data races). Expect a live-coding round building a small feature end-to-end and a review of your GitHub/App Store portfolio if available — Apple weighs shipped polish heavily."
            ),
            (
                new Guid("22220003-0000-0000-0000-000000000003"),
                "Apple SRE involves heavy on-call responsibilities for services like iCloud, App Store, and Apple Pay. Linux internals, distributed systems, and incident management are key interview topics.",
                "Keep Apple's global services — iCloud, App Store, Apple Pay — highly available under heavy on-call responsibilities. Interviews cover Linux internals (kernel scheduling, memory pressure), distributed systems failure modes, and a live incident-response simulation where you're handed a broken dashboard and asked to triage in real time. Confidentiality and blast-radius awareness (Apple's services touch consumer payments) come up frequently in behavioral rounds."
            ),

            (
                new Guid("22220004-0000-0000-0000-000000000001"),
                "Write and optimize CUDA kernels, memory management code, and driver interfaces. Strong C/C++ and computer architecture knowledge required. Behavioral focus is on problem-solving depth and Extreme Ownership.",
                "Write and optimize CUDA kernels, memory management code, and driver interfaces that power modern AI training clusters. Interviews are unusually deep on computer architecture — memory hierarchies, warp divergence, occupancy tuning — alongside strong C/C++ coding rounds. Behavioral questions focus on problem-solving depth over breadth: interviewers want one story told in extreme technical detail rather than several shallow ones."
            ),
            (
                new Guid("22220004-0000-0000-0000-000000000002"),
                "Work with internal teams and framework partners (PyTorch, JAX) to co-design model architectures that maximize NVIDIA hardware utilization. Publication record and strong ML theory background preferred.",
                "Research and productize deep learning models co-designed with framework partners (PyTorch, JAX) to maximize NVIDIA hardware utilization. Interviews combine an ML theory deep-dive (attention mechanisms, mixed-precision training, distributed training strategies like tensor/pipeline parallelism) with a coding round in Python/CUDA. A publication record or open-source contribution is preferred and frequently discussed in-depth during the technical screen."
            ),
            (
                new Guid("22220004-0000-0000-0000-000000000003"),
                "Low-level software development for Linux kernel, firmware, and hardware abstraction layers. Strong OS internals, concurrency, and debugging skills required.",
                "Build drivers, runtimes, and platform software for GPU systems — this means low-level Linux kernel modules, firmware, and hardware abstraction layers. Interviews test OS internals (interrupt handling, DMA, page tables), lock-free concurrency, and live debugging of a crashing kernel module using tools like gdb/kgdb. Strong signal comes from candidates who can reason about race conditions at the instruction level, not just describe them abstractly."
            ),

            (
                new Guid("22220005-0000-0000-0000-000000000001"),
                "C/C++ expertise in RTOS environments, CAN/Ethernet automotive protocols, and safety-critical coding standards (MISRA/AUTOSAR). Interviews heavily probe low-level problem-solving and fast iteration under constraints.",
                "Write real-time firmware for vehicle control and power systems, working in RTOS environments with CAN/Ethernet automotive protocols. Interviews heavily probe low-level problem-solving under hard real-time constraints (worst-case execution time, priority inversion) and knowledge of safety-critical coding standards like MISRA/AUTOSAR. Tesla's fast-iteration culture shows up in behavioral rounds too — expect questions about shipping under tight deadlines with incomplete specs."
            ),
            (
                new Guid("22220005-0000-0000-0000-000000000002"),
                "Work on the full self-driving stack: computer vision, sensor fusion, neural network inference, and motion planning. Strong C++17, Python, and ML deployment experience required.",
                "Develop perception, planning, and control software for Full Self-Driving, working across the entire autonomy stack: computer vision, multi-sensor fusion, neural network inference optimization, and motion planning. Interviews include a systems-level design round (real-time constraints on embedded inference hardware) and a coding round in modern C++ (C++17/20) plus Python for tooling. Candidates are expected to reason about failure modes with real safety consequences, not just accuracy metrics."
            ),
            (
                new Guid("22220005-0000-0000-0000-000000000003"),
                "Design and maintain distributed data ingestion and labeling infrastructure. Spark, Kafka, and large-scale storage systems (S3-compatible) are central. Speed and iteration pace are key cultural signals.",
                "Build the pipelines that ingest and label petabytes of fleet-collected video and sensor data for Autopilot model training. Core tools are Spark, Kafka, and large-scale S3-compatible object storage, with an emphasis on cost-aware pipeline design at extreme data volumes. Tesla explicitly interviews for iteration speed — expect a take-home or live exercise scored partly on how fast you produce a working (not perfect) solution."
            ),

            (
                new Guid("22220006-0000-0000-0000-000000000001"),
                "Microsoft SWE interviews combine coding (LeetCode medium/hard), system design, and behavioral questions anchored to the Growth Mindset culture. Expect to demo curiosity and cross-team collaboration in behavioral rounds.",
                "Build features across Azure, Microsoft 365, or Xbox platforms. Interviews combine coding (LeetCode medium/hard on a shared IDE with real compilation), a lightweight system design round, and behavioral questions explicitly anchored to Microsoft's 'Growth Mindset' culture. The 'As Appropriate' (senior loop member) interview at the end specifically checks whether earlier interviewers' concerns were addressed, so consistency across rounds matters more here than at most companies."
            ),
            (
                new Guid("22220006-0000-0000-0000-000000000002"),
                "Senior bar at Microsoft requires clear examples of technical leadership, influencing without authority, and shipping complex projects. System design weight increases significantly at this level.",
                "Drive the technical vision for a product area or core service. The Senior bar requires clear examples of technical leadership and influencing without direct authority across teams, plus a track record of shipping complex, multi-quarter projects. System design weight increases significantly (often a full 45-60 min round on a service Microsoft actually operates, like a messaging or identity system), and interviewers probe how you handled disagreement with a peer or manager on technical direction."
            ),
            (
                new Guid("22220006-0000-0000-0000-000000000003"),
                "Distributed systems, networking, Linux/Windows infra, and IaC (ARM/Bicep/Terraform) are the core competencies. On-call experience and SRE mindset expected at this level.",
                "Design and operate global-scale cloud infrastructure on Azure. Core competencies tested are distributed systems trade-offs, networking (VNets, load balancing, DNS failover), Linux/Windows infra internals, and Infrastructure-as-Code (ARM/Bicep/Terraform). Expect a scenario-based incident question — 'a region is down, walk me through your response' — since Azure explicitly hires for SRE mindset and on-call maturity at this level."
            ),
            (
                new Guid("22220006-0000-0000-0000-000000000004"),
                "Principals own technical direction across several teams. Interviews include architectural deep-dives, leadership scenarios, and cross-org influence questions. Written design proposals are part of the evaluation.",
                "Set multi-year technical strategy for a major product or platform, owning technical direction across several teams. Interviews include architectural deep-dives on systems with org-wide blast radius, leadership scenario questions (managing conflicting stakeholder priorities), and a review of a written design proposal you're asked to bring or produce live. Weak signal at this level is usually 'told what to build' answers rather than 'decided what to build and why'."
            ),
        };

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ── Expand existing seed positions' ContextualDescription ────────────
            foreach ((Guid id, string _, string newDescription) in DescriptionUpdates())
            {
                migrationBuilder.UpdateData(
                    table: "Positions",
                    keyColumn: "Id",
                    keyValue: id,
                    column: "ContextualDescription",
                    value: newDescription);
            }

            // ── Seed: Google (BigTech) + new BTier companies ─────────────────────
            migrationBuilder.InsertData(
                table: "Companies",
                columns: new[] { "Id", "Name", "Tier", "Description", "AmountOfEmployees", "CreatedDate", "UpdatedDate" },
                values: new object[,]
                {
                    { GoogleId,      "Google",      "BigTech", "Search, cloud, Android, and AI research powerhouse under Alphabet. Home of Gmail, Google Cloud, and DeepMind/Gemini.", "180,000+", SeedDate, SeedDate },
                    { NetflixId,     "Netflix",     "BTier",   "Streaming entertainment leader known for a high-performance, high-autonomy engineering culture.", "14,000+", SeedDate, SeedDate },
                    { UberId,        "Uber",        "BTier",   "Global ride-sharing and delivery platform operating real-time marketplaces at massive scale.", "30,000+", SeedDate, SeedDate },
                    { AirbnbId,      "Airbnb",      "BTier",   "Marketplace connecting hosts and travelers worldwide, known for design-led engineering culture.", "6,500+", SeedDate, SeedDate },
                    { SalesforceId,  "Salesforce",  "BTier",   "Enterprise CRM and cloud platform leader, home of Sales Cloud, Slack, and Einstein AI.", "70,000+", SeedDate, SeedDate },
                    { AdobeId,       "Adobe",       "BTier",   "Creative and digital experience software leader behind Photoshop, Creative Cloud, and Adobe Experience Platform.", "29,000+", SeedDate, SeedDate },
                    { OracleId,      "Oracle",      "BTier",   "Enterprise database, ERP, and cloud infrastructure provider serving large regulated industries.", "160,000+", SeedDate, SeedDate }
                });

            // ── Seed: Positions for Google + new BTier companies ─────────────────
            migrationBuilder.InsertData(
                table: "Positions",
                columns: new[] { "Id", "CompanyId", "Title", "Level", "ShortDescription", "ContextualDescription", "EstimatedSalary", "CreatedDate", "UpdatedDate" },
                values: new object[,]
                {
                    // ── Google ──────────────────────────────────────────────────────
                    {
                        new Guid("22220007-0000-0000-0000-000000000001"), GoogleId,
                        "Software Engineer", "Middle",
                        "Build products used by billions across Search, Android, Cloud, and Workspace.",
                        "Google's loop is 4-5 rounds, almost entirely DS&A coding on a shared Google Doc (no autocomplete), graded on a strict 4-pillar rubric: General Cognitive Ability, Role-Related Knowledge, Leadership, and Googleyness. A hiring committee (not your interviewers) makes the final decision from written feedback, so verbalizing your reasoning out loud matters as much as the final answer. Expect at least one round to revisit a problem from a slightly different angle to test adaptability.",
                        "$180,000 – $250,000", SeedDate, SeedDate
                    },
                    {
                        new Guid("22220007-0000-0000-0000-000000000002"), GoogleId,
                        "Senior Software Engineer", "Senior",
                        "Lead architecture and delivery for products at Google scale.",
                        "Lead architecture and delivery for products operating at Google's global scale (billions of users, exabyte-scale data). The loop adds a dedicated system design round (e.g., design a rate limiter or a globally distributed cache) and a 'Leadership' round scored on how you drove a project across team boundaries without formal authority. The hiring committee for Senior+ roles specifically looks for evidence of technical direction-setting, not just execution.",
                        "$250,000 – $380,000", SeedDate, SeedDate
                    },
                    {
                        new Guid("22220007-0000-0000-0000-000000000003"), GoogleId,
                        "Site Reliability Engineer", "Middle",
                        "Keep Google's global services reliable through engineering, not manual ops.",
                        "Google invented the SRE discipline: this role blends software engineering (50%+ coding time on automation) with production ownership of massive-scale services. Interviews include a coding round (Python/Go/C++), a systems design round emphasizing SLOs and error budgets, and a troubleshooting round where you're handed a live-looking incident and must reason through mitigation. Google explicitly avoids toil-heavy 'ops' framing — expect to be asked how you'd automate a manual process out of existence.",
                        "$190,000 – $270,000", SeedDate, SeedDate
                    },
                    {
                        new Guid("22220007-0000-0000-0000-000000000004"), GoogleId,
                        "Machine Learning Engineer", "Senior",
                        "Build and productionize ML systems across Search, Ads, and Gemini.",
                        "Build and productionize ML systems that power ranking, Ads, and Gemini-family models at enormous scale. Interviews include ML system design (feature pipelines, training-serving consistency, evaluation offline vs. online), a coding round in Python, and a deep discussion of a shipped model's trade-offs. Strong candidates connect modeling choices to measurable product metrics (CTR, revenue, latency) rather than just describing architecture.",
                        "$260,000 – $400,000", SeedDate, SeedDate
                    },

                    // ── Netflix ──────────────────────────────────────────────────────
                    {
                        new Guid("22220008-0000-0000-0000-000000000001"), NetflixId,
                        "Senior Software Engineer", "Senior",
                        "Ship high-impact systems with unusual autonomy and no formal performance reviews.",
                        "Netflix hires almost exclusively at senior+ level and operates on its famous 'Freedom and Responsibility' culture — no mandated processes, no formal PIPs, and high expectations of self-direction. Interviews focus on system design at streaming scale (CDN edge caching, chaos engineering, global failover) and behavioral questions taken directly from the Netflix Culture Memo, especially 'Judgment' and 'Courage'. Candidates who need heavy structure or frequent feedback loops are explicitly screened out.",
                        "$250,000 – $450,000", SeedDate, SeedDate
                    },
                    {
                        new Guid("22220008-0000-0000-0000-000000000002"), NetflixId,
                        "Data Engineer", "Senior",
                        "Build the data platform behind personalization and content decisions.",
                        "Build the data platform behind personalization, A/B testing, and content investment decisions, using Spark, Flink, and Netflix's internal data mesh tooling. Interviews weigh data modeling and pipeline design heavily, plus a 'metrics debate' round where you defend a data-driven recommendation against skeptical questioning — a direct test of the 'Farming for Dissent' cultural value.",
                        "$220,000 – $360,000", SeedDate, SeedDate
                    },

                    // ── Uber ─────────────────────────────────────────────────────────
                    {
                        new Guid("22220009-0000-0000-0000-000000000001"), UberId,
                        "Software Engineer", "Middle",
                        "Build real-time marketplace systems matching riders, drivers, and couriers.",
                        "Build the real-time matching and pricing systems connecting riders, drivers, and delivery couriers across a global marketplace. The loop includes standard DS&A coding, a system design round often centered on geospatial indexing or surge pricing, and a behavioral round scored against Uber's leadership principles (notably 'Customer Obsession' and 'Solve for the Customer'). Expect questions about handling high-throughput, low-latency trade-offs under real-world network unreliability.",
                        "$165,000 – $230,000", SeedDate, SeedDate
                    },
                    {
                        new Guid("22220009-0000-0000-0000-000000000002"), UberId,
                        "Senior Software Engineer", "Senior",
                        "Own critical marketplace or platform systems end-to-end.",
                        "Own critical marketplace or platform infrastructure end-to-end, such as dispatch, ETAs, or payments. Senior loops add a deeper system design round with explicit focus on consistency/availability trade-offs during regional outages, plus a technical leadership round covering how you drove a cross-team migration or deprecation. Uber interviewers frequently push on 'what breaks at 10x scale' follow-ups.",
                        "$220,000 – $340,000", SeedDate, SeedDate
                    },

                    // ── Airbnb ───────────────────────────────────────────────────────
                    {
                        new Guid("22220010-0000-0000-0000-000000000001"), AirbnbId,
                        "Software Engineer", "Middle",
                        "Build trust, search, and booking experiences on a global two-sided marketplace.",
                        "Build trust, search, and booking systems on a two-sided marketplace where quality and safety directly affect brand trust. Interviews include coding, a system design round (often search ranking or a booking/inventory system with double-booking prevention), and a strong emphasis on Airbnb's 'Be a Host' and design-quality culture — expect a portfolio or product-sense discussion even for backend roles.",
                        "$175,000 – $250,000", SeedDate, SeedDate
                    },
                    {
                        new Guid("22220010-0000-0000-0000-000000000002"), AirbnbId,
                        "Senior Software Engineer", "Senior",
                        "Drive technical strategy for core marketplace or trust & safety systems.",
                        "Drive technical strategy for core marketplace, payments, or trust & safety systems that must balance host/guest fairness with fraud prevention. Senior interviews add a cross-functional collaboration round (working with Trust, Legal, and Design) and deeper system design focused on data consistency across payments and booking state machines.",
                        "$230,000 – $360,000", SeedDate, SeedDate
                    },

                    // ── Salesforce ───────────────────────────────────────────────────
                    {
                        new Guid("22220011-0000-0000-0000-000000000001"), SalesforceId,
                        "Software Engineer", "Middle",
                        "Build multi-tenant enterprise CRM software used by millions of businesses.",
                        "Build multi-tenant enterprise software on Salesforce's core Platform or product clouds (Sales, Service, Slack). A defining interview theme is multi-tenancy: expect design questions about isolating customer data and performance in a shared-infrastructure architecture, alongside standard coding rounds in Java/Apex. Behavioral rounds are graded against Salesforce's 'Ohana' culture and V2MOM goal-setting framework — be ready to connect your work to measurable business outcomes.",
                        "$160,000 – $225,000", SeedDate, SeedDate
                    },
                    {
                        new Guid("22220011-0000-0000-0000-000000000002"), SalesforceId,
                        "Senior Software Engineer", "Senior",
                        "Lead design of scalable, secure multi-tenant enterprise systems.",
                        "Lead design of scalable, secure multi-tenant systems serving regulated enterprise customers (finance, healthcare). Senior loops emphasize security and compliance trade-offs (SOC 2, data residency) alongside classic system design, plus a leadership round on driving a platform migration with minimal customer disruption — enterprise SaaS uptime expectations are unusually strict here.",
                        "$220,000 – $330,000", SeedDate, SeedDate
                    },

                    // ── Adobe ────────────────────────────────────────────────────────
                    {
                        new Guid("22220012-0000-0000-0000-000000000001"), AdobeId,
                        "Software Engineer", "Middle",
                        "Build creative and digital experience tools used by millions of creators.",
                        "Build creative tools (Photoshop, Premiere, Creative Cloud) or digital experience platform services used by millions of creators and enterprises. Interviews include standard coding rounds, a design round often focused on performance-sensitive desktop/cloud hybrid architectures (large file handling, real-time collaboration/sync), and behavioral questions on cross-functional work with designers and product managers, since Adobe's culture is unusually design-centric for an engineering org.",
                        "$155,000 – $220,000", SeedDate, SeedDate
                    },
                    {
                        new Guid("22220012-0000-0000-0000-000000000002"), AdobeId,
                        "Senior Software Engineer", "Senior",
                        "Own core rendering, sync, or AI-assisted creative-tooling systems.",
                        "Own core systems like rendering pipelines, cloud-document sync, or Adobe Firefly's generative AI integration. Senior interviews go deeper on performance engineering (GPU pipeline bottlenecks, large asset streaming) and include a round on mentoring/leading feature squads. Adobe increasingly tests AI/ML-adjacent system design given the Firefly and Sensei product lines.",
                        "$210,000 – $310,000", SeedDate, SeedDate
                    },

                    // ── Oracle ───────────────────────────────────────────────────────
                    {
                        new Guid("22220013-0000-0000-0000-000000000001"), OracleId,
                        "Software Engineer", "Middle",
                        "Build database, ERP, or cloud infrastructure software for enterprise customers.",
                        "Build database engine internals, ERP application logic, or Oracle Cloud Infrastructure (OCI) services relied on by large regulated enterprises (banking, government, healthcare). Interviews lean heavily on data structures, algorithms, and SQL/database internals (indexing, query planning, transaction isolation), reflecting Oracle's database-first legacy. Reliability and backward compatibility come up often in behavioral rounds, since customers run decades-old systems on this stack.",
                        "$150,000 – $210,000", SeedDate, SeedDate
                    },
                    {
                        new Guid("22220013-0000-0000-0000-000000000002"), OracleId,
                        "Senior Software Engineer", "Senior",
                        "Design database internals or cloud infrastructure systems at enterprise scale.",
                        "Design core database engine components or OCI infrastructure services (compute, networking, storage) at enterprise scale. Senior interviews include a deep system design round on distributed transactions or storage engine trade-offs (B-trees vs LSM trees), plus a discussion of how you managed a high-stakes production issue in a system customers depend on for regulatory compliance.",
                        "$200,000 – $300,000", SeedDate, SeedDate
                    }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // ── Remove new positions (Google + BTier companies) ──────────────────
            migrationBuilder.DeleteData(
                table: "Positions",
                keyColumn: "Id",
                keyValues: new object[]
                {
                    new Guid("22220007-0000-0000-0000-000000000001"),
                    new Guid("22220007-0000-0000-0000-000000000002"),
                    new Guid("22220007-0000-0000-0000-000000000003"),
                    new Guid("22220007-0000-0000-0000-000000000004"),
                    new Guid("22220008-0000-0000-0000-000000000001"),
                    new Guid("22220008-0000-0000-0000-000000000002"),
                    new Guid("22220009-0000-0000-0000-000000000001"),
                    new Guid("22220009-0000-0000-0000-000000000002"),
                    new Guid("22220010-0000-0000-0000-000000000001"),
                    new Guid("22220010-0000-0000-0000-000000000002"),
                    new Guid("22220011-0000-0000-0000-000000000001"),
                    new Guid("22220011-0000-0000-0000-000000000002"),
                    new Guid("22220012-0000-0000-0000-000000000001"),
                    new Guid("22220012-0000-0000-0000-000000000002"),
                    new Guid("22220013-0000-0000-0000-000000000001"),
                    new Guid("22220013-0000-0000-0000-000000000002")
                });

            // ── Remove new companies (Google + BTier) ─────────────────────────────
            migrationBuilder.DeleteData(
                table: "Companies",
                keyColumn: "Id",
                keyValues: new object[]
                {
                    GoogleId, NetflixId, UberId, AirbnbId, SalesforceId, AdobeId, OracleId
                });

            // ── Restore original (shorter) ContextualDescription values ──────────
            foreach ((Guid id, string oldDescription, string _) in DescriptionUpdates())
            {
                migrationBuilder.UpdateData(
                    table: "Positions",
                    keyColumn: "Id",
                    keyValue: id,
                    column: "ContextualDescription",
                    value: oldDescription);
            }
        }
    }
}
