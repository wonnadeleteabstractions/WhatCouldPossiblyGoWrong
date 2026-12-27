## Services

- **BlobService** -- is responsible for storing files in S3 (MinIO) storage: receives files as a stream via gRPC, stores their metadata and issues short-lived presigned download links;<br>Address: gRPC `http://localhost:5500`
- **ClinicalService** -- is responsible for the patient's medical data, referrals, visits with diagnoses;<br>Address: WebApi `http://localhost:5400/api`, Consumers `http://localhost:5401`
- **IdentityService** -- is responsible for everything related to the identity context via the external provider Keycloak;<br> Address: WebApi `http://localhost:5300/api`, Consumers `http://localhost:5301`
- **NotificationService** -- is responsible for notifications via email and in real time via SignalR;<br> Address: WebApi `http://localhost:5100/api`, SignalR `http://localhost:5110/hubs/notifications`
- **PrescriptionService** -- is responsible for prescriptions and medications: issuing prescriptions, dispensing them at the pharmacy and checking the patient's allergies;<br>Address: TBD
- **RegistryService** -- is responsible for the registry of medical facilities and medical workers and their employment at the facilities;<br>Address: WebApi `http://localhost:5700/api`
- **ReportService** -- is responsible for generating all reports centrally;<br>Address:
- **SchedulingService** -- is responsible for doctors' schedules, slots and patients' appointment bookings;<br>Address: TBD
- **StaticService** -- is responsible for storing static content centrally, i.e. email templates, notification content, .pdf reports;<br>Address: gRPC `http://localhost:5200`

### System overview

```mermaid
flowchart TB
    subgraph Services
        Blob[BlobService]
        Clinical[ClinicalService]
        Identity[IdentityService]
        Notification[NotificationService]
        Report[ReportService]
        Static[StaticService]
        Prescription[PrescriptionService]
        Registry[RegistryService]
        Scheduling[SchedulingService]
    end

    subgraph Postgres
        BlobDb[(blob_service)]
        ClinicalDb[(clinical_service)]
        IdentityDb[(identity_service)]
        NotificationDb[(notification_service)]
        ReportDb[(report_service)]
        PrescriptionDb[(prescription_service)]
        RegistryDb[(registry_service)]
        SchedulingDb[(scheduling_service)]
    end

    Minio[(MinIO bucket<br/>wcpgw-files)]
    StaticFiles[(Files on disk<br/>templates)]

    Blob --> BlobDb
    Blob --> Minio
    Clinical --> ClinicalDb
    Identity --> IdentityDb
    Notification --> NotificationDb
    Report --> ReportDb
    Static --> StaticFiles
    Prescription -.-> PrescriptionDb
    Registry --> RegistryDb
    Scheduling -.-> SchedulingDb

    classDef service fill:#000,stroke:#000,color:#fff
    classDef store fill:gray,stroke:#000,color:#fff
    classDef planned fill:none,stroke:silver,stroke-dasharray: 5 5,color:silver
    class Blob,Clinical,Identity,Notification,Registry,Report,Static service
    class BlobDb,ClinicalDb,IdentityDb,NotificationDb,RegistryDb,ReportDb,Minio,StaticFiles store
    class Prescription,Scheduling,PrescriptionDb,SchedulingDb planned
    style Services fill:none,stroke:#000,color:#000
    style Postgres fill:none,stroke:#000,color:#000
    linkStyle default stroke:gray
    linkStyle 7,9 stroke:silver
```

### Docker
Every host has a `Dockerfile` next to its project and an `appsettings.Docker.json` (environment `Docker`) that points at the containers of `infrastructure/docker` (`postgres`, `redis`, `rabbitmq`, `keycloak`, `minio`, `papercut`, `seq`) and at the other services as `http://<name>:8080`.
Images are built from the repository root; the Shared packages need `GITHUB_USERNAME` and `GITHUB_TOKEN` (read:packages):
```bash
docker build -f services/ClinicalService/src/HostSide/WebApi/Dockerfile \
  --secret id=github_username,env=GITHUB_USERNAME --secret id=github_token,env=GITHUB_TOKEN \
  -t wcpgw/clinical-service:local .
```
To build and run all of them (migrations first, then the services; only the gateway is published on `http://localhost:5000`), start the infrastructure and run `infrastructure/scripts/run-docker-services.sh`.

### Kubernetes
Manifests live in `infrastructure/kubernetes` (namespace `wcpgw`, images `wcpgw/<name>:dev`); the infrastructure keeps running in Docker and the pods reach it as `host.docker.internal`.
With Docker Desktop Kubernetes and the infrastructure running:
1. `infrastructure/scripts/k8s-build.sh` builds every image (or only the services passed as arguments);
2. `infrastructure/scripts/k8s-deploy.sh` creates the connection strings secret from `infrastructure/docker/.env`, runs the migration jobs, deploys the services and waits until they are ready.

The gateway is published on `http://localhost:5000`; stop the local or Docker Compose gateway first.