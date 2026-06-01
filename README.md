# PickletonProjectSolution

This repository contains the solution for the Pickleton platform.

## Branching Strategy

This project follows a structured branching model:
- **`master`**: Main production branch. Protected. Only authorized merges via Pull Requests are allowed.
- **`develop`**: Main development branch. All feature branches should merge here. Default branch for PRs.
- **`test`**: QA and staging branch. Code from `develop` is merged here for testing before production release.

## Getting Started

1. Clone the repository.
2. Checkout the `develop` branch: `git checkout develop`.
3. Restore dependencies: `dotnet restore`.
4. Build the project: `dotnet build`.

## Contributors

- Project Owner (Main Admin)
- Developers

## Overview
PickleOn is a social platform built for the pickleball community. This API handles:

User authentication (sign up / login)
Player profile onboarding and editing
Community feed — Posts, Q&A Questions, and Appreciations
Feed interactions — Likes, Comments, Answers, Pin, Hide, Delete
Player search, public profile viewing, Follow & Connect
Notifications (follow, connection requests, likes)
Media uploads to Supabase Storage (profile photos, post images/videos)

# Project Structure
PickleonProjectSolution/
├── Controllers/              # HTTP route handlers
│   ├── LoginController.cs
│   ├── SignUpController.cs
│   ├── ProfileController.cs
│   ├── PostController.cs
│   ├── UploadController.cs
│   ├── UserSearchController.cs
│   └── NotificationController.cs
│
├── Busineesslayer/           # Service interfaces & implementations
│   ├── IUserService.cs / UserService.cs
│   ├── IProfileService.cs / ProfileService.cs
│   ├── IPostService.cs / PostService.cs
│   ├── IUploadService.cs / UploadService.cs
│   ├── INotificationService.cs / NotificationService.cs
│   ├── IUserSearchService.cs / UserSearchService.cs  (interface file: UserSearchService.cs)
│   └── AuthService.cs
│
├── Post/
│   ├── Models/               # PostDto, request/response models
│   └── Repository/           # IPostRepository / PostRepository (Dapper)
│
├── User/
│   ├── Models/               # UserModels, NotificationModels
│   └── Repository/           # IUserRepository / UserRepository (Dapper)
│
├── Profile/                  # Profile models & onboarding logic
├── GetProfile/               # GetProfileResponse model
├── SignUp/                   # SignUp request/response models
├── Constants/
│   └── StoredProcedures.cs   # All SP name constants
├── Supabase/                 # Supabase client configuration
├── ImageService/             # Image helper utilities
├── Hubs/                     # SignalR hubs (future real-time)
├── Program.cs                # Entry point, DI registrations, middleware
└── appsettings.json          # Connection strings & config
