# Database Design (MySQL 8.x / utf8mb4)

All tables use `utf8mb4` encoding with `Guid` primary keys and audit timestamps (`CreatedAtUtc`, `UpdatedAtUtc`):
- **Identity:** `Users`, `Roles`, `UserRoles`, `UserClaims`, `UserLogins`, `UserTokens`, `RoleClaims`, `RefreshTokens` (SHA-256 `TokenHash`).
- **Candidate & Resume:** `CandidateProfiles`, `CandidatePreferences`, `CandidateSkills`, `CandidateExperiences`, `CandidateEducation`, `CandidateCertifications`, `Resumes`, `ResumeVersions`, `ResumeSkills`, `ResumeAnalysis`.
- **Jobs & Applications:** `JobSources`, `Companies`, `JobPostings`, `JobRequirements`, `JobMatchScores`, `SavedJobs`, `JobApplications`, `ApplicationDocuments`, `ApplicationEvents`, `ApplicationApprovals`, `RecruiterContacts`, `InterviewRounds`.
- **Research & Prep:** `CompanyResearch`, `ResearchSources`, `InterviewQuestions`, `QuestionSources`, `StudyPlans`, `StudyDays`, `StudyTopics`, `StudyProgress`, `StudyNotes`, `Flashcards`, `CodingExercises`, `MockInterviews`, `MockInterviewQuestions`, `CandidateAnswers`, `InterviewEvaluations`.