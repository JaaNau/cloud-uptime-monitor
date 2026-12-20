# Cloud Uptime Monitor

A cloud-focused DevOps portfolio project for monitoring the availability of HTTP endpoints.

The application provides a REST API for managing monitored endpoints and a .NET background worker that periodically checks their availability, records response times and HTTP results, and updates monitor status.

The main purpose of this project is to demonstrate practical software delivery, automated testing, containerization, security scanning, and cloud deployment skills through a realistic application context.

> **Project status:** Active development. The containerized backend, automated CI and integration tests, security scanning, SBOM generation, and GitHub Container Registry publishing are implemented. The frontend and cloud deployment are planned.

## Current features

- ASP.NET Core Minimal API for monitor creation, retrieval, update, and deletion
- Input validation with Problem Details responses
- PostgreSQL persistence and Entity Framework Core migrations
- Check-result history with response times, HTTP status codes, and error details
- Monitor status tracking (`pending`, `up`, `degraded`, `down`) based on consecutive checks
- .NET Checker Worker for scheduled HTTP endpoint checks, timeouts, and error handling
- Docker Compose stack for the API, worker, and PostgreSQL, including health checks and persistent database storage
- Automated .NET builds, formatting checks, and xUnit tests in GitHub Actions
- Docker Compose integration smoke tests using an internal mock HTTP target
- NuGet dependency auditing, Trivy image vulnerability scanning, and CycloneDX SBOM artifacts
- Automated publishing of API and worker container images to GitHub Container Registry (GHCR) on `main`, tagged with the commit SHA and `latest`

## Architecture

Current backend:

```text
                         +-----------------------+
                         | HTTP client           |
                         | (future React UI)     |
                         +-----------+-----------+
                                     |
                                     v
                         +-----------------------+
                         | ASP.NET Core API      |
                         | Monitors and checks   |
                         +-----------+-----------+
                                     |
                                     v
                         +-----------------------+
                         | PostgreSQL            |
                         +-----------------------+

  .NET Checker Worker ---> Monitor API (read monitors / submit results)
           |
           v
  Monitored HTTP endpoints
```

The worker communicates with the API rather than accessing PostgreSQL directly. The API handles persistence and monitor status transitions.

Planned additions include a React + TypeScript dashboard and on-demand AWS deployment. Notifications may be added later.

## Technology stack

### Implemented

- C# and .NET 10 LTS
- ASP.NET Core Minimal APIs and .NET Worker Service
- Entity Framework Core and Npgsql
- PostgreSQL 17
- xUnit
- Docker and Docker Compose
- GitHub Actions and GitHub Container Registry
- Trivy and CycloneDX SBOM

### Planned

- TypeScript and React
- Terraform
- Ansible
- AWS EC2

## API

### Health

```http
GET /health
```

### Monitor management

```http
POST   /api/v1/monitors
GET    /api/v1/monitors
GET    /api/v1/monitors/{id}
PUT    /api/v1/monitors/{id}
DELETE /api/v1/monitors/{id}
```

### Check results

```http
POST /api/v1/monitors/{id}/checks
GET  /api/v1/monitors/{id}/checks?limit=20
```

## CI and container delivery

The project uses a lightweight GitHub Flow: short-lived feature branches, pull requests, automated checks, and squash merges into `main`.

Pull requests are validated through:

1. .NET formatting, Release build, xUnit tests, and NuGet dependency auditing
2. Container image builds and a Docker Compose integration smoke test
3. Trivy image scanning and CycloneDX SBOM generation, with reports saved as workflow artifacts

After changes are merged into `main`, a separate GitHub Actions workflow publishes the Monitor API and Checker Worker images to GHCR with commit-specific and `latest` tags.

The publishing workflow is triggered by updates to `main`; it is not yet a deployment pipeline or a single sequential release gate across all workflows.

## Development

The backend can be run locally with Docker Compose. PostgreSQL configuration is supplied through environment variables, and Entity Framework Core migrations keep the database schema reproducible.

Local development is primarily used for implementation and integration testing. The intended cloud environment will be provisioned on demand rather than hosted continuously.

## Roadmap

- [x] Monitor API health endpoint and CRUD operations
- [x] PostgreSQL persistence and Entity Framework Core migrations
- [x] Check-result persistence and monitor status transitions
- [x] Automated .NET Checker Worker
- [x] Backend services containerized with Docker Compose
- [x] Automated .NET build, formatting, and test workflow
- [x] Compose integration smoke tests
- [x] NuGet dependency auditing
- [x] Trivy container image scanning and CycloneDX SBOM generation
- [x] Publish versioned container images to GHCR
- [ ] React and TypeScript dashboard
- [ ] Frontend testing and container delivery
- [ ] AWS infrastructure provisioning with Terraform
- [ ] EC2 configuration and deployment with Ansible
- [ ] On-demand deployment, smoke testing, and infrastructure teardown workflows
- [ ] Optional Discord outage and recovery notifications

## Planned cloud deployment

The AWS environment will be provisioned only when needed, rather than kept running continuously:

```text
GitHub Actions
    |
    v
Terraform provisions AWS infrastructure
    |
    v
Ansible configures the EC2 instance
    |
    v
Docker Compose runs published application images
    |
    v
External smoke test validates the deployment
    |
    v
Terraform destroys the temporary infrastructure
```

This approach aims to keep deployments reproducible while avoiding unnecessary cloud costs.

## License

This project is licensed under the MIT License. See [LICENSE](LICENSE).
