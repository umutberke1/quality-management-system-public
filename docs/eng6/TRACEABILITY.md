# Yazılım Birimi İzlenebilirlik Kaydı

| Gereksinim | Tasarım bileşeni | Yazılım birimi | Kaynak | Doğrulama |
| --- | --- | --- | --- | --- |
| FR-ORG-01 | CMP-ORG | OrganizationalUnit | `src/server/Bu.Kys.Domain/Units/OrganizationalUnit.cs` | UT-ORG-001, UT-ORG-003 |
| FR-ORG-01 | CMP-ORG | UnitService | `src/server/Bu.Kys.Application/Units/UnitService.cs` | UT-ORG-001, UT-ORG-002, UT-ORG-003 |
| FR-ORG-01 | CMP-ORG | UnitRepository | `src/server/Bu.Kys.Infrastructure/Persistence/UnitRepository.cs` | Derleme ve sonraki entegrasyon testi |
| FR-ORG-01 | CMP-ORG | UnitsController | `src/server/Bu.Kys.Api/Controllers/UnitsController.cs` | Swagger sözleşmesi ve sonraki API testi |
| NFR-MAINT-01 | CMP-PLATFORM | Katmanlı çözüm | `Bu.Kys.slnx` | `dotnet build` |
| NFR-DEP-01 | CMP-PLATFORM | Docker Compose | `docker-compose.yml` | Docker bulunan ortamda `docker compose up --build` |
| NFR-OBS-01 | CMP-PLATFORM | CorrelationIdMiddleware | `src/server/Bu.Kys.Api/Middleware/CorrelationIdMiddleware.cs` | Derleme ve HTTP başlık kontrolü |
| NFR-USE-01 | CMP-WEB | React App | `src/client/src/App.tsx` | UT-WEB-001 ve responsive görsel kontrol |
