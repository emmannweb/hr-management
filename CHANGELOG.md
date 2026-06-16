# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- Initial project setup with clean architecture
- Employee management endpoints
- Department management endpoints
- User authentication with JWT
- PostgreSQL database integration
- Entity Framework Core migrations
- OpenAPI/Swagger documentation
- Health check endpoints
- Serilog structured logging
- Docker and Docker Compose support
- Comprehensive unit tests

### Changed

- Employee repository now includes department navigation
- Use IQueryable<T> for query composition

### Fixed

- Fixed type mismatch in Include() method for Department association

## [1.0.0] - 2024-XX-XX

### Added

- Project initialization
- Clean architecture implementation
- Base infrastructure setup
- Authentication and authorization framework
- Database schema design
- API documentation structure

---

## Versioning

The versioning follows Semantic Versioning 2.0.0:

- **MAJOR**: Incompatible API changes
- **MINOR**: New functionality (backward compatible)
- **PATCH**: Bug fixes and minor improvements

## How to Add Changes

When making changes:

1. Update this file with your changes under the `[Unreleased]` section
2. Use the following categories as needed:
   - **Added**: New features
   - **Changed**: Changes in existing functionality
   - **Deprecated**: Features that will be removed in future
   - **Removed**: Removed features
   - **Fixed**: Bug fixes
   - **Security**: Security vulnerability fixes

3. When releasing, create a new section with the version and date

## Release Process

1. Decide on new version number based on changes
2. Create new section in CHANGELOG with version and date
3. Move all `[Unreleased]` content to the new version
4. Commit with message: `Release: Version X.Y.Z`
5. Tag commit: `git tag vX.Y.Z`
6. Push changes and tag

---

For more information about this project, see [README.md](README.md).
