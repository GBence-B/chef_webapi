# ChefRentalApi - TODO (Séfbérlési rendszer)

- [x] 1) EF Core + SQLite beépítése a projekthez (csomagok, DbContext, connection string)
- [ ] 2) Domain modell: Berles + kalkulált totalPrice (NotMapped)
- [ ] 3) DbContext: Berlesek DbSet
- [ ] 4) DTO-k: Bejövő POST payload és válaszok
- [ ] 5) POST üzleti szabályok implementálása (400 BadRequest, ütközés chefId-ra, dátum szabályok)
- [ ] 6) API végpontok implementálása:
  - [ ] GET /api/berlesek
  - [ ] GET /api/berlesek/{id}
  - [ ] POST /api/berlesek
  - [ ] DELETE /api/berlesek/{id}
- [ ] 7) Program.cs módosítása: controllers + EF Core migráció/seed
- [x] 8) Futattás és alap ellenőrzés (dotnet run)


