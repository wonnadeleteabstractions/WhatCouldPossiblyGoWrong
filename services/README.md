## Services

- **BlobService** -- is responsible for storing files in S3 (MinIO) storage: receives files as a stream via gRPC, stores their metadata and issues short-lived presigned download links; Address: gRPC `http://localhost:5500`
- **ClinicalService** -- is responsible for the patient's medical data, referrals, visits with diagnoses; Address: WebApi `http://localhost:5400/api`, Consumers `http://localhost:5401`
- **IdentityService** -- is responsible for everything related to the identity context via the external provider Keycloak; Address: WebApi `http://localhost:5300/api`
- **NotificationService** -- is responsible for notifications via email and in real time via SignalR; Address: WebApi `http://localhost:5100/api`, SignalR `http://localhost:5110/hubs/notifications`
- **PrescriptionService** -- is responsible for prescriptions and medications: issuing prescriptions, dispensing them at the pharmacy and checking the patient's allergies; Address: TBD
- **RegistryService** -- is responsible for the registry of medical facilities and medical workers and their employment at the facilities; Address: TBD
- **ReportService** -- is responsible for generating all reports centrally; Address:
- **SchedulingService** -- is responsible for doctors' schedules, slots and patients' appointment bookings; Address: TBD
- **StaticService** -- is responsible for storing static content centrally, i.e. email templates, notification content, .pdf reports; Address: gRPC `http://localhost:5200`