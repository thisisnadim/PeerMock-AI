# PeerMock AI

### A Peer-to-Peer Mock Interview Platform

## About the Project

PeerMock AI is a web-based mock interview platform designed to help candidates improve their interview skills through peer-to-peer practice and evaluation.

The platform provides an environment where candidates can explore job opportunities, apply for interviews, book available interview slots, answer job-related questions, and receive scores and constructive feedback from interviewers.

Interviewers can manage job postings, create interview questions, review candidate submissions, and evaluate performance.

The main goal of PeerMock AI is to make interview preparation more accessible, structured, and interactive by connecting candidates with interviewers in a collaborative learning environment.

## Project Objectives

- Provide a platform for realistic mock interview practice.
- Connect candidates and interviewers through a structured interview process.
- Allow candidates to practice answering job-specific interview questions.
- Enable interviewers to assess candidate performance through scores and feedback.
- Help candidates identify their strengths and areas for improvement.
- Encourage continuous learning through a practice-point and reward system.

## Key Features

- **User Authentication:** Secure registration and login with role-based access.
- **User Profiles:** Manage personal information and professional profiles.
- **Company Management:** Organize company-related information.
- **Job Management:** Interviewers can create and manage job postings.
- **Job Applications:** Candidates can browse and apply for available opportunities.
- **Interview Scheduling:** Interviewers can create available slots, and candidates can book them.
- **Question Management:** Interviewers can create job-specific interview questions.
- **Answer Submission:** Candidates can submit answers to assigned interview questions.
- **Evaluation System:** Interviewers can review submissions and provide scores and constructive feedback.
- **Reward System:** Candidates can earn practice points after successful evaluations.
- **Notifications:** Users receive notifications about relevant evaluation activities.

## User Roles

**1. Candidate**

Candidates can:
- Register and log in to the platform.
- Manage their profiles.
- Browse available job postings.
- Apply for jobs.
- Book available interview slots.
- View interview questions.
- Submit answers to interview questions.
- View evaluation scores and feedback.
- Track earned practice points and notifications.

**2. Interviewer**

Interviewers can:
- Register and manage their profiles.
- Manage company information.
- Create and manage job postings.
- Create interview slots.
- Manage job-specific interview questions.
- Review candidate submissions.
- Evaluate answers by providing scores and feedback.

## Technology Stack

**Backend**
- C#
- ASP.NET Core Web API
- .NET 10

**Database**
- PostgreSQL
- Entity Framework Core

**Architecture and Design**
- Three-Tier Architecture
- RESTful API
- Data Transfer Objects (DTOs)
- Repository Pattern
- Dependency Injection

**Authentication and Security**
- JWT Bearer Authentication
- Role-Based Authorization

**Development and Testing Tools**
- Visual Studio / Visual Studio Code
- Docker and Docker Compose
- Postman
- Git and GitHub

## System Architecture

The application follows a Three-Tier Architecture to maintain separation of concerns, improve maintainability, and organize business operations.

- **Presentation Layer (API):** Handles HTTP requests, controllers, authentication, authorization, and API responses.
- **Business Logic Layer (BLL):** Manages application logic, business rules, services, DTOs, and data mapping.
- **Data Access Layer (DAL):** Handles database operations, entity models, repositories, and Entity Framework Core configurations.

This architecture makes the application more modular, maintainable, and easier to extend.

## Project Scope

The first version (V1) focuses on the complete peer-to-peer mock interview workflow, from job application and interview booking to answer submission and human evaluation.

The evaluation process is performed by interviewers. AI-based evaluation, live coding interviews, payment integration, and other advanced features are outside the scope of this initial version.

## Future Improvements

Potential future enhancements include:

- AI-powered interview evaluation.
- Real-time mock interview sessions.
- Live coding interview environments.
- Advanced performance analytics.
- Personalized interview preparation recommendations.
- Enhanced notification and communication features.

## Team Members

PeerMock AI is developed as a collaborative software engineering project.

| Member | Responsibility |
|---|---|
| Promi | Authentication, User Profiles & Company Management |
| Nadim | Job Postings, Applications & Interview Scheduling |
| Shoshi | Questions, Submissions & Evaluations |
| Shishab | Wallet, Points & Notifications |

## Conclusion

PeerMock AI aims to create a collaborative environment where candidates can practice interviews, receive meaningful feedback, and continuously improve their professional skills. By combining job management, interview scheduling, question management, and performance evaluation in one platform, it provides a structured approach to interview preparation.

---

**Project Name:** PeerMock AI  
**Version:** 1.0  
**Project Type:** Web-Based Mock Interview Platform  
**Architecture:** Three-Tier Architecture  
