# URL Shortener roadmap

## Implemented

- [x] Create short URLs with generated or custom codes.
- [x] Redirect active short URLs and record clicks.
- [x] List, retrieve and deactivate URLs.
- [x] Aggregate click counts by time period.
- [x] Validate HTTP(S) URLs and URL-safe codes.
- [x] Return validation errors as HTTP 400.
- [x] Add initial xUnit unit tests for domain and application behavior.
- [x] Containerize the API and PostgreSQL with Docker Compose.
- [x] Configure CI with build, unit tests and container-based API smoke tests.
- [x] Document setup, architecture and API usage.

## Next priorities

- [ ] Extend integration tests and automate architecture boundary checks.
- [ ] Add database concurrency handling and durable click recording.
- [ ] Add pagination and an explicit expiration input.
- [ ] Implement authentication, authorization and link ownership.
- [ ] Introduce rate limiting and broader public-service abuse protections.
- [ ] Improve analytics and observability.
- [ ] Measure coverage and performance before setting numerical targets.
- [ ] Add a production deployment configuration.

The service is a development and portfolio project; CI does not deploy it.
