using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SpeakDiff.Api.Migrations
{
    /// <inheritdoc />
    // Tops up every company (BigTech + BTier) to at least 30 positions each
    // by applying a shared pool of 30 generic-but-detailed role templates
    // (covering backend/frontend/mobile/data/ML/infra/security/QA/EM/TPM
    // tracks) across all 13 companies. Rows are generated in code rather than
    // hand-typed 390 times, using deterministic ids so Down() can reverse
    // this seed precisely without touching any other migration's data.
    public partial class SeedExpandedPositionsPerCompany : Migration
    {
        private static readonly DateTimeOffset SeedDate =
            new(2025, 1, 1, 0, 0, 0, TimeSpan.Zero);

        private static readonly (Guid Id, string Name)[] Companies =
        {
            (new Guid("11111111-0000-0000-0000-000000000001"), "Meta"),
            (new Guid("11111111-0000-0000-0000-000000000002"), "Amazon"),
            (new Guid("11111111-0000-0000-0000-000000000003"), "Apple"),
            (new Guid("11111111-0000-0000-0000-000000000004"), "NVIDIA"),
            (new Guid("11111111-0000-0000-0000-000000000005"), "Tesla"),
            (new Guid("11111111-0000-0000-0000-000000000006"), "Microsoft"),
            (new Guid("11111111-0000-0000-0000-000000000007"), "Google"),
            (new Guid("11111111-0000-0000-0000-000000000008"), "Netflix"),
            (new Guid("11111111-0000-0000-0000-000000000009"), "Uber"),
            (new Guid("11111111-0000-0000-0000-000000000010"), "Airbnb"),
            (new Guid("11111111-0000-0000-0000-000000000011"), "Salesforce"),
            (new Guid("11111111-0000-0000-0000-000000000012"), "Adobe"),
            (new Guid("11111111-0000-0000-0000-000000000013"), "Oracle")
        };

        // (Title, Level, ShortDescription, ContextualDescription template
        // with "{0}" as the company name placeholder, EstimatedSalary)
        private static readonly (string Title, string Level, string ShortDescription, string ContextualDescriptionTemplate, string EstimatedSalary)[] Templates =
        {
            (
                "Backend Engineer", "Middle",
                "Build and scale server-side services and APIs.",
                "Design, build, and operate server-side services and APIs that power {0}'s core products. Interviews cover data structures and algorithms, a service-oriented system design round (API contracts, data modeling, scaling reads/writes), and a debugging exercise on a realistic production-style bug. Behavioral questions focus on how you balance shipping speed against long-term maintainability.",
                "$150,000 – $220,000"
            ),
            (
                "Frontend Engineer", "Middle",
                "Build performant, accessible user interfaces used by millions.",
                "Build performant, accessible user interfaces for {0}'s web products, working closely with design and product. Interviews include a live coding round in JavaScript/TypeScript (often building a small component with state management), a round on rendering performance and accessibility trade-offs, and a discussion of a UI bug you diagnosed under real user load. Attention to detail on cross-browser and a11y edge cases is a strong signal here.",
                "$145,000 – $210,000"
            ),
            (
                "Full-Stack Engineer", "Middle",
                "Ship end-to-end features across the frontend and backend stack.",
                "Ship end-to-end features spanning {0}'s frontend and backend stack, from UI to data layer. The loop mixes a frontend coding round, a backend/API design round, and a behavioral round on how you scoped and delivered a feature solo from idea to production. Generalist breadth is valued as much as depth in any single layer.",
                "$150,000 – $225,000"
            ),
            (
                "iOS Engineer", "Middle",
                "Build native mobile experiences on Apple platforms.",
                "Build native mobile experiences for {0} using Swift and modern iOS frameworks (SwiftUI, Combine/async-await). Interviews include a live-coding round building a small feature, a round on memory management and concurrency, and a discussion of app architecture (MVVM, modularization) at scale. App Store release process familiarity and offline/sync handling are common follow-up topics.",
                "$155,000 – $230,000"
            ),
            (
                "Android Engineer", "Middle",
                "Build native mobile experiences on the Android platform.",
                "Build native mobile experiences for {0} using Kotlin and Jetpack (Compose, Coroutines, Room). Interviews include a live-coding round, a round on Android lifecycle and background execution constraints, and an architecture discussion (MVVM/MVI, modularization across a large app). Battery/network efficiency trade-offs on low-end devices come up frequently.",
                "$150,000 – $225,000"
            ),
            (
                "Data Engineer", "Middle",
                "Build the pipelines and data models powering analytics and ML.",
                "Build and operate the batch/streaming pipelines and data models that power analytics, reporting, and ML features at {0}. Interviews include a SQL screen, a pipeline design round (schema evolution, backfills, exactly-once vs at-least-once processing), and a coding round in Python/Scala/Spark. Data quality incident handling is a common behavioral topic.",
                "$155,000 – $225,000"
            ),
            (
                "Data Scientist", "Middle",
                "Turn data into product and business decisions.",
                "Analyze product and business data to drive decisions at {0}, from experiment design to causal inference. Interviews include a statistics/probability round, a SQL and product-sense case study (e.g. 'metric X dropped 10%, why?'), and a coding round in Python/R. Strong candidates connect analysis directly to a concrete business recommendation, not just a finding.",
                "$150,000 – $220,000"
            ),
            (
                "Machine Learning Engineer", "Middle",
                "Train and productionize ML models used in real products.",
                "Train and productionize machine learning models embedded in {0}'s products. Interviews include ML fundamentals (bias/variance, evaluation metrics, feature engineering), a coding round in Python, and a system design round on model serving, monitoring, and retraining pipelines. Interviewers look for production awareness — latency, drift, rollback plans — not just modeling theory.",
                "$180,000 – $280,000"
            ),
            (
                "Research Scientist", "Senior",
                "Advance the state of the art and translate research into products.",
                "Conduct original research and translate findings into shipped product features at {0}. Interviews include a deep-dive into your publication record or past research, a whiteboard problem testing theoretical foundations, and a discussion of how you'd productionize a research idea under real latency/cost constraints. A strong publication record or demonstrable novel contribution is expected at this level.",
                "$220,000 – $360,000"
            ),
            (
                "Site Reliability Engineer", "Middle",
                "Keep production systems available through engineering, not manual ops.",
                "Improve reliability, observability, and incident response for {0}'s production systems through automation rather than manual operations. Interviews include a coding/scripting round, a systems design round on SLOs and error budgets, and a live incident-triage exercise. On-call rotation expectations and blameless postmortem culture are discussed directly.",
                "$165,000 – $245,000"
            ),
            (
                "DevOps Engineer", "Middle",
                "Build CI/CD pipelines and infrastructure automation.",
                "Build and maintain CI/CD pipelines, infrastructure-as-code, and deployment automation for {0}'s engineering teams. Interviews include a scripting/coding round (Bash/Python/Go), an IaC design round (Terraform/Ansible/Helm), and a troubleshooting scenario on a broken pipeline or environment drift. Security of the deployment pipeline itself is a recurring theme.",
                "$150,000 – $220,000"
            ),
            (
                "Cloud Infrastructure Engineer", "Middle",
                "Design and operate scalable cloud infrastructure.",
                "Design and operate the cloud infrastructure (compute, networking, storage) underpinning {0}'s services. Interviews cover networking fundamentals (VPCs, load balancing, DNS), a capacity-planning/cost-optimization case study, and an incident-response scenario involving a regional outage. Multi-region failover design is a common deep-dive.",
                "$160,000 – $240,000"
            ),
            (
                "Security Engineer", "Middle",
                "Protect systems, data, and users from real-world threats.",
                "Identify and remediate vulnerabilities across {0}'s applications and infrastructure, and build tooling to prevent regressions. Interviews include a secure-code-review exercise, a threat-modeling discussion for a hypothetical feature, and a round on incident response for a live compromise scenario. Candidates are expected to balance security rigor against shipping velocity, not block it outright.",
                "$170,000 – $260,000"
            ),
            (
                "QA / SDET Engineer", "Middle",
                "Build automated testing systems that catch bugs before customers do.",
                "Design and build automated test frameworks and CI test infrastructure that catch regressions before they reach {0}'s customers. Interviews include a coding round writing test automation, a discussion of test strategy trade-offs (unit vs integration vs e2e coverage), and a case study on triaging a flaky test suite. Advocacy for quality without blocking releases is a key behavioral theme.",
                "$135,000 – $195,000"
            ),
            (
                "Database Engineer", "Middle",
                "Operate and optimize the databases that everything else depends on.",
                "Operate, tune, and scale the relational and/or distributed databases that {0}'s critical services depend on. Interviews include SQL and query-plan analysis, a design round on schema/index trade-offs at scale, and a troubleshooting scenario involving a production slow-query incident. Replication, sharding, and backup/restore strategy come up frequently.",
                "$160,000 – $235,000"
            ),
            (
                "Platform Engineer", "Middle",
                "Build the internal tools and services other engineers depend on.",
                "Build internal developer platforms, tooling, and shared services used by hundreds of engineers at {0}. Interviews include a coding round, a design round on internal API/tooling ergonomics, and a discussion of how you drove adoption of a platform change across teams that don't report to you. Developer experience and self-service are core evaluation themes.",
                "$165,000 – $245,000"
            ),
            (
                "Network Engineer", "Middle",
                "Design and operate the network fabric behind global-scale services.",
                "Design, operate, and troubleshoot the network fabric (routing, load balancing, CDN, DNS) behind {0}'s global-scale services. Interviews cover networking fundamentals (BGP, TCP/IP internals), a capacity and redundancy design exercise, and a live packet-level troubleshooting scenario. Experience with software-defined networking is a plus at larger scale.",
                "$150,000 – $220,000"
            ),
            (
                "Embedded Software Engineer", "Middle",
                "Write firmware and low-level software for hardware products.",
                "Write firmware and low-level control software for hardware products at {0}, working close to the metal in C/C++. Interviews include a systems programming coding round, a discussion of real-time constraints and interrupt handling, and a debugging exercise on a hypothetical hardware/firmware interaction bug. Power and memory footprint trade-offs are recurring topics.",
                "$150,000 – $215,000"
            ),
            (
                "Engineering Manager", "Senior",
                "Lead and grow a team of engineers while owning delivery.",
                "Lead and grow a team of engineers at {0}, owning both people development and technical delivery for your team's roadmap. Interviews include a technical screen (enough depth to earn team credibility), a people-management case study (underperformer, conflict resolution, calibration), and a round on driving a cross-team technical initiative. Ability to still go deep technically when needed is explicitly evaluated.",
                "$220,000 – $340,000"
            ),
            (
                "Technical Program Manager", "Senior",
                "Drive cross-team execution on complex, multi-quarter technical programs.",
                "Drive cross-team execution on complex, multi-quarter technical programs at {0}, without direct authority over the engineers involved. Interviews include a program-planning case study (dependency mapping, risk identification), a stakeholder-conflict scenario, and a technical-depth check to confirm you can meaningfully unblock engineering discussions. Written status-reporting samples are often requested.",
                "$180,000 – $270,000"
            ),
            (
                "Solutions Architect", "Senior",
                "Design end-to-end technical solutions for large customers or internal orgs.",
                "Design end-to-end technical solutions integrating {0}'s platform into large customer or internal-org environments. Interviews include a whiteboard architecture exercise for an ambiguous customer requirement, a discussion of trade-offs you made on a past complex integration, and a presentation-style round where you defend a design to a skeptical technical audience. Communication clarity is weighted as heavily as technical correctness.",
                "$170,000 – $260,000"
            ),
            (
                "Growth Engineer", "Middle",
                "Run rapid, data-informed experiments to move core growth metrics.",
                "Build and run rapid, data-informed experiments (A/B tests, funnel optimization) to move core growth metrics at {0}. Interviews include a coding round, a product-analytics case study on interpreting an experiment result, and a discussion of a growth experiment you ran that failed and what you learned. Speed of iteration is explicitly valued over polish.",
                "$150,000 – $220,000"
            ),
            (
                "Business Intelligence Engineer", "Middle",
                "Build dashboards and metrics infrastructure leadership relies on.",
                "Build the dashboards, metrics definitions, and semantic data layer that {0}'s leadership relies on for decision-making. Interviews include an advanced SQL round, a data-modeling exercise (star schema, metric consistency across teams), and a stakeholder-communication scenario translating ambiguous asks into precise metric definitions.",
                "$135,000 – $195,000"
            ),
            (
                "Data Analyst", "Associate",
                "Answer business questions with rigorous, self-service analysis.",
                "Answer concrete business questions for product and operations teams at {0} using SQL, spreadsheets, and lightweight scripting. Interviews include a SQL screen, a case study interpreting a metrics dashboard, and a communication round presenting a finding to a non-technical stakeholder. Precision and skepticism of your own numbers are explicitly tested.",
                "$95,000 – $140,000"
            ),
            (
                "Staff Software Engineer", "SeniorPlus",
                "Set technical direction across multiple teams without being a manager.",
                "Set technical direction across multiple teams at {0} as a senior individual contributor, without formal management authority. Interviews include a deep system design round on a company-critical system, a technical-leadership behavioral round on driving a cross-team initiative, and a review of a design document or RFC you authored. The bar is explicitly about organizational technical influence, not just individual output.",
                "$260,000 – $400,000"
            ),
            (
                "Principal Engineer", "SeniorPlus",
                "Own long-term technical strategy for a major system or domain.",
                "Own long-term technical strategy for a major system or business domain at {0}. The loop includes a rigorous architecture deep-dive, a written-document review (a tech position or design proposal you're asked to bring), and a panel round testing whether you can drive alignment across teams and leaders with competing priorities. Vague, high-level answers without measurable organizational outcomes are the most common reason this loop fails.",
                "$300,000 – $480,000"
            ),
            (
                "Product Manager, Technical", "Senior",
                "Define product strategy for a technically complex, platform-level product.",
                "Define product strategy and roadmap for a technically complex, platform-level product at {0}, working closely with engineering on feasibility trade-offs. Interviews include a product-sense case study, a technical-depth screen to confirm you can hold your own in architecture discussions, and an execution round on how you sequenced a roadmap under resource constraints. Being able to read and question a system design doc is a common bar-raiser check.",
                "$190,000 – $290,000"
            ),
            (
                "UX Engineer", "Middle",
                "Bridge design and engineering to build polished, usable interfaces.",
                "Bridge design and engineering at {0}, translating design-system specs into pixel-accurate, accessible, and performant interfaces. Interviews include a frontend coding round with a strong visual/interaction-detail bar, a design-critique round where you push back constructively on a spec, and a discussion of an accessibility issue you fixed. Comfort partnering directly with designers (not just consuming specs) is explicitly evaluated.",
                "$150,000 – $220,000"
            ),
            (
                "Release Engineer", "Middle",
                "Own the build, release, and rollout pipeline for shipping software safely.",
                "Own the build, versioning, and staged-rollout pipeline that ships {0}'s software safely to production or app stores. Interviews include a scripting/tooling coding round, a design round on canary/rollback strategy, and a scenario on diagnosing a bad release already partially rolled out. Risk-averse, methodical thinking under time pressure is the key signal here.",
                "$145,000 – $210,000"
            ),
            (
                "Support / Escalation Engineer", "Middle",
                "Resolve the hardest customer-facing technical issues.",
                "Resolve the hardest customer-facing technical issues escalated from front-line support at {0}, often requiring source-level debugging. Interviews include a live debugging exercise against an unfamiliar codebase, a customer-communication scenario under pressure, and a discussion of a past escalation you root-caused and prevented from recurring. Composure while explaining technical nuance to non-technical stakeholders is central.",
                "$120,000 – $175,000"
            ),
            (
                "Accessibility Engineer", "Middle",
                "Ensure products are usable by everyone, including assistive-technology users.",
                "Audit and improve {0}'s products for accessibility (WCAG conformance, screen-reader and keyboard-navigation support) across web and/or native platforms. Interviews include a hands-on accessibility-audit exercise, a coding round fixing a real a11y bug (ARIA roles, focus management), and a discussion of how you drove accessibility fixes into a team's regular workflow rather than as a one-off cleanup. Familiarity with assistive-technology testing tools is explicitly checked.",
                "$140,000 – $205,000"
            )
        };

        // Deterministic id per (company, template) pair so this seed is fully
        // reversible and re-running "add migration" never collides with any
        // id used by earlier seed migrations (which use the "2222...".
        // prefix). Both indexes are small decimal numbers, so they are valid
        // hex digits and always produce a well-formed Guid.
        private static Guid PositionId(int companyIndex, int templateIndex) =>
            new($"33330000-0000-0000-{companyIndex:D4}-{templateIndex:D12}");

        private static object[,] BuildRows()
        {
            var rows = new List<object[]>();

            for (int companyIndex = 0; companyIndex < Companies.Length; companyIndex++)
            {
                (Guid companyId, string companyName) = Companies[companyIndex];

                for (int templateIndex = 0; templateIndex < Templates.Length; templateIndex++)
                {
                    (string title, string level, string shortDescription,
                        string contextualDescriptionTemplate, string estimatedSalary) = Templates[templateIndex];

                    rows.Add(new object[]
                    {
                        PositionId(companyIndex, templateIndex),
                        companyId,
                        title,
                        level,
                        shortDescription,
                        string.Format(contextualDescriptionTemplate, companyName),
                        estimatedSalary,
                        SeedDate,
                        SeedDate
                    });
                }
            }

            var result = new object[rows.Count, 9];

            for (int i = 0; i < rows.Count; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    result[i, j] = rows[i][j];
                }
            }

            return result;
        }

        private static Guid[] AllPositionIds() =>
            Enumerable.Range(0, Companies.Length)
                .SelectMany(companyIndex => Enumerable.Range(0, Templates.Length)
                    .Select(templateIndex => PositionId(companyIndex, templateIndex)))
                .ToArray();

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Positions",
                columns: new[]
                {
                    "Id", "CompanyId", "Title", "Level", "ShortDescription",
                    "ContextualDescription", "EstimatedSalary", "CreatedDate", "UpdatedDate"
                },
                values: BuildRows());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Positions",
                keyColumn: "Id",
                keyValues: AllPositionIds().Cast<object>().ToArray());
        }
    }
}
