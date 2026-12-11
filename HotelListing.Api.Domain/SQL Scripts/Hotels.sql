USE [HotelListingDb];
GO
INSERT INTO Hotels (Name, Address, Rating, CountryId, PerNightRate)
SELECT
    H.Name,
    H.Address,
    CAST(1 + (ABS(CHECKSUM(NEWID())) % 41) / 10.0 AS FLOAT),
    C.CountryId,
    CAST(50 + (ABS(CHECKSUM(NEWID())) % 451) AS DECIMAL(18, 2))
FROM Countries AS C
CROSS APPLY
(
    VALUES
        ('Fancy ' + C.Name + ' Palace', '13 Spooky Street, ' + C.Name),
        ('Creepy ' + C.Name + ' Hotel', '45 Red Road, ' + C.Name),
        ('Average ' + C.Name + ' Inn', '23 Shady Alley, ' + C.Name),
        ('Broken ' + C.Name + ' Villa', '13 Shady Street, ' + C.Name),
        ('Glass ' + C.Name + ' House', '45 Green Road, ' + C.Name),
        ('Major ' + C.Name + ' Inn', '43 Shady Avenue, ' + C.Name),
        ('Grand ' + C.Name + ' Tent', '7 Forest Street, ' + C.Name),
        ('Haunted ' + C.Name + ' Mansion', '13 Bloody Road, ' + C.Name),
        ('Cozy ' + C.Name + ' Cabin', '49 Warm Road, ' + C.Name)

) AS H(Name, Address)
WHERE NOT EXISTS
(
    SELECT 1
    FROM Hotels AS ExistingHotel
    WHERE ExistingHotel.Name = H.Name
      AND ExistingHotel.CountryId = C.CountryId
);