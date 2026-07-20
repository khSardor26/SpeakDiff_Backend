using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SpeakDiff.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedBigTechCompaniesAndPositions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IeltsFeedbacks");

            migrationBuilder.DropTable(
                name: "IeltsTurns");

            migrationBuilder.DropTable(
                name: "IeltsSessions");

            migrationBuilder.DropTable(
                name: "IeltsTopics");

            migrationBuilder.CreateTable(
                name: "Companies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Tier = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    AmountOfEmployees = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MockSessions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Company = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Transcript = table.Column<string>(type: "text", nullable: true),
                    DurationInMinutes = table.Column<int>(type: "integer", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MockSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MockSessions_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Positions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Level = table.Column<string>(type: "text", nullable: false),
                    ShortDescription = table.Column<string>(type: "text", nullable: true),
                    ContextualDescription = table.Column<string>(type: "text", nullable: true),
                    EstimatedSalary = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Positions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Positions_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SessionTurns",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MockSessionId = table.Column<Guid>(type: "uuid", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    InterviewerQuestion = table.Column<string>(type: "text", nullable: true),
                    InterviewerTimestamp = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    UserResponse = table.Column<string>(type: "text", nullable: true),
                    UserTimestamp = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    FeedbackInsightId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SessionTurns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SessionTurns_MockSessions_MockSessionId",
                        column: x => x.MockSessionId,
                        principalTable: "MockSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FeedbackInsights",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SessionTurnId = table.Column<Guid>(type: "uuid", nullable: false),
                    TraitName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Score = table.Column<int>(type: "integer", nullable: false),
                    WeakPhraseQuote = table.Column<string>(type: "text", nullable: true),
                    RefactoredSuggestion = table.Column<string>(type: "text", nullable: true),
                    GeneralFeedback = table.Column<string>(type: "text", nullable: true),
                    TimestampOffset = table.Column<TimeSpan>(type: "interval", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeedbackInsights", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeedbackInsights_SessionTurns_SessionTurnId",
                        column: x => x.SessionTurnId,
                        principalTable: "SessionTurns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FeedbackInsights_SessionTurnId",
                table: "FeedbackInsights",
                column: "SessionTurnId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MockSessions_UserId",
                table: "MockSessions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Positions_CompanyId",
                table: "Positions",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_SessionTurns_MockSessionId",
                table: "SessionTurns",
                column: "MockSessionId");

            // ── Seed: BigTech Companies ───────────────────────────────────────────
            var seedDate = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero);

            // Company IDs (fixed so positions FK can reference them deterministically)
            var metaId     = new Guid("11111111-0000-0000-0000-000000000001");
            var amazonId   = new Guid("11111111-0000-0000-0000-000000000002");
            var appleId    = new Guid("11111111-0000-0000-0000-000000000003");
            var nvidiaId   = new Guid("11111111-0000-0000-0000-000000000004");
            var teslaId    = new Guid("11111111-0000-0000-0000-000000000005");
            var microsoftId = new Guid("11111111-0000-0000-0000-000000000006");

            migrationBuilder.InsertData(
                table: "Companies",
                columns: new[] { "Id", "Name", "Tier", "Description", "AmountOfEmployees", "CreatedDate", "UpdatedDate" },
                values: new object[,]
                {
                    { metaId,      "Meta",      "BigTech", "Social media, AR/VR, and AI conglomerate behind Facebook, Instagram, and WhatsApp.", "70,000+",  seedDate, seedDate },
                    { amazonId,    "Amazon",    "BigTech", "E-commerce and cloud computing giant. AWS powers ~33% of the global cloud market.",  "1,500,000+", seedDate, seedDate },
                    { appleId,     "Apple",     "BigTech", "Consumer electronics, software, and services. Home of iPhone, macOS, and the App Store.", "160,000+", seedDate, seedDate },
                    { nvidiaId,    "NVIDIA",    "BigTech", "GPU and AI accelerator leader driving the modern deep-learning and HPC revolution.",    "30,000+",  seedDate, seedDate },
                    { teslaId,     "Tesla",     "BigTech", "Electric vehicles, energy storage, and autonomous driving technology.",               "130,000+", seedDate, seedDate },
                    { microsoftId, "Microsoft", "BigTech", "Enterprise software, cloud (Azure), gaming (Xbox), and AI (Copilot) powerhouse.",     "220,000+", seedDate, seedDate }
                });

            // ── Seed: Positions ───────────────────────────────────────────────────
            migrationBuilder.InsertData(
                table: "Positions",
                columns: new[] { "Id", "CompanyId", "Title", "Level", "ShortDescription", "ContextualDescription", "EstimatedSalary", "CreatedDate", "UpdatedDate" },
                values: new object[,]
                {
                    // ── Meta ────────────────────────────────────────────────────────
                    {
                        new Guid("22220001-0000-0000-0000-000000000001"), metaId,
                        "Software Engineer", "Middle",
                        "Build and scale products used by billions of people.",
                        "Collaborate on cross-functional teams to design, build, and ship high-impact product features across Meta's family of apps. Interviews focus heavily on coding, system design, and behavioral leadership principles (especially Move Fast and Be Bold).",
                        "$180,000 – $250,000", seedDate, seedDate
                    },
                    {
                        new Guid("22220001-0000-0000-0000-000000000002"), metaId,
                        "Senior Software Engineer", "Senior",
                        "Lead design and delivery of complex technical systems.",
                        "Own significant components of Meta's infrastructure and product stack. Expected to mentor others, drive technical direction, and operate with high autonomy. System design and leadership signal are key interview dimensions.",
                        "$250,000 – $380,000", seedDate, seedDate
                    },
                    {
                        new Guid("22220001-0000-0000-0000-000000000003"), metaId,
                        "Data Engineer", "Middle",
                        "Build pipelines that power Meta's data-driven decision-making.",
                        "Design and maintain large-scale data infrastructure using tools like Spark, Presto, and internal Meta frameworks. Interview emphasis on SQL, distributed systems, and data modeling.",
                        "$170,000 – $230,000", seedDate, seedDate
                    },
                    {
                        new Guid("22220001-0000-0000-0000-000000000004"), metaId,
                        "ML Engineer", "Senior",
                        "Train and deploy machine-learning models at Facebook/Instagram scale.",
                        "Work at the intersection of research and production: take ML prototypes and ship them as high-reliability services. Deep knowledge of PyTorch, model serving, and feature stores expected.",
                        "$260,000 – $400,000", seedDate, seedDate
                    },

                    // ── Amazon ───────────────────────────────────────────────────────
                    {
                        new Guid("22220002-0000-0000-0000-000000000001"), amazonId,
                        "Software Development Engineer", "Middle",
                        "Design and ship services that handle millions of transactions per second.",
                        "Amazon SDE interviews are famous for the Leadership Principles bar. Expect 4–5 behavioral questions combined with LeetCode-style coding and system design. Ownership and Bias for Action are the most-tested principles.",
                        "$165,000 – $230,000", seedDate, seedDate
                    },
                    {
                        new Guid("22220002-0000-0000-0000-000000000002"), amazonId,
                        "Senior SDE", "Senior",
                        "Own the end-to-end technical design of a product or service.",
                        "Lead cross-team architectural decisions and mentor junior SDEs. Senior bar at Amazon requires clear examples of Dive Deep, Have Backbone, and Deliver Results. High system design weight in the loop.",
                        "$220,000 – $340,000", seedDate, seedDate
                    },
                    {
                        new Guid("22220002-0000-0000-0000-000000000003"), amazonId,
                        "Cloud Support Engineer", "Associate",
                        "Help AWS customers architect and troubleshoot cloud solutions.",
                        "First responders for enterprise AWS customers. Strong networking, Linux, and at least one AWS service specialty required. Customer Obsession LP is central to all interviews.",
                        "$100,000 – $145,000", seedDate, seedDate
                    },
                    {
                        new Guid("22220002-0000-0000-0000-000000000004"), amazonId,
                        "Principal Engineer", "SeniorPlus",
                        "Set the long-term technical strategy for an entire business domain.",
                        "One of Amazon's most prestigious IC tracks. Principals are expected to influence org-level roadmaps, publish tech positions, and be the single-threaded owner of foundational systems. Expect a rigorous writing/doc review as part of the loop.",
                        "$350,000 – $500,000+", seedDate, seedDate
                    },

                    // ── Apple ────────────────────────────────────────────────────────
                    {
                        new Guid("22220003-0000-0000-0000-000000000001"), appleId,
                        "Software Engineer", "Middle",
                        "Build the software that ships inside billions of Apple devices.",
                        "Apple SWE interviews are highly domain-specific — iOS, macOS, silicon, or services depending on the team. Coding, system design, and a strong emphasis on craftsmanship and attention to detail in behavioral rounds.",
                        "$175,000 – $245,000", seedDate, seedDate
                    },
                    {
                        new Guid("22220003-0000-0000-0000-000000000002"), appleId,
                        "iOS Engineer", "Senior",
                        "Own complex features across UIKit, SwiftUI, and Apple platform frameworks.",
                        "Deep expertise in Swift, Objective-C interoperability, and performance profiling expected. Senior iOS interviews include architectural design (MVC/MVVM/TCA), memory management, and concurrency with Swift Structured Concurrency.",
                        "$240,000 – $360,000", seedDate, seedDate
                    },
                    {
                        new Guid("22220003-0000-0000-0000-000000000003"), appleId,
                        "Site Reliability Engineer", "Middle",
                        "Keep Apple's global services and infrastructure highly available.",
                        "Apple SRE involves heavy on-call responsibilities for services like iCloud, App Store, and Apple Pay. Linux internals, distributed systems, and incident management are key interview topics.",
                        "$180,000 – $250,000", seedDate, seedDate
                    },

                    // ── NVIDIA ───────────────────────────────────────────────────────
                    {
                        new Guid("22220004-0000-0000-0000-000000000001"), nvidiaId,
                        "CUDA Software Engineer", "Middle",
                        "Optimize and develop GPU compute software for AI and HPC workloads.",
                        "Write and optimize CUDA kernels, memory management code, and driver interfaces. Strong C/C++ and computer architecture knowledge required. Behavioral focus is on problem-solving depth and Extreme Ownership.",
                        "$185,000 – $260,000", seedDate, seedDate
                    },
                    {
                        new Guid("22220004-0000-0000-0000-000000000002"), nvidiaId,
                        "Deep Learning Engineer", "Senior",
                        "Research and productize DL models on NVIDIA silicon.",
                        "Work with internal teams and framework partners (PyTorch, JAX) to co-design model architectures that maximize NVIDIA hardware utilization. Publication record and strong ML theory background preferred.",
                        "$270,000 – $420,000", seedDate, seedDate
                    },
                    {
                        new Guid("22220004-0000-0000-0000-000000000003"), nvidiaId,
                        "Systems Software Engineer", "Middle",
                        "Build drivers, runtimes, and platform software for GPU systems.",
                        "Low-level software development for Linux kernel, firmware, and hardware abstraction layers. Strong OS internals, concurrency, and debugging skills required.",
                        "$180,000 – $250,000", seedDate, seedDate
                    },

                    // ── Tesla ────────────────────────────────────────────────────────
                    {
                        new Guid("22220005-0000-0000-0000-000000000001"), teslaId,
                        "Embedded Software Engineer", "Middle",
                        "Write real-time firmware for vehicle control and power systems.",
                        "C/C++ expertise in RTOS environments, CAN/Ethernet automotive protocols, and safety-critical coding standards (MISRA/AUTOSAR). Interviews heavily probe low-level problem-solving and fast iteration under constraints.",
                        "$160,000 – $220,000", seedDate, seedDate
                    },
                    {
                        new Guid("22220005-0000-0000-0000-000000000002"), teslaId,
                        "Autopilot Software Engineer", "Senior",
                        "Develop perception, planning, and control software for FSD.",
                        "Work on the full self-driving stack: computer vision, sensor fusion, neural network inference, and motion planning. Strong C++17, Python, and ML deployment experience required.",
                        "$250,000 – $380,000", seedDate, seedDate
                    },
                    {
                        new Guid("22220005-0000-0000-0000-000000000003"), teslaId,
                        "Data Platform Engineer", "Middle",
                        "Build the pipelines that process petabytes of fleet data for Autopilot training.",
                        "Design and maintain distributed data ingestion and labeling infrastructure. Spark, Kafka, and large-scale storage systems (S3-compatible) are central. Speed and iteration pace are key cultural signals.",
                        "$175,000 – $240,000", seedDate, seedDate
                    },

                    // ── Microsoft ────────────────────────────────────────────────────
                    {
                        new Guid("22220006-0000-0000-0000-000000000001"), microsoftId,
                        "Software Engineer", "Middle",
                        "Build features across Azure, Microsoft 365, or Xbox platforms.",
                        "Microsoft SWE interviews combine coding (LeetCode medium/hard), system design, and behavioral questions anchored to the Growth Mindset culture. Expect to demo curiosity and cross-team collaboration in behavioral rounds.",
                        "$170,000 – $240,000", seedDate, seedDate
                    },
                    {
                        new Guid("22220006-0000-0000-0000-000000000002"), microsoftId,
                        "Senior Software Engineer", "Senior",
                        "Drive the technical vision for a product area or core service.",
                        "Senior bar at Microsoft requires clear examples of technical leadership, influencing without authority, and shipping complex projects. System design weight increases significantly at this level.",
                        "$240,000 – $360,000", seedDate, seedDate
                    },
                    {
                        new Guid("22220006-0000-0000-0000-000000000003"), microsoftId,
                        "Azure Cloud Engineer", "Middle",
                        "Design and operate global-scale cloud infrastructure on Azure.",
                        "Distributed systems, networking, Linux/Windows infra, and IaC (ARM/Bicep/Terraform) are the core competencies. On-call experience and SRE mindset expected at this level.",
                        "$180,000 – $250,000", seedDate, seedDate
                    },
                    {
                        new Guid("22220006-0000-0000-0000-000000000004"), microsoftId,
                        "Principal Software Engineer", "SeniorPlus",
                        "Set multi-year technical strategy for a major product or platform.",
                        "Principals own technical direction across several teams. Interviews include architectural deep-dives, leadership scenarios, and cross-org influence questions. Written design proposals are part of the evaluation.",
                        "$350,000 – $500,000+", seedDate, seedDate
                    }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FeedbackInsights");

            migrationBuilder.DropTable(
                name: "Positions");

            migrationBuilder.DropTable(
                name: "SessionTurns");

            migrationBuilder.DropTable(
                name: "Companies");

            migrationBuilder.DropTable(
                name: "MockSessions");

            migrationBuilder.CreateTable(
                name: "IeltsTopics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Part = table.Column<string>(type: "text", nullable: false),
                    Title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IeltsTopics", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IeltsSessions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TopicId = table.Column<Guid>(type: "uuid", nullable: false),
                    ApplicationUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    DurationInSeconds = table.Column<int>(type: "integer", nullable: false),
                    EstimatedBandScore = table.Column<double>(type: "double precision", nullable: false),
                    Title = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    UpdatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IeltsSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IeltsSessions_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_IeltsSessions_IeltsTopics_TopicId",
                        column: x => x.TopicId,
                        principalTable: "IeltsTopics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IeltsTurns",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IeltsSessionId = table.Column<Guid>(type: "uuid", nullable: false),
                    ExaminerQuestion = table.Column<string>(type: "text", nullable: true),
                    FeedbackId = table.Column<Guid>(type: "uuid", nullable: true),
                    QuestionTimestamp = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    ResponseTimestamp = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    StudentResponse = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IeltsTurns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IeltsTurns_IeltsSessions_IeltsSessionId",
                        column: x => x.IeltsSessionId,
                        principalTable: "IeltsSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "IeltsFeedbacks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IeltsTurnId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    FluencyScore = table.Column<double>(type: "double precision", nullable: false),
                    GeneralFeedback = table.Column<string>(type: "text", nullable: true),
                    GrammarScore = table.Column<double>(type: "double precision", nullable: false),
                    LexicalScore = table.Column<double>(type: "double precision", nullable: false),
                    PronunciationScore = table.Column<double>(type: "double precision", nullable: false),
                    RefactoredSuggestion = table.Column<string>(type: "text", nullable: true),
                    RoundBandScore = table.Column<double>(type: "double precision", nullable: false),
                    WeakPhraseQuote = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IeltsFeedbacks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IeltsFeedbacks_IeltsTurns_IeltsTurnId",
                        column: x => x.IeltsTurnId,
                        principalTable: "IeltsTurns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IeltsFeedbacks_IeltsTurnId",
                table: "IeltsFeedbacks",
                column: "IeltsTurnId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IeltsSessions_ApplicationUserId",
                table: "IeltsSessions",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_IeltsSessions_TopicId",
                table: "IeltsSessions",
                column: "TopicId");

            migrationBuilder.CreateIndex(
                name: "IX_IeltsTurns_IeltsSessionId",
                table: "IeltsTurns",
                column: "IeltsSessionId");
        }
    }
}
